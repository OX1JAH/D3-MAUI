using System.Globalization;
using Microsoft.Maui.Graphics;

namespace D3Net.Maui;

/// <summary>A coloured range drawn along a <see cref="RadialAxis"/> (e.g. risk bands of a gauge).</summary>
/// <param name="From">Start value.</param>
/// <param name="To">End value.</param>
/// <param name="Color">CSS colour (<c>var()</c> allowed).</param>
/// <param name="Label">Optional name (tooltips).</param>
public sealed record RadialBand(double From, double To, string Color, string? Label = null);

/// <summary>
/// A polar axis for gauges and radial charts: a linear scale mapped onto an angle range around a centre (d3
/// convention: radians, 0 at 12 o'clock, clockwise). Major ticks, minor ticks and labels come from the scale
/// (<c>scale.ticks</c>, <c>scale.tickFormat</c>, or a <see cref="TickStep"/>); optional coloured bands; hover marks
/// (a caret and a value badge at a value, or a highlighted range). Add it to the host's <c>Axes.Radial</c> while
/// rendering (the hosts clear the list before each render) and set <see cref="Center"/> / <see cref="Radius"/> to the
/// chart's geometry.
/// </summary>
public sealed class RadialAxis
{
    /// <summary>Creates a radial axis over <paramref name="scale"/>'s domain (its range is set to the angles).</summary>
    public RadialAxis(ScaleLinear<double, double> scale) => Scale = scale ?? throw new ArgumentNullException(nameof(scale));

    /// <summary>The value scale (domain = values; the range is the angle range, set by the axis).</summary>
    public ScaleLinear<double, double> Scale { get; }

    /// <summary>Angle of the domain start (radians, 0 = 12 o'clock, clockwise).</summary>
    public double StartAngle { get; set; } = -0.75 * Math.PI;

    /// <summary>Angle of the domain end.</summary>
    public double EndAngle { get; set; } = 0.75 * Math.PI;

    /// <summary>The centre (view coordinates).</summary>
    public PointF Center { get; set; }

    /// <summary>The radius the ticks start from.</summary>
    public float Radius { get; set; } = 100;

    /// <summary>Major tick length; positive points outwards, negative inwards.</summary>
    public float TickSize { get; set; } = 8;

    /// <summary>Minor tick length (same sign convention).</summary>
    public float MinorTickSize { get; set; } = 4;

    /// <summary>Distance from the end of a major tick to the label centre.</summary>
    public float LabelOffset { get; set; } = 10;

    /// <summary>Approximate number of major ticks (null: about one per 55 px of arc).</summary>
    public double? TickCount { get; set; }

    /// <summary>Exact major tick step in values.</summary>
    public double? TickStep { get; set; }

    /// <summary>Minor ticks per major interval.</summary>
    public int MinorTicks { get; set; }

    /// <summary>Tick label format (d3-format; passed to <c>scale.tickFormat</c>).</summary>
    public string? Format { get; set; }

    /// <summary>Custom tick label formatter.</summary>
    public Func<double, string>? Formatter { get; set; }

    /// <summary>Format of exact values (hover badges; null: the tick format, one step finer).</summary>
    public string? ValueFormat { get; set; }

    /// <summary>Unit appended to hover values.</summary>
    public string? Unit { get; set; }

    /// <summary>Title (drawn below the centre in the arc's opening, or at the bottom of full circles).</summary>
    public string? Title { get; set; }

    /// <summary>Whether tick labels are drawn.</summary>
    public bool ShowLabels { get; set; } = true;

    /// <summary>Whether a line is drawn along <see cref="Radius"/>.</summary>
    public bool ShowLine { get; set; }

    /// <summary>Tick label font size.</summary>
    public float LabelFontSize { get; set; } = 10;

    /// <summary>Coloured ranges.</summary>
    public IList<RadialBand> Bands { get; } = [];

    /// <summary>Radius offset of the bands from <see cref="Radius"/>.</summary>
    public float BandOffset { get; set; } = 2;

