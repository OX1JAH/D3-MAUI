using System;
using System.Collections.Generic;
using System.Linq;
using D3Net;
using D3Net.Maui;
using Microsoft.Maui.Graphics;

namespace D3Gallery.Charts;

/// <summary>The classic letter-frequency bar chart: a letter band axis and a percent axis with gridlines, value
/// labels above the bars (overlaps hidden, larger values first). Hover: the letter's band is highlighted, badges read
/// the letter and the frequency, the tooltip adds the rank.</summary>
public sealed class BarChart : D3Chart<IReadOnlyList<Slice>>
{
    public BarChart() => TooltipMode = TooltipMode.NearestX;

    protected override void ConfigureAxes(IReadOnlyList<Slice> data)
    {
        Axes.X = ChartAxis.Bottom(D3.ScaleBand<string>().Domain(data.Select(d => d.Label)).Padding(0.1)).WithTitle("Letter");
        Axes.Y = ChartAxis.Left(D3.ScaleLinear().Domain([0, data.Max(d => d.Value)])).WithTitle("Frequency").WithFormat("%", ".2%");
        Series.Add("Frequency", "var(--accent)", data, d => d.Label, d => d.Value, SeriesKind.Bar);
    }

    protected override TooltipContent? ComposeTooltip(AxisHover hover)
    {
        var c = hover.CreateDefaultContent();
        if (hover.Points.FirstOrDefault()?.Datum is Slice d && Data is { } data)
            c.Row("Rank", "#" + (data.Count(o => o.Value > d.Value) + 1) + " of " + data.Count);
        return c;
    }

    protected override void Render(Selection svg, IReadOnlyList<Slice> data, RectF bounds)
    {
        var x = Axes.X!.ScaleAs<ScaleBand<string>>();
        var y = Axes.Y!.ScaleAs<ScaleLinear<double, double>>();
        var plot = ChartKit.Root(svg);
        var bars = ChartKit.Layer(plot, "bars").SelectAll("rect").Data(data, (Slice d) => d.Label).Join("rect")
            .Attr("class", "bar")
            .Attr("fill", "var(--accent)")
            .Attr("x", (Slice d) => x.Invoke(d.Label) ?? 0).Attr("width", x.Bandwidth())
            .Attr("y", (Slice d) => y.Invoke(d.Value)).Attr("height", (Slice d) => y.Invoke(0) - y.Invoke(d.Value));

        // Value labels above the bars, inside the plot; where they would collide (a 3 px gap at least), the larger
        // value keeps its label — at phone width that is every other bar or so.
        var labelled = ShowDataLabels ? bars : bars.Filter("nothing");
        labelled.Labels((Slice d) => ChartKit.Fmt(".1~%", d.Value), LabelPosition.Top, 3, cssClass: "value",
            options: new LabelOptions { FontSize = 9, Collision = LabelCollision.Hide, Padding = 6, Bounds = bounds }, priority: d => d.Value);
    }
}
