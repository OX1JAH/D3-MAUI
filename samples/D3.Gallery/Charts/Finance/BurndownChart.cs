using System;
using System.Collections.Generic;
using System.Linq;
using D3Net;
using D3Net.Maui;
using Microsoft.Maui.Graphics;

namespace D3Gallery.Charts;

/// <summary>Debt burndown (canvas host): time axis (months, with the year as a second label level), money
/// axis with gridlines, a Today plot line, dashed ideal line, stepped actual balance, dotted projection and regen
/// markers. Hover: weekly snap with date and balance badges; the tooltip lists Balance (or Projected), Ideal and how
/// far ahead of / behind the ideal.</summary>
public sealed class BurndownChart : D3CanvasChart<BurndownData>
{
    public BurndownChart() => TooltipMode = TooltipMode.NearestX;

    protected override string? Describe(BurndownData data) =>
        $"Debt burndown: {ChartKit.Money(data.Actual[^1].Balance)} left of {ChartKit.Money(data.StartBalance)}; projected paid off {data.Projection[^1].Date:MMMM d}.";

    private static double Ideal(BurndownData data, DateTime d) =>
        data.StartBalance * (1 - (d - data.Start).TotalDays / (data.End - data.Start).TotalDays);

    private static double BalanceOn(BurndownData data, DateTime d)
    {
        if (d <= data.Today) return data.Actual.Last(p => p.Date <= d).Balance;
        double perDay = data.Projection.Count > 1 ? (data.Projection[0].Balance - data.Projection[^1].Balance) / Math.Max(1, (data.Projection[^1].Date - data.Projection[0].Date).TotalDays) : 0;
        return Math.Max(0, data.Projection[0].Balance - perDay * (d - data.Today).TotalDays);
    }

    protected override void ConfigureAxes(BurndownData data)
    {
        Axes.X = ChartAxis.Bottom(D3.ScaleTime().Domain([data.Start, data.End])).WithFormat(null, "%b %-d, %Y");
        Axes.X.PlotLines.Add(new AxisPlotLine(data.Today, "Today", "var(--ink)"));
        Axes.Y = ChartAxis.Left(D3.ScaleLinear().Domain([0, data.StartBalance])).WithTitle("Balance").WithFormat("$~s", "$,.0f").MoneyTicks();
        // Weekly samples of each line feed the crosshair snap and the tooltip rows.
        var weeks = new List<DateTime>();
        for (var d = data.Start; d <= data.End; d = d.AddDays(7)) weeks.Add(d);
        Series.Add("Balance", "var(--accent)", weeks.Where(d => d <= data.Today), d => d, d => BalanceOn(data, d));
        Series.Add("Projected", "var(--accent)", weeks.Where(d => d > data.Today), d => d, d => BalanceOn(data, d)).ShowInLegend = false;
        Series.Add("Ideal", "var(--ink)", weeks, d => d, d => Ideal(data, d)).ShowMarker = false;
    }

    protected override TooltipContent? ComposeTooltip(AxisHover hover)
    {
        var c = hover.CreateDefaultContent();
        if (hover.IndexValue is DateTime d && Data is { } data)
        {
            if (d > data.Today) c.Title += " · projected";
            double diff = BalanceOn(data, d) - Ideal(data, d);
            c.Row(diff <= 0 ? "Ahead by" : "Behind by", ChartKit.Usd(Math.Abs(diff)));
        }
        return c;
    }

    protected override void Draw(ICanvas canvas, RectF bounds, BurndownData data)
    {
        var x = Axes.X!.ScaleAs<ScaleTime<double, double>>();
        var y = Axes.Y!.ScaleAs<ScaleLinear<double, double>>();
        canvas.SaveState();

        // Ideal: straight from the start balance to zero at the end.
        canvas.StrokeColor = Color("ink");
        canvas.StrokeSize = 1.5f;
        canvas.StrokeDashPattern = [5 / 1.5f, 4 / 1.5f];
        canvas.DrawLine((float)x.Invoke(data.Start), (float)y.Invoke(data.StartBalance), (float)x.Invoke(data.End), (float)y.Invoke(0));

        // Projection: dotted, clipped to the plot (it runs on to the payoff date, which may lie after the axis end).
        var line = D3.Line<BurndownPoint>(p => x.Invoke(p.Date), p => y.Invoke(p.Balance));
        canvas.StrokeColor = Color("accent");
        canvas.StrokeDashPattern = [1, 2];
        canvas.StrokeLineCap = LineCap.Round;
        canvas.SaveState();
        canvas.ClipRectangle(PlotBounds);
        canvas.DrawPath(line.ToPathF(data.Projection));
        canvas.RestoreState();
        canvas.StrokeDashPattern = null;
        canvas.StrokeColor = Color("accent");

        // Actual: stepped.
        canvas.StrokeSize = 2;
        canvas.StrokeLineJoin = LineJoin.Miter;
        canvas.StrokeLineCap = LineCap.Butt;
        canvas.DrawPath(line.Curve(D3.CurveStepAfter).ToPathF(data.Actual));

        // Regen markers.
        canvas.FillColor = Color("ink");
        foreach (var r in data.Regen)
            canvas.FillRectangle((float)x.Invoke(r.Date) - 3.5f, (float)y.Invoke(r.Balance) - 3.5f, 7, 7);

        float tx = (float)x.Invoke(data.Today), ty = (float)y.Invoke(data.Actual[^1].Balance);
        canvas.FillColor = Color("accent");
        canvas.FillRectangle(tx - 4, ty - 4, 8, 8);

        if (ShowDataLabels)
        {
            var labels = Labels(canvas);
            labels.AddPoint(new PointF(tx, ty), ChartKit.Usd(data.Actual[^1].Balance) + " left", LabelPosition.Right, Color("ink"), halo: true, offset: 8, priority: 2);
            var payoff = data.Projection[^1];
            if (payoff.Date <= data.End)
                labels.AddPoint(new PointF((float)x.Invoke(payoff.Date), (float)y.Invoke(0)), "paid off " + ChartKit.Date("%b %-d", payoff.Date),
                    LabelPosition.Top, Color("accent"), halo: true, offset: 8, priority: 1);
            labels.Draw(bounds);
        }
        canvas.RestoreState();
    }
}
