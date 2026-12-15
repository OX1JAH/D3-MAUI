using System;
using System.Collections.Generic;
using System.Linq;
using D3Net;
using D3Net.Maui;
using Microsoft.Maui.Graphics;

namespace D3Gallery.Charts;

/// <summary>Ranked share bars (SVG host), on a category band axis (left) and a share-of-total axis
/// (bottom, 0–100 %, with gridlines): a track for the whole (it spans the axis), the fill for the share (largest in accent), the percentage inside the bar (hidden when the bar
/// is too short for it) and the amount after the bar. Hover: the row is highlighted, badges read the category and the
/// share, the tooltip gives amount, share and rank.</summary>
public sealed class ShareBarChart : D3Chart<IReadOnlyList<ShareItem>>
{
    public ShareBarChart()
    {
        UpdateDuration = 400;
        TooltipMode = TooltipMode.NearestX;
    }

    protected override string? Describe(IReadOnlyList<ShareItem> data) =>
        string.Join("; ", data.OrderByDescending(d => d.Value).Select(d => $"{d.Label} {ChartKit.Money(d.Value)}"));

    private static List<ShareItem> Ranked(IReadOnlyList<ShareItem> data) => data.OrderByDescending(d => d.Value).ToList();

    protected override void ConfigureAxes(IReadOnlyList<ShareItem> data)
    {
        var rows = Ranked(data);
        double total = rows.Sum(r => r.Value);
        var y = D3.ScaleBand<string>().Domain(rows.Select(r => r.Label)).PaddingInner(0.45).PaddingOuter(0.25);
        Axes.Y = ChartAxis.Left(y);
        Axes.Y.TickSize = 0;
        Axes.Y.ShowDomainLine = false;
        // The domain is the whole: 0–100 %. Each track is the 100 % a share is out of, so it spans the axis, and the
        // amount after the largest bar always has room.
        Axes.X = ChartAxis.Bottom(D3.ScaleLinear().Domain([0, 1])).WithTitle("Share of spending").WithFormat("%", ".1%").WithGridLines();
        Axes.X.Nice = false;
        Series.Add("Share", "var(--accent)", rows, r => r.Label, r => r.Value / total, SeriesKind.Bar, indexAxis: Axes.Y, valueAxis: Axes.X);
    }

    protected override TooltipContent? ComposeTooltip(AxisHover hover)
    {
        if (hover.Points.FirstOrDefault()?.Datum is not ShareItem r || Data is not { } data) return null;
        var rows = Ranked(data);
        int rank = rows.IndexOf(r);
        return TooltipContent.Create(r.Label, r)
            .Row("Amount", r.Value, "$,.0f", rank == 0 ? "var(--accent)" : "var(--ink)")
            .Row("Share", hover.ValueAxis!.FormatValue(r.Value / rows.Sum(x => x.Value)))
            .Row("Rank", $"#{rank + 1} of {rows.Count}");
    }

    protected override void Render(Selection svg, IReadOnlyList<ShareItem> data, RectF bounds)
    {
        var rows = Ranked(data);
        double total = rows.Sum(r => r.Value);
        var x = Axes.X!.ScaleAs<ScaleLinear<double, double>>();
        var y = Axes.Y!.ScaleAs<ScaleBand<string>>();
        double bh = y.Bandwidth(), x0 = x.Invoke(0);
        var plot = ChartKit.Root(svg);

        var row = plot.SelectAll("g.row").Data(rows, (ShareItem r) => r.Label)
            .Join(enter =>
            {
                var g = enter.Append("g").Attr("class", "row");
                g.Append("rect").Attr("class", "track").Attr("rx", 4).Attr("fill", "var(--rule-faint)");
                g.Append("rect").Attr("class", "fill").Attr("rx", 4).Attr("width", 0);
                g.Append("text").Attr("class", "value").Attr("font-size", 11)
                    .Attr("dominant-baseline", "middle").Attr("fill", "var(--muted)");
                return g;
            });
        row.Select("rect.track").Attr("x", x0).Attr("y", 0).Attr("height", bh).Attr("width", x.Invoke(x.Domain()[1]) - x0);
        var fill = row.Select("rect.fill").Attr("x", x0).Attr("y", 0).Attr("height", bh)
            .Attr("fill", (ShareItem r, int i) => i == 0 ? "var(--accent)" : "var(--ink)");
        var value = row.Select("text.value").Attr("y", bh / 2).Attr("display", ShowDataLabels ? null : "none").Text((ShareItem r) => ChartKit.Usd(r.Value));

        if (Animated)
        {
            row.Transition().Duration(UpdateDuration).Attr("transform", (ShareItem r) => $"translate(0,{ChartKit.Num(y.Invoke(r.Label) ?? 0)})");
            fill.Transition().Duration(UpdateDuration).Attr("width", (ShareItem r) => x.Invoke(r.Value / total) - x0);
            value.Transition().Duration(UpdateDuration).Attr("x", (ShareItem r) => x.Invoke(r.Value / total) + 5);
        }
        else
        {
            row.Attr("transform", (ShareItem r) => $"translate(0,{ChartKit.Num(y.Invoke(r.Label) ?? 0)})");
            fill.Attr("width", (ShareItem r) => x.Invoke(r.Value / total) - x0);
            value.Attr("x", (ShareItem r) => x.Invoke(r.Value / total) + 5);
        }

        // Percentages inside the bars, from each bar's final geometry (the bars may still be animating); a bar too
        // short for its label gets none.
        var marks = ShowDataLabels ? fill : fill.Filter("nothing");
        marks.Labels((ShareItem r) => ChartKit.Fmt(".0%", r.Value / total), LabelPosition.Inside, 5, cssClass: "pct",
            options: new LabelOptions { Horizontal = true, InsideOnly = true, FontSize = 10, FontWeight = 600, Duration = Animated ? UpdateDuration : 0, Collision = LabelCollision.None },
            box: r => new RectF((float)x0, (float)(y.Invoke(r.Label) ?? 0), (float)(x.Invoke(r.Value / total) - x0), (float)bh));
    }
}
