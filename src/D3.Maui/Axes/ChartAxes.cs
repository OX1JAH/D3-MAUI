using Microsoft.Maui.Graphics;

namespace D3Net.Maui;

/// <summary>What the tooltip presenter gets from an axis system for one hover paint.</summary>
internal readonly record struct HoverDecoration(List<RectF> Avoid, RectF? Container, bool DrewCrosshair, List<RectF>? Soft = null, List<RectF>? Text = null);

/// <summary>Implemented by <see cref="ChartAxes"/>: paints the axis-aware part of the hover overlay.</summary>
internal interface ITooltipDecorator
{
    HoverDecoration Decorate(ICanvas canvas, TooltipHit hit, TooltipCrosshair crosshair, RectF view);
}

/// <summary>
/// The axes of a chart host and everything that hangs off them: up to four cartesian axes (<see cref="X"/> bottom,
/// <see cref="Y"/> left, <see cref="X2"/> top, <see cref="Y2"/> right — the position comes from each axis), radial
/// axes, a colour legend, and the registered <see cref="Series"/>. The host arranges them before each render
/// (margins from measured labels, nice domains, ranges set to the plot), paints gridlines under the marks and axes
/// over them, animates axis changes, and resolves hovers into crosshair values, axis badges and the default tooltip.
/// </summary>
public sealed class ChartAxes : ITooltipDecorator
{
    private readonly Action _redraw;
    private readonly Dictionary<AxisPosition, (AxisLayout Layout, ChartScale Scale)> _previous = [];
    private readonly Dictionary<AxisPosition, AxisAnimation> _animations = [];
    private D3Net.Timer? _timer;
    private RectF _view, _area;
    private AxisTextMeasure? _measure;

    internal ChartAxes(Action redraw) => _redraw = redraw;

    /// <summary>The primary x axis (usually <see cref="AxisPosition.Bottom"/>).</summary>
    public ChartAxis? X { get; set; }

    /// <summary>The primary y axis (usually <see cref="AxisPosition.Left"/>).</summary>
    public ChartAxis? Y { get; set; }

    /// <summary>A secondary x axis (usually <see cref="AxisPosition.Top"/>).</summary>
    public ChartAxis? X2 { get; set; }

    /// <summary>A secondary y axis (usually <see cref="AxisPosition.Right"/>).</summary>
    public ChartAxis? Y2 { get; set; }

    /// <summary>The registered series (cleared by the host before each render).</summary>
    public ChartSeriesCollection Series { get; } = new();

    /// <summary>Radial axes drawn over the scene (cleared by the host before each render).</summary>
    public IList<RadialAxis> Radial { get; } = [];

    /// <summary>A colour legend (the host reserves its space; null: none).</summary>
    public ColorScaleLegend? ColorLegend { get; set; }

    /// <summary>Master switch for gridlines (the gallery's "Gridlines" toggle).</summary>
    public bool ShowGridLines { get; set; } = true;

    /// <summary>Whether the crosshair snaps to data (default) or follows the location freely.</summary>
    public bool CrosshairSnap { get; set; } = true;

    /// <summary>Minimum free space between the plot and the edges of the chart area, for labels the chart draws
    /// beside its marks (an end-of-line value label needs room on the right). Axes use more when they need it.</summary>
    public Microsoft.Maui.Thickness PlotPadding { get; set; }

    /// <summary>The plot rectangle from the last arrange (view coordinates).</summary>
    public RectF Plot { get; private set; }

    /// <summary>The cartesian axes that are set.</summary>
    public IEnumerable<ChartAxis> All => new[] { X, Y, X2, Y2 }.OfType<ChartAxis>();

    /// <summary>Whether any cartesian axis, radial axis or colour legend is set.</summary>
    public bool IsEmpty => !All.Any() && Radial.Count == 0 && ColorLegend is null;

    /// <summary>Whether an axis transition is running.</summary>
    public bool IsAnimating => _animations.Count > 0;

    internal Func<AxisStyle>? StyleProvider { get; set; }

    /// <summary>The host's soft obstacles for a hover panel (its text, the hovered mark's neighbours).</summary>
    internal Func<TooltipHit, (List<RectF> Text, List<RectF> Marks)>? Obstacles { get; set; }

