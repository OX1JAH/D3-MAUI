// d3-axis port support (no JS file): the scale interface axis.js relies on (JS duck typing) and adapters that let
// every scale of src/D3/Scale be passed to D3.AxisTop/Right/Bottom/Left without glue code.
namespace D3Net;

/// <summary>
/// What an axis needs from a scale — exactly the members axis.js uses: call it, <c>domain()</c>, <c>range()</c>,
/// <c>copy()</c>, and the optional <c>ticks(...args)</c>, <c>tickFormat(...args)</c>, <c>bandwidth()</c> (with
/// <c>round()</c>). Every d3-scale type is adapted automatically (see <see cref="AxisScale"/>); implement this
/// interface to drive an axis from a custom scale.
/// </summary>
/// <remarks>
/// Values are untyped like in JS: tick values and domain values are boxed (<see cref="double"/>,
/// <see cref="DateTime"/>, the band domain type…). A C# <c>null</c> returned by <see cref="Invoke"/> or found in
/// <see cref="Range"/> stands for JS <c>undefined</c> (a position of NaN; a data-join key of "undefined").
/// </remarks>
public interface IAxisScale
{
    /// <summary>JS <c>scale(value)</c>: the scale's output for a tick value (coerced with JS <c>+</c> by the axis).</summary>
    object? Invoke(object? value);

    /// <summary>JS <c>scale.domain()</c>.</summary>
    IReadOnlyList<object?> Domain();

    /// <summary>JS <c>scale.range()</c> (the first and last values are coerced with JS <c>+</c>).</summary>
    IReadOnlyList<object?> Range();

    /// <summary>JS <c>scale.copy()</c>: an independent copy (the axis keeps it to position ticks in later transitions).</summary>
    IAxisScale Copy();

    /// <summary>Whether the scale has <c>ticks</c> (JS <c>scale.ticks</c> is truthy); if not, the domain is used.</summary>
    bool HasTicks { get; }

    /// <summary>JS <c>scale.ticks.apply(scale, args)</c>.</summary>
    IReadOnlyList<object?> Ticks(IReadOnlyList<object?> args);

    /// <summary>Whether the scale has <c>tickFormat</c>; if not, the identity format (JS <c>String(d)</c>) is used.</summary>
    bool HasTickFormat { get; }

    /// <summary>JS <c>scale.tickFormat.apply(scale, args)</c>.</summary>
    Func<object?, object?> TickFormat(IReadOnlyList<object?> args);

    /// <summary>Whether the scale has <c>bandwidth</c> (band and point scales): ticks are then centred in the band.</summary>
    bool HasBandwidth { get; }

    /// <summary>JS <c>scale.bandwidth()</c> (only called when <see cref="HasBandwidth"/>).</summary>
    double Bandwidth();

    /// <summary>JS <c>scale.round()</c> (only called when <see cref="HasBandwidth"/>).</summary>
    bool Round();
}

/// <summary>An <see cref="IAxisScale"/> built from delegates (what <see cref="AxisScale"/> returns).</summary>
internal sealed class AxisScaleAdapter(
    object source,
    Func<object?, object?> invoke,
    Func<IReadOnlyList<object?>> domain,
    Func<IReadOnlyList<object?>> range,
    Func<IAxisScale> copy,
    Func<IReadOnlyList<object?>, IReadOnlyList<object?>>? ticks = null,
    Func<IReadOnlyList<object?>, Func<object?, object?>>? tickFormat = null,
    Func<double>? bandwidth = null,
    Func<bool>? round = null) : IAxisScale
{
    /// <summary>The adapted scale.</summary>
    public object Source => source;

    public object? Invoke(object? value) => invoke(value);

    public IReadOnlyList<object?> Domain() => domain();

    public IReadOnlyList<object?> Range() => range();

    public IAxisScale Copy() => copy();

    public bool HasTicks => ticks != null;

    public IReadOnlyList<object?> Ticks(IReadOnlyList<object?> args) =>
        (ticks ?? throw new InvalidOperationException("scale.ticks is not a function"))(args);

    public bool HasTickFormat => tickFormat != null;

    public Func<object?, object?> TickFormat(IReadOnlyList<object?> args) =>
        (tickFormat ?? throw new InvalidOperationException("scale.tickFormat is not a function"))(args);

    public bool HasBandwidth => bandwidth != null;

    public double Bandwidth() => (bandwidth ?? throw new InvalidOperationException("scale.bandwidth is not a function"))();

    public bool Round() => (round ?? throw new InvalidOperationException("scale.round is not a function"))();
}

