using System.Globalization;

namespace D3Net.Maui;

/// <summary>Which side of the plot an axis sits on.</summary>
public enum AxisPosition
{
    /// <summary>Under the plot (the usual x axis).</summary>
    Bottom,
    /// <summary>Left of the plot (the usual y axis).</summary>
    Left,
    /// <summary>Right of the plot (a secondary y axis).</summary>
    Right,
    /// <summary>Above the plot (a secondary x axis).</summary>
    Top,
}

/// <summary>A reference line across the plot at a value of an axis (Highcharts "plotLine"), e.g. today or zero.</summary>
/// <param name="Value">The axis value.</param>
/// <param name="Label">Optional text drawn at the line's end (top for x axes, right for y axes).</param>
/// <param name="Color">CSS colour (<c>var()</c> allowed).</param>
/// <param name="Dashed">Dashed line.</param>
/// <param name="Width">Stroke width.</param>
public sealed record AxisPlotLine(object? Value, string? Label = null, string Color = "var(--ink)", bool Dashed = false, float Width = 1);

/// <summary>A shaded range of an axis across the plot (Highcharts "plotBand"), drawn under the marks.</summary>
/// <param name="From">Start value.</param>
/// <param name="To">End value.</param>
/// <param name="Color">CSS fill (<c>var()</c> allowed).</param>
/// <param name="Label">Optional label at the band's start.</param>
public sealed record AxisPlotBand(object? From, object? To, string Color, string? Label = null);

/// <summary>
/// A chart axis on top of a ported d3 scale (linear, log, pow/sqrt, symlog, time/utc, band, point). Declare axes on a
/// chart host (<c>Axes.X = ChartAxis.Bottom(x)</c>, <c>Axes.Y = ChartAxis.Left(y)</c>); the host sets the scale's
/// range to the plot, reserves the margins the tick labels and title need (measured), nices the domain, draws
/// gridlines under the marks and the axis (domain line, major and minor ticks, labels, title) beside them, and uses
/// the axis to label the crosshair (value badges) and the default tooltip. Ticks, minor ticks and gridlines always
/// come from the scale (<c>scale.ticks</c>, <c>scale.tickFormat</c>).
/// <code>
/// Axes.X = ChartAxis.Bottom(D3.ScaleTime().Domain([start, end]))
///     .WithTitle("Date");
/// Axes.Y = ChartAxis.Left(D3.ScaleLinear().Domain([0, max]))
///     .WithTitle("Balance").WithUnit("USD").WithFormat("$~s", "$,.0f").WithMinorTicks(1);
/// </code>
/// </summary>
public sealed class ChartAxis
{
    private ChartScale _base;
    private ChartScale _scale;
    private ZoomTransform? _transform;

    /// <summary>Creates an axis on <paramref name="position"/> for a wrapped scale.</summary>
    public ChartAxis(AxisPosition position, ChartScale scale)
    {
        Position = position;
        _base = scale ?? throw new ArgumentNullException(nameof(scale));
        _scale = scale;
    }

    // ---- factories (one per scale type, so any ported scale can be passed directly) ----

    /// <summary>An axis for a linear scale.</summary>
    public static ChartAxis Create(AxisPosition position, ScaleLinear<double, double> scale) => new(position, ChartScale.From(scale));
    /// <summary>An axis for a log scale.</summary>
    public static ChartAxis Create(AxisPosition position, ScaleLog<double, double> scale) => new(position, ChartScale.From(scale));
    /// <summary>An axis for a pow/sqrt scale.</summary>
    public static ChartAxis Create(AxisPosition position, ScalePow<double, double> scale) => new(position, ChartScale.From(scale));
    /// <summary>An axis for a symlog scale.</summary>
    public static ChartAxis Create(AxisPosition position, ScaleSymlog<double, double> scale) => new(position, ChartScale.From(scale));
    /// <summary>An axis for a time/utc scale.</summary>
    public static ChartAxis Create(AxisPosition position, ScaleTime<double, double> scale) => new(position, ChartScale.From(scale));
    /// <summary>An axis for a band scale.</summary>
    public static ChartAxis Create<T>(AxisPosition position, ScaleBand<T> scale) => new(position, ChartScale.From(scale));
    /// <summary>An axis for a point scale.</summary>
    public static ChartAxis Create<T>(AxisPosition position, ScalePoint<T> scale) => new(position, ChartScale.From(scale));

