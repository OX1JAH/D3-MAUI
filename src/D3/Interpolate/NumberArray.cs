// Port of d3-interpolate/src/numberArray.js
using System.Collections;
using System.Numerics;

namespace D3Net;

internal static class InterpolateNumberArrayHelpers
{
    // export default function(a, b) {
    //   if (!b) b = [];
    //   var n = a ? Math.min(b.length, a.length) : 0, c = b.slice(), i;
    //   return function(t) {
    //     for (i = 0; i < n; ++i) c[i] = a[i] * (1 - t) + b[i] * t;
    //     return c;
    //   };
    // }
    public static Func<double, T[]> NumberArray<T>(IList? a, T[]? b) where T : unmanaged, INumberBase<T>
    {
        b ??= [];
        var store = Store<T>();
        int n = a is not null ? Math.Min(b.Length, a.Count) : 0;
        var c = (T[])b.Clone();
        var bb = b;
        if (a is double[] ad)
        {
            return t =>
            {
                for (int i = 0; i < n; ++i) c[i] = store(ad[i] * (1 - t) + double.CreateTruncating(bb[i]) * t);
                return c;
            };
        }
        return t =>
        {
            for (int i = 0; i < n; ++i) c[i] = store(InterpolateValue.ToNumber(a![i]) * (1 - t) + double.CreateTruncating(bb[i]) * t);
            return c;
        };
    }

    /// <summary>The typed-array element store conversion (ECMAScript NumericToRawBytes: ToInt32, ToUint8, … or fround).</summary>
    private static Func<double, T> Store<T>()
    {
        object f = typeof(T) switch
        {
            var x when x == typeof(double) => (Func<double, double>)(v => v),
            var x when x == typeof(float) => (Func<double, float>)(v => (float)v),
            var x when x == typeof(int) => (Func<double, int>)(v => Js.ToInt32(v)),
            var x when x == typeof(uint) => (Func<double, uint>)(v => Js.ToUint32(v)),
            var x when x == typeof(short) => (Func<double, short>)(v => unchecked((short)Js.ToInt32(v))),
            var x when x == typeof(ushort) => (Func<double, ushort>)(v => Js.ToUint16(v)),
            var x when x == typeof(sbyte) => (Func<double, sbyte>)(v => unchecked((sbyte)Js.ToInt32(v))),
            var x when x == typeof(byte) => (Func<double, byte>)(v => unchecked((byte)Js.ToInt32(v))),
            _ => throw new ArgumentException($"{typeof(T).Name}[] is not a supported typed array (double, float, int, uint, short, ushort, sbyte, byte)."),
        };
        return (Func<double, T>)f;
    }
}

public static partial class D3
{
    /// <summary>
    /// Returns an interpolator between the two arrays of numbers a and b. The result is a copy of b (same element
    /// type, e.g. <c>double[]</c> for Float64Array, <c>byte[]</c> for Uint8Array) whose first min(a.length,
    /// b.length) elements are <c>a[i] * (1 - t) + b[i] * t</c>, stored with JS typed-array conversion (fround,
    /// ToInt32, ToUint8 …). As in JS, the <b>same</b> result array is returned on every call, and a and b are read
    /// live on each call. A null a or b is an empty array. Elements of a are coerced like JS unary plus.
    /// (JS <c>d3.interpolateNumberArray(a, b)</c>.)
    /// </summary>
    public static Func<double, T[]> InterpolateNumberArray<T>(IList? a, T[]? b) where T : unmanaged, INumberBase<T> =>
        InterpolateNumberArrayHelpers.NumberArray(a, b);
}