    /// <summary>The index axis series use by default (X, then X2).</summary>
    public ChartAxis? DefaultIndexAxis => X ?? X2;

    /// <summary>The value axis series use by default (Y, then Y2).</summary>
    public ChartAxis? DefaultValueAxis => Y ?? Y2;

    // ---------------------------------------------------------------- layout

    /// <summary>Reserves the colour legend and the axes inside <paramref name="bounds"/> and returns the plot: nices
    /// the domains, sets every scale's range to the plot, lays the ticks out (measured labels), and repeats until
    /// the margins settle. With <paramref name="animateMs"/> &gt; 0, axis changes animate from the previous layout.</summary>
    public RectF Arrange(RectF bounds, RectF view, AxisTextMeasure measure, double animateMs = 0)
    {
        ArgumentNullException.ThrowIfNull(measure);
        _view = view;
        _measure = measure;
        var area = bounds;
        if (ColorLegend is { } legend)
        {
            float need = legend.Reserve(measure);
            RectF box;
            switch (legend.Position)
            {
                case LegendPosition.Top:
                    box = new RectF(area.Left, area.Top, area.Width, need);
                    area = new RectF(area.Left, area.Top + need, area.Width, Math.Max(0, area.Height - need));
                    break;
                case LegendPosition.Right:
                    box = new RectF(area.Right - need, area.Top, need, area.Height);
                    area = new RectF(area.Left, area.Top, Math.Max(0, area.Width - need), area.Height);
                    break;
                default:
                    box = new RectF(area.Left, area.Bottom - need, area.Width, need);
                    area = new RectF(area.Left, area.Top, area.Width, Math.Max(0, area.Height - need));
                    break;
            }
            legend.Arrange(box, view, measure);
        }
        _area = area;
        var axes = All.ToList();
        if (axes.Count == 0)
        {
            Plot = area;
            return area;
        }
        foreach (var a in axes)
            if (a.NiceOn && a.Transform is null)
                a.BaseScale.Nice(a.TickCount ?? Math.Max(2, Math.Floor((a.IsHorizontal ? area.Width : area.Height) / (a.IsHorizontal ? 80 : 45))));

        var plot = Inset(area, axes, null, PlotPadding);
        for (int pass = 0; pass < 4; pass++)
        {
            var next = Inset(area, axes, LayoutAll(axes, plot, view, measure), PlotPadding);
            bool settled = Math.Abs(next.Left - plot.Left) < 0.5f && Math.Abs(next.Right - plot.Right) < 0.5f
                && Math.Abs(next.Top - plot.Top) < 0.5f && Math.Abs(next.Bottom - plot.Bottom) < 0.5f;
            plot = next;
            if (settled) break;
        }
        LayoutAll(axes, plot, view, measure);
        Plot = plot;
        StartAnimations(axes, animateMs);
        return plot;
    }

    /// <summary>Re-lays the axes out against the current plot (after <see cref="ChartAxis.Zoom"/> or a scale change)
    /// and returns false when the labels no longer fit the reserved margins (the host then re-arranges).</summary>
    public bool Relayout()
    {
        if (_measure is null || Plot.Width <= 0) return true;
        var axes = All.ToList();
        var old = axes.ToDictionary(a => a, a => a.Layout?.Thickness ?? 0);
        LayoutAll(axes, Plot, _view, _measure);
        foreach (var a in axes)
        {
            _previous[a.Position] = (a.Layout!, a.Scale.Copy());
            if (a.Layout!.Thickness > old[a] + 0.5f) return false;
        }
        return true;
    }