    /// <summary>A bottom axis.</summary>
    public static ChartAxis Bottom(ScaleLinear<double, double> scale) => Create(AxisPosition.Bottom, scale);
    /// <summary>A bottom axis.</summary>
    public static ChartAxis Bottom(ScaleLog<double, double> scale) => Create(AxisPosition.Bottom, scale);
    /// <summary>A bottom axis.</summary>
    public static ChartAxis Bottom(ScalePow<double, double> scale) => Create(AxisPosition.Bottom, scale);
    /// <summary>A bottom axis.</summary>
    public static ChartAxis Bottom(ScaleSymlog<double, double> scale) => Create(AxisPosition.Bottom, scale);
    /// <summary>A bottom axis.</summary>
    public static ChartAxis Bottom(ScaleTime<double, double> scale) => Create(AxisPosition.Bottom, scale);
    /// <summary>A bottom axis.</summary>
    public static ChartAxis Bottom<T>(ScaleBand<T> scale) => Create(AxisPosition.Bottom, scale);
    /// <summary>A bottom axis.</summary>
    public static ChartAxis Bottom<T>(ScalePoint<T> scale) => Create(AxisPosition.Bottom, scale);
    /// <summary>A left axis.</summary>
    public static ChartAxis Left(ScaleLinear<double, double> scale) => Create(AxisPosition.Left, scale);
    /// <summary>A left axis.</summary>
    public static ChartAxis Left(ScaleLog<double, double> scale) => Create(AxisPosition.Left, scale);
    /// <summary>A left axis.</summary>
    public static ChartAxis Left(ScalePow<double, double> scale) => Create(AxisPosition.Left, scale);
    /// <summary>A left axis.</summary>
    public static ChartAxis Left(ScaleSymlog<double, double> scale) => Create(AxisPosition.Left, scale);
    /// <summary>A left axis.</summary>
    public static ChartAxis Left(ScaleTime<double, double> scale) => Create(AxisPosition.Left, scale);
    /// <summary>A left axis.</summary>
    public static ChartAxis Left<T>(ScaleBand<T> scale) => Create(AxisPosition.Left, scale);
    /// <summary>A left axis.</summary>
    public static ChartAxis Left<T>(ScalePoint<T> scale) => Create(AxisPosition.Left, scale);
    /// <summary>A right axis.</summary>
    public static ChartAxis Right(ScaleLinear<double, double> scale) => Create(AxisPosition.Right, scale);
    /// <summary>A right axis.</summary>
    public static ChartAxis Right(ScaleLog<double, double> scale) => Create(AxisPosition.Right, scale);
    /// <summary>A right axis.</summary>
    public static ChartAxis Right<T>(ScaleBand<T> scale) => Create(AxisPosition.Right, scale);
    /// <summary>A top axis.</summary>
    public static ChartAxis Top(ScaleLinear<double, double> scale) => Create(AxisPosition.Top, scale);
    /// <summary>A top axis.</summary>
    public static ChartAxis Top(ScaleTime<double, double> scale) => Create(AxisPosition.Top, scale);
    /// <summary>A top axis.</summary>
    public static ChartAxis Top<T>(ScaleBand<T> scale) => Create(AxisPosition.Top, scale);

    /// <summary>The side of the plot.</summary>
    public AxisPosition Position { get; }

    /// <summary>Whether the axis runs horizontally (bottom/top).</summary>
    public bool IsHorizontal => Position is AxisPosition.Bottom or AxisPosition.Top;

    /// <summary>The scale in use (after <see cref="Zoom"/>, the rescaled copy).</summary>
    public ChartScale Scale => _scale;

    /// <summary>The scale as configured (before any zoom transform).</summary>
    public ChartScale BaseScale => _base;

