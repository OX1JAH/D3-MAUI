using D3Gallery.Charts;
using Microsoft.Maui.Graphics;

namespace D3Net.Maui.Tests;

/// <summary>Tooltip resolution, behaviour and repaint cost, driven through the real input path (DomInputRouter).</summary>
[Collection("GlobalTokens")]
public class TooltipTest
{
    private static readonly RectF Bounds = new(0, 0, 200, 100);

    /// <summary>Two bars with element tooltips, the second inside a group whose provider is on the group.</summary>
    private static D3View ElementView(DispatcherScope scope)
    {
        var view = new D3View { DeferRedraws = false };
        view.RenderScene = (svg, b) =>
        {
            svg.SelectAll("rect.a").Data(new[] { "A" }).Join("rect").Attr("class", "a")
                .Attr("x", 10).Attr("y", 10).Attr("width", 40).Attr("height", 80).Attr("fill", "red")
                .Tooltip((string s) => TooltipContent.Create("Bar " + s).Row("Value", 42, ",d", "red"));
            var g = svg.SelectAll("g.grp").Data(new[] { "G" }).Join("g").Attr("class", "grp")
                .Tooltip((string s) => TooltipContent.Create("Group " + s));
            g.SelectAll("rect").Data(new[] { 1 }).Join("rect").Attr("x", 100).Attr("y", 10).Attr("width", 40).Attr("height", 80).Attr("fill", "blue");
        };
        view.SetViewport(Bounds);
        _ = scope;
        return view;
    }

    [Fact]
    public void ElementModeResolvesTheProviderAndWalksUpAncestors()
    {
        using var scope = new DispatcherScope();
        var view = ElementView(scope);
        int shown = 0, hidden = 0;
        view.TooltipShown += (_, _) => shown++;
        view.TooltipHidden += (_, _) => hidden++;

        view.Input.Hover(30, 50);
        Assert.Equal("Bar A", view.Tooltip.Current?.Content.Title);
        Assert.Equal("42", view.Tooltip.Current!.Content.Rows[0].Value);
        Assert.Equal("red", view.Tooltip.Current.Content.Rows[0].Swatch);
        Assert.Equal("A", view.Tooltip.Current.Content.Datum);

        view.Input.Hover(32, 52); // same element: no new Shown
        Assert.Equal(1, shown);

        view.Input.Hover(120, 50); // the rect has no provider; its parent g does
        Assert.Equal("Group G", view.Tooltip.Current?.Content.Title);
        Assert.Equal(2, shown);

        view.Input.Hover(75, 50); // empty space
        Assert.Null(view.Tooltip.Current);
        Assert.Equal(1, hidden);
    }

    [Fact]
    public void HidesOnExitAndTapElsewhereAndWhenDisabled()
    {
        using var scope = new DispatcherScope();
        var view = ElementView(scope);
        view.Input.Hover(30, 50);
        Assert.NotNull(view.Tooltip.Current);
        view.Input.HoverExit();
        Assert.Null(view.Tooltip.Current);

        // Tap: shows; a tap on empty space hides.
        view.Input.TouchStart(1, 30, 50);
        Assert.Equal(TooltipTrigger.Touch, view.Tooltip.Trigger);
        Assert.NotNull(view.Tooltip.Current);
        view.Input.TouchEnd(1, 30, 50);
        view.Input.TouchStart(2, 75, 50);
        Assert.Null(view.Tooltip.Current);
        view.Input.TouchEnd(2, 75, 50);

        view.Input.Hover(30, 50);
        Assert.NotNull(view.Tooltip.Current);
        view.IsTooltipEnabled = false;
        Assert.Null(view.Tooltip.Current);
        view.Input.Hover(31, 50);
        Assert.Null(view.Tooltip.Current);
    }

    [Fact]
    public void TouchEndHidesAfterTheDelayThroughTheTimerHost()
    {
        using var scope = new DispatcherScope();
        using var timers = new TimerScope(scope.Dispatcher);
        var view = ElementView(scope);
        view.TouchTooltipDuration = 1000;
        view.Input.TouchStart(1, 30, 50);
        view.Input.TouchMove(1, 120, 50); // scrubbing
        Assert.Equal("Group G", view.Tooltip.Current?.Content.Title);
        view.Input.TouchEnd(1, 120, 50);
        Assert.NotNull(view.Tooltip.Current);
        scope.Dispatcher.Advance(900);
        Assert.NotNull(view.Tooltip.Current);
        scope.Dispatcher.Advance(200);
        Assert.Null(view.Tooltip.Current);
    }

