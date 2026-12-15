using System.Globalization;

namespace D3Net.Maui;

/// <summary>What kind of scale an axis uses (decides tick generation, minor ticks, formats and hover snapping).</summary>
public enum AxisScaleKind
{
    /// <summary>d3.scaleLinear.</summary>
    Linear,
    /// <summary>d3.scaleLog.</summary>
    Log,
    /// <summary>d3.scalePow / d3.scaleSqrt.</summary>
    Pow,
    /// <summary>d3.scaleSymlog.</summary>
    Symlog,
    /// <summary>d3.scaleTime / d3.scaleUtc.</summary>
    Time,
    /// <summary>d3.scaleBand.</summary>
    Band,
    /// <summary>d3.scalePoint.</summary>
    Point,
}

/// <summary>
/// A uniform view over the ported d3 scales an axis can use (linear, log, pow/sqrt, symlog, time/utc, band, point):
/// set the range, position and invert values, nice the domain, generate ticks and tick formats (through the scale
/// itself and the d3-axis <see cref="IAxisScale"/> adapter), copy, and rescale with a d3-zoom transform. Values are
/// boxed like in d3-axis: <see cref="double"/> for numeric scales, <see cref="DateTime"/> for time scales, the domain
/// type for band and point scales.
/// </summary>
public sealed class ChartScale
{
    private readonly Func<object?, double> _position;
    private readonly Action<double, double> _setRange;
    private readonly Func<double[]> _range;
    private readonly Func<double, object?> _invert;
    private readonly Action<double?> _nice;
    private readonly Func<double?, TimeInterval?, IReadOnlyList<object?>> _ticks;
    private readonly Func<double?, string?, Func<object?, string>> _tickFormat;
    private readonly Func<double> _bandwidth, _step;
    private readonly Func<ChartScale> _copy;
    private readonly Func<ZoomTransform, bool, ChartScale>? _rescale;
    private readonly Func<IReadOnlyList<object?>> _domain;

    private ChartScale(object source, IAxisScale adapter, AxisScaleKind kind, Func<object?, double> position, Action<double, double> setRange,
        Func<double[]> range, Func<double, object?> invert, Action<double?> nice, Func<double?, TimeInterval?, IReadOnlyList<object?>> ticks,
        Func<double?, string?, Func<object?, string>> tickFormat, Func<IReadOnlyList<object?>> domain, Func<ChartScale> copy,
        Func<ZoomTransform, bool, ChartScale>? rescale = null, Func<double>? bandwidth = null, Func<double>? step = null)
    {
        Source = source;
        Adapter = adapter;
        Kind = kind;
        _position = position;
        _setRange = setRange;
        _range = range;
        _invert = invert;
        _nice = nice;
        _ticks = ticks;
        _tickFormat = tickFormat;
        _domain = domain;
        _copy = copy;
        _rescale = rescale;
        _bandwidth = bandwidth ?? (() => 0);
        _step = step ?? (() => 0);
    }

    /// <summary>The d3 scale object (e.g. a <c>ScaleLinear&lt;double, double&gt;</c>).</summary>
    public object Source { get; }

    /// <summary>The d3-axis adapter of <see cref="Source"/>.</summary>
    public IAxisScale Adapter { get; }

    /// <summary>The scale kind.</summary>
    public AxisScaleKind Kind { get; }

    /// <summary>Whether the scale is ordinal (band or point): ticks are the domain values.</summary>
    public bool IsOrdinal => Kind is AxisScaleKind.Band or AxisScaleKind.Point;

    /// <summary>Whether the scale can be rescaled by a zoom transform (every continuous scale).</summary>
    public bool IsZoomable => _rescale is not null;

    /// <summary>The domain (boxed values).</summary>
    public IReadOnlyList<object?> Domain() => _domain();

    /// <summary>The range [r0, r1].</summary>
    public double[] Range() => _range();

    /// <summary>Sets the range.</summary>
    public void SetRange(double r0, double r1) => _setRange(r0, r1);

    /// <summary>The pixel of <paramref name="value"/>: the band centre for band scales, NaN when it is not in the domain.</summary>
    public double Position(object? value) => _position(value) + _bandwidth() / 2;

    /// <summary>The start of the band of <paramref name="value"/> (band scales), else <see cref="Position"/>.</summary>
    public double BandStart(object? value) => _position(value);

    /// <summary>The band width (0 for continuous and point scales).</summary>
    public double Bandwidth => _bandwidth();

