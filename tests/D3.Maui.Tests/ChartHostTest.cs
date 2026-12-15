using System.Collections.ObjectModel;
using Microsoft.Maui.Graphics;
using MColor = Microsoft.Maui.Graphics.Color;

namespace D3Net.Maui.Tests;

public class ChartHostTest
{
    private sealed class Bars : D3Chart<IReadOnlyList<double>>
    {
        public int Renders;
        public List<bool> AnimatedLog { get; } = [];
        public RectF LastBounds;

        protected override void Render(Selection svg, IReadOnlyList<double> data, RectF bounds)
        {
            Renders++;
            AnimatedLog.Add(Animated);
            LastBounds = bounds;
            var x = D3.ScaleBand<int>().Domain(Enumerable.Range(0, data.Count)).Range([bounds.Left, bounds.Right]).Padding(0.1);
            var y = D3.ScaleLinear().Domain([0, data.Count == 0 ? 1 : data.Max()]).Range([bounds.Bottom, bounds.Top]);
            svg.SelectAll("rect").Data(data.Select((v, i) => (v, i)).ToList()).Join("rect")
                .Attr<(double V, int I)>("x", d => x.Invoke(d.I))
                .Attr<(double V, int I)>("y", d => y.Invoke(d.V))
                .Attr("width", x.Bandwidth())
                .Attr<(double V, int I)>("height", d => bounds.Bottom - y.Invoke(d.V))
                .Attr("fill", "var(--accent)");
        }

        protected override string? Describe(IReadOnlyList<double> data) => $"{data.Count} bars";
    }

    [Fact]
    public void ShowRendersOncePerDispatcherTurn()
    {
        using var scope = new DispatcherScope();
        var chart = new Bars();
        Assert.Same(scope.Dispatcher, chart.Dispatcher);
        chart.SetViewport(new RectF(0, 0, 100, 50));
        Assert.Equal(0, chart.Renders); // no data yet: RenderEmpty
        chart.Show([1, 2, 3]);
        chart.Show([3, 2, 1]);
        chart.Show([4, 5, 6, 7]);
        Assert.Equal(0, chart.Renders);
        scope.Dispatcher.RunPending();
        Assert.Equal(1, chart.Renders);
        Assert.Equal(4, chart.Svg.SelectAll("rect").Size());
        Assert.Equal("4 bars", SemanticProperties.GetDescription(chart));
        Assert.Equal(new RectF(0, 0, 100, 50), chart.LastBounds);
    }

    [Fact]
    public void ShowSameListAgainRefreshes()
    {
        using var scope = new DispatcherScope();
        var chart = new Bars();
        chart.SetViewport(new RectF(0, 0, 100, 50));
        var list = new List<double> { 1, 2 };
        chart.Show(list);
        scope.Dispatcher.RunPending();
        list.Add(3);
        chart.Show(list);
        scope.Dispatcher.RunPending();
        Assert.Equal(2, chart.Renders);
        Assert.Equal(3, chart.Svg.SelectAll("rect").Size());
    }

    [Fact]
    public void BindableDataAndObservableCollection()
    {
        using var scope = new DispatcherScope();
        var chart = new Bars();
        chart.SetViewport(new RectF(0, 0, 100, 50));
        var items = new ObservableCollection<double> { 1, 2 };
        var vm = new { Items = items };
        chart.BindingContext = vm;
        chart.SetBinding(Bars.DataProperty, "Items");
        scope.Dispatcher.RunPending();
        Assert.Equal(1, chart.Renders);
        items.Add(3);
        items.Add(4);
        items[0] = 9;
        scope.Dispatcher.RunPending();
        Assert.Equal(2, chart.Renders);
        Assert.Equal(4, chart.Svg.SelectAll("rect").Size());
        chart.Data = null;
        items.Add(5); // unsubscribed
        scope.Dispatcher.RunPending();
        Assert.Equal(2, chart.Renders);
        Assert.Equal(0, chart.Svg.SelectAll("rect").Size());
    }

    [Fact]
    public void ResizeRerenders()
    {
        using var scope = new DispatcherScope();
        var chart = new Bars();
        chart.Show([1, 2]);
        scope.Dispatcher.RunPending();
        Assert.Equal(0, chart.Renders); // no size yet
        chart.SetViewport(new RectF(0, 0, 100, 50));
        Assert.Equal(1, chart.Renders);
        chart.SetViewport(new RectF(0, 0, 200, 50));
        Assert.Equal(2, chart.Renders);
        Assert.Equal("200", chart.SvgElement.GetAttribute("width"));
    }

    [Fact]
    public void TokenChangesRepaintOnceWithoutRerendering()
    {
        using var scope = new DispatcherScope();
        var chart = new Bars();
        chart.SetViewport(new RectF(0, 0, 100, 50));
        chart.Show([1, 2, 3]);
        scope.Dispatcher.RunPending();
        int redraws = 0;
        chart.Redrawing += (_, _) => redraws++;
        chart.Accent = Colors.Red;
        chart.Ink = Colors.White;
        chart.Rule = Colors.Gray;
        Assert.Equal(0, redraws);
        scope.Dispatcher.RunPending();
        Assert.Equal(1, redraws);
        Assert.Equal(1, chart.Renders);
        var canvas = new RecordingCanvas();
        chart.Paint(canvas, chart.Viewport);
        Assert.All(canvas.Calls.Where(c => c.Op == "FillPath"), c => Assert.Equal(Colors.Red, c.Fill));
        chart.Accent = Colors.Blue;
        scope.Dispatcher.RunPending();
        canvas = new RecordingCanvas();
        chart.Paint(canvas, chart.Viewport);
        Assert.All(canvas.Calls.Where(c => c.Op == "FillPath"), c => Assert.Equal(Colors.Blue, c.Fill));
    }

