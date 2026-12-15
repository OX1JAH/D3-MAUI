using System;
using System.Collections.Generic;
using System.Linq;
using D3Net;
using D3Net.Maui;
using Microsoft.Maui.Graphics;

namespace D3Gallery.Charts;

/// <summary>Shared axes, series and shapes of the forecast chart (the SVG and canvas versions draw the same thing).
/// The scales are ranged by the host in view coordinates.</summary>
internal static class ForecastLayout
{
    /// <summary>Declares the axes (time x with a Today line and a forecast band, money y with a zero line) and the
    /// Balance / Low / High series.</summary>
    public static void Configure(ChartAxes axes, ForecastData data)
    {
        var pts = data.Points;
        var x = D3.ScaleTime().Domain([data.DateOf(0), data.DateOf(pts.Count - 1)]);
        double lo = Math.Min(0, pts.Min(p => p.Low)), hi = Math.Max(0, pts.Max(p => p.High));
        var y = D3.ScaleLinear().Domain([lo, hi]);
        var today = data.DateOf(data.Today);
        axes.X = ChartAxis.Bottom(x).WithFormat(null, "%a, %b %-d, %Y");
        axes.X.PlotLines.Add(new AxisPlotLine(today, "Today", "var(--ink)"));
        axes.X.PlotBands.Add(new AxisPlotBand(today, data.DateOf(pts.Count - 1), "var(--accent-dim)", "Forecast"));
        axes.Y = ChartAxis.Left(y).WithTitle("Balance").WithFormat("$~s", "$,.0f").MoneyTicks();
        axes.Y.PlotLines.Add(new AxisPlotLine(0.0, null, "var(--negative)", Dashed: true));

        var future = pts.Where(p => p.Day > data.Today).ToList();
        axes.Series.Add("Balance", "var(--accent)", pts, p => data.DateOf(p.Day), p => p.Value);
        axes.Series.Add("High", "var(--muted)", future, p => data.DateOf(p.Day), p => p.High).ShowMarker = false;
        axes.Series.Add("Low", "var(--muted)", future, p => data.DateOf(p.Day), p => p.Low).ShowMarker = false;
        foreach (var s in axes.Series) s.ShowInLegend = false;
    }

    /// <summary>Where the "$X today" label goes: 14 px above the marker, left of the Today line (right of it when the
    /// line is near the plot's left edge), so the line never crosses the text.</summary>
    public static (PointF At, LabelPosition Side) TodayLabel(float tx, float ty, RectF plot)
    {
        var side = tx - plot.Left > 110 ? LabelPosition.Left : LabelPosition.Right;
        return (new PointF(tx, Math.Max(plot.Top + 8, ty - 14)), side);
    }

    /// <summary>The default tooltip, with "· today" / "· forecast" on the date.</summary>
    public static TooltipContent Tooltip(AxisHover hover, ForecastData data)
    {
        var c = hover.CreateDefaultContent();
        if (hover.IndexValue is DateTime d)
        {
            var today = data.DateOf(data.Today);
            c.Title += d.Date == today.Date ? " · today" : d > today ? " · forecast" : "";
        }
        return c;
    }

    public static Line<ForecastPoint> Line(ForecastData data, ScaleTime<double, double> x, ScaleLinear<double, double> y) =>
        D3.Line<ForecastPoint>(p => x.Invoke(data.DateOf(p.Day)), p => y.Invoke(p.Value)).Curve(D3.CurveMonotoneX);

    public static Area<ForecastPoint> Band(ForecastData data, ScaleTime<double, double> x, ScaleLinear<double, double> y) =>
        D3.Area<ForecastPoint>(p => x.Invoke(data.DateOf(p.Day)), p => y.Invoke(p.Low), p => y.Invoke(p.High)).Curve(D3.CurveMonotoneX);
}

/// <summary>Balance forecast (SVG host): time axis with a Today line and a forecast band, money axis with
/// a dashed zero line, low/high band ahead of today. Hover: crosshair with date and balance badges, shared tooltip
/// (Balance, High, Low).</summary>
public sealed class ForecastChart : D3Chart<ForecastData>
{
    public ForecastChart()
    {
        UpdateDuration = 450;
        TooltipMode = TooltipMode.NearestX;
    }

    protected override string? Describe(ForecastData data) =>
        $"Balance forecast: {ChartKit.Money(data.Points[data.Today].Value)} today, {ChartKit.Money(data.Points[^1].Value)} in {data.Points.Count - 1 - data.Today} days.";

    protected override void ConfigureAxes(ForecastData data) => ForecastLayout.Configure(Axes, data);