    [Fact]
    public void TwoFingerTouchIsAGestureNotATooltip()
    {
        using var scope = new DispatcherScope();
        var view = ElementView(scope);
        view.Input.TouchStart(1, 30, 50);
        Assert.NotNull(view.Tooltip.Current);
        view.Input.TouchStart(2, 120, 50);
        Assert.True(view.Tooltip.GestureActive);
        Assert.Null(view.Tooltip.Current);
    }

    private sealed class PointsView : D3View
    {
        public PointsView()
        {
            DeferRedraws = false;
            RenderScene = (svg, b) =>
            {
                TooltipTargets.Clear();
                TooltipTargets.Add(20, 20, TooltipContent.Create("p1"));
                TooltipTargets.Add(100, 80, TooltipContent.Create("p2"));
                TooltipTargets.Add(100, 30, TooltipContent.Create("p3"));
                TooltipTargets.Add(180, 50, TooltipContent.Create("p4"));
            };
        }
    }

    [Fact]
    public void NearestModeUsesTheQuadtreeWithinMaxDistance()
    {
        using var scope = new DispatcherScope();
        var view = new PointsView { TooltipMode = TooltipMode.Nearest, TooltipMaxDistance = 20 };
        view.SetViewport(Bounds);
        view.Input.Hover(95, 70);
        Assert.Equal("p2", view.Tooltip.Current?.Content.Title);
        Assert.Equal(new PointF(100, 80), view.Tooltip.Current!.Anchor);
        view.Input.Hover(60, 60); // nothing within 20
        Assert.Null(view.Tooltip.Current);
    }

    [Fact]
    public void NearestXSnapsToTheColumnAndPicksTheNearestY()
    {
        using var scope = new DispatcherScope();
        var view = new PointsView { TooltipMode = TooltipMode.NearestX };
        view.SetViewport(Bounds);
        view.Input.Hover(130, 95); // x nearest 100 (two targets): y nearest 80
        Assert.Equal("p2", view.Tooltip.Current?.Content.Title);
        Assert.True(view.Tooltip.Current!.SnappedX);
        Assert.Equal(100f, view.Tooltip.Current.Anchor!.Value.X);
        view.Input.Hover(130, 5);
        Assert.Equal("p3", view.Tooltip.Current?.Content.Title);
        view.Input.Hover(170, 5);
        Assert.Equal("p4", view.Tooltip.Current?.Content.Title);
    }

    [Fact]
    public void PointerMovesRepaintOnlyTheOverlay()
    {
        using var scope = new DispatcherScope();
        var view = new PointsView { TooltipMode = TooltipMode.NearestX };
        int renders = 0, layouts = 0, redraws = 0;
        var inner = view.RenderScene!;
        view.RenderScene = (svg, b) => { renders++; inner(svg, b); };
        view.SetViewport(Bounds);
        view.Paint(new RecordingCanvas(), Bounds);
        view.Renderer.LayoutUpdated += (_, _) => layouts++;
        view.Redrawing += (_, _) => redraws++;
        int rendersBefore = renders;
        for (int x = 10; x < 190; x += 7)
        {
            view.Input.Hover(x, 50);
            view.Paint(new RecordingCanvas(), Bounds);
        }
        Assert.Equal(rendersBefore, renders);
        Assert.Equal(0, layouts);
        Assert.Equal(3, redraws); // shown at x=20, then moved to the columns at 100 and 180
    }

