using Microsoft.Maui.Graphics;

namespace D3Net.Maui;

/// <summary>Measures a string: (text, font size, weight) → advance width and line height.</summary>
public delegate SizeF AxisTextMeasure(string text, float fontSize, int weight);

/// <summary>One major tick of a laid-out axis.</summary>
public sealed class AxisTick
{
    internal AxisTick(object? value, double position, string label)
    {
        Value = value;
        Position = position;
        Label = label;
    }

    /// <summary>The tick value (double, DateTime or the band domain value).</summary>
    public object? Value { get; }

    /// <summary>The pixel along the axis (view coordinates).</summary>
    public double Position { get; }

    /// <summary>The tick label (first line).</summary>
    public string Label { get; }

    /// <summary>The second label line of multi-level time axes (the larger unit where it changes), or null.</summary>
    public string? Label2 { get; internal set; }

    /// <summary>Whether the label is drawn (false when thinned out to avoid overlaps).</summary>
    public bool LabelVisible { get; internal set; } = true;

    /// <summary>The label's bounding box (view coordinates; for rotated labels the rotated text's box).</summary>
    public RectF LabelBox { get; internal set; }

    /// <summary>The label's anchor point (where the text is drawn from).</summary>
    public PointF LabelAnchor { get; internal set; }

    internal SizeF Size { get; set; }
    internal SizeF Size2 { get; set; }
}

/// <summary>
/// The computed geometry of one <see cref="ChartAxis"/> for a plot rectangle: major ticks from the scale (count
/// reduced until the labels fit, then 45° rotation and/or deterministic thinning for fixed tick sets), minor ticks
/// derived from the scale, label boxes kept inside the view, and the thickness the axis needs beside the plot.
/// Pure geometry (no drawing); <see cref="AxisPainter"/> draws it.
/// </summary>
public sealed class AxisLayout
{
    /// <summary>Gap required between neighbouring labels.</summary>
    public const float LabelGap = 6;

    private AxisLayout(ChartAxis axis, RectF plot)
    {
        Axis = axis;
        Plot = plot;
    }

    /// <summary>The axis.</summary>
    public ChartAxis Axis { get; }

    /// <summary>The plot rectangle the axis was laid out against.</summary>
    public RectF Plot { get; }

    /// <summary>Major ticks in axis order.</summary>
    public IReadOnlyList<AxisTick> Ticks { get; private set; } = [];

    /// <summary>Minor tick values.</summary>
    public IReadOnlyList<object?> MinorValues { get; private set; } = [];

    /// <summary>Minor tick pixels.</summary>
    public IReadOnlyList<double> MinorPositions { get; private set; } = [];

    /// <summary>Label rotation in degrees (0, or -45 when horizontal labels had to be rotated).</summary>
    public float Rotation { get; private set; }

    /// <summary>Every n-th label is shown (1 = all).</summary>
    public int LabelStride { get; private set; } = 1;

    /// <summary>The tick count passed to the scale (after reductions).</summary>
    public double TickCount { get; private set; }

    /// <summary>The space the axis takes beside the plot (ticks, labels, title, offset).</summary>
    public float Thickness { get; private set; }

    /// <summary>How far tick labels reach past the plot ends along the axis (before/after), so the host can keep them
    /// inside the view.</summary>
    public (float Before, float After) Overhang { get; private set; }

    /// <summary>Label line height.</summary>
    public float LineHeight { get; private set; }

    /// <summary>Whether any tick has a second label line.</summary>
    public bool HasSecondLine { get; private set; }

    /// <summary>The axis area: the band beside the plot that holds ticks, labels and the title.</summary>
    public RectF Box { get; private set; }

    /// <summary>The title's centre point (view coordinates; vertical titles are drawn rotated around it).</summary>
    public PointF TitleCenter { get; private set; }

    /// <summary>The axis line position (y for horizontal axes, x for vertical ones).</summary>
    public float Line { get; private set; }

