using Microsoft.Maui.Graphics;

namespace D3Net.Maui;

/// <summary>
/// A colour legend for choropleths, heatmaps and swatches: a continuous ramp (sequential/diverging interpolator) or
/// stepped swatches (quantize/threshold), with an axis whose ticks and labels come from a linear scale over the
/// colour scale's domain (or the thresholds), a title with unit, and a hover marker (a caret and a value badge on
/// the ramp, see <see cref="TooltipContent.MarkOn"/>). Set it on a host's <c>Axes.ColorLegend</c>; the host reserves
/// its space and draws it.
/// </summary>
public sealed class ColorScaleLegend
{
    private readonly Func<double, string>? _ramp;
    private RectF _ramp_box;
    private AxisLayout? _layout;
    private ChartAxis _axis;

    private ColorScaleLegend(double min, double max, Func<double, string>? ramp, IReadOnlyList<double>? thresholds, IReadOnlyList<string>? colors)
    {
        Min = min;
        Max = max;
        _ramp = ramp;
        Thresholds = thresholds ?? [];
        Colors = colors ?? [];
        _axis = ChartAxis.Bottom(D3.ScaleLinear().Domain([min, max]));
    }

    /// <summary>A continuous ramp: <paramref name="color"/> maps a domain value to a CSS colour.</summary>
    public static ColorScaleLegend Continuous(Func<double, string> color, double min, double max) =>
        new(min, max, color ?? throw new ArgumentNullException(nameof(color)), null, null);

    /// <summary>A continuous ramp from a d3 sequential scale (domain and interpolator).</summary>
    public static ColorScaleLegend From(ScaleSequential<string> scale)
    {
        ArgumentNullException.ThrowIfNull(scale);
        var d = scale.Domain();
        return Continuous(v => scale.Invoke(v), d[0], d[1]);
    }

    /// <summary>Stepped swatches from a d3 quantize scale (thresholds as ticks).</summary>
    public static ColorScaleLegend From(ScaleQuantize<string> scale)
    {
        ArgumentNullException.ThrowIfNull(scale);
        var d = scale.Domain();
        return new ColorScaleLegend(d[0], d[1], null, scale.Thresholds(), scale.Range());
    }

    /// <summary>Stepped swatches from a d3 threshold scale over [<paramref name="min"/>, <paramref name="max"/>].</summary>
    public static ColorScaleLegend From(ScaleThreshold<double, string> scale, double min, double max)
    {
        ArgumentNullException.ThrowIfNull(scale);
        return new ColorScaleLegend(min, max, null, scale.Domain(), scale.Range());
    }

    /// <summary>Domain start.</summary>
    public double Min { get; }

    /// <summary>Domain end.</summary>
    public double Max { get; }

    /// <summary>Thresholds of stepped legends.</summary>
    public IReadOnlyList<double> Thresholds { get; }

    /// <summary>Colours of stepped legends (one more than the thresholds).</summary>
    public IReadOnlyList<string> Colors { get; }

    /// <summary>Whether the legend is stepped.</summary>
    public bool IsStepped => _ramp is null;

    /// <summary>Title (left of / above the ramp).</summary>
    public string? Title { get; set; }

    /// <summary>Unit ("Title (unit)" and appended to the hover value).</summary>
    public string? Unit { get; set; }

    /// <summary>Tick format (d3-format, through <c>scale.tickFormat</c>).</summary>
    public string? Format { get; set; }

    /// <summary>Hover value format.</summary>
    public string? ValueFormat { get; set; }

    /// <summary>Approximate number of ticks (null: from the width).</summary>
    public double? TickCount { get; set; }

    /// <summary>Minor ticks per major.</summary>
    public int MinorTicks { get; set; }

    /// <summary>Legend position (Top, Bottom or Right of the chart).</summary>
    public LegendPosition Position { get; set; } = LegendPosition.Bottom;

    /// <summary>Ramp thickness.</summary>
    public float RampThickness { get; set; } = 10;

    /// <summary>Largest ramp length.</summary>
    public float MaxLength { get; set; } = 300;

    /// <summary>The axis under the ramp (a linear scale over [Min, Max]).</summary>
    public ChartAxis Axis => _axis;

    /// <summary>The ramp rectangle from the last arrange.</summary>
    public RectF RampBox => _ramp_box;

    /// <summary>The layout of the legend axis from the last arrange.</summary>
    public AxisLayout? Layout => _layout;

    /// <summary>The colour of <paramref name="value"/>.</summary>
    public string ColorOf(double value)
    {
        if (_ramp is not null) return _ramp(value);
        int i = 0;
        while (i < Thresholds.Count && value >= Thresholds[i]) i++;
        return Colors.Count == 0 ? "var(--" + ChartTokens.Muted + ")" : Colors[Math.Min(i, Colors.Count - 1)];
    }