/// <summary>
/// Adapts the d3-scale types to <see cref="IAxisScale"/>. Overloads of <c>D3.AxisTop/Right/Bottom/Left</c> and
/// <see cref="Axis.Scale(IAxisScale)"/> call these, so user code passes scales directly.
/// </summary>
/// <remarks>
/// Tick arguments are mapped like JS arguments: the first is the count (any number; null = the default) or, for
/// time scales, a <see cref="TimeInterval"/>; the second is the format specifier (a string, or for log scales also a
/// <c>Func&lt;double,string&gt;</c> / <see cref="NumberFormat"/>).
/// </remarks>
public static class AxisScale
{
    // ---- argument coercion (JS ticks(count) / tickFormat(count, specifier)) ----

    private static object? Arg(IReadOnlyList<object?> args, int i) => i < args.Count ? args[i] : null;

    private static double? Count(IReadOnlyList<object?> args) => Arg(args, 0) is { } c ? Js.ToNumber(c) : null;

    private static string? Specifier(IReadOnlyList<object?> args) => Arg(args, 1) switch
    {
        null => null,
        string s => s,
        var v => Js.ToJsString(v),
    };

    private static object?[] Box<T>(IEnumerable<T> values) => [.. values.Select(v => (object?)v)];

    private static Func<object?, object?> Fmt(NumberFormat f) => d => f.Invoke(d);

    private static Func<object?, object?> Fmt(TimeFormatter f) => d => f.Invoke(d);

    private static Func<object?, object?> Fmt(Func<double, string> f) => d => f(Axis.ToNumber(d));

    private static Func<double, string> LogTickFormat(IReadOnlyList<object?> args,
        Func<double?, string?, Func<double, string>> byString, Func<double?, Func<double, string>, Func<double, string>> byFunction) =>
        Arg(args, 1) switch
        {
            NumberFormat f => byFunction(Count(args), f),
            Func<double, string> f => byFunction(Count(args), f),
            _ => byString(Count(args), Specifier(args)),
        };