    /// <summary>Lays <paramref name="axis"/> out against <paramref name="plot"/> inside <paramref name="view"/>. The
    /// axis scale's range must already span the plot.</summary>
    public static AxisLayout Compute(ChartAxis axis, RectF plot, RectF view, AxisTextMeasure measure)
    {
        ArgumentNullException.ThrowIfNull(axis);
        ArgumentNullException.ThrowIfNull(measure);
        var layout = new AxisLayout(axis, plot);
        layout.Run(view, measure);
        return layout;
    }

    private void Run(RectF view, AxisTextMeasure measure)
    {
        var axis = Axis;
        var scale = axis.Scale;
        bool horizontal = axis.IsHorizontal;
        float fs = axis.LabelFontSize;
        LineHeight = measure("Ag", fs, 400).Height is > 0 and var lh ? Math.Max(lh, fs * 1.15f) : fs * 1.2f;
        double length = horizontal ? Plot.Width : Plot.Height;
        bool fixedSet = scale.IsOrdinal || axis.TickValues is not null || axis.TickInterval is not null || axis.TickStep is not null;
        double count = axis.TickCount ?? Math.Max(2, Math.Floor(length / (horizontal ? 80 : 45)));
        List<AxisTick> ticks = [];
        for (int attempt = 0; attempt < 8; attempt++)
        {
            ticks = Generate(count, measure);
            if (fixedSet || axis.TickCount is not null || !Overlaps(ticks, horizontal, 1)) break;
            if (count <= 2)
            {
                // Two ticks still overlap: keep the ends only.
                break;
            }
            count = Math.Max(2, Math.Floor(count * 0.65));
        }
        TickCount = count;
        axis.LastCount = count;

        // Fixed tick sets (bands, explicit values) and stubborn overlaps: rotate (horizontal), then thin.
        if (Overlaps(ticks, horizontal, 1))
        {
            // Thinning keeps labels level; rotation is used only when it shows more of them (long labels).
            int flat = 2;
            while (flat < ticks.Count && Overlaps(ticks, horizontal, flat)) flat++;
            LabelStride = flat;
            if (horizontal && axis.AllowRotation)
            {
                double spacing = MinSpacing(ticks);
                double need = LineHeight * 1.42 + 1;
                int rotated = spacing <= 0 ? 1 : Math.Max(1, (int)Math.Ceiling(need / spacing));
                if (rotated < flat)
                {
                    Rotation = -45;
                    LabelStride = rotated;
                }
            }
            for (int i = 0; i < ticks.Count; i++) ticks[i].LabelVisible = i % LabelStride == 0;
        }
        Ticks = ticks;
        Minor(ticks);
        Place(view);
    }

    private List<AxisTick> Generate(double count, AxisTextMeasure measure)
    {
        var axis = Axis;
        var scale = axis.Scale;
        IReadOnlyList<object?> values;
        if (axis.TickValues is { } explicitValues) values = explicitValues;
        else if (axis.TickStep is { } step && step > 0 && !scale.IsOrdinal && scale.Kind != AxisScaleKind.Time) values = StepTicks(step);
        else values = scale.Ticks(count, axis.TickInterval);

        Func<object?, string> format = axis.Formatter ?? scale.TickFormat(count, axis.Format);
        bool multi = scale.Kind == AxisScaleKind.Time && axis.Formatter is null && axis.Format is null && axis.MultiLevelLabels && axis.IsHorizontal;
        var ticks = new List<AxisTick>(values.Count);
        var (lo, hi) = RangeExtent();
        foreach (var v in values)
        {
            double p = scale.Position(v);
            if (!double.IsFinite(p) || p < lo - 0.5 || p > hi + 0.5) continue;
            ticks.Add(new AxisTick(v, p, multi ? "" : format(v)));
        }
        if (multi) MultiLevel(ticks);
        foreach (var t in ticks)
        {
            t.Size = measure(t.Label, axis.LabelFontSize, 400);
            if (t.Label2 is not null) t.Size2 = measure(t.Label2, axis.LabelFontSize, 600);
        }
        HasSecondLine = ticks.Any(t => t.Label2 is not null);
        return ticks;
    }

