// Port of d3-interpolate/src/array.js
using System.Collections;
using System.Numerics;

namespace D3Net;

internal static class InterpolateArrayHelpers
{
    // export function genericArray(a, b) {
    //   var nb = b ? b.length : 0, na = a ? Math.min(nb, a.length) : 0, x = new Array(na), c = new Array(nb), i;
    //   for (i = 0; i < na; ++i) x[i] = value(a[i], b[i]);
    //   for (; i < nb; ++i) c[i] = b[i];
    //   return function(t) { for (i = 0; i < na; ++i) c[i] = x[i](t); return c; };
    // }
    public static Func<double, object?[]> GenericArray(IList? a, IList? b)
    {
        int nb = b is not null ? b.Count : 0,
            na = a is not null ? Math.Min(nb, a.Count) : 0,
            i;
        var x = new Func<double, object?>[na];
        var c = new object?[nb];
        for (i = 0; i < na; ++i) x[i] = InterpolateValue.Value(a![i], b![i]);
        for (; i < nb; ++i) c[i] = b![i];
        return t =>
        {
            for (int j = 0; j < na; ++j) c[j] = x[j](t);
            return c;
        };
    }
}

public static partial class D3
{
    /// <summary>
    /// Returns an interpolator between the two arrays a and b (JS <c>d3.interpolateArray(a, b)</c>). If b is a typed
    /// array (<c>double[]</c>, <c>float[]</c>, <c>int[]</c>, <c>uint[]</c>, <c>short[]</c>, <c>ushort[]</c>,
    /// <c>sbyte[]</c>, <c>byte[]</c>) this is <see cref="InterpolateNumberArray{T}(IList?, T[])"/> and the result has
    /// b's type. Otherwise the result is an <c>object?[]</c> of b's length: the first min(a.length, b.length)
    /// elements are interpolated with <see cref="Interpolate(object?, object?)"/>, the rest are b's elements. As in
    /// JS, the <b>same</b> result array is returned on every call. A null a or b is an empty array.
    /// </summary>
    public static Func<double, IList> InterpolateArray(IList? a, IList? b)
    {
        if (InterpolateValue.IsNumberArray(b))
        {
            var f = InterpolateValue.Value(a, b);
            return t => (IList)f(t)!;
        }
        return InterpolateArrayHelpers.GenericArray(a, b);
    }

    /// <summary>
    /// <see cref="InterpolateArray(IList?, IList?)"/> for a typed array b, with a typed result: same as
    /// <see cref="InterpolateNumberArray{T}(IList?, T[])"/>.
    /// </summary>
    public static Func<double, T[]> InterpolateArray<T>(IList? a, T[] b) where T : unmanaged, INumberBase<T> =>
        InterpolateNumberArrayHelpers.NumberArray(a, b);
}
