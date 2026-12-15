// Port of d3-interpolate/src/piecewise.js
namespace D3Net;

internal static class InterpolatePiecewiseHelpers
{
    // export default function piecewise(interpolate, values) {
    //   if (values === undefined) values = interpolate, interpolate = value;
    //   var i = 0, n = values.length - 1, v = values[0], I = new Array(n < 0 ? 0 : n);
    //   while (i < n) I[i] = interpolate(v, v = values[++i]);
    //   return function(t) {
    //     var i = Math.max(0, Math.min(n - 1, Math.floor(t *= n)));
    //     return I[i](t - i);
    //   };
    // }
    public static Func<double, TOut> Piecewise<T, TOut>(Func<T, T, Func<double, TOut>> interpolate, IReadOnlyList<T> values)
    {
        int i = 0, n = values.Count - 1;
        var v = values.Count > 0 ? values[0] : default!;
        var I = new Func<double, TOut>[n < 0 ? 0 : n];
        while (i < n) I[i] = interpolate(v, v = values[++i]);
        return t =>
        {
            var k = Js.Max(0, Js.Min(n - 1, Math.Floor(t *= n)));
            if (!(k >= 0 && k < I.Length)) throw new InvalidOperationException("I[i] is not a function");
            return I[(int)k](t - k);
        };
    }
}

public static partial class D3
{
    /// <summary>
    /// Returns a piecewise interpolator, composing interpolators for each adjacent pair of values: the returned
    /// interpolator maps t in [0, 1 / (n - 1)] to <c>interpolate(values[0], values[1])</c>, and so on. Calling it
    /// with fewer than two values (or t = NaN) throws, like JS ("I[i] is not a function").
    /// (JS <c>d3.piecewise(interpolate, values)</c>.)
    /// </summary>
    public static Func<double, TOut> Piecewise<T, TOut>(Func<T, T, Func<double, TOut>> interpolate, IReadOnlyList<T> values) =>
        InterpolatePiecewiseHelpers.Piecewise(interpolate, values);

    /// <summary>
    /// JS <c>d3.piecewise(values)</c>: a piecewise interpolator using <see cref="Interpolate(object?, object?)"/>
    /// between adjacent values.
    /// </summary>
    public static Func<double, object?> Piecewise(IReadOnlyList<object?> values) =>
        InterpolatePiecewiseHelpers.Piecewise<object?, object?>(InterpolateValue.Value, values);

    /// <summary>JS <c>d3.piecewise(values)</c> for numbers (the default interpolator on numbers is interpolateNumber).</summary>
    public static Func<double, double> Piecewise(IReadOnlyList<double> values) =>
        InterpolatePiecewiseHelpers.Piecewise<double, double>(InterpolateNumberHelpers.Number, values);

    /// <summary>
    /// JS <c>d3.piecewise(values)</c> for strings (the default interpolator on strings: RGB if the end is a color,
    /// otherwise the string interpolator).
    /// </summary>
    public static Func<double, string?> Piecewise(IReadOnlyList<string?> values) =>
        InterpolatePiecewiseHelpers.Piecewise<string?, string?>(Interpolate, values);
}
