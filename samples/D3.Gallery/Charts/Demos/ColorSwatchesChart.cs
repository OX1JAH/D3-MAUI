using System;
using System.Collections.Generic;
using System.Linq;
using D3Net;
using D3Net.Maui;
using Microsoft.Maui.Graphics;

namespace D3Gallery.Charts;

/// <summary>d3-scale-chromatic interpolators and schemes as swatch rows (canvas host), on a t axis (0…1, the
/// interpolator parameter, with minor ticks) and a band axis of scheme names. Hover a swatch: the crosshair reads t
/// on the bottom axis and highlights the scheme's row; the tooltip gives the position and the colour in hex and
/// rgb.</summary>
public sealed class ColorSwatchesChart : D3CanvasChart<IReadOnlyList<SwatchRow>>
{
    public ColorSwatchesChart() => TooltipCrosshair = TooltipCrosshair.Both;

    protected override void ConfigureAxes(IReadOnlyList<SwatchRow> data)
    {
        Axes.X = ChartAxis.Bottom(D3.ScaleLinear().Domain([0, 1])).WithTitle("t").WithFormat(null, ".2f").WithMinorTicks(1);
        Axes.X.ShowGridLines = false;
        Axes.Y = ChartAxis.Left(D3.ScaleBand<string>().Domain(data.Select(r => r.Name)).PaddingInner(0.2).PaddingOuter(0.1));
        Axes.Y.TickSize = 0;
        Axes.Y.ShowDomainLine = false;
    }

    private RectF Cell(SwatchRow row, int i)
    {
        var x = Axes.X!.ScaleAs<ScaleLinear<double, double>>();
        var y = Axes.Y!.ScaleAs<ScaleBand<string>>();
        double x0 = x.Invoke(0), w = (x.Invoke(1) - x0) / Math.Max(1, row.Colors.Count);
        return new RectF((float)(x0 + i * w), (float)(y.Invoke(row.Name) ?? 0), (float)w, (float)y.Bandwidth());
    }

    protected override TooltipHit? FindTooltip(PointF position)
    {
        if (Data is not { } data || Axes.HoverAt(position) is not { } hover || hover.Value is not string name) return null;
        var row = data.FirstOrDefault(r => r.Name == name);
        if (row is null) return null;
        double t = Math.Clamp(Convert.ToDouble(hover.IndexValue, System.Globalization.CultureInfo.InvariantCulture), 0, 1);
        int i = Math.Clamp((int)(t * row.Colors.Count), 0, row.Colors.Count - 1);
        string css = row.Colors[i];
        var rgb = D3.Rgb(css);
        bool continuous = row.Colors.Count > 12;
        var content = TooltipContent.Create(row.Name, css)
            .Row("t", Axes.X!.FormatValue(t), css)
            .Row(continuous ? "Step" : "Colour", (i + 1) + " of " + row.Colors.Count)
            .Row("Hex", rgb.FormatHex())
            .Row("RGB", $"{rgb.R:0}, {rgb.G:0}, {rgb.B:0}");
        return new TooltipHit(content) { Key = (name, i, Math.Round(t, 2)), Hover = hover, Avoid = [Cell(row, i)], FollowPointer = true };
    }

    protected override void Draw(ICanvas canvas, RectF bounds, IReadOnlyList<SwatchRow> data)
    {
        foreach (var row in data)
        {
            for (int i = 0; i < row.Colors.Count; i++)
            {
                canvas.FillColor = MauiColors.ParseCss(row.Colors[i]) ?? Colors.Black;
                var c = Cell(row, i);
                // Overlap by half a pixel so continuous ramps have no seams.
                canvas.FillRectangle(c.X, c.Y, c.Width + (i < row.Colors.Count - 1 ? 0.5f : 0), c.Height);
            }
        }
    }
}