    /// <summary>The space the legend needs at its position (height for top/bottom, width for right).</summary>
    internal float Reserve(AxisTextMeasure measure)
    {
        float title = string.IsNullOrEmpty(TitleText) ? 0 : 11 * 1.35f;
        return Position == LegendPosition.Right ? 64 : title + RampThickness + 4 + 3 + 12 + 8;
    }

    /// <summary>"Title (unit)".</summary>
    public string? TitleText => string.IsNullOrEmpty(Unit) ? Title : string.IsNullOrEmpty(Title) ? Unit : $"{Title} ({Unit})";

    /// <summary>Lays the legend out inside <paramref name="box"/>.</summary>
    internal void Arrange(RectF box, RectF view, AxisTextMeasure measure)
    {
        float title = string.IsNullOrEmpty(TitleText) ? 0 : 11 * 1.35f;
        float length = Math.Min(MaxLength, box.Width - 16);
        float x = box.Right - length - 8;
        if (box.Width < 260) x = box.Left + (box.Width - length) / 2;
        _ramp_box = new RectF(x, box.Top + title + 2, Math.Max(10, length), RampThickness);
        var scale = D3.ScaleLinear().Domain([Min, Max]).Range([_ramp_box.Left, _ramp_box.Right]);
        _axis = ChartAxis.Bottom(scale);
        _axis.Format = Format;
        _axis.ValueFormat = ValueFormat;
        _axis.Unit = Unit;
        _axis.TickSize = 4;
        _axis.MinorTicks = MinorTicks;
        _axis.TickCount = TickCount ?? Math.Max(2, Math.Floor(length / 48));
        if (IsStepped)
        {
            var values = new List<object?> { Min };
            values.AddRange(Thresholds.Select(t => (object?)t));
            values.Add(Max);
            _axis.TickValues = values;
        }
        _axis.ShowDomainLine = false;
        _layout = AxisLayout.Compute(_axis, _ramp_box, view, measure);
    }

    /// <summary>Draws the ramp, ticks, labels and title.</summary>
    internal void Paint(ICanvas canvas, AxisStyle style)
    {
        if (_layout is null) return;
        canvas.SaveState();
        var r = _ramp_box;
        if (_ramp is not null)
        {
            int steps = Math.Max(2, (int)(r.Width / 2));
            float w = r.Width / steps;
            for (int i = 0; i < steps; i++)
            {
                double v = Min + (Max - Min) * (i + 0.5) / steps;
                canvas.FillColor = style.ResolveColor(_ramp(v)) ?? style.Line;
                canvas.FillRectangle(r.Left + i * w, r.Top, w + 0.6f, r.Height);
            }
        }
        else
        {
            var bounds = new List<double> { Min };
            bounds.AddRange(Thresholds);
            bounds.Add(Max);
            var s = _axis.Scale;
            for (int i = 0; i + 1 < bounds.Count; i++)
            {
                float x0 = (float)s.Position(bounds[i]), x1 = (float)s.Position(bounds[i + 1]);
                canvas.FillColor = style.ResolveColor(Colors.Count > i ? Colors[i] : null) ?? style.Line;
                canvas.FillRectangle(x0, r.Top, x1 - x0 + 0.5f, r.Height);
            }
        }
        canvas.StrokeColor = style.Line;
        canvas.StrokeSize = 0.5f;
        canvas.DrawRectangle(r);
        AxisPainter.PaintAxis(canvas, _layout, style, null);
        if (!string.IsNullOrEmpty(TitleText))
        {
            CanvasText.Draw(canvas, TitleText, r.Left, r.Top - 5, HorizontalAlignment.Left, style.MediumFont, 11, style.Title);
        }
        canvas.RestoreState();
    }

    /// <summary>Marks <paramref name="value"/> on the ramp: a caret above it and a badge with the value; returns the
    /// badge rectangle.</summary>
    internal RectF PaintMark(ICanvas canvas, AxisStyle style, ITextMeasurer measurer, double value, string? text)
    {
        var r = _ramp_box;
        float x = (float)Math.Clamp(_axis.Scale.Position(Math.Clamp(value, Math.Min(Min, Max), Math.Max(Min, Max))), r.Left, r.Right);
        canvas.SaveState();
        canvas.StrokeColor = style.BadgeBackground;
        canvas.StrokeSize = 2;
        canvas.DrawLine(x, r.Top - 1, x, r.Bottom + 1);
        canvas.StrokeColor = style.Background;
        canvas.StrokeSize = 1;
        canvas.DrawLine(x - 1.5f, r.Top, x - 1.5f, r.Bottom);
        canvas.DrawLine(x + 1.5f, r.Top, x + 1.5f, r.Bottom);
        // The badge sits over the tick labels, under the ramp (like an axis crosshair badge).
        var rect = AxisPainter.Badge(canvas, style, measurer, text ?? _axis.FormatValue(value),
            new PointF(x, r.Bottom + 3), AxisBadgeAlign.Below, new RectF(r.Left - 30, r.Top, r.Width + 60, 60));
        canvas.RestoreState();
        return rect;
    }
}