    /// <summary>Band thickness.</summary>
    public float BandThickness { get; set; } = 4;

    /// <summary>Whether the arc is a full circle (the end tick, equal to the start, is skipped).</summary>
    public bool IsFullCircle => Math.Abs(Math.Abs(EndAngle - StartAngle) - 2 * Math.PI) < 1e-6;

    /// <summary>The angle of <paramref name="value"/>.</summary>
    public double AngleOf(double value)
    {
        Sync();
        return Scale.Invoke(value);
    }

    /// <summary>The point at <paramref name="angle"/> and <paramref name="radius"/>.</summary>
    public PointF PointAt(double angle, double radius) =>
        new((float)(Center.X + Math.Sin(angle) * radius), (float)(Center.Y - Math.Cos(angle) * radius));

    /// <summary>The value under <paramref name="point"/> (by angle), or null outside the angle range.</summary>
    public double? ValueAt(PointF point)
    {
        Sync();
        double a = Math.Atan2(point.X - Center.X, -(point.Y - Center.Y));
        double lo = Math.Min(StartAngle, EndAngle), hi = Math.Max(StartAngle, EndAngle);
        while (a < lo) a += 2 * Math.PI;
        while (a > hi + 1e-9 && a - 2 * Math.PI >= lo - 1e-9) a -= 2 * Math.PI;
        if (a < lo - 1e-9 || a > hi + 1e-9) return null;
        return Scale.Invert(a);
    }

    /// <summary>Major tick values.</summary>
    public IReadOnlyList<double> Ticks()
    {
        Sync();
        var d = Scale.Domain();
        double min = Math.Min(d[0], d[^1]), max = Math.Max(d[0], d[^1]);
        IEnumerable<double> values;
        if (TickStep is { } step && step > 0)
        {
            var list = new List<double>();
            for (double k = Math.Ceiling(min / step - 1e-9); k * step <= max + step * 1e-9; k++) list.Add(Math.Round(k * step, 12));
            values = list;
        }
        else values = Scale.Ticks(Count());
        if (IsFullCircle) values = values.Where(v => Math.Abs(v - d[^1]) > 1e-9 * Math.Max(1, Math.Abs(v)));
        return [.. values];
    }

    /// <summary>Minor tick values (equal subdivisions of the major step).</summary>
    public IReadOnlyList<double> MinorTickValues()
    {
        var majors = Ticks();
        if (MinorTicks <= 0 || majors.Count < 2) return [];
        var d = Scale.Domain();
        double min = Math.Min(d[0], d[^1]), max = Math.Max(d[0], d[^1]);
        double step = (majors[1] - majors[0]) / (MinorTicks + 1);
        var list = new List<double>();
        double start = majors[0] - Math.Floor((majors[0] - min) / step + 1e-9) * step;
        for (double v = start; v <= max + step * 1e-9; v += step)
        {
            double r = Math.Round(v, 12);
            if (!majors.Any(m => Math.Abs(m - r) <= step * 1e-6) && !(IsFullCircle && Math.Abs(r - d[^1]) < step * 1e-6)) list.Add(r);
        }
        return list;
    }

    private double Count() => TickCount ?? Math.Max(2, Math.Abs(EndAngle - StartAngle) * Radius / 55);

    /// <summary>A tick label.</summary>
    public string FormatTick(double v) => Formatter?.Invoke(v) ?? Scale.TickFormat(Count(), Format).Invoke(v);

    /// <summary>An exact value with the unit (hover badges).</summary>
    public string FormatValue(double v)
    {
        string text = ValueFormat is not null ? D3.Format(ValueFormat).Invoke(v)
            : Formatter is not null ? Formatter(v)
            : Scale.TickFormat(Count() * 10, Format).Invoke(v);
        if (string.IsNullOrEmpty(Unit) || text.Contains(Unit, StringComparison.Ordinal)) return text;
        return Unit == "%" ? text + Unit : text + " " + Unit;
    }

