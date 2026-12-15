using System;
using System.Linq;
using D3Net;
using D3Net.Maui;
using Microsoft.Maui.Graphics;

namespace D3Gallery.Charts;

/// <summary>A 270° score gauge (SVG host), drawn on a 300-unit square scaled to fit: zero at lower left,
/// 100 at lower right, clockwise; track, coloured bands, the fill and a centre number. The scale is a
/// <see cref="RadialAxis"/> outside the bands (major ticks every 10 with labels, minor every 5). Hover over the fill:
/// the score, badged on the scale; over the track, bands or scale: the scale value under the pointer, badged there,
/// with its band highlighted. The tooltip docks in the gauge's opening at the bottom.</summary>
public sealed class ScoreRadialChart : D3Chart<double>
{
    private const double R = 98, Thickness = 16;
    private static readonly (double From, double To, string Color)[] Bands = [(0, 45, "var(--negative)"), (45, 80, "var(--warning)"), (80, 100, "var(--positive)")];
    private RadialAxis? _axis;

    /// <summary>Score (0…100) to d3 angle (radians, 0 = 12 o'clock, clockwise).</summary>
    private static double Angle(double score) => (-135 + 270 * Math.Clamp(score, 0, 100) / 100) * Math.PI / 180;

    private static string ArcPath(double from, double to, double inner, double outer) =>
        D3.Arc().Invoke(new ArcDatum { InnerRadius = inner, OuterRadius = outer, StartAngle = Angle(from), EndAngle = Angle(to) }) ?? "";

    private static string BandName(double from) => from switch { < 45 => "At risk", < 80 => "Fair", _ => "Good" };

    protected override string? Describe(double data) => $"Score {Math.Round(data)} out of 100.";

    private PointF _centre;
    private double _k = 1;

    public ScoreRadialChart() => TooltipMode = TooltipMode.Nearest;

    /// <summary>Hit-tests the gauge by radius and angle. Over the fill: the score (badge on the scale at the score).
    /// Over the unfilled track, the bands or the scale: the scale reading at the pointer (badge at the pointer's
    /// value, the band it falls in highlighted) and how the score compares — one reading, never two. The panel docks
    /// at the bottom centre, in the gauge's opening, clear of the numbers and the badge.</summary>
    protected override TooltipHit? FindTooltip(PointF position)
    {
        if (_axis is not { } axis) return null;
        double score = Data;
        double r = Math.Sqrt(Math.Pow(position.X - _centre.X, 2) + Math.Pow(position.Y - _centre.Y, 2)) / _k;
        if (r < R - Thickness - 3 || r > R + 12 || axis.ValueAt(position) is not double v) return null;
        v = Math.Clamp(Math.Round(v), 0, 100);
        var band = Bands.Last(b => v >= b.From);
        TooltipContent content;
        object key;
        bool onFill = r <= R + 1 && v <= score;
        if (onFill)
        {
            var mine = Bands.Last(b => score >= b.From);
            content = TooltipContent.Create("Your score", score)
                .Row("Score", $"{Math.Round(score)} / 100", "var(--accent)")
                .Row("Band", $"{BandName(mine.From)} ({mine.From:0}–{mine.To:0})", mine.Color)
                .MarkOn(axis, score, text: ChartKit.Num(Math.Round(score)));
            key = "score";
        }
        else
        {
            double diff = Math.Round(score) - v;
            content = TooltipContent.Create($"Scale at {v:0}", v)
                .Row("Band", $"{BandName(band.From)} ({band.From:0}–{band.To:0})", band.Color)
                .Row("Your score", $"{Math.Round(score)} ({(diff == 0 ? "here" : diff > 0 ? $"{diff:0} above" : $"{-diff:0} below")})", "var(--accent)")
                .MarkOn(axis, band.From, band.To, "", band.Color)
                .MarkOn(axis, v, text: ChartKit.Num(v));
            key = ("scale", v);
        }
        return new TooltipHit(content)
        {
            Key = key,
            Dock = TooltipDock.Bottom,
            Avoid = [new RectF(position.X - 6, position.Y - 6, 12, 12)],
        };
    }

    protected override void Render(Selection svg, double score, RectF bounds)
    {
        double size = Math.Min(bounds.Width, bounds.Height);
        double k = size / 300;
        var centre = new PointF(bounds.Center.X, (float)(bounds.Center.Y + 12 * k));
        var g = ChartKit.Layer(svg, "gauge")
            .Attr("transform", $"translate({ChartKit.Num(centre.X)},{ChartKit.Num(centre.Y)}) scale({ChartKit.Num(k, "0.####")})");
        _centre = centre;
        _k = k;
        var axis = _axis = new RadialAxis(D3.ScaleLinear().Domain([0, 100]))
        {
            StartAngle = Angle(0), EndAngle = Angle(100), Center = centre, Radius = (float)((R + 10) * k),
            TickStep = 10, MinorTicks = 1, TickSize = (float)(7 * k), MinorTickSize = (float)(4 * k), LabelOffset = (float)(10 * k) + 4,
            LabelFontSize = (float)Math.Clamp(12 * k, 9, 12), ValueFormat = ".0f",
        };
        Axes.Radial.Add(axis);
        string Rounded() => ChartKit.Num(Math.Round(score));

        ChartKit.Layer(g, "track", "path").Attr("d", ArcPath(0, 100, R - Thickness, R)).Attr("fill", "var(--rule-faint)");
        ChartKit.Layer(g, "bands").SelectAll("path").Data(Bands).Join("path")
            .Attr("d", ((double From, double To, string Color) b) => ArcPath(b.From, b.To, R + 3, R + 7))
            .Attr("fill", ((double From, double To, string Color) b) => b.Color);
        ChartKit.Layer(g, "fill", "path").Attr("d", ArcPath(0, score, R - Thickness, R)).Attr("fill", "var(--accent)");

        double e = Angle(score);
        ChartKit.Layer(g, "end", "line")
            .Attr("x1", Math.Sin(e) * (R - Thickness - 4)).Attr("y1", -Math.Cos(e) * (R - Thickness - 4))
            .Attr("x2", Math.Sin(e) * (R + 4)).Attr("y2", -Math.Cos(e) * (R + 4))
            .Attr("stroke", "var(--ink)").Attr("stroke-width", 3);

        // Centre label: the score and its caption (a data label: hidden with the labels toggle).
        ChartKit.Layer(g, "centre").Call(c =>
        {
            if (ShowDataLabels) c.CenterLabel(Rounded(), "SCORE / 100", new PointF(0, -4), 56, 12);
            else c.SelectAll("*").Remove();
        });
    }
}
