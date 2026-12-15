using Microsoft.Maui.Graphics;

namespace D3Net.Maui.Tests;

/// <summary>Keeps the README / Maui.md quick-start code compiling and working.</summary>
public class ReadmeExampleTest
{
    public sealed class SpendChart : D3Chart<IReadOnlyList<double>>
    {
        public SpendChart() => UpdateDuration = 300;

        protected override void Render(Selection svg, IReadOnlyList<double> data, RectF bounds)
        {
            var x = D3.ScaleLinear().Domain([0, data.Count - 1]).Range([bounds.Left + 4, bounds.Right - 4]);
            var y = D3.ScaleLinear().Domain([0, data.Max()]).Nice().Range([bounds.Bottom - 4, bounds.Top + 4]);
            var line = D3.Line<double>((d, i, _) => x.Invoke(i), (d, _, _) => y.Invoke(d));

            var path = svg.SelectAll("path").Data([data]).Join("path")
                .Attr("fill", "none").Attr("stroke", "var(--accent)").Attr("stroke-width", 2);
            if (Animated) path.Transition().Duration(UpdateDuration).Attr("d", line.Invoke(data));
            else path.Attr("d", line.Invoke(data));
        }

        protected override string? Describe(IReadOnlyList<double> data) => $"Spending, {data.Count} days";
    }

    public sealed record Day(DateTime Date, double Value, double Change);

    /// <summary>The README "Axes" / "Crosshair &amp; tooltips" example.</summary>
    public sealed class BalanceChart : D3Chart<IReadOnlyList<Day>>
    {
        public BalanceChart() => TooltipMode = TooltipMode.NearestX;

        protected override void ConfigureAxes(IReadOnlyList<Day> data)
        {
            Axes.X = ChartAxis.Bottom(D3.ScaleTime().Domain([data[0].Date, data[^1].Date]))
                .WithFormat(null, "%a, %b %-d, %Y");
            Axes.Y = ChartAxis.Left(D3.ScaleLinear().Domain([0, data.Max(d => d.Value)]))
                .WithTitle("Balance").WithUnit("USD").WithFormat("$~s", "$,.0f").WithMinorTicks(1);
            Axes.X.PlotLines.Add(new AxisPlotLine(data[2].Date, "Today"));
            Series.Add("Balance", "var(--accent)", data, d => d.Date, d => d.Value);
        }

        protected override void Render(Selection svg, IReadOnlyList<Day> data, RectF plot)
        {
            var x = Axes.X!.ScaleAs<ScaleTime<double, double>>();
            var y = Axes.Y!.ScaleAs<ScaleLinear<double, double>>();
            svg.SelectAll("path").Data([data]).Join("path").Attr("fill", "none").Attr("stroke", "var(--accent)")
                .Attr("d", D3.Line<Day>(d => x.Invoke(d.Date), d => y.Invoke(d.Value)).Invoke(data));
        }

        protected override TooltipContent? ComposeTooltip(AxisHover hover)
        {
            var c = hover.CreateDefaultContent();
            if (hover.Points.FirstOrDefault()?.Datum is Day d) c.Row("Change", D3.Format("+$,.0f").Invoke(d.Change));
            return c;
        }
    }

    [Fact]
    public void AxesExampleWorks()
    {
        using var scope = new DispatcherScope();
        var chart = new BalanceChart();
        chart.SetViewport(new RectF(0, 0, 400, 240));
        var start = new DateTime(2026, 5, 1);
        chart.Show([.. Enumerable.Range(0, 7).Select(i => new Day(start.AddDays(i), 1000 + 100 * i, 100))]);
        scope.Dispatcher.RunPending();
        Assert.True(chart.PlotBounds.Left > 30);
        var p = chart.Axes.Points()[3].Pixel;
        chart.Input.Hover(p.X, p.Y);
        var tip = chart.Tooltip.Current!.Content;
        Assert.Equal("Mon, May 4, 2026", tip.Title);
        Assert.Equal(("Balance", "$1,300 USD"), (tip.Rows[0].Label, tip.Rows[0].Value));
        Assert.Equal("+$100", tip.Rows[1].Value);
    }

    [Fact]
    public void QuickStartWorks()
    {
        using var scope = new DispatcherScope();
        var chart = new SpendChart { HeightRequest = 160, Accent = Colors.Teal };
        chart.SetViewport(new RectF(0, 0, 300, 160));
        chart.Show([12, 30, 18, 44, 27]);
        scope.Dispatcher.RunPending();
        var canvas = new RecordingCanvas();
        chart.Paint(canvas, chart.Viewport);
        var stroke = Assert.Single(canvas.Calls);
        Assert.Equal(Colors.Teal, stroke.Stroke);
        Assert.Equal("Spending, 5 days", SemanticProperties.GetDescription(chart));
    }

    public sealed record Row(string Name, double Value);

    /// <summary>The README "Tooltips" and "Labels" examples in one chart.</summary>
    public sealed class BarsChart : D3Chart<IReadOnlyList<Row>>
    {
        public BarsChart() { Title = "Spending"; XAxisTitle = "Month"; YAxisTitle = "USD"; }

        protected override void Render(Selection svg, IReadOnlyList<Row> data, RectF bounds)
        {
            double total = data.Sum(r => r.Value);
            var x = D3.ScaleBand<string>().Domain(data.Select(r => r.Name)).Range([bounds.Left, bounds.Right]).Padding(0.1);
            var y = D3.ScaleLinear().Domain([0, data.Max(r => r.Value)]).Nice().Range([bounds.Bottom, bounds.Top]);
            var bars = svg.SelectAll("rect").Data(data).Join("rect")
                .Attr("x", (Row r) => x.Invoke(r.Name) ?? 0).Attr("y", (Row r) => y.Invoke(r.Value))
                .Attr("width", x.Bandwidth()).Attr("height", (Row r) => bounds.Bottom - y.Invoke(r.Value)).Attr("fill", "var(--accent)")
                .Tooltip((Row r) => TooltipContent.Create(r.Name, r)
                    .Row("Amount", r.Value, "$,.0f", "var(--accent)")
                    .Row("Share", r.Value / total, ".1%"));
            if (ShowDataLabels)
                bars.Labels((Row r) => D3.Format("$~s").Invoke(r.Value), LabelPosition.Inside,
                    options: new LabelOptions { Collision = LabelCollision.Hide }, priority: r => r.Value);
        }

        protected override IEnumerable<LegendItem>? GetLegend(IReadOnlyList<Row> data) => [new("Spend", "var(--accent)")];
    }

    [Fact]
    public void TooltipAndLabelExamplesWork()
    {
        using var scope = new DispatcherScope();
        var chart = new BarsChart();
        chart.SetViewport(new RectF(0, 0, 300, 200));
        chart.Show([new Row("Jan", 1200), new Row("Feb", 800), new Row("Mar", 1500)]);
        scope.Dispatcher.RunPending();
        Assert.True(chart.PlotBounds.Top > 20);
        Assert.Equal(3, chart.Svg.SelectAll("text.label").Size());
        var bar = chart.Svg.SelectAll("rect").Nodes().Cast<DomElement>().Last();
        double bx = double.Parse(bar.GetAttribute("x")!, System.Globalization.CultureInfo.InvariantCulture) + 5;
        chart.Input.Hover(bx, chart.PlotBounds.Bottom - 5);
        Assert.Equal("Mar", chart.Tooltip.Current?.Content.Title);
        Assert.Equal(["$1,500", "42.9%"], chart.Tooltip.Current!.Content.Rows.Select(r => r.Value));
    }
}