    private (double Lo, double Hi) RangeExtent()
    {
        var r = Axis.Scale.Range();
        return (Math.Min(r[0], r[^1]), Math.Max(r[0], r[^1]));
    }

    private List<object?> StepTicks(double step)
    {
        var (min, max) = Axis.Scale.NumericExtent();
        var list = new List<object?>();
        double start = Math.Ceiling(min / step - 1e-9);
        for (double k = start; k * step <= max + step * 1e-9; k++) list.Add(Math.Round(k * step, 12));
        return list;
    }

    /// <summary>Two-level time labels: the small unit on line one, the larger unit on line two where it changes
    /// (and on the first tick).</summary>
    private static void MultiLevel(List<AxisTick> ticks)
    {
        if (ticks.Count == 0) return;
        var dates = ticks.Select(t => t.Value is DateTime d ? d.ToLocalTime() : DateTime.MinValue).ToList();
        double stepDays = ticks.Count > 1 ? (dates[^1] - dates[0]).TotalDays / (ticks.Count - 1) : 30;
        string primary, secondary;
        Func<DateTime, DateTime, bool> changed;
        if (stepDays >= 300) { primary = "%Y"; secondary = ""; changed = (_, _) => false; }
        else if (stepDays >= 27) { primary = "%b"; secondary = "%Y"; changed = (a, b) => a.Year != b.Year; }
        else if (stepDays >= 0.99) { primary = "%-d"; secondary = "%b %Y"; changed = (a, b) => a.Month != b.Month || a.Year != b.Year; }
        else if (stepDays >= 1.0 / 24 / 60 * 0.99) { primary = "%H:%M"; secondary = "%a %b %-d"; changed = (a, b) => a.Date != b.Date; }
        else { primary = "%H:%M:%S"; secondary = "%b %-d"; changed = (a, b) => a.Date != b.Date; }
        var f1 = D3.TimeFormat(primary);
        var f2 = secondary.Length > 0 ? D3.TimeFormat(secondary) : null;
        var labelled = new List<AxisTick>(ticks.Count);
        for (int i = 0; i < ticks.Count; i++)
        {
            var t = ticks[i];
            var d = (DateTime)t.Value!;
            var nt = new AxisTick(t.Value, t.Position, f1.Invoke(d));
            if (f2 is not null && (i == 0 || changed(dates[i - 1], dates[i]))) nt.Label2 = f2.Invoke(d);
            labelled.Add(nt);
        }
        ticks.Clear();
        ticks.AddRange(labelled);
    }

    private static double MinSpacing(List<AxisTick> ticks)
    {
        double min = double.PositiveInfinity;
        for (int i = 1; i < ticks.Count; i++) min = Math.Min(min, Math.Abs(ticks[i].Position - ticks[i - 1].Position));
        return double.IsFinite(min) ? min : 0;
    }

    private bool Overlaps(List<AxisTick> ticks, bool horizontal, int stride)
    {
        AxisTick? prev = null;
        var ordered = ticks.Where((_, i) => i % stride == 0).OrderBy(t => t.Position);
        foreach (var t in ordered)
        {
            if (prev is not null)
            {
                double gap = t.Position - prev.Position;
                double need = horizontal
                    ? (Math.Max(prev.Size.Width, prev.Size2.Width) + Math.Max(t.Size.Width, t.Size2.Width)) / 2 + LabelGap
                    : LineHeight + 1;
                if (gap < need) return true;
            }
            prev = t;
        }
        return false;
    }