    /// <summary>The d3 scale object in use, typed: <c>Axes.X.ScaleAs&lt;ScaleLinear&lt;double, double&gt;&gt;()</c>.</summary>
    public T ScaleAs<T>() where T : class => (T)_scale.Source;

    /// <summary>The zoom transform applied to the base scale (null: none).</summary>
    public ZoomTransform? Transform => _transform;

    /// <summary>Applies a d3-zoom transform: the axis uses <c>transform.rescaleX/Y(base scale)</c> (x for horizontal
    /// axes). Call the host's <c>InvalidateAxes()</c> afterwards to repaint ticks, gridlines and badges.</summary>
    public ChartAxis Zoom(ZoomTransform? transform)
    {
        _transform = transform;
        _scale = transform is null || IsIdentity(transform) ? _base : _base.Rescale(transform, IsHorizontal);
        return this;
    }

    /// <summary>Replaces the scale (keeps every other setting).</summary>
    public ChartAxis SetScale(ChartScale scale)
    {
        _base = scale ?? throw new ArgumentNullException(nameof(scale));
        return Zoom(_transform);
    }

    private static bool IsIdentity(ZoomTransform t) => t.K == 1 && t.X == 0 && t.Y == 0;

    // ---- appearance and ticks ----

    /// <summary>Axis title (drawn centred along the axis; vertical titles are rotated).</summary>
    public string? Title { get; set; }

    /// <summary>The unit of the values (e.g. "USD", "pts", "ms"): shown in the title as "Title (unit)" and appended to
    /// crosshair badges and tooltip values when <see cref="UnitInValues"/> (default) and the value format does not
    /// already carry it.</summary>
    public string? Unit { get; set; }

    /// <summary>Whether <see cref="Unit"/> is appended to formatted values (badges, tooltips). Default true.</summary>
    public bool UnitInValues { get; set; } = true;

    /// <summary>Tick label format: a d3-format specifier for numeric scales (passed to <c>scale.tickFormat(count,
    /// specifier)</c>, so the precision follows the tick step), or a d3-time-format specifier for time scales. Null:
    /// the scale's default (time scales: two-level month/year style labels, see <see cref="MultiLevelLabels"/>).</summary>
    public string? Format { get; set; }

    /// <summary>A custom tick label formatter (overrides <see cref="Format"/>).</summary>
    public Func<object?, string>? Formatter { get; set; }

    /// <summary>Format of exact values (crosshair badges, tooltips): a d3-format / d3-time-format specifier. Null: derived
    /// from the axis (ten times finer than the ticks for numbers; a full date for time scales).</summary>
    public string? ValueFormat { get; set; }

    /// <summary>A custom exact-value formatter (overrides <see cref="ValueFormat"/>).</summary>
    public Func<object?, string>? ValueFormatter { get; set; }

    /// <summary>Approximate number of major ticks (null: from the axis length, about one per 80 px horizontally and
    /// 45 px vertically).</summary>
    public double? TickCount { get; set; }

    /// <summary>Exact tick step in domain units (numeric scales): ticks at every multiple inside the domain.</summary>
    public double? TickStep { get; set; }

    /// <summary>Explicit tick values (null: from the scale). Prefer <see cref="TickCount"/> / <see cref="TickInterval"/>.</summary>
    public IReadOnlyList<object?>? TickValues { get; set; }

    /// <summary>A time interval for the ticks (time scales), e.g. <c>D3.TimeMonth.Every(3)</c>.</summary>
    public TimeInterval? TickInterval { get; set; }

    /// <summary>Minor ticks per major interval (0 = none). Derived from the scale: equal subdivisions of the major step
    /// for linear/pow/symlog, 2…9 multiples per decade for log, the next finer calendar interval for time.</summary>
    public int MinorTicks { get; set; }

    /// <summary>Major tick length (outwards).</summary>
    public float TickSize { get; set; } = 5;

    /// <summary>Minor tick length.</summary>
    public float MinorTickSize { get; set; } = 3;

    /// <summary>Space between a tick and its label.</summary>
    public float TickPadding { get; set; } = 3;

