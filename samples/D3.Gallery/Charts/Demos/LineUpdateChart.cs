using System;
using System.Collections.Generic;
using System.Linq;
using D3Net;
using D3Net.Maui;
using Microsoft.Maui.Graphics;

namespace D3Gallery.Charts;

/// <summary>A line with axes whose data can be replaced: path, dots and both axes animate to the new values.
/// Hover: crosshair with step and value badges, the tooltip shows the value and the change; labels on the highest and
/// lowest points and the last value.</summary>
public sealed class LineUpdateChart : D3Chart<IReadOnlyList<XY>>
{
    private readonly List<(int Index, Selection Label)> _labels = [];

    public LineUpdateChart()
    {
        UpdateDuration = 750;
        TooltipMode = TooltipMode.NearestX;
        // A value label steps aside while the hover marker sits on its point (the badge and tooltip carry the value).
        Tooltip.Shown += (_, _) => HideHoveredLabels();
        Tooltip.Hidden += (_, _) => HideHoveredLabels();
    }

    private void HideHoveredLabels()
    {
        var hovered = Tooltip.Current?.Hover?.Points.Select(p => p.Index).ToHashSet() ?? [];
        foreach (var (index, label) in _labels) label.Attr("opacity", hovered.Contains(index) ? 0 : null);
        RequestRedraw();
    }

    protected override void ConfigureAxes(IReadOnlyList<XY> data)
    {
        Axes.X = ChartAxis.Bottom(D3.ScaleLinear().Domain([0, data.Count - 1])).WithTitle("Step").WithFormat(null, ",.0f");
        Axes.X.Nice = false;
        Axes.Y = ChartAxis.Left(D3.ScaleLinear().Domain([data.Min(p => p.Y) - 5, data.Max(p => p.Y) + 5])).WithTitle("Value").WithUnit("pts").WithFormat(null, ",.1f");
        Axes.Y.UnitInValues = true;
        // Room on the right for the last value's label (measured), so it is never clipped or pushed onto the line.
        float end = ShowDataLabels ? MeasureText(D3.Format(".1f").Invoke(data[^1].Y), 11, 600).Width + LabelGap + 4 : 0;
        Axes.PlotPadding = new Microsoft.Maui.Thickness(0, 0, end, 0);
        Series.Add("Value", "var(--accent)", data, p => p.X, p => p.Y);
    }

    /// <summary>Distance between a point and its label: clear of the 4.5 px hover marker and its stroke.</summary>
    private const float LabelGap = 9;

    protected override TooltipContent? ComposeTooltip(AxisHover hover)
    {
        var c = hover.CreateDefaultContent();
        if (hover.Points.FirstOrDefault() is { } p && Data is { } data)
            c.Row("Change", p.Index == 0 ? "—" : ChartKit.Fmt("+.1f", p.Y - data[p.Index - 1].Y) + " pts");
        return c;
    }

    protected override void Render(Selection svg, IReadOnlyList<XY> data, RectF bounds)
    {
        var x = Axes.X!.ScaleAs<ScaleLinear<double, double>>();
        var y = Axes.Y!.ScaleAs<ScaleLinear<double, double>>();
        var plot = ChartKit.Root(svg);
        var path = ChartKit.Layer(plot, "line", "path")
            .Attr("fill", "none").Attr("stroke", "var(--accent)").Attr("stroke-width", 2).Attr("stroke-linejoin", "round");
        var dots = ChartKit.Layer(plot, "dots").SelectAll("circle").Data(data, (XY p) => p.X)
            .Join("circle")
            .Attr("cx", (XY p) => x.Invoke(p.X)).Attr("r", 3)
            .Attr("fill", "var(--bg, white)").Attr("stroke", "var(--accent)").Attr("stroke-width", 1.5);

        var line = D3.Line<XY>(p => x.Invoke(p.X), p => y.Invoke(p.Y)).Curve(D3.CurveMonotoneX);
        if (Animated)
        {
            double ms = UpdateDuration;
            path.Transition().Duration(ms).Attr("d", line.Invoke(data));
            dots.Transition().Duration(ms).Attr("cy", (XY p) => y.Invoke(p.Y));
        }
        else
        {
            path.Attr("d", line.Invoke(data));
            dots.Attr("cy", (XY p) => y.Invoke(p.Y));
        }

        // Labels: the maximum (above), the minimum (below) and the last value (right), with a background halo.
        XY hi = data.MaxBy(p => p.Y)!, lo = data.MinBy(p => p.Y)!, last = data[^1];
        var marked = ChartKit.When(ShowDataLabels, new[] { (P: hi, Pos: LabelPosition.Top), (P: lo, Pos: LabelPosition.Bottom), (P: last, Pos: LabelPosition.Right) }
            .DistinctBy(m => m.P).ToList());
        var fmt = D3.Format(".1f");
        _labels.Clear();
        foreach (var pos in new[] { LabelPosition.Top, LabelPosition.Bottom, LabelPosition.Right })
        {
            var at = marked.Where(m => m.Pos == pos).ToList();
            var label = plot.PointLabels(at, m => fmt.Invoke(m.P.Y), m => new PointF((float)x.Invoke(m.P.X), (float)y.Invoke(m.P.Y)),
                pos, LabelGap, "extreme-" + pos.ToString().ToLowerInvariant(),
                new LabelOptions { Halo = LabelOptions.BackgroundHalo, FontWeight = 600, Duration = Animated ? UpdateDuration : 0 }, key: m => m.Pos);
            foreach (var m in at) _labels.Add((data.ToList().IndexOf(m.P), label));
        }
    }
}
