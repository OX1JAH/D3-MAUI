using D3Net;
using D3Net.Maui;
using Microsoft.Maui.Graphics;

namespace MyApp.Topics;

// [snippet:axes-day]
public sealed record Day(DateTime Date, double Value, double Change);
// [/snippet]

// [snippet:axes-balance]
public sealed class BalanceChart : D3Chart<IReadOnlyList<Day>>
{
    public BalanceChart() => TooltipMode = TooltipMode.NearestX;

    protected override void ConfigureAxes(IReadOnlyList<Day> data)
    {
        Axes.X = ChartAxis.Bottom(D3.ScaleTime().Domain([data[0].Date, data[^1].Date]))
            .WithFormat(null, "%a, %b %-d, %Y");                       // ticks from the scale; value format for badges
        Axes.Y = ChartAxis.Left(D3.ScaleLinear().Domain([0, data.Max(d => d.Value)]))
            .WithTitle("Balance").WithUnit("USD").WithFormat("$~s", "$,.0f").WithMinorTicks(1);
        Axes.X.PlotLines.Add(new AxisPlotLine(DateTime.Today, "Today"));
        Series.Add("Balance", "var(--accent)", data, d => d.Date, d => d.Value);   // hover, tooltip, legend
    }

    protected override void Render(Selection svg, IReadOnlyList<Day> data, RectF plot)
    {
        var x = Axes.X!.ScaleAs<ScaleTime<double, double>>();       // already ranged to the plot
        var y = Axes.Y!.ScaleAs<ScaleLinear<double, double>>();
        svg.SelectAll("path").Data([data]).Join("path").Attr("fill", "none").Attr("stroke", "var(--accent)")
            .Attr("d", D3.Line<Day>(d => x.Invoke(d.Date), d => y.Invoke(d.Value)).Invoke(data));
    }

    // [snippet:tooltip-compose]
    protected override TooltipContent? ComposeTooltip(AxisHover hover)
    {
        var c = hover.CreateDefaultContent();          // "Day: Mon, May 4, 2026" + one row per series
        if (hover.Points.FirstOrDefault()?.Datum is Day d) c.Row("Change", D3.Format("+$,.0f").Invoke(d.Change));
        return c;
    }
    // [/snippet]
}
// [/snippet]

public sealed class AxisOptions : D3Chart<IReadOnlyList<Day>>
{
    protected override void ConfigureAxes(IReadOnlyList<Day> data)
    {
        // [snippet:axes-options]
        var y = ChartAxis.Left(D3.ScaleLog().Domain([1, 100_000]))
            .WithTitle("Volume").WithFormat("~s", ",.0f").WithTicks(5);
        y.ShowDomainLine = false;                       // no vertical rule
        y.Nice = false;                                 // keep the domain exactly as given
        y.PlotBands.Add(new AxisPlotBand(1_000.0, 10_000.0, "var(--accent-dim)", "Normal"));
        Axes.Y = y;

        // A second value axis on the right, for a series in other units
        Axes.Y2 = ChartAxis.Right(D3.ScaleLinear().Domain([0, 1])).WithTitle("Share").WithFormat("%", ".1%");
        Axes.X = ChartAxis.Bottom(D3.ScaleTime().Domain([data[0].Date, data[^1].Date]));
        Series.Add("Volume", "var(--accent)", data, d => d.Date, d => d.Value);
        Series.Add("Share", "var(--series-2)", data, d => d.Date, d => d.Change, valueAxis: Axes.Y2);
        // [/snippet]
    }

    protected override void Render(Selection svg, IReadOnlyList<Day> data, RectF plot)
    {
    }
}
