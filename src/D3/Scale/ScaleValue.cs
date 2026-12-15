// Not a port of a single d3-scale file: the JavaScript value semantics that d3-scale relies on (dynamic typing of
// range values, "undefined" results, `+x` coercion, `===`) mapped onto the C# generic scale types.
using System.Collections;

namespace D3Net;

/// <summary>
/// JS value helpers shared by the d3-scale port. A scale's range/output type is a generic parameter; these helpers
/// give the C# meaning of the JavaScript values the d3 code produces for it:
/// <list type="bullet">
/// <item><see cref="Undefined{T}"/>: what JS <c>undefined</c> becomes (NaN for <see cref="double"/>/<see cref="float"/>,
/// null for reference and nullable types, <c>default</c> otherwise).</item>
/// <item><see cref="Cast{T}"/>: converts a dynamically typed JS value (as returned by the <c>object?</c>
/// interpolators) to the scale's output type.</item>
/// <item><see cref="FromNumber{T}"/>: a JS number literal (the default ranges <c>[0, 1]</c>) as a value of type T.</item>
/// </list>
/// </summary>
internal static class ScaleValue
{
    /// <summary>JS <c>undefined</c> as a value of type T.</summary>
    public static T Undefined<T>()
    {
        if (typeof(T) == typeof(double)) return (T)(object)double.NaN;
        if (typeof(T) == typeof(float)) return (T)(object)float.NaN;
        return default!;
    }

    /// <summary>Boxes a value of type T the way the JS dispatchers expect (C# null = JS undefined).</summary>
    public static object? Box<T>(T value) => value;

    /// <summary>
    /// Converts a JS value to T: the value itself when it already is a T; <see cref="Undefined{T}"/> for null
    /// (undefined); JS <c>+v</c> for numeric targets; JS <c>v + ""</c> for strings. Other conversions throw
    /// <see cref="InvalidCastException"/> (give the scale an interpolate factory that produces T instead).
    /// </summary>
    public static T Cast<T>(object? v)
    {
        if (v is T t) return t;
        if (v is null) return Undefined<T>();
        if (typeof(T) == typeof(double) || typeof(T) == typeof(double?)) return (T)(object)InterpolateValue.ToNumber(v);
        if (typeof(T) == typeof(float) || typeof(T) == typeof(float?)) return (T)(object)(float)InterpolateValue.ToNumber(v);
        if (typeof(T) == typeof(string)) return (T)(object)InterpolateValue.ToStr(v);
        if (typeof(T) == typeof(object)) return (T)v;
        throw new InvalidCastException($"Cannot convert a value of type {v.GetType()} to {typeof(T)}; specify an interpolate factory (or interpolator) that returns {typeof(T)}.");
    }

    /// <summary>The JS number <paramref name="x"/> as a value of type T (used for default ranges/domains).</summary>
    public static T FromNumber<T>(double x)
    {
        if (typeof(T) == typeof(double)) return (T)(object)x;
        if (typeof(T) == typeof(double?)) return (T)(object)x;
        if (typeof(T) == typeof(float)) return (T)(object)(float)x;
        if (typeof(T) == typeof(float?)) return (T)(object)(float)x;
        if (typeof(T) == typeof(int)) return (T)(object)(int)x;
        if (typeof(T) == typeof(int?)) return (T)(object)(int)x;
        if (typeof(T) == typeof(long)) return (T)(object)(long)x;
        if (typeof(T) == typeof(decimal)) return (T)(object)(decimal)x;
        if (typeof(T) == typeof(string)) return (T)(object)Js.NumberToString(x);
        if (typeof(T).IsAssignableFrom(typeof(double))) return (T)(object)x;
        return default!;
    }

    /// <summary>JS unary <c>+x</c> (C# null = undefined → NaN; dates → epoch ms; <see cref="IValueOf"/>; strings).</summary>
    public static double ToNumber(object? x) => x is double d ? d : InterpolateValue.ToNumber(x);

    /// <summary>JS unary <c>+x</c> for a statically typed value.</summary>
    public static double ToNumber<T>(T x)
    {
        if (x is double d) return d;
        return InterpolateValue.ToNumber(x);
    }

    /// <summary>JS <c>x == null</c> for a statically typed value (C# null, or a null Nullable).</summary>
    public static bool IsNull<T>(T x) => x is null;

    /// <summary>
    /// JS strict equality <c>a === b</c> as used by <c>Array.prototype.indexOf</c>: numbers by value (NaN never equal,
    /// +0 equals −0), strings by value, other objects by reference (value types by <see cref="object.Equals(object)"/>).
    /// </summary>
    public static bool StrictEquals<T>(T a, T b)
    {
        object? x = a, y = b;
        if (x is null || y is null) return x is null && y is null;
        if (IsNumber(x) && IsNumber(y)) return Js.ToNumber(x) == Js.ToNumber(y);
        if (x is string sx && y is string sy) return string.Equals(sx, sy, StringComparison.Ordinal);
        if (x.GetType().IsValueType) return x.Equals(y);
        return ReferenceEquals(x, y);
    }

