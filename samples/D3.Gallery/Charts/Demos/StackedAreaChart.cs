using System;
using System.Collections.Generic;
using System.Linq;
using D3Net;
using D3Net.Maui;
using Microsoft.Maui.Graphics;
using Row = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace D3Gallery.Charts;

/// <summary>Monthly spending by category as a stacked area (d3.stack + d3.area) on a month point axis and a money
/// axis, with a title, a legend, series names inside their bands, and a shared tooltip that lists every series top to
/// bottom plus the total (the value badge reads the stack top, which is the total).</summary>
public sealed class StackedAreaChart : D3Chart<StackedData>
{
    public StackedAreaChart()
    {
        TooltipMode = TooltipMode.NearestX;
        Title = "Monthly spending";
        Subtitle = "By category, 2026";
    }

    private static string ColorOf(int i) => D3.SchemeTableau10[i % D3.SchemeTableau10.Count];

    protected override IEnumerable<LegendItem>? GetLegend(StackedData data) =>
        data.Keys.Select((k, i) => new LegendItem(k, ColorOf(i)));

    protected override void ConfigureAxes(StackedData data)
    {
        var stack = D3.Stack().Keys(data.Keys).Invoke(data.Rows);
        Axes.X = ChartAxis.Bottom(D3.ScalePoint<string>().Domain(data.Labels)).WithTitle("Month");
        Axes.Y = ChartAxis.Left(D3.ScaleLinear().Domain([0, stack[^1].Max(p => p[1])])).WithTitle("Spending").WithFormat("$~s", "$,.0f").MoneyTicks();
        var months = Enumerable.Range(0, data.Rows.Count).ToList();
        foreach (var s in stack)
            Series.Add(s.Key, ColorOf(s.Index), months, i => data.Labels[i], i => data.Rows[i][s.Key], SeriesKind.Area, plotY: i => s[i][1]);
        Series.Stacked = true;
        Series.TotalLabel = "Total";
    }

    protected override void Render(Selection svg, StackedData data, RectF bounds)
    {
        var series = D3.Stack().Keys(data.Keys).Invoke(data.Rows);
        var xs = Axes.X!.ScaleAs<ScalePoint<string>>();
        var y = Axes.Y!.ScaleAs<ScaleLinear<double, double>>();
        double X(int i) => xs.Invoke(data.Labels[i]) ?? 0;
        var plot = ChartKit.Root(svg);

        var area = D3.Area<SeriesPoint<Row>>()
            .X((p, i) => X(i)).Y0(p => y.Invoke(p[0])).Y1(p => y.Invoke(p[1]))
            .Curve(D3.CurveMonotoneX);

        ChartKit.Layer(plot, "areas").SelectAll("path").Data(series).Join("path")
            .Attr("fill", (Series<Row, string> s) => ColorOf(s.Index))
            .Attr("fill-opacity", 0.85)
            .Attr("d", (Series<Row, string> s) => area.Invoke(s));

        // Direct labels: each series' name at the month where its band is thickest, in the band's contrast colour
        // (hidden when the band is too thin for the text or the label would overlap another).
        var thickest = series.Select(s =>
        {
            int best = 0;
            for (int i = 1; i < s.Count; i++) if (s[i][1] - s[i][0] > s[best][1] - s[best][0]) best = i;
            return (Series: s, Index: best);
        }).Where(t => y.Invoke(t.Series[t.Index][0]) - y.Invoke(t.Series[t.Index][1]) >= 14).ToList();
        plot.PointLabels(ChartKit.When(ShowDataLabels, thickest), t => t.Series.Key,
            t => new PointF((float)X(t.Index), (float)(y.Invoke(t.Series[t.Index][0]) + y.Invoke(t.Series[t.Index][1])) / 2),
            LabelPosition.Center, 0, "series-label", new LabelOptions { FontWeight = 600 },
            key: t => t.Series.Key, fill: t => "contrast-color(" + ColorOf(t.Series.Index) + ")");
    }
}
