using D3Gallery.Charts;
using Microsoft.Maui.Graphics;
using MColor = Microsoft.Maui.Graphics.Color;

namespace D3Net.Maui.Tests;

/// <summary>Label layout (positions, inside/outside, contrast, collisions), chart chrome margins and the text halo.</summary>
public class LabelTest
{
    private static readonly ITextMeasurer Measurer = ApproximateTextMeasurer.Instance;
    private static IFont Font(int w) => new Microsoft.Maui.Graphics.Font("sans-serif", w);

    [Fact]
    public void HideKeepsTheHigherPriorityLabel()
    {
        var a = new LabelItem("first", 50, 50) { Priority = 1 };
        var b = new LabelItem("second", 52, 50) { Priority = 5 };
        var c = new LabelItem("apart", 150, 50);
        LabelLayout.Arrange([a, b, c], Measurer, Font, null, LabelCollision.Hide);
        Assert.False(a.Visible);
        Assert.True(b.Visible);
        Assert.True(c.Visible);
    }

    [Fact]
    public void NudgeMovesTheLaterLabelToAFreeSlotAndRespectsDirection()
    {
        var a = new LabelItem("aaaa", 50, 50);
        var b = new LabelItem("bbbb", 50, 52);
        LabelLayout.Arrange([a, b], Measurer, Font, null, LabelCollision.Nudge);
        Assert.True(a.Visible && b.Visible);
        Assert.Equal(50, a.Y);
        Assert.False(a.Box.IntersectsWith(b.Box));
        Assert.NotEqual(52, b.Y); // moved to the nearest free slot

        var c = new LabelItem("cccc", 50, 50);
        var d = new LabelItem("dddd", 50, 48) { NudgeDirection = 1 };
        LabelLayout.Arrange([c, d], Measurer, Font, null, LabelCollision.Nudge);
        Assert.True(d.Y > 48); // only downwards
        Assert.False(c.Box.IntersectsWith(d.Box));
    }

    [Fact]
    public void LabelsAreClampedIntoBoundsAndHiddenWhenTheyDoNotFitTheirContainer()
    {
        var bounds = new RectF(0, 0, 100, 100);
        var edge = new LabelItem("edge label", 2, 50);
        var big = new LabelItem("far too long for this box", 50, 50) { Container = new RectF(40, 40, 30, 20) };
        LabelLayout.Arrange([edge, big], Measurer, Font, bounds, LabelCollision.None);
        Assert.True(edge.Visible);
        Assert.True(edge.Box.Left >= 0);
        Assert.False(big.Visible);
    }

    [Fact]
    public void ContrastPicksWhiteOrDarkText()
    {
        Assert.Equal(Colors.White, LabelColors.Contrast(MColor.FromArgb("#1f4e9c")));
        Assert.NotEqual(Colors.White, LabelColors.Contrast(MColor.FromArgb("#ffe066")));
        Assert.True(LabelColors.ContrastRatio(Colors.White, Colors.Black) > 20);
    }

    [Fact]
    public void BarLabelsSwitchFromInsideToOutsideAndUseContrastColor()
    {
        var s = new TestScene("<svg width='200' height='100'><g id='bars'>" +
                              "<rect x='10' y='10' width='40' height='80' fill='#1f4e9c'/>" +
                              "<rect x='60' y='84' width='40' height='6' fill='#1f4e9c'/></g></svg>");
        var bars = D3.Select(s["bars"]).SelectAll("rect").Data(new[] { 10.0, 1.0 });
        var texts = bars.Labels((double v) => v.ToString(System.Globalization.CultureInfo.InvariantCulture), LabelPosition.Inside, 4);
        var nodes = texts.Nodes().Cast<DomElement>().ToList();
        Assert.Equal(2, nodes.Count);
        Assert.Equal("contrast-color(#1f4e9c)", nodes[0].GetAttribute("fill"));
        Assert.True(double.Parse(nodes[0].GetAttribute("y")!, System.Globalization.CultureInfo.InvariantCulture) > 10); // inside
        Assert.Equal("var(--ink)", nodes[1].GetAttribute("fill"));
        Assert.True(double.Parse(nodes[1].GetAttribute("y")!, System.Globalization.CultureInfo.InvariantCulture) < 84); // above the bar

        // contrast-color() resolves at paint time to white on the dark fill.
        var painted = s.Paint().Calls.Where(c => c.Op == "DrawString" && c.Text == "10").ToList();
        Assert.Single(painted);
        Assert.Equal(Colors.White, painted[0].Fill);

        // InsideOnly drops the label that does not fit.
        var inside = bars.Labels((double v) => "x" + v, LabelPosition.Inside, 4, cssClass: "inside-only", options: new LabelOptions { InsideOnly = true });
        Assert.Equal("none", inside.Nodes().Cast<DomElement>().Last().GetAttribute("display") ?? (inside.Size() == 1 ? "none" : null));
    }

    [Fact]
    public void HaloDrawsTheStrokeBehindTheText()
    {
        var s = new TestScene("<svg><text x='10' y='20' font-size='10' paint-order='stroke' stroke='white' stroke-width='3' fill='black'>Hi</text></svg>");
        var calls = s.Paint().Calls.Where(c => c.Op == "DrawString" && c.Text == "Hi").ToList();
        Assert.True(calls.Count > 2);
        Assert.All(calls.Take(calls.Count - 1), c => Assert.Equal(Colors.White, c.Fill));
        Assert.Equal(Colors.Black, calls[^1].Fill); // the fill comes last, on top
        var plain = new TestScene("<svg><text x='10' y='20' font-size='10' fill='black'>Hi</text></svg>");
        Assert.Single(plain.Paint().Calls, c => c.Op == "DrawString");
    }