    private void Sync()
    {
        var r = Scale.Range();
        if (r.Length != 2 || r[0] != StartAngle || r[1] != EndAngle) Scale.Range([StartAngle, EndAngle]);
    }

    // ---- painting ----

    /// <summary>The tick label boxes of the last paint (a hover panel keeps off them).</summary>
    internal List<RectF> LabelBoxes { get; } = [];

    /// <summary>Draws bands, the line, ticks, labels and the title.</summary>
    public void Paint(ICanvas canvas, AxisStyle style) => Paint(canvas, style, null);

    /// <summary>Paints, skipping tick labels that would overlap <paramref name="occupied"/> (labels of radial axes
    /// painted before, e.g. neighbouring chord groups); drawn labels are added to it.</summary>
    public void Paint(ICanvas canvas, AxisStyle style, IList<RectF>? occupied)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        ArgumentNullException.ThrowIfNull(style);
        Sync();
        LabelBoxes.Clear();
        canvas.SaveState();
        foreach (var b in Bands)
        {
            var c = style.ResolveColor(b.Color) ?? style.Line;
            canvas.StrokeColor = c;
            canvas.StrokeSize = BandThickness;
            canvas.StrokeLineCap = LineCap.Butt;
            float rb = Radius + (TickSize >= 0 ? -1 : 1) * 0 + BandOffset + BandThickness / 2;
            DrawArc(canvas, AngleOf(b.From), AngleOf(b.To), rb);
        }
        if (ShowLine)
        {
            canvas.StrokeColor = style.Line;
            canvas.StrokeSize = 1;
            DrawArc(canvas, StartAngle, EndAngle, Radius);
        }
        canvas.StrokeLineCap = LineCap.Butt;
        // Minor ticks in the label colour, lighter than the majors but legible on light and dark backgrounds.
        canvas.StrokeColor = style.Label.WithAlpha(style.Label.Alpha * 0.6f);
        canvas.StrokeSize = 1.2f;
        foreach (var v in MinorTickValues())
        {
            double a = AngleOf(v);
            var p0 = PointAt(a, Radius);
            var p1 = PointAt(a, Radius + MinorTickSize);
            canvas.DrawLine(p0, p1);
        }
        canvas.StrokeColor = style.Label;
        canvas.StrokeSize = 1.4f;
        foreach (var v in Ticks())
        {
            double a = AngleOf(v);
            canvas.DrawLine(PointAt(a, Radius), PointAt(a, Radius + TickSize));
            if (!ShowLabels) continue;
            var lp = PointAt(a, Radius + TickSize + Math.Sign(TickSize == 0 ? 1 : TickSize) * LabelOffset);
            string label = FormatTick(v);
            if (label.Length == 0) continue;
            var size = CanvasText.MeasurerFor(canvas).Measure(label, style.Font, LabelFontSize);
            var box = new RectF(lp.X - size.Width / 2 - 1, lp.Y - LabelFontSize * 0.6f, size.Width + 2, LabelFontSize * 1.2f);
            if (occupied is not null)
            {
                if (occupied.Any(o => o.IntersectsWith(box))) continue;
                occupied.Add(box);
            }
            LabelBoxes.Add(box);
            PaintTrace.Mark("tick");
            CanvasText.Draw(canvas, label, lp.X, lp.Y + LabelFontSize * 0.36f, HorizontalAlignment.Center, style.Font, LabelFontSize, style.Label);
        }
        if (!string.IsNullOrEmpty(Title))
        {
            float ty = IsFullCircle ? Center.Y + Math.Abs(Radius) + Math.Abs(TickSize) + LabelOffset + LabelFontSize * 2 : Center.Y + Math.Abs(Radius) * 0.78f;
            CanvasText.Draw(canvas, Title, Center.X, ty, HorizontalAlignment.Center, style.MediumFont, LabelFontSize + 1, style.Title);
        }
        canvas.RestoreState();
    }

    /// <summary>Marks <paramref name="value"/> (a caret outside the bands and a value badge) or the range
    /// <paramref name="value"/>…<paramref name="to"/> (a highlighted arc and a badge at its middle); returns the
    /// badge rectangle.</summary>
    public RectF PaintMark(ICanvas canvas, AxisStyle style, ITextMeasurer measurer, double value, double? to = null, string? text = null, string? color = null)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        ArgumentNullException.ThrowIfNull(style);
        ArgumentNullException.ThrowIfNull(measurer);
        Sync();
        canvas.SaveState();
        var c = style.ResolveColor(color) ?? style.BadgeBackground;
        double at;
        float outer = Radius + Math.Max(TickSize, 0) + (Bands.Count > 0 ? BandOffset + BandThickness : 0);
        if (to is { } end)
        {
            double a0 = AngleOf(value), a1 = AngleOf(end);
            // On the tick band (between the axis line and the tick ends), so it never runs through the labels.
            float tick = Math.Max(TickSize, 0);
            canvas.StrokeColor = c.WithAlpha(c.Alpha * 0.6f);
            canvas.StrokeSize = Math.Max(3, tick);
            canvas.StrokeLineCap = LineCap.Butt;
            DrawArc(canvas, a0, a1, Bands.Count > 0 ? outer + 3 : Radius + tick / 2);
            at = (a0 + a1) / 2;
            text ??= FormatValue(end - value);
        }
        else
        {
            at = AngleOf(value);
            // Caret pointing at the scale, just outside it.
            // Short enough to stay clear of the tick labels beyond.
            float caret = ShowLabels && TickSize >= 0 ? Math.Clamp(LabelOffset - LabelFontSize * 0.7f - 1, 4, 9) : 9;
            double spread = 0.06 * caret / 9;
            var tip = PointAt(at, outer + 1);
            var b1 = PointAt(at - spread, outer + 1 + caret);
            var b2 = PointAt(at + spread, outer + 1 + caret);
            var path = new PathF();
            path.MoveTo(tip);
            path.LineTo(b1);
            path.LineTo(b2);
            path.Close();
            canvas.FillColor = style.BadgeBackground;
            canvas.FillPath(path);
            text ??= FormatValue(value);
        }
        if (text.Length == 0)
        {
            // Highlight only (the caller shows the value elsewhere, e.g. in a data label).
            canvas.RestoreState();
            return RectF.Zero;
        }
        // Beyond the tick labels, so the badge never hides one.
        float labels = ShowLabels ? Math.Sign(TickSize == 0 ? 1 : TickSize) * LabelOffset + LabelFontSize * 0.8f : 0;
        var bs = AxisPainter.BadgeSize(style, measurer, text);
        float badgeHalf = (float)(Math.Abs(Math.Sin(at)) * bs.Width / 2 + Math.Abs(Math.Cos(at)) * bs.Height / 2);
        var anchor = PointAt(at, outer + Math.Max(to is null ? 22 : 16, labels + badgeHalf + 4));
        var rect = AxisPainter.Badge(canvas, style, measurer, text, anchor, AxisBadgeAlign.Center);
        canvas.RestoreState();
        return rect;
    }

    private void DrawArc(ICanvas canvas, double a0, double a1, float r)
    {
        // Approximate with a polyline (exact enough at these sizes, and identical on every canvas).
        int n = Math.Max(2, (int)Math.Ceiling(Math.Abs(a1 - a0) * Math.Max(r, 1) / 4));
        var path = new PathF();
        for (int i = 0; i <= n; i++)
        {
            var p = PointAt(a0 + (a1 - a0) * i / n, r);
            if (i == 0) path.MoveTo(p);
            else path.LineTo(p);
        }
        canvas.DrawPath(path);
    }

    /// <inheritdoc/>
    public override string ToString() => string.Create(CultureInfo.InvariantCulture, $"RadialAxis [{Scale.Domain()[0]}, {Scale.Domain()[^1]}] r={Radius}");
}
