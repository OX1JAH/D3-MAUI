using System;
using System.Collections.Generic;
using System.Linq;
using D3Net;
using D3Net.Maui;
using Microsoft.Maui.Graphics;

namespace D3Gallery.Charts;

/// <summary>A donut (d3.pie + d3.arc) with outside labels on leader lines, the total in the middle, and a percent
/// scale (a <see cref="RadialAxis"/> from 0 to 100 %, labelled 0 %, 25 %, 50 %, 75 %, minor ticks every 5 %) along
/// the inner edge of the ring, clear of the slice labels outside. Hovering a slice outlines it, highlights its span on
/// the percent scale (with the share as a badge when the slice labels are off), and shows amount, share and the
/// cumulative range; the panel keeps off the ring, the total and the labels.</summary>
public sealed class DonutChart : D3Chart<IReadOnlyList<Slice>>
{
    public DonutChart()
    {
        HoverClass = "hover";
        Renderer.StyleSheet.Add("path.slice.hover", "stroke: var(--ink); stroke-width: 2");
    }

    private PointF _centre;
    private double _inner, _outer;

    /// <summary>The ring, tiled into small boxes (arc bounding boxes are far larger than the arcs): the panel prefers
    /// the free space outside it.</summary>
    protected override IEnumerable<RectF>? TooltipObstacles(TooltipHit hit)
    {
        const int n = 36;
        for (int i = 0; i < n; i++)
        {
            double a0 = 2 * Math.PI * i / n, a1 = 2 * Math.PI * (i + 1) / n;
            var pts = new[] { (a0, _inner), (a0, _outer), (a1, _inner), (a1, _outer) }
                .Select(p => new PointF(_centre.X + (float)(Math.Sin(p.Item1) * p.Item2), _centre.Y - (float)(Math.Cos(p.Item1) * p.Item2))).ToList();
            float l = pts.Min(p => p.X), t = pts.Min(p => p.Y);
            yield return new RectF(l, t, pts.Max(p => p.X) - l, pts.Max(p => p.Y) - t);
        }
    }

    protected override void Render(Selection svg, IReadOnlyList<Slice> data, RectF bounds)
    {
        // Leave room on both sides for the outside labels.
        double r = Math.Max(20, Math.Min(bounds.Height / 2 - 30, bounds.Width / 2 - (ShowDataLabels ? 104 : 30)));
        double total = data.Sum(d => d.Value);
        (_centre, _inner, _outer) = (bounds.Center, r * 0.58, r);
        var pie = D3.Pie<Slice>().Value(s => s.Value).Sort(null).PadAngle(0.012);
        var arcs = pie.Invoke(data);
        var arc = D3.Arc<PieArc<Slice>>().InnerRadius(r * 0.58).OuterRadius(r).CornerRadius(3)
            .StartAngle(a => a.StartAngle).EndAngle(a => a.EndAngle).PadAngle(a => a.PadAngle);
        var colors = D3.SchemeTableau10;
        string ColorOf(PieArc<Slice> a) => colors[a.Index % colors.Count];
        var share = D3.Format(".0%");
        // The percent scale runs along the hole's edge, ticks and labels pointing inwards.
        double hole = r * 0.58;
        var ring = new RadialAxis(D3.ScaleLinear().Domain([0, 1]))
        {
            StartAngle = 0, EndAngle = 2 * Math.PI, Center = bounds.Center, Radius = (float)hole - 2,
            TickStep = 0.25, MinorTicks = 4, TickSize = -5, MinorTickSize = -2.5f, Format = ".0%", ValueFormat = ".1%",
            LabelOffset = 8, LabelFontSize = 9, Title = null,
        };
        Axes.Radial.Add(ring);

        var g = ChartKit.Layer(svg, "donut")
            .Attr("transform", $"translate({ChartKit.Num(bounds.Center.X)},{ChartKit.Num(bounds.Center.Y)})");
        g.SelectAll("path.slice").Data(arcs).Join("path")
            .Attr("class", "slice")
            .Attr("fill", (PieArc<Slice> a) => ColorOf(a))
            .Attr("d", (PieArc<Slice> a) => arc.Invoke(a))
            .Tooltip((PieArc<Slice> a) => TooltipContent.Create(a.Data.Label, a.Data)
                .Row("Amount", a.Value, "$,.0f", ColorOf(a))
                .Row("Share", a.Value / total, ".1%")
                .Row("Range", D3.Format(".1%").Invoke(a.StartAngle / (2 * Math.PI)) + " – " + D3.Format(".1%").Invoke(a.EndAngle / (2 * Math.PI)))
                // The slice's span on the percent ring (with a badge when the slice labels are off).
                .MarkOn(ring, a.StartAngle / (2 * Math.PI), a.EndAngle / (2 * Math.PI), ShowDataLabels ? "" : D3.Format(".1%").Invoke(a.Value / total), ColorOf(a)));

        // Outside labels with leader lines, nudged apart where they crowd.
        ChartKit.Layer(g, "labels").ArcLabels(ChartKit.When(ShowDataLabels, arcs), a => $"{a.Data.Label} {share.Invoke(a.Value / total)}",
            a => a.StartAngle, a => a.EndAngle, r + 9, LabelPosition.Outside, key: a => a.Data.Label);

        // Centre label: the total, sized to fit inside the percent labels.
        float room = (float)(hole - 2 - 5 - 8) - MeasureText("75%", 9).Width / 2 - 4;
        float size = (float)Math.Min(r * 0.24, 26);
        while (size > 10 && MeasureText(ChartKit.Usd(total), size, 600).Width / 2 > room) size -= 0.5f;
        ChartKit.Layer(g, "centre").CenterLabel(ChartKit.Usd(total), "per month", new PointF(0, 0), size, Math.Min(11, size * 0.75f));
    }
}
