// Port of d3-interpolate/src/discrete.js
namespace D3Net;

internal static class InterpolateDiscreteHelpers
{
    // return range[Math.max(0, Math.min(n - 1, Math.floor(t * n)))];  — undefined (here: found = false) when the
    // index is NaN or the range is empty.
    public static Func<double, (bool found, T value)> Discrete<T>(IReadOnlyList<T> range)
    {
        double n = range.Count;
        return t =>
        {
            var i = Js.Max(0, Js.Min(n - 1, Math.Floor(t * n)));
            return i >= 0 && i < range.Count ? (true, range[(int)i]) : (false, default!);
        };
    }
}

public static partial class D3
{
    /// <summary>
    /// Returns a discrete interpolator for the given array of values: t in [0, 1) is split into equal bands, one per
    /// value (t below 0 gives the first, t ≥ 1 the last). For t = NaN or an empty range JS returns undefined; here
    /// that is <c>default(T)</c> (null for reference types; use the <c>double</c> overload to tell it apart for
    /// numbers). (JS <c>d3.interpolateDiscrete(values)</c>.)
    /// </summary>
    public static Func<double, T?> InterpolateDiscrete<T>(IReadOnlyList<T> range)
    {
        var i = InterpolateDiscreteHelpers.Discrete(range);
        return t => i(t).value;
    }

    /// <summary>
    /// <see cref="InterpolateDiscrete{T}(IReadOnlyList{T})"/> for numbers; null stands for JS undefined (t = NaN or
    /// an empty range).
    /// </summary>
    public static Func<double, double?> InterpolateDiscrete(IReadOnlyList<double> range)
    {
        var i = InterpolateDiscreteHelpers.Discrete(range);
        return t => i(t) is (true, var v) ? v : null;
    }
}