    [Fact]
    public void ArcLabelsGoOutsideWithLeadersAndCellLabelsFit()
    {
        var s = new TestScene("<svg width='300' height='200'><g id='g' transform='translate(150,100)'/></svg>");
        var arcs = new[] { (0.0, 1.0), (1.0, 6.2) };
        var g = D3.Select(s["g"]);
        g.ArcLabels(arcs, a => "slice", a => a.Item1, a => a.Item2, 60);
        var texts = g.SelectAll("text").Nodes().Cast<DomElement>().ToList();
        Assert.Equal(2, texts.Count);
        Assert.Equal(2, g.SelectAll("polyline").Size());
        Assert.Equal("start", texts[0].GetAttribute("text-anchor")); // first slice is on the right
        // Near its arc, beyond the radius (not in a far side column).
        double lx = double.Parse(texts[0].GetAttribute("x")!, System.Globalization.CultureInfo.InvariantCulture);
        double ly = double.Parse(texts[0].GetAttribute("y")!, System.Globalization.CultureInfo.InvariantCulture);
        Assert.True(lx > 0 && Math.Sqrt(lx * lx + ly * ly) > 60, $"label at {lx},{ly}");
        Assert.True(lx < 60 + 18, $"label at {lx} is not near its arc");

        var cells = D3.Select(s.Root).Append("g");
        cells.CellLabels(new[] { new RectF(0, 0, 120, 40), new RectF(0, 50, 14, 10) }, r => ["A long category name", "$1,234"], r => r);
        var cellTexts = cells.SelectAll("text").Nodes().Cast<DomElement>().Where(e => e.GetAttribute("display") != "none").ToList();
        Assert.Contains(cellTexts, t => t.TextContent == "$1,234");
        Assert.DoesNotContain(cellTexts, t => t.TextContent == "A long category name" && t.GetAttribute("y") is "55");
    }

    [Fact]
    public void ChartChromeReservesMargins()
    {
        var bounds = new RectF(0, 0, 400, 300);
        var labels = new ChartLabels();
        Assert.Equal(bounds, labels.Arrange(bounds, Measurer, Font));
        labels.Title = "Spending";
        labels.Subtitle = "2026";
        labels.Legend = [new LegendItem("In", "green"), new LegendItem("Out", "black")];
        labels.XAxisTitle = "Month";
        labels.YAxisTitle = "Amount";
        var plot = labels.Arrange(bounds, Measurer, Font);
        Assert.True(plot.Top > 14 + 11 + 11); // title, subtitle, legend row
        Assert.True(plot.Bottom < 300 - 11);  // x title
        Assert.True(plot.Left > 11);          // rotated y title
        Assert.Equal(400, plot.Right);
        Assert.Equal(2, labels.LegendBoxes.Count);
        Assert.All(labels.LegendBoxes, b => Assert.True(b.Bottom <= plot.Top));

        labels.ShowLegend = false;
        Assert.True(labels.Arrange(bounds, Measurer, Font).Top < plot.Top);
        labels.ShowLegend = true;
        labels.LegendPosition = LegendPosition.Right;
        var right = labels.Arrange(bounds, Measurer, Font);
        Assert.True(right.Right < 400);
    }

    [Fact]
    public void ChartHostPassesThePlotRectToRender()
    {
        using var scope = new DispatcherScope();
        // A chart without axes: the host draws the axis titles at the edges (charts with axes move them onto the axes).
        var chart = (D3Chart<IReadOnlyList<Slice>>)GalleryCatalog.All.Single(e => e.Id == "donut").Create();
        chart.XAxisTitle = "Category";
        chart.YAxisTitle = "Amount";
        chart.SetViewport(new RectF(0, 0, 420, 280));
        scope.Dispatcher.RunPending();
        var withTitles = chart.PlotBounds;
        chart.XAxisTitle = null;
        chart.YAxisTitle = null;
        scope.Dispatcher.RunPending();
        Assert.True(chart.PlotBounds.Width > withTitles.Width);
        Assert.True(chart.PlotBounds.Height > withTitles.Height);
        Assert.Equal(new RectF(0, 0, 420, 280), chart.PlotBounds);

        chart.ShowDataLabels = false;
        scope.Dispatcher.RunPending();
        Assert.Equal(0, chart.Svg.SelectAll("text.value").Size() - chart.Svg.SelectAll("text.value[display=none]").Size());
    }

    [Fact]
    public void LabelPainterPlacesBarLabelsWithContrast()
    {
        var canvas = new RecordingCanvas();
        var painter = new LabelPainter(canvas, Font, Colors.Black, Measurer);
        painter.AddBar(new RectF(10, 10, 40, 80), "tall", MColor.FromArgb("#1f4e9c"), LabelPosition.Inside);
        painter.AddBar(new RectF(60, 85, 40, 5), "short", MColor.FromArgb("#1f4e9c"), LabelPosition.Inside);
        painter.Draw(new RectF(0, 0, 200, 100));
        var tall = canvas.Calls.Single(c => c.Text == "tall");
        var shortLabel = canvas.Calls.Single(c => c.Text == "short");
        Assert.Equal(Colors.White, tall.Fill);
        Assert.True(tall.Y > 10);
        Assert.Equal(Colors.Black, shortLabel.Fill);
        Assert.True(shortLabel.Y < 85);
    }
}