    [Fact]
    public void CanvasHostCachesItsDrawingAndRepaintsOnlyTheOverlay()
    {
        using var scope = new DispatcherScope();
        var view = new D3CanvasView { TooltipMode = TooltipMode.NearestX };
        view.Drawing += (canvas, b) =>
        {
            canvas.FillColor = Colors.Red;
            canvas.FillRectangle(10, 10, 20, 20);
            view.TooltipTargets.Clear();
            view.TooltipTargets.Area = new RectF(0, 0, 200, 100);
            view.TooltipTargets.Add(20, 20, TooltipContent.Create("left"));
            view.TooltipTargets.Add(150, 20, TooltipContent.Create("right"));
        };
        IDrawable d = view;
        d.Draw(new RecordingCanvas(), Bounds);
        Assert.Equal(1, view.DrawCount);
        view.Tooltip.Process(new PointerInputEventArgs(PointerInputKind.MouseMove, 140, 50, false, 0, 0));
        Assert.Equal("right", view.Tooltip.Current?.Content.Title);
        var canvas = new RecordingCanvas();
        d.Draw(canvas, Bounds);
        view.Tooltip.Process(new PointerInputEventArgs(PointerInputKind.MouseMove, 30, 50, false, 0, 0));
        d.Draw(new RecordingCanvas(), Bounds);
        Assert.Equal("left", view.Tooltip.Current?.Content.Title);
        Assert.Equal(1, view.DrawCount); // replayed from the picture
        Assert.NotNull(view.TooltipPanel); // the overlay was painted on top of the replayed content
        Assert.Contains(canvas.Calls, c => c.Fill == Colors.Red);

        // The replayed picture draws the same content as a direct paint (plus the same overlay).
        var direct = new RecordingCanvas();
        view.CacheDrawing = false;
        d.Draw(direct, Bounds);
        Assert.Equal(2, view.DrawCount);
        Assert.Contains(direct.Calls, c => c.Fill == Colors.Red);
    }

    [Fact]
    public void DragZoomAndBrushSuppressTheTooltip()
    {
        using var scope = new DispatcherScope();
        using var timers = new TimerScope(scope.Dispatcher);
        foreach (var id in new[] { "scatter-zoom", "brush" })
        {
            var view = (D3View)GalleryCatalog.All.Single(e => e.Id == id).Create();
            view.DeferRedraws = false;
            view.SetViewport(new RectF(0, 0, 420, 280));
            view.Rerender();
            var points = ((ChartAxes)view.GetType().GetProperty("Axes")!.GetValue(view)!).Points();
            var t = points[points.Count / 2].Pixel;
            view.Input.Hover(t.X, t.Y);
            Assert.NotNull(view.Tooltip.Current);

            view.Input.MouseDown(t.X, t.Y);
            view.Input.MouseMove(t.X + 20, t.Y);
            view.Input.MouseMove(t.X + 40, t.Y);
            Assert.True(view.Tooltip.GestureActive, id);
            Assert.Null(view.Tooltip.Current);
            view.Input.MouseUp(t.X + 40, t.Y);
            Assert.False(view.Tooltip.GestureActive, id);
        }
    }

    [Fact]
    public void ScatterTooltipFollowsZoom()
    {
        using var scope = new DispatcherScope();
        using var timers = new TimerScope(scope.Dispatcher);
        var view = (D3View)GalleryCatalog.All.Single(e => e.Id == "scatter-zoom").Create();
        view.SetViewport(new RectF(0, 0, 420, 280));
        view.Rerender();
        var axes = ((ScatterZoomChart)view).Axes;
        var before = axes.Points().ToDictionary(t => t.Datum!, t => t.Pixel);
        string ticksBefore = string.Join(",", axes.X!.Layout!.Ticks.Select(t => t.Label));
        view.Input.Wheel(210, 140, 0, -200);
        scope.Dispatcher.Advance(1000);
        var after = axes.Points().ToDictionary(t => t.Datum!, t => t.Pixel);
        var moved = after.Keys.First(k => before.ContainsKey(k) && before[k] != after[k]);
        var p = after[moved];
        view.Input.Hover(p.X, p.Y);
        Assert.Same(moved, view.Tooltip.Current?.Content.Datum);
        // The axes followed the zoom, and so does the hover badge (read on the zoomed scale).
        Assert.NotEqual(ticksBefore, string.Join(",", axes.X!.Layout!.Ticks.Select(t => t.Label)));
        var hover = view.Tooltip.Current!.Hover!;
        Assert.Equal(p.X, (float)hover.HorizontalPixel, 0.5f);
        Assert.Equal(((ScatterPoint)moved).X, (double)hover.HorizontalValue!, 6);
    }

