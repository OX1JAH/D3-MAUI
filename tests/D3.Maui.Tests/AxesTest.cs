using D3Gallery.Charts;
using Microsoft.Maui.Graphics;

namespace D3Net.Maui.Tests;

/// <summary>The axis model: layout (margins, thinning / rotation, minor ticks, multi-level time labels, band,
/// reversed, secondary axis), hover resolution and badges (linear, time, band, log, zoom), the default tooltip, radial
/// ticks, the colour legend, and overlay-only repaint.</summary>
[Collection("GlobalTokens")]
public class AxesTest
{
    private static readonly AxisTextMeasure Measure = (text, size, weight) => new SizeF(text.Length * size * 0.6f, size * 1.2f);
    private static readonly RectF View = new(0, 0, 400, 300);

    private static ChartAxes NewAxes() => new(() => { });

    [Fact]
    public void ArrangeReservesMarginsForLabelsAndTitles()
    {
        var axes = NewAxes();
        axes.X = ChartAxis.Bottom(D3.ScaleLinear().Domain([0, 100])).WithTitle("Spend");
        axes.Y = ChartAxis.Left(D3.ScaleLinear().Domain([0, 123456])).WithTitle("Amount").WithFormat("$,.0f");
        var plot = axes.Arrange(View, View, Measure);
        var x = axes.X.Layout!;
        var y = axes.Y.Layout!;
        // The left margin holds the widest tick label, the tick, the padding and the title.
        float widest = y.Ticks.Where(t => t.LabelVisible).Max(t => Measure(t.Label, 10, 400).Width);
        Assert.True(plot.Left >= widest + axes.Y.TickSize + axes.Y.TickPadding + 11, $"{plot.Left} < {widest}");
        Assert.True(View.Bottom - plot.Bottom >= x.Thickness - 0.5f);
        // Ranges are in view coordinates and match the plot.
        Assert.Equal(plot.Left, axes.X.PositionOf(0.0), 3);
        Assert.Equal(plot.Right, axes.X.PositionOf(100.0), 3);
        Assert.Equal(plot.Bottom, axes.Y.PositionOf(0.0), 3);
        // Nice domain: the top tick is the domain end.
        Assert.Equal(140000, (double)axes.Y.Scale.Domain()[1]!, 6);
        Assert.Contains(y.Ticks, t => t.Label == "$140,000");
    }

    [Fact]
    public void TicksComeFromTheScale()
    {
        var axes = NewAxes();
        var scale = D3.ScaleLinear().Domain([0, 1]);
        axes.X = ChartAxis.Bottom(scale).WithTicks(5).WithFormat("%");
        axes.Arrange(View, View, Measure);
        Assert.Equal(scale.Ticks(5), axes.X.Layout!.Ticks.Select(t => (double)t.Value!).ToArray());
        Assert.Equal(["0%", "20%", "40%", "60%", "80%", "100%"], axes.X.Layout.Ticks.Select(t => t.Label));
    }

    [Fact]
    public void LongCategoryLabelsRotateShortOnesThin()
    {
        var axes = NewAxes();
        var names = Enumerable.Range(0, 30).Select(i => "Category number " + i).ToList();
        axes.X = ChartAxis.Bottom(D3.ScaleBand<string>().Domain(names));
        axes.Y = ChartAxis.Left(D3.ScaleLinear().Domain([0, 1]));
        axes.Arrange(View, View, Measure);
        Assert.Equal(-45, axes.X.Layout!.Rotation);

        var letters = NewAxes();
        letters.X = ChartAxis.Bottom(D3.ScaleBand<string>().Domain(Enumerable.Range(0, 26).Select(i => ((char)('A' + i)).ToString() + "x")));
        letters.Arrange(new RectF(0, 0, 300, 200), new RectF(0, 0, 300, 200), Measure);
        var l = letters.X.Layout!;
        Assert.Equal(0, l.Rotation);
        Assert.True(l.LabelStride > 1);
        // Visible labels never overlap.
        var boxes = l.Ticks.Where(t => t.LabelVisible).Select(t => t.LabelBox).OrderBy(b => b.Left).ToList();
        for (int i = 1; i < boxes.Count; i++) Assert.True(boxes[i - 1].Right <= boxes[i].Left + 0.5f);
    }