    [Fact]
    public void DomMutationsCoalesceIntoOneRedraw()
    {
        using var scope = new DispatcherScope();
        var view = new D3View();
        view.SetViewport(new RectF(0, 0, 100, 100));
        scope.Dispatcher.RunPending();
        int redraws = 0;
        view.Redrawing += (_, _) => redraws++;
        for (int i = 0; i < 50; i++) view.Svg.Append("circle").Attr("r", i);
        scope.Dispatcher.RunPending();
        Assert.Equal(1, redraws);
    }

    [Fact]
    public void ThemeTokensFlowIntoCurrentColor()
    {
        using var scope = new DispatcherScope();
        var view = new Bars { Ink = MColor.FromArgb("#123456") };
        view.SetViewport(new RectF(0, 0, 100, 100));
        view.Svg.Append("line").Attr("x2", 10).Attr("stroke", "currentColor");
        var canvas = new RecordingCanvas();
        view.Paint(canvas, view.Viewport);
        Assert.Equal(MColor.FromArgb("#123456"), canvas.Calls.Single(c => c.Op == "DrawPath").Stroke);
    }

    [Fact]
    public void UnsetTokenPropertiesFollowTheGlobalTheme()
    {
        using var scope = new DispatcherScope();
        var theme = new DesignTokens();
        var chart = new Bars();
        chart.Tokens.Parent = theme;
        theme.Set("accent", Colors.Orange);
        chart.SetViewport(new RectF(0, 0, 100, 50));
        chart.Show([1, 2]);
        scope.Dispatcher.RunPending();
        var canvas = new RecordingCanvas();
        chart.Paint(canvas, chart.Viewport);
        Assert.All(canvas.Calls, c => Assert.Equal(Colors.Orange, c.Fill));
        Assert.Null(chart.Accent);
        chart.Accent = Colors.Red;             // local override
        canvas = new RecordingCanvas();
        chart.Paint(canvas, chart.Viewport);
        Assert.All(canvas.Calls, c => Assert.Equal(Colors.Red, c.Fill));
        chart.Accent = null;                   // back to the theme
        theme.Set("accent", Colors.Purple);
        canvas = new RecordingCanvas();
        chart.Paint(canvas, chart.Viewport);
        Assert.All(canvas.Calls, c => Assert.Equal(Colors.Purple, c.Fill));
    }

    [Fact]
    public void AnimatedOnlyForUpdatesWithDurationAndMotion()
    {
        using var scope = new DispatcherScope();
        var chart = new Bars { UpdateDuration = 300 };
        chart.SetViewport(new RectF(0, 0, 100, 50));
        chart.Show([1]);
        scope.Dispatcher.RunPending();
        chart.Show([2]);
        scope.Dispatcher.RunPending();
        D3Maui.ReduceMotion = true;
        try
        {
            chart.Show([3]);
            scope.Dispatcher.RunPending();
        }
        finally
        {
            D3Maui.ReduceMotion = false;
        }
        Assert.Equal([false, true, false], chart.AnimatedLog);
    }

    private sealed class Spark : D3CanvasChart<double[]>
    {
        protected override void Draw(ICanvas canvas, RectF bounds, double[] data)
        {
            var x = D3.ScaleLinear().Domain([0, data.Length - 1]).Range([bounds.Left, bounds.Right]);
            var y = D3.ScaleLinear().Domain([0, data.Max()]).Range([bounds.Bottom, bounds.Top]);
            canvas.StrokeColor = Color(ChartTokens.Accent);
            canvas.DrawPath(D3.Line<double>((d, i, _) => x.Invoke(i), (d, _, _) => y.Invoke(d)).ToPathF(data));
        }
    }

    [Fact]
    public void CanvasChartDrawsAndCoalesces()
    {
        using var scope = new DispatcherScope();
        var chart = new Spark { Accent = Colors.Green };
        int redraws = 0;
        chart.Redrawing += (_, _) => redraws++;
        chart.Show([1, 3, 2]);
        chart.Accent = Colors.Orange;
        scope.Dispatcher.RunPending();
        Assert.Equal(1, redraws);
        var canvas = new RecordingCanvas();
        chart.Paint(canvas, new RectF(0, 0, 20, 10));
        var call = Assert.Single(canvas.Calls);
        Assert.Equal(Colors.Orange, call.Stroke);
        Assert.Equal("M0,6.667L10,0L20,3.333", PathAssert.Describe(call.Path!));
    }
}

public class DesignTokensTest
{
    [Fact]
    public void ChildrenFollowParentAndAreHeldWeakly()
    {
        var parent = new DesignTokens();
        var child = new DesignTokens(parent);
        int changes = 0;
        child.Changed += (_, _) => changes++;
        parent.Set("ink", "red");
        Assert.Equal(1, changes);
        Assert.Equal("red", child.Get("ink"));
        using (parent.BeginUpdate())
        {
            parent.Set("a", "1");
            parent.Set("b", "2");
        }
        Assert.Equal(2, changes);

        var weak = MakeOrphan(parent);
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        Assert.False(weak.TryGetTarget(out _));
        parent.Set("ink", "blue"); // prunes the dead child without error
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    private static WeakReference<DesignTokens> MakeOrphan(DesignTokens parent) => new(new DesignTokens(parent));
}