    protected override TooltipContent? ComposeTooltip(AxisHover hover) => ForecastLayout.Tooltip(hover, Data!);

    protected override void Render(Selection svg, ForecastData data, RectF bounds)
    {
        var x = Axes.X!.ScaleAs<ScaleTime<double, double>>();
        var y = Axes.Y!.ScaleAs<ScaleLinear<double, double>>();
        var root = ChartKit.Root(svg);
        var future = data.Points.Where(p => p.Day >= data.Today).ToList();
        var today = data.Points[data.Today];

        var band = ChartKit.Layer(root, "band", "path").Attr("fill", "var(--accent-dim)");
        var line = ChartKit.Layer(root, "line", "path")
            .Attr("fill", "none").Attr("stroke", "var(--accent)").Attr("stroke-width", 2)
            .Attr("stroke-linejoin", "round").Attr("stroke-linecap", "round");
        double tx = x.Invoke(data.DateOf(data.Today)), ty = y.Invoke(today.Value);
        var marker = ChartKit.Layer(root, "marker", "circle")
            .Attr("r", 4).Attr("fill", "var(--bg, white)").Attr("stroke", "var(--ink)").Attr("stroke-width", 2);

        // "Today" data label above-left of the today marker: wholly on one side of the Today line, with a halo over
        // the balance line.
        var (at, side) = ForecastLayout.TodayLabel((float)tx, (float)ty, bounds);
        ChartKit.Layer(root, "today-label").PointLabels(
            ChartKit.When(ShowDataLabels, new[] { today }),
            p => ChartKit.Usd(p.Value) + " today", p => at,
            side, 6, "today-label", new LabelOptions { FontSize = 11, FontWeight = 600, Halo = LabelOptions.BackgroundHalo, Collision = LabelCollision.None });

        string bandD = ForecastLayout.Band(data, x, y).Invoke(future) ?? "", lineD = ForecastLayout.Line(data, x, y).Invoke(data.Points) ?? "";
        if (Animated)
        {
            double ms = UpdateDuration;
            band.Transition().Duration(ms).Attr("d", bandD);
            line.Transition().Duration(ms).Attr("d", lineD);
            marker.Transition().Duration(ms).Attr("cx", tx).Attr("cy", ty);
        }
        else
        {
            band.Attr("d", bandD);
            line.Attr("d", lineD);
            marker.Attr("cx", tx).Attr("cy", ty);
        }
    }
}

/// <summary>The same forecast drawn straight onto the canvas (no element tree), with the same axes and tooltip.</summary>
public sealed class ForecastCanvasChart : D3CanvasChart<ForecastData>
{
    public ForecastCanvasChart() => TooltipMode = TooltipMode.NearestX;

    protected override void ConfigureAxes(ForecastData data) => ForecastLayout.Configure(Axes, data);

    protected override TooltipContent? ComposeTooltip(AxisHover hover) => ForecastLayout.Tooltip(hover, Data!);

    protected override void Draw(ICanvas canvas, RectF bounds, ForecastData data)
    {
        var x = Axes.X!.ScaleAs<ScaleTime<double, double>>();
        var y = Axes.Y!.ScaleAs<ScaleLinear<double, double>>();
        var future = data.Points.Where(p => p.Day >= data.Today).ToList();
        canvas.SaveState();
        canvas.FillColor = Color("accent-dim");
        canvas.FillPath(ForecastLayout.Band(data, x, y).ToPathF(future));

        canvas.StrokeColor = Color("accent");
        canvas.StrokeSize = 2;
        canvas.StrokeLineJoin = LineJoin.Round;
        canvas.StrokeLineCap = LineCap.Round;
        canvas.DrawPath(ForecastLayout.Line(data, x, y).ToPathF(data.Points));

        var today = data.Points[data.Today];
        float tx = (float)x.Invoke(data.DateOf(data.Today)), ty = (float)y.Invoke(today.Value);
        canvas.FillColor = Color("bg", Colors.White);
        canvas.FillCircle(tx, ty, 4);
        canvas.StrokeColor = Color("ink");
        canvas.StrokeSize = 2;
        canvas.DrawCircle(tx, ty, 4);

        if (ShowDataLabels)
        {
            var labels = Labels(canvas);
            labels.FontWeight = 600;
            var (at, side) = ForecastLayout.TodayLabel(tx, ty, bounds);
            labels.AddPoint(at, ChartKit.Usd(today.Value) + " today", side, halo: true, offset: 6);
            labels.Draw(bounds);
        }
        canvas.RestoreState();
    }
}