    [Fact]
    public void MinorTicksSubdivideTheMajors()
    {
        var axes = NewAxes();
        axes.X = ChartAxis.Bottom(D3.ScaleLinear().Domain([0, 100])).WithTicks(5).WithMinorTicks(4);
        axes.Arrange(View, View, Measure);
        var l = axes.X.Layout!;
        double step = l.Ticks[1].Position - l.Ticks[0].Position;
        Assert.Equal(4 * (l.Ticks.Count - 1), l.MinorPositions.Count);
        Assert.Contains(l.MinorPositions, p => Math.Abs(p - (l.Ticks[0].Position + step / 5)) < 0.01);

        var log = NewAxes();
        log.Y = ChartAxis.Left(D3.ScaleLog().Domain([1, 1000])).WithMinorTicks(1);
        log.Arrange(View, View, Measure);
        // 2…9 inside each decade: the scale's own log ticks between the majors.
        Assert.True(log.Y.Layout!.MinorPositions.Count >= 16);
    }

    [Fact]
    public void TimeAxisHasASecondLabelLevel()
    {
        var axes = NewAxes();
        axes.X = ChartAxis.Bottom(D3.ScaleTime().Domain([new DateTime(2026, 1, 1), new DateTime(2026, 12, 31)]));
        axes.Arrange(new RectF(0, 0, 900, 300), new RectF(0, 0, 900, 300), Measure);
        var ticks = axes.X.Layout!.Ticks;
        Assert.Contains(ticks, t => t.Label == "Jan" && t.Label2 == "2026");
        Assert.Contains(ticks, t => t.Label == "Jul");
        Assert.Single(ticks, t => !string.IsNullOrEmpty(t.Label2));
    }

    [Fact]
    public void ReversedAndSecondaryAxes()
    {
        var axes = NewAxes();
        axes.X = ChartAxis.Bottom(D3.ScaleLinear().Domain([0, 10]));
        axes.X.Reversed = true;
        axes.Y = ChartAxis.Left(D3.ScaleLinear().Domain([0, 100])).WithTitle("Left");
        axes.Y2 = ChartAxis.Right(D3.ScaleLinear().Domain([0, 1])).WithTitle("Right").WithFormat("%");
        var plot = axes.Arrange(View, View, Measure);
        Assert.Equal(plot.Right, axes.X.PositionOf(0.0), 3);
        Assert.True(View.Right - plot.Right > 20, "right margin for the secondary axis");
        Assert.Equal(plot.Top, axes.Y2.PositionOf(1.0), 3);
        // Vertical band axes read top to bottom.
        var bands = NewAxes();
        bands.Y = ChartAxis.Left(D3.ScaleBand<string>().Domain(["a", "b", "c"]));
        bands.Arrange(View, View, Measure);
        Assert.True(bands.Y.PositionOf("a") < bands.Y.PositionOf("c"));
    }

    private static ChartAxes LineAxes(out List<(DateTime D, double V)> data)
    {
        var axes = NewAxes();
        var start = new DateTime(2026, 1, 1);
        data = Enumerable.Range(0, 10).Select(i => (start.AddDays(i), 10.0 + i)).ToList();
        axes.X = ChartAxis.Bottom(D3.ScaleTime().Domain([data[0].D, data[^1].D])).WithTitle("Day").WithFormat(null, "%b %-d");
        axes.Y = ChartAxis.Left(D3.ScaleLinear().Domain([0, 20])).WithTitle("Value").WithUnit("kg").WithFormat(null, ".1f");
        axes.Series.Add("A", "red", data, p => p.D, p => p.V);
        axes.Series.Add("B", "blue", data, p => p.D, p => p.V * 0.5);
        axes.Arrange(View, View, Measure);
        return axes;
    }

