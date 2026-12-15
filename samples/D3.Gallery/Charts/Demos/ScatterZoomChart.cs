using System;
using System.Collections.Generic;
using System.Linq;
using D3Net;
using D3Net.Maui;
using Microsoft.Maui.Graphics;

namespace D3Gallery.Charts;

/// <summary>A scatter plot with d3-zoom: wheel / pinch zooms, drag pans, double-click zooms in. Both axes carry
/// minor ticks and major + minor gridlines and follow the zoom (<see cref="ChartAxis.Zoom"/>). Hover: the nearest
/// point, a full crosshair with an x and a y badge read on the zoomed axes; hidden while panning.</summary>
public sealed class ScatterZoomChart : D3Chart<IReadOnlyList<ScatterPoint>>
{
    private static readonly string[] GroupColors = ["var(--accent)", "var(--positive)", "var(--warning)"];
    private static readonly string[] GroupNames = ["Cluster A", "Cluster B", "Cluster C"];
    private readonly ZoomBehavior _zoom = D3.Zoom().ScaleExtent(new double[] { 0.5, 40 });
    private ZoomTransform? _transform;

    public ScatterZoomChart()
    {
        TooltipMode = TooltipMode.Nearest;
        TooltipMaxDistance = 24;
        TooltipCrosshair = TooltipCrosshair.Both;
    }

    protected override void ConfigureAxes(IReadOnlyList<ScatterPoint> data)
    {
        Axes.X = ChartAxis.Bottom(D3.ScaleLinear().Domain([0, 100])).WithTitle("Spend score").WithFormat(null, ".1f").WithMinorTicks(4, gridLines: true).WithGridLines();
        Axes.Y = ChartAxis.Left(D3.ScaleLinear().Domain([0, 100])).WithTitle("Saving score").WithFormat(null, ".1f").WithMinorTicks(4, gridLines: true);
        Axes.X.Zoom(_transform);
        Axes.Y.Zoom(_transform);
        for (int g = 0; g < GroupNames.Length; g++)
        {
            int group = g;
            var s = Series.Add(GroupNames[g], GroupColors[g], data.Where(p => p.Group == group), p => p.X, p => p.Y, SeriesKind.Point);
            s.Symbol = LegendSymbol.Circle;
        }
    }

    protected override void Render(Selection svg, IReadOnlyList<ScatterPoint> data, RectF bounds)
    {
        ChartKit.Layer(svg, "defs", "defs").SelectAll("clipPath").Data([0]).Join(enter =>
        {
            var c = enter.Append("clipPath").Attr("id", "scatter-clip");
            c.Append("rect");
            return c;
        }).Select("rect").Attr("x", bounds.Left).Attr("y", bounds.Top).Attr("width", Math.Max(0, bounds.Width)).Attr("height", Math.Max(0, bounds.Height));

        var dots = ChartKit.Root(svg).Attr("clip-path", "url(#scatter-clip)")
            .SelectAll("circle").Data(data).Join("circle")
            .Attr("r", 3.5).Attr("fill-opacity", 0.75)
            .Attr("fill", (ScatterPoint p) => GroupColors[p.Group % GroupColors.Length]);

        void Draw()
        {
            var zx = Axes.X!.ScaleAs<ScaleLinear<double, double>>();
            var zy = Axes.Y!.ScaleAs<ScaleLinear<double, double>>();
            dots.Attr("cx", (ScatterPoint p) => zx.Invoke(p.X)).Attr("cy", (ScatterPoint p) => zy.Invoke(p.Y));
        }

        _zoom.Extent(new double[][] { [bounds.Left, bounds.Top], [bounds.Right, bounds.Bottom] })
             .On("zoom", (ZoomEvent e) =>
             {
                 _transform = e.Transform;
                 Axes.X!.Zoom(e.Transform);
                 Axes.Y!.Zoom(e.Transform);
                 InvalidateAxes();
                 Draw();
             });
        svg.Call(_zoom);
        Draw();

        ChartKit.Layer(svg, "hint", "text").Attr("x", bounds.Right - 4).Attr("y", bounds.Top + 12).Attr("text-anchor", "end")
            .Attr("font-size", 10).Attr("fill", "var(--muted)").Attr("pointer-events", "none")
            .Attr("paint-order", "stroke").Attr("stroke", "var(--bg, white)").Attr("stroke-width", 3)
            .Text("scroll / pinch to zoom · drag to pan");
    }
}