    private void Minor(List<AxisTick> majors)
    {
        var axis = Axis;
        var scale = axis.Scale;
        int n = axis.MinorTicks;
        var values = new List<object?>();
        if (n > 0 && !scale.IsOrdinal && majors.Count > 0)
        {
            var majorNums = majors.Select(t => scale.Numeric(t.Value)).ToList();
            var (min, max) = scale.NumericExtent();
            switch (scale.Kind)
            {
                case AxisScaleKind.Log:
                    for (int e = (int)Math.Floor(Math.Log10(min)); e <= (int)Math.Ceiling(Math.Log10(max)); e++)
                        for (int m = 2; m <= 9; m++)
                        {
                            double v = m * Math.Pow(10, e);
                            if (v >= min && v <= max && !majorNums.Any(x => Math.Abs(x - v) <= 1e-9 * v)) values.Add(v);
                        }
                    break;
                case AxisScaleKind.Time:
                    foreach (var v in scale.Ticks(TickCount * (n + 1)))
                        if (!majorNums.Any(x => Math.Abs(x - scale.Numeric(v)) < 1)) values.Add(v);
                    break;
                default:
                    if (majorNums.Count >= 2)
                    {
                        double step = (majorNums[1] - majorNums[0]) / (n + 1);
                        if (step > 0)
                        {
                            double start = majorNums[0] - Math.Floor((majorNums[0] - min) / step + 1e-9) * step;
                            for (double v = start; v <= max + step * 1e-9; v += step)
                            {
                                double r = Math.Round(v, 12);
                                if (!majorNums.Any(x => Math.Abs(x - r) <= step * 1e-6)) values.Add(r);
                            }
                        }
                    }
                    break;
            }
        }
        var (lo, hi) = RangeExtent();
        var kept = values.Select(v => (V: v, P: scale.Position(v))).Where(x => double.IsFinite(x.P) && x.P >= lo - 0.5 && x.P <= hi + 0.5).ToList();
        MinorValues = [.. kept.Select(x => x.V)];
        MinorPositions = [.. kept.Select(x => x.P)];
    }