    [Fact]
    public void SharedHoverSnapsToTheNearestXAndBuildsTheTooltipFromTheAxes()
    {
        var axes = LineAxes(out var data);
        double px = axes.X!.PositionOf(data[4].D) + 3;
        var hover = axes.Resolve(new PointF((float)px, axes.Plot.Center.Y), TooltipMode.NearestX)!;
        Assert.Equal(data[4].D, hover.IndexValue);
        Assert.Equal(axes.X.PositionOf(data[4].D), hover.IndexPixel, 3);
        var content = hover.CreateDefaultContent();
        Assert.Equal("Day: Jan 5", content.Title);
        // Rows in visual order (A is higher on screen), values with the axis format and unit.
        Assert.Equal(["A", "B"], content.Rows.Select(r => r.Label));
        Assert.Equal("14.0 kg", content.Rows[0].Value);
        Assert.Equal("7.0 kg", content.Rows[1].Value);
        Assert.Equal("red", content.Rows[0].Swatch);
        // The value badge reads the focused point on the value axis.
        Assert.Equal("Jan 5", hover.HorizontalAxis!.FormatValue(hover.HorizontalValue));
        Assert.EndsWith("kg", hover.VerticalAxis!.FormatValue(hover.VerticalValue));
    }

    [Fact]
    public void TotalPercentAndStackedFocus()
    {
        var axes = NewAxes();
        axes.X = ChartAxis.Bottom(D3.ScalePoint<string>().Domain(["a", "b"]));
        axes.Y = ChartAxis.Left(D3.ScaleLinear().Domain([0, 10])).WithFormat(null, ",.0f");
        int[] idx = [0, 1];
        axes.Series.Add("Low", "red", idx, i => i == 0 ? "a" : "b", i => 2, SeriesKind.Area, plotY: i => 2);
        axes.Series.Add("High", "blue", idx, i => i == 0 ? "a" : "b", i => 6, SeriesKind.Area, plotY: i => 8);
        axes.Series.Stacked = true;
        axes.Series.TotalLabel = "Total";
        axes.Series.ShowPercent = true;
        axes.Arrange(View, View, Measure);
        var hover = axes.Resolve(new PointF((float)axes.X.PositionOf("b"), axes.Plot.Bottom - 2), TooltipMode.NearestX)!;
        Assert.Equal("b", hover.IndexValue);
        Assert.Equal(8, Convert.ToDouble(hover.Value, System.Globalization.CultureInfo.InvariantCulture), 6); // the stack top
        var c = hover.CreateDefaultContent();
        Assert.Equal(["High", "Low", "Total"], c.Rows.Select(r => r.Label));
        Assert.Equal("6 · 75%", c.Rows[0].Value);
        Assert.Equal("8", c.Rows[2].Value);
    }

    [Fact]
    public void BandHoverAndSplitHover()
    {
        var axes = NewAxes();
        string[] cats = ["x", "y", "z"];
        axes.X = ChartAxis.Bottom(D3.ScaleBand<string>().Domain(cats).Padding(0.2)).WithTitle("Cat");
        axes.Y = ChartAxis.Left(D3.ScaleLinear().Domain([0, 3]));
        axes.Series.Add("N", "red", cats, c => c, c => cats.ToList().IndexOf(c) + 1, SeriesKind.Bar);
        axes.Arrange(View, View, Measure);
        // Anywhere in y's band (even far above the bar) reads "y".
        var hover = axes.Resolve(new PointF((float)axes.X.PositionOf("y") + 5, axes.Plot.Top + 2), TooltipMode.NearestX)!;
        Assert.Equal("y", hover.IndexValue);
        Assert.Equal("Cat: y", hover.Header());
        var hit = ChartAxes.HitFor(hover, hover.CreateDefaultContent(), TooltipPlacement.Auto);
        Assert.Single(hit.Avoid); // the hovered bar

        var split = axes.Resolve(new PointF((float)axes.X.PositionOf("z"), (float)axes.Y.PositionOf(3.0) + 1), TooltipMode.Nearest)!;
        Assert.True(split.Split);
        var c = split.CreateDefaultContent();
        Assert.Equal("N", c.Title);
        Assert.Equal("Cat", c.Rows[0].Label);
        Assert.Equal("z", c.Rows[0].Value);
    }