    [Fact]
    public void DataChangeHidesTheTooltip()
    {
        using var scope = new DispatcherScope();
        var chart = (D3Chart<IReadOnlyList<Slice>>)GalleryCatalog.All.Single(e => e.Id == "bar-axes").Create();
        chart.SetViewport(new RectF(0, 0, 420, 280));
        chart.Rerender();
        var bar = chart.Axes.Points()[0].Bar!.Value;
        chart.Input.Hover(bar.Center.X, bar.Bottom - 2);
        Assert.NotNull(chart.Tooltip.Current);
        chart.Show(chart.Data!.Select(s => s with { Value = s.Value / 2 }).ToList());
        scope.Dispatcher.RunPending();
        Assert.Null(chart.Tooltip.Current);
    }

    [Fact]
    public void ABindablePropertyChangeInvalidatesOnce()
    {
        using var scope = new DispatcherScope();
        var view = new PointsView();
        view.DeferRedraws = true;
        view.SetViewport(Bounds);
        scope.Dispatcher.RunPending();
        int redraws = 0;
        view.Redrawing += (_, _) => redraws++;
        view.TooltipMode = TooltipMode.Nearest;
        view.TooltipFontSize = 14;
        scope.Dispatcher.RunPending();
        Assert.Equal(1, redraws);

        var chart = (D3Chart<IReadOnlyList<Slice>>)GalleryCatalog.All.Single(e => e.Id == "bar-axes").Create();
        chart.SetViewport(new RectF(0, 0, 420, 280));
        scope.Dispatcher.RunPending();
        int chartRedraws = 0, renders = 0;
        chart.Redrawing += (_, _) => chartRedraws++;
        chart.Rendered += (_, _) => renders++;
        chart.Title = "Letters";
        scope.Dispatcher.RunPending();
        Assert.Equal(1, renders);
        Assert.Equal(1, chartRedraws);
    }

    [Fact]
    public void PlacementPrefersTopThenFlipsAndClamps()
    {
        var bounds = new RectF(0, 0, 300, 200);
        var size = new SizeF(100, 40);
        var top = TooltipLayout.Place(size, new PointF(150, 100), bounds);
        Assert.Equal(TooltipSide.Top, top.Side);
        Assert.Equal(new RectF(100, 50, 100, 40), top.Panel);

        var flipped = TooltipLayout.Place(size, new PointF(150, 20), bounds);
        Assert.Equal(TooltipSide.Bottom, flipped.Side);
        Assert.Equal(30, flipped.Panel.Top);

        var clamped = TooltipLayout.Place(size, new PointF(10, 100), bounds);
        Assert.Equal(TooltipSide.Top, clamped.Side);
        Assert.Equal(4, clamped.Panel.Left); // margin
        Assert.False(clamped.CaretFits(6, 6) && clamped.Panel.Left > 10);

        var right = TooltipLayout.Place(size, new PointF(290, 100), bounds, TooltipSide.Right);
        Assert.Equal(TooltipSide.Left, right.Side);
        Assert.Equal(290 - 10 - 100, right.Panel.Left);

        // Too tall for above and below: a side placement, clamped vertically.
        var tall = TooltipLayout.Place(new SizeF(80, 150), new PointF(60, 100), bounds);
        Assert.Contains(tall.Side, new[] { TooltipSide.Left, TooltipSide.Right });
        Assert.True(bounds.Contains(tall.Panel));
    }

    [Fact]
    public void ContentFormatsWithD3Format()
    {
        var c = TooltipContent.Create("T")
            .Row("Money", 1234.5, "$,.2f")
            .Row("Share", 0.256, ".0%")
            .Row("When", new DateTime(2026, 12, 14), "%b %-d");
        Assert.Equal(["$1,234.50", "26%", "Dec 14"], c.Rows.Select(r => r.Value));
        Assert.Equal("T. Money: $1,234.50. Share: 26%. When: Dec 14", c.ToText());
    }

    [Fact]
    public void StyleComesFromTokens()
    {
        var tokens = new DesignTokens();
        tokens.Set("ink", "#111111");
        var light = TooltipStyle.FromTokens(tokens, new SvgFontRegistry());
        tokens.Set("ink", "#f5f5f5");
        var dark = TooltipStyle.FromTokens(tokens, new SvgFontRegistry());
        Assert.True(LabelColors.Luminance(light.Background) > 0.9);
        Assert.True(LabelColors.Luminance(dark.Background) < 0.1);
        tokens.Set(ChartTokens.TooltipBackground, "#336699");
        Assert.Equal(Microsoft.Maui.Graphics.Color.FromArgb("#336699"), TooltipStyle.FromTokens(tokens, new SvgFontRegistry()).Background);
    }
}
