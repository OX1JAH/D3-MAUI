using System;
using System.Collections.Generic;
using System.Linq;
using D3Net;
using D3Net.Maui;
using Microsoft.Maui.Graphics;

namespace D3Gallery.Charts;

/// <summary>Money in / money out bars per month (canvas host): a month band axis, a money axis with
/// gridlines, in = live green and out = ink as dodged bar series (legend from the series), value labels inside the
/// bars. Hover: the month band is highlighted, badges read the month and the amount, the tooltip lists In, Out and
/// Net.</summary>
public sealed class PairBarsChart : D3CanvasChart<IReadOnlyList<PairBar>>
{
    private const double Inner = 0.08;

    public PairBarsChart() => TooltipMode = TooltipMode.NearestX;

    protected override string? Describe(IReadOnlyList<PairBar> data) =>
        string.Join("; ", data.Select(d => $"{d.Label}: in {ChartKit.Money(d.In)}, out {ChartKit.Money(d.Out)}"));

    protected override void ConfigureAxes(IReadOnlyList<PairBar> data)
    {
        var x = D3.ScaleBand<string>().Domain(data.Select(d => d.Label)).PaddingInner(0.3).PaddingOuter(0.15);
        var y = D3.ScaleLinear().Domain([0, data.Max(d => Math.Max(d.In, d.Out))]);
        Axes.X = ChartAxis.Bottom(x).WithTitle("Month");
        Axes.Y = ChartAxis.Left(y).WithTitle("Amount").WithFormat("$~s", "$,.0f").MoneyTicks();
        var i = Series.Add("In", "var(--positive)", data, d => d.Label, d => d.In, SeriesKind.Bar);
        i.Dodge = (0, 2, Inner);
        var o = Series.Add("Out", "var(--ink)", data, d => d.Label, d => d.Out, SeriesKind.Bar);
        o.Dodge = (1, 2, Inner);
    }

    protected override TooltipContent? ComposeTooltip(AxisHover hover)
    {
        var c = hover.CreateDefaultContent();
        if (hover.Points.FirstOrDefault()?.Datum is PairBar d) c.Row("Net", ChartKit.Fmt("+$,.0f", d.In - d.Out));
        return c;
    }

    protected override void Draw(ICanvas canvas, RectF bounds, IReadOnlyList<PairBar> data)
    {
        var x0 = Axes.X!.ScaleAs<ScaleBand<string>>();
        var y = Axes.Y!.ScaleAs<ScaleLinear<double, double>>();
        var x1 = D3.ScaleBand<string>().Domain(["in", "out"]).Range([0, x0.Bandwidth()]).Padding(Inner);
        float baseline = (float)y.Invoke(0);
        var live = Color("positive");
        var ink = Color("ink");
        var labels = Labels(canvas);
        labels.FontSize = 8f;
        labels.Collision = LabelCollision.Hide;
        foreach (var d in data)
        {
            double bx = x0.Invoke(d.Label) ?? 0;
            float w = (float)x1.Bandwidth();
            float xi = (float)(bx + (x1.Invoke("in") ?? 0)), xo = (float)(bx + (x1.Invoke("out") ?? 0));
            float yi = (float)y.Invoke(d.In), yo = (float)y.Invoke(d.Out);
            var inBar = new RectF(xi, yi, w, baseline - yi);
            var outBar = new RectF(xo, yo, w, baseline - yo);
            canvas.FillColor = live;
            canvas.FillRectangle(inBar);
            canvas.FillColor = ink;
            canvas.FillRectangle(outBar);
            if (ShowDataLabels)
            {
                labels.AddBar(inBar, ChartKit.Money(d.In), live, LabelPosition.Inside, offset: 4);
                labels.AddBar(outBar, ChartKit.Money(d.Out), ink, LabelPosition.Inside, offset: 4);
            }
        }
        labels.Draw(bounds);
    }
}