    [Fact]
    public void LogAxisBadgeAndFreeCrosshair()
    {
        var axes = NewAxes();
        axes.X = ChartAxis.Bottom(D3.ScaleLinear().Domain([0, 10]));
        axes.Y = ChartAxis.Left(D3.ScaleLog().Domain([1, 1000]));
        axes.Series.Add("S", "red", new[] { 5.0 }, v => v, v => 100);
        axes.CrosshairSnap = false;
        axes.Arrange(View, View, Measure);
        float y = (float)axes.Y.PositionOf(10.0);
        var hover = axes.Resolve(new PointF((float)axes.X.PositionOf(5.0), y), TooltipMode.NearestX)!;
        Assert.False(hover.Snapped);
        Assert.Equal(y, (float)hover.VerticalPixel, 0.01f);
        Assert.Equal("10", axes.Y.FormatValue(hover.VerticalValue));
    }

    [Fact]
    public void ZoomRescalesTicksAndBadges()
    {
        var axes = LineAxes(out var data);
        axes.Y = ChartAxis.Left(D3.ScaleLinear().Domain([0, 20]));
        axes.X = ChartAxis.Bottom(D3.ScaleLinear().Domain([0, 100]));
        axes.Series.Clear();
        axes.Series.Add("P", "red", new[] { 50.0 }, v => v, v => 10);
        axes.Arrange(View, View, Measure);
        string before = string.Join(",", axes.X.Layout!.Ticks.Select(t => t.Label));
        axes.X.Zoom(new ZoomTransform(4, -3 * axes.Plot.Center.X, 0));
        axes.Relayout();
        string after = string.Join(",", axes.X.Layout!.Ticks.Select(t => t.Label));
        Assert.NotEqual(before, after);
        var p = axes.Points()[0].Pixel;
        var hover = axes.Resolve(p, TooltipMode.NearestX)!;
        Assert.Equal(50.0, (double)hover.HorizontalValue!, 6);
        Assert.Equal(axes.X.PositionOf(50.0), hover.HorizontalPixel, 3);
    }

    [Fact]
    public void RadialTicksAndValueAtPointer()
    {
        var axis = new RadialAxis(D3.ScaleLinear().Domain([0, 100])) { TickStep = 10, MinorTicks = 1, Center = new PointF(100, 100), Radius = 50 };
        Assert.Equal(Enumerable.Range(0, 11).Select(i => i * 10.0), axis.Ticks());
        Assert.Equal(10, axis.MinorTickValues().Count);
        Assert.Contains(5.0, axis.MinorTickValues());
        // 50 sits at 12 o'clock on the default 270° gauge.
        Assert.Equal(0, axis.AngleOf(50), 6);
        Assert.Equal(50, axis.ValueAt(new PointF(100, 20))!.Value, 6);
        Assert.Null(axis.ValueAt(new PointF(100, 180))); // the gap at the bottom
        var full = new RadialAxis(D3.ScaleLinear().Domain([0, 1])) { StartAngle = 0, EndAngle = 2 * Math.PI, TickStep = 0.25 };
        Assert.Equal([0, 0.25, 0.5, 0.75], full.Ticks()); // 100 % coincides with 0 %
    }