    /// <summary>JS <c>array.indexOf(value)</c> with <see cref="StrictEquals{T}"/>.</summary>
    public static int IndexOf<T>(IReadOnlyList<T> array, T value)
    {
        for (int i = 0; i < array.Count; i++) if (StrictEquals(array[i], value)) return i;
        return -1;
    }

    private static bool IsNumber(object x) =>
        x is double or float or int or long or short or byte or sbyte or ushort or uint or ulong or decimal;

    /// <summary>The element at index i, or JS undefined (<see cref="Undefined{T}"/>) when i is out of range.</summary>
    public static T At<T>(IReadOnlyList<T> list, int i) => i >= 0 && i < list.Count ? list[i] : Undefined<T>();

    /// <summary>JS <c>Array.from(iterable)</c>.</summary>
    public static T[] ArrayFrom<T>(IEnumerable<T> values) => values is null
        ? throw new ArgumentException("object null is not iterable (cannot read property Symbol(Symbol.iterator))")
        : values.ToArray();

    /// <summary>JS <c>Array.from(iterable, number)</c>: each value coerced with <c>+x</c>.</summary>
    public static double[] Numbers(IEnumerable<object?> values) => values is null
        ? throw new ArgumentException("object null is not iterable (cannot read property Symbol(Symbol.iterator))")
        : values.Select(ToNumber).ToArray();

    /// <summary>JS destructuring <c>[a, b, …] = iterable</c>: the first <paramref name="n"/> values (undefined if missing).</summary>
    public static T[] Destructure<T>(IEnumerable<T> values, int n)
    {
        var result = new T[n];
        for (int i = 0; i < n; i++) result[i] = Undefined<T>();
        int k = 0;
        foreach (var v in values)
        {
            if (k >= n) break;
            result[k++] = v;
        }
        return result;
    }

    /// <summary>True when the value is a JS iterable other than a string (used only for diagnostics).</summary>
    public static bool IsIterable(object? x) => x is IEnumerable and not string;
}

/// <summary>
/// The default <c>interpolate</c> of continuous scales (JS <c>d3.interpolate</c>, i.e. <c>interpolateValue</c>) and
/// <c>interpolateRound</c> (used by <c>rangeRound</c>), typed for a range type and an output type. For
/// <c>(double, double)</c> these are exactly <see cref="D3.Interpolate(double, double)"/> and
/// <see cref="D3.InterpolateRound(double, double)"/>; for <c>(object?, object?)</c> exactly
/// <see cref="D3.Interpolate(object?, object?)"/> and <see cref="D3.InterpolateRound(object?, object?)"/>; otherwise the
/// runtime dispatcher with its result converted by <see cref="ScaleValue.Cast{T}"/>.
/// </summary>
internal static class ScaleInterpolate<TRange, TOutput>
{
    public static readonly Func<TRange, TRange, Func<double, TOutput>> Value = CreateValue();

    public static readonly Func<TRange, TRange, Func<double, TOutput>> Round = CreateRound();

    private static Func<TRange, TRange, Func<double, TOutput>> CreateValue()
    {
        if (typeof(TRange) == typeof(double) && typeof(TOutput) == typeof(double))
            return (Func<TRange, TRange, Func<double, TOutput>>)(object)new Func<double, double, Func<double, double>>(D3.Interpolate);
        if (typeof(TRange) == typeof(object) && typeof(TOutput) == typeof(object))
            return (Func<TRange, TRange, Func<double, TOutput>>)(object)new Func<object?, object?, Func<double, object?>>(D3.Interpolate);
        return (a, b) =>
        {
            var f = D3.Interpolate(ScaleValue.Box(a), ScaleValue.Box(b));
            return t => ScaleValue.Cast<TOutput>(f(t));
        };
    }

    private static Func<TRange, TRange, Func<double, TOutput>> CreateRound()
    {
        if (typeof(TRange) == typeof(double) && typeof(TOutput) == typeof(double))
            return (Func<TRange, TRange, Func<double, TOutput>>)(object)new Func<double, double, Func<double, double>>(D3.InterpolateRound);
        if (typeof(TRange) == typeof(object) && typeof(TOutput) == typeof(object))
            return (a, b) =>
            {
                var f = D3.InterpolateRound(ScaleValue.Box(a), ScaleValue.Box(b));
                return t => (TOutput)(object)f(t);
            };
        return (a, b) =>
        {
            var f = D3.InterpolateRound(ScaleValue.Box(a), ScaleValue.Box(b));
            return t => ScaleValue.Cast<TOutput>(f(t));
        };
    }
}

/// <summary>
/// The default interpolator of sequential/diverging scales (JS <c>identity</c>) and the factories their
/// <c>range</c>/<c>rangeRound</c> use (JS <c>interpolate</c> / <c>interpolateRound</c>), typed for the output type.
/// </summary>
internal static class ScaleInterpolator<T>
{
    public static readonly Func<double, T> Identity = typeof(T) == typeof(double)
        ? (Func<double, T>)(object)new Func<double, double>(ScaleContinuous.Identity)
        : t => ScaleValue.Cast<T>(t);

    public static Func<T, T, Func<double, T>> Value => ScaleInterpolate<T, T>.Value;

    public static Func<T, T, Func<double, T>> Round => ScaleInterpolate<T, T>.Round;
}
