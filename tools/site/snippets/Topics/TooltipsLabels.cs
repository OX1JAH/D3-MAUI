using D3Net;
using D3Net.Maui;
using Microsoft.Maui.Graphics;

namespace MyApp.Topics;

public sealed record Row(string Name, double Value);

// [snippet:labels-bars]
public sealed class BarsChart : D3Chart<IReadOnlyList<Row>>
{
    public BarsChart() { Title = "Spending"; XAxisTitle = "Month"; YAxisTitle = "USD"; }

    protected override void Render(Selection svg, IReadOnlyList<Row> data, RectF bounds)   // bounds = the plot
    {
        double total = data.Sum(r => r.Value);
        var x = D3.ScaleBand<string>().Domain(data.Select(r => r.Name)).Range([bounds.Left, bounds.Right]).Padding(0.2);
        var y = D3.ScaleLinear().Domain([0, data.Max(r => r.Value)]).Nice().Range([bounds.Bottom, bounds.Top]);

        // [snippet:tooltip-element]
        var bars = svg.SelectAll("rect").Data(data).Join("rect")
            .Attr("fill", "var(--accent)")
            .Attr("x", (Row r) => x.Invoke(r.Name) ?? 0).Attr("width", x.Bandwidth())
            .Attr("y", (Row r) => y.Invoke(r.Value)).Attr("height", (Row r) => bounds.Bottom - y.Invoke(r.Value))
            .Tooltip((Row r) => TooltipContent.Create(r.Name, r)
                .Row("Amount", r.Value, "$,.0f", "var(--accent)")   // label, value, d3-format, swatch
                .Row("Share", r.Value / total, ".1%"));
        // [/snippet]

        if (ShowDataLabels)
            bars.Labels((Row r) => D3.Format("$~s").Invoke(r.Value), LabelPosition.Inside,   // falls back to Outside
                options: new LabelOptions { Collision = LabelCollision.Hide }, priority: r => r.Value);
    }

    protected override IEnumerable<LegendItem>? GetLegend(IReadOnlyList<Row> data) => [new("Spend", "var(--accent)")];
}
// [/snippet]

public sealed record Point(DateTime Date, double Value);

// [snippet:tooltip-nearest]
public sealed class PointsChart : D3Chart<IReadOnlyList<Point>>
{
    public PointsChart()
    {
        TooltipMode = TooltipMode.NearestX;            // a vertical rule, a marker and the nearest point's values
        TooltipCrosshair = TooltipCrosshair.Vertical;
    }

    protected override void Render(Selection svg, IReadOnlyList<Point> points, RectF bounds)
    {
        var x = D3.ScaleTime().Domain([points[0].Date, points[^1].Date]).Range([bounds.Left, bounds.Right]);
        var y = D3.ScaleLinear().Domain([0, points.Max(p => p.Value)]).Range([bounds.Bottom, bounds.Top]);
        svg.SelectAll("path").Data([points]).Join("path").Attr("fill", "none").Attr("stroke", "var(--accent)")
            .Attr("d", D3.Line<Point>(p => x.Invoke(p.Date), p => y.Invoke(p.Value)).Invoke(points));

        // Points in view coordinates, registered on every render (the host clears them first).
        TooltipTargets.AddRange(points, p => x.Invoke(p.Date), p => y.Invoke(p.Value),
            p => TooltipContent.Create(D3.TimeFormat("%b %-d").Invoke(p.Date), p).Row("Balance", p.Value, "$,.0f"));
    }
}
// [/snippet]

public sealed class TooltipSettings
{
    public static void Configure(BarsChart chart)
    {
        // [snippet:tooltip-settings]
        chart.IsTooltipEnabled = true;
        chart.TooltipPlacement = TooltipPlacement.FollowPointer;
        chart.TooltipFontSize = 12;
        chart.TooltipShown += (_, _) => { /* e.g. haptics, or show details elsewhere */ };
        chart.TooltipHidden += (_, _) => { };
        // [/snippet]
    }
}
