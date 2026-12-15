using System;
using System.Linq;
using D3Net;
using D3Net.Maui;
using Microsoft.Maui.Graphics;

namespace D3Gallery.Charts;

/// <summary>Money flows between accounts as a chord diagram (d3.chord + d3.ribbon + d3.arc). Group labels outside
/// the ring on leader lines; each group carries its own value scale (a <see cref="RadialAxis"/> along the arc, ticks
/// every d3.tickStep of the total, labelled majors). Hover: groups mark their outflow on their scale, ribbons mark
/// the flow's span on the source group's scale; tooltips give both directions.</summary>
public sealed class ChordDiagramChart : D3Chart<ChordData>
{
    public ChordDiagramChart()
    {
        HoverClass = "hover";
        Renderer.StyleSheet.Add("path.ribbon.hover", "fill-opacity: 0.95; stroke: var(--ink); stroke-width: 1");
        Renderer.StyleSheet.Add("g.group.hover path", "stroke: var(--ink); stroke-width: 1.5");
    }

    protected override void Render(Selection svg, ChordData data, RectF bounds)
    {
        // Room for the outside labels on both sides.
        double outer = Math.Max(20, Math.Min(bounds.Height / 2 - 46, bounds.Width / 2 - (ShowDataLabels ? 104 : 30))), inner = outer - 12;
        var chords = D3.Chord().PadAngle(0.05).SortSubgroups((a, b) => b - a).Invoke(data.Matrix);
        // Turn the ring so the small groups sit at 9 o'clock: their labels stack beside their arcs on short leaders
        // instead of crowding the top edge.
        double grandTotal = chords.Groups.Sum(g => g.Value);
        var small = chords.Groups.Where(g => g.Value < grandTotal * 0.08).ToList();
        if (small.Count > 0)
        {
            double mid = small.Average(g => (g.StartAngle + g.EndAngle) / 2);
            double turn = 1.5 * Math.PI - mid;
            var seen = new System.Collections.Generic.HashSet<object>(ReferenceEqualityComparer.Instance);
            foreach (var g in chords.Groups)
                if (seen.Add(g)) { g.StartAngle += turn; g.EndAngle += turn; }
            foreach (var c in chords)
                foreach (var sg in new[] { c.Source, c.Target })
                    if (seen.Add(sg)) { sg.StartAngle += turn; sg.EndAngle += turn; }
        }
        var arc = D3.Arc<ChordGroup>().InnerRadius(inner).OuterRadius(outer)
            .StartAngle(g => g.StartAngle).EndAngle(g => g.EndAngle);
        var ribbon = D3.Ribbon().Radius(inner - 1).PadAngle(1 / inner);
        var colors = D3.SchemeTableau10;
        string ColorOf(int i) => colors[i % colors.Count];
        var usd = D3.Format("$,.0f");
        int n = data.Names.Count;
        double Out(int i) => data.Matrix[i].Sum();
        double In(int i) => Enumerable.Range(0, n).Sum(j => data.Matrix[j][i]);

        // One value scale per group along its arc; a shared tick step (about one major per 60 px of circumference).
        double grand = data.Matrix.Sum(row => row.Sum());
        double major = D3.TickStep(0, grand, Math.Max(4, 2 * Math.PI * outer / 60));
        var tickLabel = D3.Format("$~s");
        var axes = chords.Groups.Select(g => new RadialAxis(D3.ScaleLinear().Domain([0, g.Value]))
        {
            StartAngle = g.StartAngle, EndAngle = g.EndAngle, Center = bounds.Center, Radius = (float)outer + 1,
            TickStep = major, MinorTicks = 4, TickSize = 5, MinorTickSize = 2.5f, LabelOffset = 8, LabelFontSize = 9,
            Formatter = v => v == 0 ? "" : tickLabel.Invoke(v), // groups touch: no "$0" at every start ValueFormat = "$,.0f",
        }).ToList();
        foreach (var a in axes) Axes.Radial.Add(a);
        double ValueOn(int group, double angle)
        {
            var g = chords.Groups[group];
            return g.Value * (angle - g.StartAngle) / Math.Max(1e-9, g.EndAngle - g.StartAngle);
        }

        var root = ChartKit.Layer(svg, "chord")
            .Attr("transform", $"translate({ChartKit.Num(bounds.Center.X)},{ChartKit.Num(bounds.Center.Y)})");
        ChartKit.Layer(root, "ribbons").SelectAll("path").Data(chords.ToList()).Join("path")
            .Attr("class", "ribbon")
            .Attr("fill", (Chord c) => ColorOf(c.Source.Index))
            .Attr("fill-opacity", 0.7)
            .Attr("stroke", "var(--bg, white)").Attr("stroke-width", 0.5)
            .Attr("d", (Chord c) => ribbon.Invoke(c))
            .Tooltip((Chord c) =>
            {
                int s = c.Source.Index, t = c.Target.Index;
                var tip = TooltipContent.Create(s == t ? data.Names[s] : $"{data.Names[s]} and {data.Names[t]}", c)
                    .Row($"{data.Names[s]} to {data.Names[t]}", usd.Invoke(data.Matrix[s][t]), ColorOf(s));
                if (s != t) tip.Row($"{data.Names[t]} to {data.Names[s]}", usd.Invoke(data.Matrix[t][s]), ColorOf(t));
                return tip.MarkOn(axes[s], ValueOn(s, c.Source.StartAngle), ValueOn(s, c.Source.EndAngle), ShowDataLabels ? "" : usd.Invoke(c.Source.Value), ColorOf(s));
            });

        var groups = ChartKit.Layer(root, "groups").SelectAll("g").Data(chords.Groups).Join(enter =>
        {
            var g = enter.Append("g").Attr("class", "group");
            g.Append("path");
            return g;
        }).Tooltip((ChordGroup g) => TooltipContent.Create(data.Names[g.Index], g)
            .Row("Out", usd.Invoke(Out(g.Index)), ColorOf(g.Index))
            .Row("In", usd.Invoke(In(g.Index)))
            .Row("Net", ChartKit.Fmt("+$,.0f", In(g.Index) - Out(g.Index)))
            .MarkOn(axes[g.Index], 0, g.Value, ShowDataLabels ? "" : usd.Invoke(g.Value), ColorOf(g.Index)));
        groups.Select("path").Attr("fill", (ChordGroup g) => ColorOf(g.Index)).Attr("d", (ChordGroup g) => arc.Invoke(g));

        // Group labels outside the ring, horizontal, on leader lines.
        ChartKit.Layer(root, "group-labels").ArcLabels(ChartKit.When(ShowDataLabels, chords.Groups.ToList()), g => data.Names[g.Index],
            g => g.StartAngle, g => g.EndAngle, outer + 22, LabelPosition.Outside, minAngle: 0.02, key: g => g.Index);
    }
}