    private static Dictionary<AxisPosition, AxisLayout> LayoutAll(List<ChartAxis> axes, RectF plot, RectF view, AxisTextMeasure measure)
    {
        var result = new Dictionary<AxisPosition, AxisLayout>();
        foreach (var a in axes)
        {
            if (a.IsHorizontal)
            {
                if (a.Reversed) a.BaseScale.SetRange(plot.Right, plot.Left);
                else a.BaseScale.SetRange(plot.Left, plot.Right);
            }
            else
            {
                // Values grow upwards; categories read top to bottom (d3 convention for vertical band/point axes).
                bool down = a.BaseScale.IsOrdinal != a.Reversed;
                if (down) a.BaseScale.SetRange(plot.Top, plot.Bottom);
                else a.BaseScale.SetRange(plot.Bottom, plot.Top);
            }
            a.Zoom(a.Transform);
            var layout = AxisLayout.Compute(a, plot, view, measure);
            a.Layout = layout;
            result[a.Position] = layout;
        }
        // Value axes reserve room for their crosshair badge (the widest formatted domain value).
        foreach (var a in axes.Where(a => !a.IsHorizontal && a.Visible && !a.Scale.IsOrdinal))
        {
            var d = a.Scale.Domain();
            float widest = d.Select(v => measure(a.FormatValue(v), 10.5f, 600).Width + 10).DefaultIfEmpty(0).Max();
            var l = result[a.Position];
            float labelsAndTicks = l.Thickness - (string.IsNullOrEmpty(a.TitleText) ? 0 : a.TitleFontSize * 1.3f + 4);
            if (widest + 4 > labelsAndTicks) l.GrowThickness(widest + 4 - labelsAndTicks);
        }
        return result;
    }

    private static RectF Inset(RectF area, List<ChartAxis> axes, Dictionary<AxisPosition, AxisLayout>? layouts, Microsoft.Maui.Thickness padding)
    {
        float left = 0, right = 0, top = 0, bottom = 0;
        bool hasVertical = axes.Any(a => !a.IsHorizontal && a.Visible), hasHorizontal = axes.Any(a => a.IsHorizontal && a.Visible);
        float overL = 0, overR = 0, overT = 0, overB = 0;
        if (layouts is not null)
        {
            foreach (var (pos, l) in layouts)
            {
                switch (pos)
                {
                    case AxisPosition.Left: left = l.Thickness; break;
                    case AxisPosition.Right: right = l.Thickness; break;
                    case AxisPosition.Top: top = l.Thickness; break;
                    default: bottom = l.Thickness; break;
                }
                if (l.Axis.IsHorizontal) { overL = Math.Max(overL, l.Overhang.Before); overR = Math.Max(overR, l.Overhang.After); }
                else { overT = Math.Max(overT, l.Overhang.Before); overB = Math.Max(overB, l.Overhang.After); }
            }
        }
        // Half a label of breathing room where vertical tick labels reach past the plot, and room for end labels of
        // horizontal axes that would otherwise be pushed off their ticks.
        if (hasVertical) { top = Math.Max(top, Math.Max(overT, 10)); bottom = Math.Max(bottom, Math.Max(overB, 10)); }
        if (hasHorizontal) { left = Math.Max(left, Math.Min(overL, 40)); right = Math.Max(right, Math.Min(overR, 40)); }
        if (hasHorizontal && right < 8) right = 8;
        if (hasVertical && left < 4) left = 4;
        left = Math.Max(left, (float)padding.Left);
        right = Math.Max(right, (float)padding.Right);
        top = Math.Max(top, (float)padding.Top);
        bottom = Math.Max(bottom, (float)padding.Bottom);
        return new RectF(area.Left + left, area.Top + top, Math.Max(10, area.Width - left - right), Math.Max(10, area.Height - top - bottom));
    }

    private void StartAnimations(List<ChartAxis> axes, double ms)
    {
        _timer?.Stop();
        _timer = null;
        _animations.Clear();
        if (ms > 0)
        {
            foreach (var a in axes)
                if (_previous.TryGetValue(a.Position, out var prev) && prev.Scale.Kind == a.Scale.Kind)
                    _animations[a.Position] = new AxisAnimation(prev.Layout, prev.Scale);
        }
        foreach (var a in axes) _previous[a.Position] = (a.Layout!, a.Scale.Copy());
        if (_animations.Count == 0) return;
        _timer = D3.Timer(elapsed =>
        {
            double e = Math.Min(1, elapsed / ms);
            foreach (var an in _animations.Values) an.Progress = D3.EaseCubicInOut(e);
            if (e >= 1)
            {
                _timer?.Stop();
                _timer = null;
                _animations.Clear();
            }
            _redraw();
        });
    }

    /// <summary>Stops axis transitions (their final state shows).</summary>
    public void StopAnimations()
    {
        _timer?.Stop();
        _timer = null;
        _animations.Clear();
    }