    /// <summary>Whether the axis line along the plot edge is drawn (default true).</summary>
    public bool ShowDomainLine { get; set; } = true;

    /// <summary>Major gridlines across the plot (null: on for left/right value axes, off for x and band axes).</summary>
    public bool? ShowGridLines { get; set; }

    /// <summary>Minor gridlines (fainter; needs <see cref="MinorTicks"/>).</summary>
    public bool ShowMinorGridLines { get; set; }

    /// <summary>Whether the host nices the domain before layout (continuous scales; default true except time).</summary>
    public bool? Nice { get; set; }

    /// <summary>Reverses the direction (left axes then grow downwards, bottom axes leftwards).</summary>
    public bool Reversed { get; set; }

    /// <summary>Whether crowded horizontal labels may be rotated 45° before they are thinned (default true).</summary>
    public bool AllowRotation { get; set; } = true;

    /// <summary>Time axes without a <see cref="Format"/>: a second label line with the larger unit where it changes
    /// (days → month, months → year, hours → day). Default true (bottom/top axes only).</summary>
    public bool MultiLevelLabels { get; set; } = true;

    /// <summary>Whether the axis is drawn at all (a hidden axis still positions marks and answers hover).</summary>
    public bool Visible { get; set; } = true;

    /// <summary>Tick label font size (default 10).</summary>
    public float LabelFontSize { get; set; } = 10;

    /// <summary>Title font size (default 11).</summary>
    public float TitleFontSize { get; set; } = 11;

    /// <summary>Space between the plot and the axis (default 0).</summary>
    public float Offset { get; set; }

    /// <summary>Reference lines across the plot.</summary>
    public IList<AxisPlotLine> PlotLines { get; } = [];

    /// <summary>Shaded ranges across the plot.</summary>
    public IList<AxisPlotBand> PlotBands { get; } = [];

    /// <summary>A highlighted range on the axis itself (e.g. a brush selection): drawn as a tinted strip over the
    /// tick labels with a value badge at each end. Null: none.</summary>
    public (object? From, object? To)? Range { get; set; }

    // ---- fluent setters ----

    /// <summary>Sets <see cref="Title"/>.</summary>
    public ChartAxis WithTitle(string? title) { Title = title; return this; }
    /// <summary>Sets <see cref="Unit"/>.</summary>
    public ChartAxis WithUnit(string? unit, bool inValues = true) { Unit = unit; UnitInValues = inValues; return this; }
    /// <summary>Sets <see cref="Format"/> and optionally <see cref="ValueFormat"/>.</summary>
    public ChartAxis WithFormat(string? tickFormat, string? valueFormat = null) { Format = tickFormat; ValueFormat = valueFormat ?? ValueFormat; return this; }
    /// <summary>Sets <see cref="TickCount"/>.</summary>
    public ChartAxis WithTicks(double? count) { TickCount = count; return this; }
    /// <summary>Sets <see cref="MinorTicks"/>.</summary>
    public ChartAxis WithMinorTicks(int perMajor, bool gridLines = false) { MinorTicks = perMajor; ShowMinorGridLines = gridLines; return this; }
    /// <summary>Sets <see cref="ShowGridLines"/>.</summary>
    public ChartAxis WithGridLines(bool on = true) { ShowGridLines = on; return this; }
    /// <summary>Adds a plot line.</summary>
    public ChartAxis WithPlotLine(AxisPlotLine line) { PlotLines.Add(line); return this; }

    // ---- values ----

    /// <summary>The pixel of <paramref name="value"/> (band centre for band scales; view coordinates).</summary>
    public double PositionOf(object? value) => _scale.Position(value);

    /// <summary>The domain value at <paramref name="pixel"/> (continuous: <c>invert</c>; ordinal: the nearest band).</summary>
    public object? ValueAt(double pixel) => _scale.Invert(pixel);

    /// <summary>The title with the unit: "Title (unit)".</summary>
    public string? TitleText => string.IsNullOrEmpty(Unit) ? Title : string.IsNullOrEmpty(Title) ? Unit : $"{Title} ({Unit})";