    /// <summary>The distance between band (or point) starts (0 for continuous scales).</summary>
    public double Step => _step();

    /// <summary>The domain value at <paramref name="pixel"/>: <c>scale.invert</c> for continuous scales, the band or
    /// point nearest to the pixel for ordinal scales.</summary>
    public object? Invert(double pixel) => _invert(pixel);

    /// <summary>Extends the domain to nice round values (no-op for ordinal scales).</summary>
    public void Nice(double? count) => _nice(count);

    /// <summary>Tick values: <c>scale.ticks(count)</c> / <c>scale.ticks(interval)</c>, or the domain (ordinal).</summary>
    public IReadOnlyList<object?> Ticks(double? count, TimeInterval? interval = null) => _ticks(count, interval);

    /// <summary>The tick format: <c>scale.tickFormat(count, specifier)</c> (d3-format or, for time scales, d3-time-format).</summary>
    public Func<object?, string> TickFormat(double? count, string? specifier) => _tickFormat(count, specifier);

    /// <summary>An independent copy.</summary>
    public ChartScale Copy() => _copy();

    /// <summary><c>transform.rescaleX(scale)</c> (or rescaleY when <paramref name="horizontal"/> is false); ordinal
    /// scales are returned as they are.</summary>
    public ChartScale Rescale(ZoomTransform transform, bool horizontal)
    {
        ArgumentNullException.ThrowIfNull(transform);
        return _rescale is null ? this : _rescale(transform, horizontal);
    }

    /// <summary>A numeric value for ordering/distances: the number, the time in ms, or the band position.</summary>
    public double Numeric(object? value) => value switch
    {
        double d => d,
        DateTime t => new DateTimeOffset(t.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(t, DateTimeKind.Local) : t).ToUnixTimeMilliseconds(),
        float f => f,
        int i => i,
        long l => l,
        decimal m => (double)m,
        _ => IsOrdinal ? Position(value) : double.NaN,
    };

    /// <summary>The numeric domain extent [min, max] of a continuous scale (time: ms).</summary>
    internal (double Min, double Max) NumericExtent()
    {
        var d = Domain();
        if (d.Count == 0) return (double.NaN, double.NaN);
        double a = Numeric(d[0]), b = Numeric(d[^1]);
        return (Math.Min(a, b), Math.Max(a, b));
    }

    // ---- factories ----

    /// <summary>Wraps a linear scale.</summary>
    public static ChartScale From(ScaleLinear<double, double> scale)
    {
        ArgumentNullException.ThrowIfNull(scale);
        return new ChartScale(scale, AxisScale.From(scale), AxisScaleKind.Linear,
            v => scale.Invoke(ToDouble(v)), (a, b) => scale.Range([a, b]), scale.Range, px => scale.Invert(px),
            c => scale.Nice(c), (c, _) => Box(scale.Ticks(c)), (c, s) => Fmt(scale.TickFormat(c, s)),
            () => Box(scale.Domain()), () => From(scale.Copy()), (t, h) => From(h ? t.RescaleX(scale) : t.RescaleY(scale)));
    }

    /// <summary>Wraps a log scale.</summary>
    public static ChartScale From(ScaleLog<double, double> scale)
    {
        ArgumentNullException.ThrowIfNull(scale);
        return new ChartScale(scale, AxisScale.From(scale), AxisScaleKind.Log,
            v => scale.Invoke(ToDouble(v)), (a, b) => scale.Range([a, b]), scale.Range, px => scale.Invert(px),
            _ => scale.Nice(), (c, _) => Box(scale.Ticks(c)), (c, s) => Fmt(scale.TickFormat(c, s)),
            () => Box(scale.Domain()), () => From(scale.Copy()), (t, h) => From(h ? t.RescaleX(scale) : t.RescaleY(scale)));
    }

    /// <summary>Wraps a power (or sqrt) scale.</summary>
    public static ChartScale From(ScalePow<double, double> scale)
    {
        ArgumentNullException.ThrowIfNull(scale);
        return new ChartScale(scale, AxisScale.From(scale), AxisScaleKind.Pow,
            v => scale.Invoke(ToDouble(v)), (a, b) => scale.Range([a, b]), scale.Range, px => scale.Invert(px),
            c => scale.Nice(c), (c, _) => Box(scale.Ticks(c)), (c, s) => Fmt(scale.TickFormat(c, s)),
            () => Box(scale.Domain()), () => From(scale.Copy()), (t, h) => From(h ? t.RescaleX(scale) : t.RescaleY(scale)));
    }