    // ---------------------------------------------------------------- painting

    /// <summary>Paints plot bands and gridlines (under the marks).</summary>
    public void PaintBackground(ICanvas canvas, AxisStyle style)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        ArgumentNullException.ThrowIfNull(style);
        PlotLabels.Clear();
        AxisPainter.LabelSink = PlotLabels;
        foreach (var a in All)
        {
            if (a.Layout is not { } l) continue;
            AxisPainter.PaintPlotBands(canvas, l, style);
            if (ShowGridLines && a.GridLinesOn) AxisPainter.PaintGrid(canvas, l, style, _animations.GetValueOrDefault(a.Position));
        }
        AxisPainter.LabelSink = null;
    }

    /// <summary>The plot line and band label boxes of the last paint.</summary>
    internal List<RectF> PlotLabels { get; } = [];

    /// <summary>Paints plot lines, the axes, radial axes and the colour legend (over the marks).</summary>
    public void PaintForeground(ICanvas canvas, AxisStyle style)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        ArgumentNullException.ThrowIfNull(style);
        AxisPainter.LabelSink = PlotLabels;
        foreach (var a in All)
            if (a.Layout is { } l) AxisPainter.PaintPlotLines(canvas, l, style);
        AxisPainter.LabelSink = null;
        foreach (var a in All)
            if (a.Layout is { } l) AxisPainter.PaintAxis(canvas, l, style, _animations.GetValueOrDefault(a.Position));
        var labels = new List<RectF>();
        foreach (var r in Radial) r.Paint(canvas, style, labels);
        ColorLegend?.Paint(canvas, style);
    }

    /// <summary>Paints the axis range highlights (<see cref="ChartAxis.Range"/>: a strip on the axis and a badge at
    /// each end), skipping badges that would overlap <paramref name="occupied"/>; returns the badge rectangles.</summary>
    public List<RectF> PaintRanges(ICanvas canvas, AxisStyle style, ITextMeasurer measurer, IReadOnlyList<RectF> occupied)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        ArgumentNullException.ThrowIfNull(style);
        ArgumentNullException.ThrowIfNull(occupied);
        var drawn = new List<RectF>();
        foreach (var a in All)
        {
            if (a.Range is not { } range || a.Layout is not { } l) continue;
            double p0 = a.PositionOf(range.From), p1 = a.PositionOf(range.To);
            if (!double.IsFinite(p0) || !double.IsFinite(p1)) continue;
            if (p0 > p1) (p0, p1) = (p1, p0);
            canvas.SaveState();
            canvas.StrokeColor = style.BadgeBackground.WithAlpha(0.55f);
            canvas.StrokeSize = 3;
            if (a.IsHorizontal) canvas.DrawLine((float)p0, l.Line + (a.Position == AxisPosition.Bottom ? 1.5f : -1.5f), (float)p1, l.Line + (a.Position == AxisPosition.Bottom ? 1.5f : -1.5f));
            else canvas.DrawLine(l.Line + (a.Position == AxisPosition.Right ? 1.5f : -1.5f), (float)p0, l.Line + (a.Position == AxisPosition.Right ? 1.5f : -1.5f), (float)p1);
            canvas.RestoreState();
            const float gap = 6;
            object? v0 = a.ValueAt(p0), v1 = a.ValueAt(p1);
            string t0 = a.FormatValue(v0), t1 = a.FormatValue(v1);
            var r0 = AxisPainter.AxisBadgeRect(l, style, measurer, p0, t0, _view);
            var r1 = AxisPainter.AxisBadgeRect(l, style, measurer, p1, t1, _view);
            if (Inflate(r0, gap / 2).IntersectsWith(Inflate(r1, gap / 2)))
            {
                // Too tight for the full format: the short one ("Feb 10"), then pushed apart around the middle of the
                // range with a gap (start badge before, end badge after).
                (t0, t1) = (a.FormatShort(v0), a.FormatShort(v1));
                r0 = AxisPainter.AxisBadgeRect(l, style, measurer, p0, t0, _view);
                r1 = AxisPainter.AxisBadgeRect(l, style, measurer, p1, t1, _view);
            }
            if (Inflate(r0, gap / 2).IntersectsWith(Inflate(r1, gap / 2)))
            {
                float mid = (float)(p0 + p1) / 2;
                if (a.IsHorizontal)
                {
                    r0 = new RectF(mid - gap / 2 - r0.Width, r0.Y, r0.Width, r0.Height);
                    r1 = new RectF(mid + gap / 2, r1.Y, r1.Width, r1.Height);
                    var shift = Math.Max(0, _view.Left - r0.Left) - Math.Max(0, r1.Right - _view.Right);
                    r0 = r0.Offset(shift, 0);
                    r1 = r1.Offset(shift, 0);
                }
                else
                {
                    r1 = new RectF(r1.X, mid - gap / 2 - r1.Height, r1.Width, r1.Height);
                    r0 = new RectF(r0.X, mid + gap / 2, r0.Width, r0.Height);
                }
            }
            foreach (var (r, t) in new[] { (r0, t0), (r1, t1) })
            {
                if (!TooltipLayout.Clear(r, occupied) || !TooltipLayout.Clear(r, drawn)) continue;
                AxisPainter.HideCoveredLabels(canvas, l, style, r);
                AxisPainter.DrawBadge(canvas, style, r, t);
                drawn.Add(r);
            }
        }
        return drawn;
    }

    private static RectF Inflate(RectF r, float d) => new(r.X - d, r.Y - d, r.Width + 2 * d, r.Height + 2 * d);

    // ---------------------------------------------------------------- hover

    /// <summary>Every series point resolved against the axes.</summary>
    public IReadOnlyList<SeriesPoint> Points()
    {
        var list = new List<SeriesPoint>();
        foreach (var s in Series)
        {
            var index = s.IndexAxis ?? DefaultIndexAxis;
            var value = s.ValueAxis ?? DefaultValueAxis;
            if (index is null || value is null) continue;
            var visible = new RectF(Plot.X - 1, Plot.Y - 1, Plot.Width + 2, Plot.Height + 2);
            for (int i = 0; i < s.Count; i++)
                if (Resolve(s, i, index, value) is { } p && (p.Bar is not null || Plot.Width <= 0 || visible.Contains(p.Pixel))) list.Add(p);
        }
        return list;
    }

    private SeriesPoint? Resolve(ChartSeries s, int i, ChartAxis index, ChartAxis value)
    {
        var x = s.Xs[i];
        double ip, slot = 0;
        if (s.Dodge is { } dodge && index.Scale.IsOrdinal && dodge.Count > 0)
        {
            double start = index.Scale.BandStart(x), bw = index.Scale.Bandwidth;
            var sub = D3.ScaleBand<int>().Domain(Enumerable.Range(0, dodge.Count)).Range([0, bw]).Padding(dodge.Padding);
            ip = start + (sub.Invoke(dodge.Index) ?? 0) + sub.Bandwidth() / 2;
            slot = sub.Bandwidth();
        }
        else
        {
            ip = index.PositionOf(x);
            slot = index.Scale.Bandwidth;
        }
        double vp = value.PositionOf(s.PlotYs[i]);
        if (!double.IsFinite(ip) || !double.IsFinite(vp)) return null;
        var pixel = index.IsHorizontal ? new PointF((float)ip, (float)vp) : new PointF((float)vp, (float)ip);
        RectF? bar = null;
        if (s.Kind == SeriesKind.Bar)
        {
            double bp = value.PositionOf(s.Baseline);
            if (!double.IsFinite(bp)) bp = value.IsHorizontal ? Plot.Left : Plot.Bottom;
            float w = (float)Math.Max(2, slot > 0 ? slot : 8);
            float a = (float)Math.Min(vp, bp), len = (float)Math.Abs(vp - bp);
            bar = index.IsHorizontal ? new RectF((float)ip - w / 2, a, w, len) : new RectF(a, (float)ip - w / 2, len, w);
        }
        return new SeriesPoint(s, i, pixel, bar);
    }

    private static bool SameKey(object? a, object? b)
    {
        if (Equals(a, b)) return true;
        if (a is double da && b is double db) return Math.Abs(da - db) <= 1e-9 * Math.Max(1, Math.Abs(da));
        return false;
    }

    /// <summary>Resolves the location against the series: <see cref="TooltipMode.NearestX"/> snaps to the nearest index
    /// value (shared rows); <see cref="TooltipMode.Nearest"/> picks the nearest point within
    /// <paramref name="maxDistance"/> (split). Null outside the plot or when nothing answers.</summary>
    public AxisHover? Resolve(PointF location, TooltipMode mode, double maxDistance = 48)
    {
        var plot = Plot;
        if (Series.Count == 0 || !new RectF(plot.X - 6, plot.Y - 6, plot.Width + 12, plot.Height + 12).Contains(location)) return null;
        var points = Points().Where(p => p.Series.ShowInTooltip).ToList();
        if (points.Count == 0) return null;
        var index = points[0].Series.IndexAxis ?? DefaultIndexAxis!;
        var value = points[0].Series.ValueAxis ?? DefaultValueAxis!;
        bool ih = index.IsHorizontal;
        double Ic(PointF p) => ih ? p.X : p.Y;
        double Vc(PointF p) => ih ? p.Y : p.X;

        if (mode == TooltipMode.Nearest)
        {
            SeriesPoint? best = null;
            double bestD = maxDistance;
            foreach (var p in points)
            {
                double d = p.Bar is { } b && b.Contains(location) ? 0 : Math.Sqrt(Math.Pow(p.Pixel.X - location.X, 2) + Math.Pow(p.Pixel.Y - location.Y, 2));
                if (d <= bestD) { bestD = d; best = p; }
            }
            if (best is null) return null;
            var bi = best.Series.IndexAxis ?? index;
            var bv = best.Series.ValueAxis ?? value;
            return new AxisHover
            {
                Location = location, IndexAxis = bi, ValueAxis = bv, Snapped = CrosshairSnap, Split = true, Points = [best], Focus = best,
                IndexValue = CrosshairSnap ? best.X : bi.ValueAt(Ic(location)), IndexPixel = CrosshairSnap ? Ic(best.Pixel) : Ic(location),
                Value = CrosshairSnap ? best.PlotY : bv.ValueAt(Vc(location)), ValuePixel = CrosshairSnap ? Vc(best.Pixel) : Vc(location),
            };
        }

        double c = Ic(location);
        object? key;
        if (index.Scale.IsOrdinal)
        {
            key = index.ValueAt(c);
            if (!points.Any(p => SameKey(p.X, key))) return null;
        }
        else
        {
            var nearest = points.MinBy(p => Math.Abs(Ic(p.Pixel) - c))!;
            key = nearest.X;
        }
        var rows = Series.Where(s => s.ShowInTooltip)
            .Select(s => points.FirstOrDefault(p => ReferenceEquals(p.Series, s) && SameKey(p.X, key)))
            .OfType<SeriesPoint>()
            .OrderBy(p => ih ? p.Pixel.Y : -p.Pixel.X)
            .ToList();
        if (rows.Count == 0) return null;
        var marked = rows.Where(p => p.Series.ShowMarker || p.Bar is not null).ToList();
        if (marked.Count == 0) marked = rows;
        var focus = Series.Stacked ? marked.MaxBy(p => p.PlotY)! : marked.MinBy(p => Math.Abs(Vc(p.Pixel) - Vc(location)))!;
        double keyPixel = index.Scale.IsOrdinal ? index.PositionOf(key) : Ic(rows[0].Pixel);
        return new AxisHover
        {
            Location = location, IndexAxis = index, ValueAxis = focus.Series.ValueAxis ?? value, Snapped = CrosshairSnap, Points = rows, Focus = focus,
            IndexValue = CrosshairSnap || index.Scale.IsOrdinal ? key : index.ValueAt(c),
            IndexPixel = CrosshairSnap || index.Scale.IsOrdinal ? keyPixel : c,
            Value = CrosshairSnap ? focus.PlotY : (focus.Series.ValueAxis ?? value).ValueAt(Vc(location)),
            ValuePixel = CrosshairSnap ? Vc(focus.Pixel) : Vc(location),
            TotalLabel = Series.TotalLabel, ShowPercent = Series.ShowPercent,
        };
    }

    /// <summary>A hover from the axes alone (no series): the crosshair at the location, snapped to the band or point
    /// under it on ordinal axes. For charts whose marks are not series (swatches, heatmaps).</summary>
    public AxisHover? HoverAt(PointF location, ChartAxis? index = null, ChartAxis? value = null)
    {
        index ??= DefaultIndexAxis;
        value ??= DefaultValueAxis;
        if (index is null && value is null) return null;
        if (!new RectF(Plot.X - 2, Plot.Y - 2, Plot.Width + 4, Plot.Height + 4).Contains(location)) return null;
        bool ih = index?.IsHorizontal ?? !(value?.IsHorizontal ?? false);
        double ic = ih ? location.X : location.Y, vc = ih ? location.Y : location.X;
        object? iv = index?.ValueAt(ic), vv = value?.ValueAt(vc);
        double ip = index is not null && index.Scale.IsOrdinal ? index.PositionOf(iv) : ic;
        double vp = value is not null && value.Scale.IsOrdinal ? value.PositionOf(vv) : vc;
        return new AxisHover { Location = location, IndexAxis = index, ValueAxis = value, IndexValue = iv, IndexPixel = ip, Value = vv, ValuePixel = vp };
    }

    /// <summary>The tooltip hit for a hover (markers on the rows, the hovered bars to avoid).</summary>
    internal static TooltipHit HitFor(AxisHover hover, TooltipContent content, TooltipPlacement placement)
    {
        var markers = new List<TooltipMarker>();
        var avoid = new List<RectF>();
        foreach (var p in hover.Points)
        {
            if (p.Bar is { } bar) avoid.Add(bar);
            else if (p.Series.ShowMarker)
            {
                float r = p.Series.Kind == SeriesKind.Point ? 5 : 4;
                markers.Add(new TooltipMarker(p.Pixel, p.Series.Color, r));
                avoid.Add(new RectF(p.Pixel.X - r - 2, p.Pixel.Y - r - 2, 2 * r + 4, 2 * r + 4));
            }
        }
        var focus = hover.Focus?.Pixel ?? hover.Location;
        return new TooltipHit(content)
        {
            Key = hover.Snapped ? (hover.IndexValue, hover.Focus?.Series, hover.Focus?.Index) : hover.Location,
            Anchor = placement == TooltipPlacement.FollowPointer ? null : focus,
            Markers = markers,
            Hover = hover,
            Avoid = avoid,
            SnappedX = !hover.Split,
            FollowPointer = true,
        };
    }

    HoverDecoration ITooltipDecorator.Decorate(ICanvas canvas, TooltipHit hit, TooltipCrosshair crosshair, RectF view)
    {
        var avoid = new List<RectF>();
        var style = StyleProvider?.Invoke() ?? new AxisStyle();
        var measurer = CanvasText.MeasurerFor(canvas);
        bool drew = false;
        RectF? container = null;
        canvas.SaveState();
        if (hit.Hover is { } h && Plot.Width > 0)
        {
            container = Plot;
            var mode = crosshair == TooltipCrosshair.Auto ? TooltipCrosshair.Both : crosshair;
            bool vertical = mode is TooltipCrosshair.Vertical or TooltipCrosshair.Both;
            bool horizontal = mode is TooltipCrosshair.Horizontal or TooltipCrosshair.Both;
            var ha = h.HorizontalAxis;
            var va = h.VerticalAxis;
            float hx = (float)h.HorizontalPixel, vy = (float)h.VerticalPixel;
            // Hovered band (category axes): a highlighted column/row instead of a line, and the label as a badge.
            foreach (var (axis, pixel, on) in new[] { (ha, (double)hx, vertical), (va, (double)vy, horizontal) })
            {
                if (!on || axis is null || axis.Scale.Kind != AxisScaleKind.Band || !double.IsFinite(pixel)) continue;
                float bw = (float)Math.Max(axis.Scale.Bandwidth, 2), step = (float)Math.Max(axis.Scale.Step, bw);
                float pad = (step - bw) / 2;
                canvas.FillColor = style.BandHighlight;
                if (axis.IsHorizontal) canvas.FillRectangle((float)pixel - bw / 2 - pad, Plot.Top, bw + 2 * pad, Plot.Height);
                else canvas.FillRectangle(Plot.Left, (float)pixel - bw / 2 - pad, Plot.Width, bw + 2 * pad);
            }
            canvas.StrokeColor = style.Crosshair;
            canvas.StrokeSize = 1;
            canvas.StrokeDashPattern = [4, 3];
            PaintTrace.Mark("crosshair-begin");
            if (vertical && ha?.Scale.Kind != AxisScaleKind.Band && double.IsFinite(hx)) canvas.DrawLine(hx, Plot.Top, hx, Plot.Bottom);
            if (horizontal && va?.Scale.Kind != AxisScaleKind.Band && double.IsFinite(vy)) canvas.DrawLine(Plot.Left, vy, Plot.Right, vy);
            PaintTrace.Mark("crosshair-end");
            canvas.StrokeDashPattern = null;
            if (vertical && ha?.Layout is { } hl && ha.Visible && double.IsFinite(hx))
                avoid.Add(AxisPainter.AxisBadge(canvas, hl, style, measurer, hx, ha.FormatValue(h.HorizontalValue), view));
            if (horizontal && va?.Layout is { } vl && va.Visible && double.IsFinite(vy))
                avoid.Add(AxisPainter.AxisBadge(canvas, vl, style, measurer, vy, va.FormatValue(h.VerticalValue), view));
            drew = true;
        }
        foreach (var m in hit.Content.Marks)
        {
            switch (m.Scale)
            {
                case ChartAxis a when a.Layout is { } l:
                    double p = a.PositionOf(m.Value);
                    if (double.IsFinite(p)) avoid.Add(AxisPainter.AxisBadge(canvas, l, style, measurer, p, m.Text ?? a.FormatValue(m.Value), view));
                    break;
                case RadialAxis r:
                    avoid.Add(r.PaintMark(canvas, style, measurer, ChartScale.ToDouble(m.Value), m.To is null ? null : ChartScale.ToDouble(m.To), m.Text, m.Color));
                    break;
                case ColorScaleLegend legend:
                    avoid.Add(legend.PaintMark(canvas, style, measurer, ChartScale.ToDouble(m.Value), m.Text));
                    break;
            }
        }
        avoid.AddRange(PaintRanges(canvas, style, measurer, avoid));
        canvas.RestoreState();
        // The panel never covers the labels of a radial scale (the gauge's numbers, a chord group's amounts).
        foreach (var r in Radial) avoid.AddRange(r.LabelBoxes);
        // Other marks and the chart's text: the panel prefers not to cover them (neighbouring bars, points, slices,
        // data labels, a centre total), nor the inside of a radial scale.
        var soft = new List<RectF>();
        if (hit.Hover is not null && Series.Count > 0)
            soft.AddRange(Points().Select(p => p.Bar ?? new RectF(p.Pixel.X - 3, p.Pixel.Y - 3, 6, 6)));
        foreach (var r in Radial)
        {
            float rr = Math.Abs(r.Radius) + Math.Max(r.TickSize, 0);
            soft.Add(new RectF(r.Center.X - rr, r.Center.Y - rr, 2 * rr, 2 * rr));
        }
        var text = new List<RectF>();
        // Plot line and band labels ("Today", "Forecast") are part of the axes: never covered.
        avoid.AddRange(PlotLabels);
        if (Obstacles?.Invoke(hit) is { } more)
        {
            soft.AddRange(more.Marks);
            text.AddRange(more.Text);
        }
        return new HoverDecoration(avoid, container, drew, soft, text);
    }
}

/// <summary>Moves the hosts' <c>XAxisTitle</c>/<c>YAxisTitle</c> onto declared axes (so they are drawn by the axis,
/// beside its labels, instead of at the chart edge).</summary>
internal static class ChartAxisTitles
{
    public static void Move(ChartLabels labels, ChartAxes axes)
    {
        if (axes.X is { } x && !string.IsNullOrEmpty(labels.XAxisTitle))
        {
            x.Title ??= labels.XAxisTitle;
            labels.XAxisTitle = null;
        }
        if (axes.Y is { } y && !string.IsNullOrEmpty(labels.YAxisTitle))
        {
            y.Title ??= labels.YAxisTitle;
            labels.YAxisTitle = null;
        }
    }
}
