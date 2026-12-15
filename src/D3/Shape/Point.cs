// Port of d3-shape/src/point.js
namespace D3Net;

/// <summary>
/// Internal helpers of d3-shape/src/point.js: the default x and y accessors <c>p =&gt; p[0]</c> and
/// <c>p =&gt; p[1]</c>, applied to an arbitrary datum at run time (the JS accessors index any object).
/// </summary>
internal static class ShapePoint
{
    // export function x(p) { return p[0]; }
    internal static double X(object? p) => Index(p, 0);

    // export function y(p) { return p[1]; }
    internal static double Y(object? p) => Index(p, 1);

    /// <summary>
    /// JS <c>+p[i]</c> for the C# shapes a JS point can take: <c>double[]</c> and any <c>IReadOnlyList&lt;double&gt;</c>
    /// (including <see cref="SeriesPoint"/>), lists of <c>double?</c> or <c>object?</c> (C# null = JS undefined → NaN),
    /// value tuples <c>(double, double)</c>, strings (character i), and dictionaries keyed by "0"/"1" (JS objects such
    /// as <c>{0: 1, y: 2}</c>). A missing element is JS <c>undefined</c> → NaN; a null datum throws like JS
    /// (<c>Cannot read properties of undefined</c>).
    /// </summary>
    internal static double Index(object? p, int i) => p switch
    {
        null => throw new InvalidOperationException($"Cannot read properties of undefined (reading '{i}')"),
        double[] a => i < a.Length ? a[i] : double.NaN,
        IReadOnlyList<double> l => i < l.Count ? l[i] : double.NaN,
        IReadOnlyList<double?> l => i < l.Count ? l[i] ?? double.NaN : double.NaN,
        ValueTuple<double, double> t => i == 0 ? t.Item1 : t.Item2,
        string s => i < s.Length ? Js.ToNumber(s[i].ToString()) : double.NaN,
        IReadOnlyDictionary<string, double> m => m.TryGetValue(i == 0 ? "0" : "1", out double v) ? v : double.NaN,
        IReadOnlyDictionary<string, double?> m => m.TryGetValue(i == 0 ? "0" : "1", out double? v) ? v ?? double.NaN : double.NaN,
        IReadOnlyDictionary<string, object?> m => m.TryGetValue(i == 0 ? "0" : "1", out object? v) ? Coerce(v) : double.NaN,
        IReadOnlyList<object?> l => i < l.Count ? Coerce(l[i]) : double.NaN,
        System.Collections.IList l => i < l.Count ? Coerce(l[i]) : double.NaN,
        _ => double.NaN,
    };

    // JS unary + where C# null stands for JS undefined (→ NaN).
    private static double Coerce(object? v) => v is null ? double.NaN : Js.ToNumber(v);
}

/// <summary>The shared default accessors <c>pointX</c>/<c>pointY</c> as delegates of the generators' accessor type
/// (one instance per datum type, so that two generators report the same default accessor, as in JS).</summary>
internal static class ShapePoint<T>
{
    internal static readonly Func<T, int, IReadOnlyList<T>, double> X = (d, _, _) => ShapePoint.X(d);
    internal static readonly Func<T, int, IReadOnlyList<T>, double> Y = (d, _, _) => ShapePoint.Y(d);
    internal static readonly Func<T, int, double> X2 = (d, _) => ShapePoint.X(d);
    internal static readonly Func<T, int, double> Y2 = (d, _) => ShapePoint.Y(d);
}