    /// <summary>
    /// The value as the scale's input type <typeparamref name="T"/> (ordinal-like scales): numeric types convert,
    /// a missing value is <c>default</c> where <typeparamref name="T"/> admits null; anything else does not match.
    /// </summary>
    private static bool TryAs<T>(object? value, out T result)
    {
        if (value is T t) { result = t; return true; }
        if (value is null)
        {
            result = default!;
            return default(T) is null;
        }
        var target = Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T);
        if (IsNumeric(target) && IsNumeric(value.GetType()))
        {
            result = (T)Convert.ChangeType(value, target, System.Globalization.CultureInfo.InvariantCulture);
            return true;
        }
        result = default!;
        return false;
    }

    private static bool IsNumeric(Type t) => t == typeof(double) || t == typeof(int) || t == typeof(float)
        || t == typeof(long) || t == typeof(decimal) || t == typeof(short) || t == typeof(byte) || t == typeof(uint)
        || t == typeof(ulong) || t == typeof(ushort) || t == typeof(sbyte);

    // ---- continuous ----

    /// <summary>Adapts a linear scale.</summary>
    public static IAxisScale From<TRange, TOutput>(ScaleLinear<TRange, TOutput> scale) => new AxisScaleAdapter(scale,
        d => scale.Invoke(d), () => Box(scale.Domain()), () => Box(scale.Range()), () => From(scale.Copy()),
        a => Box(scale.Ticks(Count(a))), a => Fmt(scale.TickFormat(Count(a), Specifier(a))));

    /// <summary>Adapts a power (or sqrt) scale.</summary>
    public static IAxisScale From<TRange, TOutput>(ScalePow<TRange, TOutput> scale) => new AxisScaleAdapter(scale,
        d => scale.Invoke(d), () => Box(scale.Domain()), () => Box(scale.Range()), () => From(scale.Copy()),
        a => Box(scale.Ticks(Count(a))), a => Fmt(scale.TickFormat(Count(a), Specifier(a))));

    /// <summary>Adapts a log scale.</summary>
    public static IAxisScale From<TRange, TOutput>(ScaleLog<TRange, TOutput> scale) => new AxisScaleAdapter(scale,
        d => scale.Invoke(d), () => Box(scale.Domain()), () => Box(scale.Range()), () => From(scale.Copy()),
        a => Box(scale.Ticks(Count(a))), a => Fmt(LogTickFormat(a, scale.TickFormat, scale.TickFormat)));

    /// <summary>Adapts a symlog scale.</summary>
    public static IAxisScale From<TRange, TOutput>(ScaleSymlog<TRange, TOutput> scale) => new AxisScaleAdapter(scale,
        d => scale.Invoke(d), () => Box(scale.Domain()), () => Box(scale.Range()), () => From(scale.Copy()),
        a => Box(scale.Ticks(Count(a))), a => Fmt(scale.TickFormat(Count(a), Specifier(a))));

    /// <summary>Adapts a time or UTC scale (tick values are <see cref="DateTime"/>s; a <see cref="TimeInterval"/> tick argument is supported).</summary>
    public static IAxisScale From<TRange, TOutput>(ScaleTime<TRange, TOutput> scale) => new AxisScaleAdapter(scale,
        d => scale.Invoke(d), () => Box(scale.Domain()), () => Box(scale.Range()), () => From(scale.Copy()),
        a => Box(Arg(a, 0) is TimeInterval interval ? scale.Ticks(interval) : scale.Ticks(Count(a))),
        a => Fmt(scale.TickFormat(null, Specifier(a))));

    /// <summary>Adapts an identity scale.</summary>
    public static IAxisScale From(ScaleIdentity scale) => new AxisScaleAdapter(scale,
        d => scale.Invoke(d), () => Box(scale.Domain()), () => Box(scale.Range()), () => From(scale.Copy()),
        a => Box(scale.Ticks(Count(a))), a => Fmt(scale.TickFormat(Count(a), Specifier(a))));

    /// <summary>Adapts a radial scale.</summary>
    public static IAxisScale From(ScaleRadial scale) => new AxisScaleAdapter(scale,
        d => scale.Invoke(d), () => Box(scale.Domain()), () => Box(scale.Range()), () => From(scale.Copy()),
        a => Box(scale.Ticks(Count(a))), a => Fmt(scale.TickFormat(Count(a), Specifier(a))));

    // ---- band / point / ordinal ----

    /// <summary>Adapts a band scale (ticks are centred in each band; values come from the domain).</summary>
    public static IAxisScale From<TDomain>(ScaleBand<TDomain> scale) => new AxisScaleAdapter(scale,
        d => TryAs<TDomain>(d, out var v) ? scale.Invoke(v) : null, () => Box(scale.Domain()), () => Box(scale.Range()),
        () => From(scale.Copy()), bandwidth: scale.Bandwidth, round: scale.Round);

    /// <summary>Adapts a point scale.</summary>
    public static IAxisScale From<TDomain>(ScalePoint<TDomain> scale) => new AxisScaleAdapter(scale,
        d => TryAs<TDomain>(d, out var v) ? scale.Invoke(v) : null, () => Box(scale.Domain()), () => Box(scale.Range()),
        () => From(scale.Copy()), bandwidth: scale.Bandwidth, round: scale.Round);

    /// <summary>Adapts an ordinal scale.</summary>
    public static IAxisScale From<TDomain, TRange>(ScaleOrdinal<TDomain, TRange> scale) => new AxisScaleAdapter(scale,
        d => TryAs<TDomain>(d, out var v) ? scale.Invoke(v) : null, () => Box(scale.Domain()), () => Box(scale.Range()),
        () => From(scale.Copy()));

    // ---- quantize / quantile / threshold ----

    /// <summary>Adapts a quantize scale.</summary>
    public static IAxisScale From<TRange>(ScaleQuantize<TRange> scale) => new AxisScaleAdapter(scale,
        d => scale.Invoke(d), () => Box(scale.Domain()), () => Box(scale.Range()), () => From(scale.Copy()),
        a => Box(scale.Ticks(Count(a))), a => Fmt(scale.TickFormat(Count(a), Specifier(a))));

    /// <summary>Adapts a quantile scale.</summary>
    public static IAxisScale From<TRange>(ScaleQuantile<TRange> scale) => new AxisScaleAdapter(scale,
        d => scale.Invoke(d), () => Box(scale.Domain()), () => Box(scale.Range()), () => From(scale.Copy()));

    /// <summary>Adapts a threshold scale.</summary>
    public static IAxisScale From<TDomain, TRange>(ScaleThreshold<TDomain, TRange> scale) => new AxisScaleAdapter(scale,
        d => TryAs<TDomain>(d, out var v) ? scale.Invoke(v) : null, () => Box(scale.Domain()), () => Box(scale.Range()),
        () => From(scale.Copy()));

    // ---- sequential / diverging ----

    /// <summary>Adapts a sequential scale.</summary>
    public static IAxisScale From<T>(ScaleSequential<T> scale) => new AxisScaleAdapter(scale,
        d => scale.Invoke(d), () => Box(scale.Domain()), () => Box(scale.Range()), () => From(scale.Copy()),
        a => Box(scale.Ticks(Count(a))), a => Fmt(scale.TickFormat(Count(a), Specifier(a))));

    /// <summary>Adapts a sequential log scale.</summary>
    public static IAxisScale From<T>(ScaleSequentialLog<T> scale) => new AxisScaleAdapter(scale,
        d => scale.Invoke(d), () => Box(scale.Domain()), () => Box(scale.Range()), () => From(scale.Copy()),
        a => Box(scale.Ticks(Count(a))), a => Fmt(LogTickFormat(a, scale.TickFormat, scale.TickFormat)));

    /// <summary>Adapts a sequential power (or sqrt) scale.</summary>
    public static IAxisScale From<T>(ScaleSequentialPow<T> scale) => new AxisScaleAdapter(scale,
        d => scale.Invoke(d), () => Box(scale.Domain()), () => Box(scale.Range()), () => From(scale.Copy()),
        a => Box(scale.Ticks(Count(a))), a => Fmt(scale.TickFormat(Count(a), Specifier(a))));

    /// <summary>Adapts a sequential symlog scale.</summary>
    public static IAxisScale From<T>(ScaleSequentialSymlog<T> scale) => new AxisScaleAdapter(scale,
        d => scale.Invoke(d), () => Box(scale.Domain()), () => Box(scale.Range()), () => From(scale.Copy()),
        a => Box(scale.Ticks(Count(a))), a => Fmt(scale.TickFormat(Count(a), Specifier(a))));

    /// <summary>Adapts a sequential quantile scale.</summary>
    public static IAxisScale From<T>(ScaleSequentialQuantile<T> scale) => new AxisScaleAdapter(scale,
        d => scale.Invoke(d), () => Box(scale.Domain()), () => Box(scale.Range()), () => From(scale.Copy()));

    /// <summary>Adapts a diverging scale.</summary>
    public static IAxisScale From<T>(ScaleDiverging<T> scale) => new AxisScaleAdapter(scale,
        d => scale.Invoke(d), () => Box(scale.Domain()), () => Box(scale.Range()), () => From(scale.Copy()),
        a => Box(scale.Ticks(Count(a))), a => Fmt(scale.TickFormat(Count(a), Specifier(a))));

    /// <summary>Adapts a diverging log scale.</summary>
    public static IAxisScale From<T>(ScaleDivergingLog<T> scale) => new AxisScaleAdapter(scale,
        d => scale.Invoke(d), () => Box(scale.Domain()), () => Box(scale.Range()), () => From(scale.Copy()),
        a => Box(scale.Ticks(Count(a))), a => Fmt(LogTickFormat(a, scale.TickFormat, scale.TickFormat)));

    /// <summary>Adapts a diverging power (or sqrt) scale.</summary>
    public static IAxisScale From<T>(ScaleDivergingPow<T> scale) => new AxisScaleAdapter(scale,
        d => scale.Invoke(d), () => Box(scale.Domain()), () => Box(scale.Range()), () => From(scale.Copy()),
        a => Box(scale.Ticks(Count(a))), a => Fmt(scale.TickFormat(Count(a), Specifier(a))));

    /// <summary>Adapts a diverging symlog scale.</summary>
    public static IAxisScale From<T>(ScaleDivergingSymlog<T> scale) => new AxisScaleAdapter(scale,
        d => scale.Invoke(d), () => Box(scale.Domain()), () => Box(scale.Range()), () => From(scale.Copy()),
        a => Box(scale.Ticks(Count(a))), a => Fmt(scale.TickFormat(Count(a), Specifier(a))));
}