    /// <summary>Whether gridlines show (resolving the null default).</summary>
    public bool GridLinesOn => ShowGridLines ?? (!IsHorizontal && !_scale.IsOrdinal);

    /// <summary>The effective nice setting.</summary>
    internal bool NiceOn => Nice ?? (_scale.Kind != AxisScaleKind.Time && !_scale.IsOrdinal);

    /// <summary>Formats an exact value for badges and tooltips: <see cref="ValueFormatter"/>, <see cref="ValueFormat"/> or
    /// a format derived from the ticks, plus <see cref="Unit"/>.</summary>
    public string FormatValue(object? value)
    {
        string text;
        if (ValueFormatter is not null) text = ValueFormatter(value);
        else if (_scale.IsOrdinal) text = Formatter?.Invoke(value) ?? Convert.ToString(value, CultureInfo.InvariantCulture) ?? "";
        else if (ValueFormat is not null) text = _scale.Kind == AxisScaleKind.Time ? FormatTime(ValueFormat, value) : D3.Format(ValueFormat).Invoke(ChartScale.ToDouble(value));
        else text = DerivedValueFormat()(value);
        return AppendUnit(text);
    }

    /// <summary>Formats a tick label (<see cref="Formatter"/>, else <see cref="Format"/> through the scale).</summary>
    public string FormatTick(object? value) => Formatter?.Invoke(value) ?? _scale.TickFormat(EffectiveCount(), Format)(value);

    /// <summary>A compact form of <see cref="FormatValue"/> for tight spots (range badges that would collide): dates
    /// without the weekday and year ("Feb 10"), numbers as tick labels.</summary>
    internal string FormatShort(object? value)
    {
        if (_scale.Kind == AxisScaleKind.Time)
        {
            var (min, max) = _scale.NumericExtent();
            double span = max - min, day = 86_400_000;
            return FormatTime(span > 3 * 365 * day ? "%b %Y" : span > 2 * day ? "%b %-d" : "%H:%M", value);
        }
        return _scale.IsOrdinal ? FormatValue(value) : AppendUnit(FormatTick(value));
    }

    internal string AppendUnit(string text)
    {
        if (!UnitInValues || string.IsNullOrEmpty(Unit) || text.Contains(Unit, StringComparison.Ordinal)) return text;
        return Unit is "%" ? text + Unit : text + " " + Unit;
    }

    internal double? LastCount { get; set; }

    internal double EffectiveCount() => TickCount ?? LastCount ?? 10;

    private Func<object?, string> DerivedValueFormat()
    {
        if (_scale.Kind == AxisScaleKind.Time)
        {
            var (min, max) = _scale.NumericExtent();
            double span = max - min, day = 86_400_000;
            string spec = span > 3 * 365 * day ? "%b %Y" : span > 2 * day ? "%a, %b %-d, %Y" : span > 2 * 3_600_000 ? "%b %-d, %H:%M" : "%H:%M:%S";
            return v => FormatTime(spec, v);
        }
        if (_scale.Kind == AxisScaleKind.Log)
        {
            var f = D3.Format(Format is { } s && !string.IsNullOrEmpty(s) ? FinerSpec(s, 2) : ",.3~r");
            return v => f.Invoke(ChartScale.ToDouble(v));
        }
        // Ten times finer than the ticks: scale.tickFormat(count * 10, specifier) picks the precision of a step a
        // tenth of the tick step (d3's precisionFixed / precisionPrefix / precisionRound logic).
        var format = _scale.TickFormat(EffectiveCount() * 10, Format);
        return format;
    }

    private static string FinerSpec(string spec, int precision)
    {
        var s = D3.FormatSpecifier(spec);
        if (s.Precision is null) s.Precision = precision;
        return s.ToString();
    }

    private static string FormatTime(string spec, object? value) =>
        value is DateTime t ? D3.TimeFormat(spec).Invoke(t) : Convert.ToString(value, CultureInfo.InvariantCulture) ?? "";

    // ---- layout result ----

    /// <summary>The ticks, labels and geometry from the host's last layout (null before the first layout).</summary>
    public AxisLayout? Layout { get; internal set; }
}