    /// <summary>Wraps a symlog scale.</summary>
    public static ChartScale From(ScaleSymlog<double, double> scale)
    {
        ArgumentNullException.ThrowIfNull(scale);
        return new ChartScale(scale, AxisScale.From(scale), AxisScaleKind.Symlog,
            v => scale.Invoke(ToDouble(v)), (a, b) => scale.Range([a, b]), scale.Range, px => scale.Invert(px),
            c => scale.Nice(c), (c, _) => Box(scale.Ticks(c)), (c, s) => Fmt(scale.TickFormat(c, s)),
            () => Box(scale.Domain()), () => From(scale.Copy()), (t, h) => From(h ? t.RescaleX(scale) : t.RescaleY(scale)));
    }

    /// <summary>Wraps a time or UTC scale (values are <see cref="DateTime"/>s).</summary>
    public static ChartScale From(ScaleTime<double, double> scale)
    {
        ArgumentNullException.ThrowIfNull(scale);
        return new ChartScale(scale, AxisScale.From(scale), AxisScaleKind.Time,
            v => v is DateTime t ? scale.Invoke(t) : scale.Invoke(v), (a, b) => scale.Range([a, b]), scale.Range, px => scale.Invert(px),
            c => scale.Nice(c), (c, i) => Box(i is not null ? scale.Ticks(i) : scale.Ticks(c)),
            (_, s) => { var f = scale.TickFormat(null, s); return v => v is DateTime t ? f.Invoke(t) : f.Invoke(v); },
            () => Box(scale.Domain()), () => From(scale.Copy()), (t, h) => From(h ? t.RescaleX(scale) : t.RescaleY(scale)));
    }

    /// <summary>Wraps a band scale (positions are band centres).</summary>
    public static ChartScale From<TDomain>(ScaleBand<TDomain> scale)
    {
        ArgumentNullException.ThrowIfNull(scale);
        return new ChartScale(scale, AxisScale.From(scale), AxisScaleKind.Band,
            v => v is TDomain d ? scale.Invoke(d) ?? double.NaN : double.NaN, (a, b) => scale.Range([a, b]), scale.Range,
            px => NearestOrdinal(scale.Domain(), d => (scale.Invoke(d) ?? double.NaN) + scale.Bandwidth() / 2, px),
            _ => { }, (_, _) => Box(scale.Domain()), (_, _) => OrdinalFormat, () => Box(scale.Domain()), () => From(scale.Copy()),
            bandwidth: scale.Bandwidth, step: scale.Step);
    }

    /// <summary>Wraps a point scale.</summary>
    public static ChartScale From<TDomain>(ScalePoint<TDomain> scale)
    {
        ArgumentNullException.ThrowIfNull(scale);
        return new ChartScale(scale, AxisScale.From(scale), AxisScaleKind.Point,
            v => v is TDomain d ? scale.Invoke(d) ?? double.NaN : double.NaN, (a, b) => scale.Range([a, b]), scale.Range,
            px => NearestOrdinal(scale.Domain(), d => scale.Invoke(d) ?? double.NaN, px),
            _ => { }, (_, _) => Box(scale.Domain()), (_, _) => OrdinalFormat, () => Box(scale.Domain()), () => From(scale.Copy()),
            step: scale.Step);
    }

    private static readonly Func<object?, string> OrdinalFormat = v => Convert.ToString(v, CultureInfo.InvariantCulture) ?? "";

    private static object? NearestOrdinal<T>(T[] domain, Func<T, double> center, double px)
    {
        object? best = null;
        double bestD = double.PositiveInfinity;
        foreach (var d in domain)
        {
            double dist = Math.Abs(center(d) - px);
            if (dist < bestD)
            {
                bestD = dist;
                best = d;
            }
        }
        return best;
    }

    internal static double ToDouble(object? v) => v switch
    {
        double d => d,
        float f => f,
        int i => i,
        long l => l,
        decimal m => (double)m,
        null => double.NaN,
        _ => Convert.ToDouble(v, CultureInfo.InvariantCulture),
    };

    private static object?[] Box<T>(IEnumerable<T> values) => [.. values.Select(v => (object?)v)];

    private static Func<object?, string> Fmt(NumberFormat f) => v => f.Invoke(ToDouble(v));

    private static Func<object?, string> Fmt(Func<double, string> f) => v => f(ToDouble(v));
}
