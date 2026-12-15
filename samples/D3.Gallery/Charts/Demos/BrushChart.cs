using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using D3Net;
using D3Net.Maui;
using Microsoft.Maui.Graphics;

namespace D3Gallery.Charts;

/// <summary>A daily series with d3.brushX on a time axis and a value axis: drag across the chart to select a range;
/// the selection's start and end dates are shown as badges on the time axis and the subtitle (above the plot, where
/// the brush never reaches) shows the range, the day count and the average. Hover: crosshair with date and value badges; suppressed while the brush is being dragged (d3-brush
/// default-prevents the moves).</summary>
public sealed class BrushChart : D3Chart<IReadOnlyList<TimePoint>>
{
    private readonly BrushBehavior<double[]> _brush = D3.BrushX();
    private bool _placed;
    private (object? From, object? To)? _range;

    /// <summary>The caption last shown (for tests).</summary>
    public string Caption { get; private set; } = "";

    public BrushChart()
    {
        TooltipMode = TooltipMode.NearestX;
        // Reserves the subtitle line; the brush rewrites its text as the selection moves (no relayout).
        Subtitle = "No selection — drag across the chart";
    }

    protected override void ConfigureAxes(IReadOnlyList<TimePoint> data)
    {
        Axes.X = ChartAxis.Bottom(D3.ScaleTime().Domain([data[0].Date, data[^1].Date])).WithFormat(null, "%a, %b %-d, %Y");
        Axes.X.Range = _range;
        Axes.Y = ChartAxis.Left(D3.ScaleLinear().Domain([0, data.Max(d => d.Value) * 1.12])).WithTitle("Value").WithFormat(null, ",.1f");
        Series.Add("Value", "var(--accent)", data, p => p.Date, p => p.Value);
    }

    protected override void Render(Selection svg, IReadOnlyList<TimePoint> data, RectF bounds)
    {
        var x = Axes.X!.ScaleAs<ScaleTime<double, double>>();
        var y = Axes.Y!.ScaleAs<ScaleLinear<double, double>>();
        svg = ChartKit.Root(svg);

        ChartKit.Layer(svg, "area", "path").Attr("fill", "var(--accent-dim)")
            .Attr("d", D3.Area<TimePoint>(p => x.Invoke(p.Date), p => y.Invoke(0), p => y.Invoke(p.Value)).Invoke(data));
        ChartKit.Layer(svg, "line", "path").Attr("fill", "none").Attr("stroke", "var(--accent)").Attr("stroke-width", 1.5)
            .Attr("d", D3.Line<TimePoint>(p => x.Invoke(p.Date), p => y.Invoke(p.Value)).Invoke(data));

        void ShowRange(double[]? sel)
        {
            if (sel is null)
            {
                Caption = "No selection — drag across the chart";
                _range = null;
            }
            else
            {
                DateTime a = x.Invert(sel[0]), b = x.Invert(sel[1]);
                var inRange = data.Where(p => p.Date >= a && p.Date <= b).ToList();
                double avg = inRange.Count == 0 ? 0 : inRange.Average(p => p.Value);
                Caption = string.Create(CultureInfo.InvariantCulture, $"{a:MMM d} – {b:MMM d} · {inRange.Count} days · avg {avg:0.0}");
                _range = (a, b);
            }
            Axes.X!.Range = _range;
            ChartLabels.Subtitle = Caption;
            RequestRedraw();
        }

        _brush.Extent(new double[][] { [bounds.Left, bounds.Top], [bounds.Right, bounds.Bottom] })
              .On("start brush end", (BrushEvent<double[]> e) => ShowRange(e.Selection));
        var gb = ChartKit.Layer(svg, "brush").Call(_brush);
        if (!_placed)
        {
            _placed = true;
            _brush.Move(gb, new[] { x.Invoke(data[40].Date), x.Invoke(data[85].Date) });
        }
        else
        {
            ShowRange(D3.BrushSelection<double[]>(gb.Node()!));
        }
    }
}