    [Fact]
    public void ColorLegendTicksAndMarker()
    {
        var axes = NewAxes();
        var legend = axes.ColorLegend = ColorScaleLegend.Continuous(t => D3.InterpolateBlues(t), 0, 1);
        legend.Format = "%";
        legend.Title = "Share";
        var plot = axes.Arrange(View, View, Measure);
        Assert.True(plot.Bottom < View.Bottom - 20, "room reserved for the legend");
        var labels = legend.Layout!.Ticks.Where(t => t.LabelVisible).Select(t => t.Label).ToList();
        Assert.Contains("0%", labels);
        Assert.Contains("100%", labels);
        Assert.True(labels.Count >= 3);
        // The marker reads the value on the legend's axis.
        double p = legend.Axis.PositionOf(0.42);
        Assert.InRange(p, legend.RampBox.Left, legend.RampBox.Right);
        Assert.Equal(0.42, (double)legend.Axis.ValueAt(p)!, 6);

        var stepped = ColorScaleLegend.From(D3.ScaleQuantize<string>([0, 100], ["a", "b", "c", "d"]));
        var a2 = NewAxes();
        a2.ColorLegend = stepped;
        a2.Arrange(View, View, Measure);
        Assert.Equal([0.0, 25, 50, 75, 100], stepped.Layout!.Ticks.Select(t => Convert.ToDouble(t.Value, System.Globalization.CultureInfo.InvariantCulture)));
    }

    [Fact]
    public void HoverRepaintsOnlyTheOverlay()
    {
        using var scope = new DispatcherScope();
        var view = (D3CanvasView)GalleryCatalog.All.Single(e => e.Id == "pair-bars").Create();
        var bounds = new RectF(0, 0, 420, 280);
        ChartHarness.Prepare(view, bounds);
        // Paint the way the platform does (IDrawable: the drawing is cached, the overlay is not).
        void Frame() => PngRenderer.Render("_overlay", bounds.Width, bounds.Height, (c, b) => ((IDrawable)view).Draw(c, b), null, System.IO.Path.Combine(PngRenderer.RepoRoot, ".work", "Axes", "tmp"));
        Frame();
        int draws = view.DrawCount;
        var presenter = ChartHarness.Presenter(view);
        int paints = presenter.PaintCount;
        var axes = ((PairBarsChart)view).Axes;
        foreach (var month in new[] { "JUL", "AUG", "SEP" })
        {
            ChartHarness.Hover(view, new PointF((float)axes.X!.PositionOf(month), axes.Plot.Center.Y));
            Frame();
        }
        Assert.Equal(draws, view.DrawCount); // the chart (axes included) was replayed from the cache
        Assert.Equal(paints + 3, presenter.PaintCount);
        Assert.Equal("Month: SEP", view.Tooltip.Current!.Content.Title);
    }

    /// <summary>For every chart, a grid of pointer positions: whenever a tooltip shows, it stays in the view, clear
    /// of the badges and the hovered marks, and (axis hovers) inside the plot.</summary>
    [Theory]
    [MemberData(nameof(AxesRenderTest.Ids), MemberType = typeof(AxesRenderTest))]
    public void PlacementNeverCoversMarksBadgesOrAxes(string id)
    {
        var previous = DesignTokens.Global.Names.ToDictionary(n => n, n => DesignTokens.Global.Get(n));
        GalleryTheme.Apply(DesignTokens.Global, false);
        try
        {
            using var scope = new DispatcherScope();
            using var timers = new TimerScope(scope.Dispatcher);
            var view = GalleryCatalog.All.Single(e => e.Id == id).Create();
            var bounds = new RectF(0, 0, 390, 300);
            ChartHarness.Prepare(view, bounds);
            int shown = 0;
            for (float y = 10; y < bounds.Height; y += 23)
                for (float x = 10; x < bounds.Width; x += 29)
                {
                    if (!ChartHarness.Hover(view, new PointF(x, y))) continue;
                    PngRenderer.Render("_grid", bounds.Width, bounds.Height, ChartHarness.PaintOf(view), null, System.IO.Path.Combine(PngRenderer.RepoRoot, ".work", "Axes", "tmp"));
                    AxesRenderTest.CheckPlacement(view, bounds, $"{id} at {x},{y}");
                    shown++;
                }
            Assert.True(shown > 0, id + ": no tooltip on the grid");
        }
        finally
        {
            foreach (var n in DesignTokens.Global.Names.ToList()) DesignTokens.Global.Remove(n);
            foreach (var (n, v) in previous) if (v is not null) DesignTokens.Global.Set(n, v);
        }
    }
}