    /// <summary>Positions labels and the title, keeps labels inside <paramref name="view"/> and computes the
    /// thickness.</summary>
    private void Place(RectF view)
    {
        var axis = Axis;
        float tick = Math.Max(0, axis.TickSize), pad = axis.TickPadding;
        bool horizontal = axis.IsHorizontal;
        float labelExtent = 0;
        float before = 0, after = 0;
        float cos = (float)Math.Cos(Math.PI / 4);
        switch (axis.Position)
        {
            case AxisPosition.Bottom: Line = Plot.Bottom + axis.Offset; break;
            case AxisPosition.Top: Line = Plot.Top - axis.Offset; break;
            case AxisPosition.Left: Line = Plot.Left - axis.Offset; break;
            default: Line = Plot.Right + axis.Offset; break;
        }
        int sign = axis.Position is AxisPosition.Bottom or AxisPosition.Right ? 1 : -1;
        float labelStart = Line + sign * (tick + pad);
        foreach (var t in Ticks)
        {
            if (!t.LabelVisible) continue;
            float w = Math.Max(t.Size.Width, t.Size2.Width), h = LineHeight;
            if (horizontal && Rotation != 0)
            {
                // Rotated -45° around the anchor at the tick: the text runs up-left (bottom) / down-left... anchored at its end.
                float ext = (t.Size.Width + LineHeight * 0.5f) * cos + LineHeight * cos;
                float x = (float)t.Position;
                float y = labelStart;
                t.LabelAnchor = new PointF(x, y);
                t.LabelBox = sign > 0 ? new RectF(x - ext, y, ext + LineHeight * cos * 0.5f, ext) : new RectF(x - ext, y - ext, ext + LineHeight * cos * 0.5f, ext);
                labelExtent = Math.Max(labelExtent, ext);
                before = Math.Max(before, (float)(Plot.Left - t.LabelBox.Left));
            }
            else if (horizontal)
            {
                float x = (float)t.Position;
                float lines = t.Label2 is not null ? 2 : 1;
                float top = sign > 0 ? labelStart : labelStart - LineHeight * lines;
                var box = new RectF(x - w / 2, top, w, LineHeight * lines);
                before = Math.Max(before, Plot.Left - box.Left);
                after = Math.Max(after, box.Right - Plot.Right);
                // Keep the label inside the view (end labels are justified inwards).
                float dx = 0;
                if (box.Left < view.Left + 1) dx = view.Left + 1 - box.Left;
                else if (box.Right > view.Right - 1) dx = view.Right - 1 - box.Right;
                box = new RectF(box.X + dx, box.Y, box.Width, box.Height);
                t.LabelBox = box;
                t.LabelAnchor = new PointF(box.Center.X, top);
                labelExtent = Math.Max(labelExtent, LineHeight * (HasSecondLine ? 2 : 1));
            }
            else
            {
                float y = (float)t.Position;
                float x = sign > 0 ? labelStart : labelStart - w;
                var box = new RectF(x, y - h / 2, w, h);
                before = Math.Max(before, Plot.Top - box.Top);
                after = Math.Max(after, box.Bottom - Plot.Bottom);
                float dy = 0;
                if (box.Top < view.Top + 1) dy = view.Top + 1 - box.Top;
                else if (box.Bottom > view.Bottom - 1) dy = view.Bottom - 1 - box.Bottom;
                box = new RectF(box.X, box.Y + dy, box.Width, box.Height);
                t.LabelBox = box;
                t.LabelAnchor = new PointF(sign > 0 ? box.Left : box.Right, box.Center.Y);
                labelExtent = Math.Max(labelExtent, w);
            }
        }
        // Justifying end labels can make them collide with their neighbours: hide the neighbour, not the end label.
        if (horizontal && Rotation == 0) HideCollisions();
        Overhang = (Math.Max(0, before), Math.Max(0, after));
        string? title = axis.TitleText;
        float titleBand = string.IsNullOrEmpty(title) ? 0 : axis.TitleFontSize * 1.3f + 4;
        float labels = Ticks.Any(t => t.LabelVisible) ? labelExtent + pad : 0;
        Thickness = axis.Offset + tick + labels + titleBand + (labels > 0 || titleBand > 0 ? 2 : 0);
        if (!axis.Visible) Thickness = 0;
        UpdateBox();
    }

    /// <summary>Adds <paramref name="extra"/> to the thickness (between the labels and the title).</summary>
    internal void GrowThickness(float extra)
    {
        if (extra <= 0 || !Axis.Visible) return;
        Thickness += extra;
        UpdateBox();
    }

    private void UpdateBox()
    {
        var axis = Axis;
        int sign = axis.Position is AxisPosition.Bottom or AxisPosition.Right ? 1 : -1;
        float outer = Line + sign * (Thickness - axis.Offset);
        float depth = Math.Max(0, Thickness - axis.Offset);
        Box = axis.Position switch
        {
            AxisPosition.Bottom => new RectF(Plot.Left, Line, Plot.Width, depth),
            AxisPosition.Top => new RectF(Plot.Left, outer, Plot.Width, depth),
            AxisPosition.Left => new RectF(outer, Plot.Top, depth, Plot.Height),
            _ => new RectF(Line, Plot.Top, depth, Plot.Height),
        };
        float tc = outer - sign * (axis.TitleFontSize * 0.65f + 1);
        TitleCenter = axis.IsHorizontal ? new PointF(Plot.Center.X, tc) : new PointF(tc, Plot.Center.Y);
    }

    private void HideCollisions()
    {
        var visible = Ticks.Where(t => t.LabelVisible).OrderBy(t => t.LabelBox.Left).ToList();
        if (visible.Count < 3) return;
        // Left end against its right neighbour, right end against its left neighbour.
        if (visible[0].LabelBox.Right + LabelGap > visible[1].LabelBox.Left) visible[1].LabelVisible = false;
        if (visible[^2].LabelVisible && visible[^2].LabelBox.Right + LabelGap > visible[^1].LabelBox.Left) visible[^2].LabelVisible = false;
    }
}
