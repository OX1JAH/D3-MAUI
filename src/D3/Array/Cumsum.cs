// Port of d3-array/src/cumsum.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Returns the cumulative sum of the given iterable of numbers, as a <c>Float64Array</c> (double[]) of the same
    /// length. Values are coerced to numbers; null (undefined) and NaN count as zero.
    /// </summary>
    public static double[] Cumsum<T>(IEnumerable<T> values)
    {
        double sum = 0;
        return values.Select(v => sum += ArrayCumsum.OrZero(ArrayJs.ToNumber(v))).ToArray();
    }

    /// <summary>Returns the cumulative sum of valueof(d) over the given iterable.</summary>
    public static double[] Cumsum<T, TValue>(IEnumerable<T> values, Func<T, TValue> valueof) => Cumsum(values, ArrayJs.A(valueof));

    /// <summary>Returns the cumulative sum of valueof(d, i) over the given iterable.</summary>
    public static double[] Cumsum<T, TValue>(IEnumerable<T> values, Func<T, int, TValue> valueof) => Cumsum(values, ArrayJs.A(valueof));

    /// <summary>Returns the cumulative sum of valueof(d, i, values) over the given iterable.</summary>
    public static double[] Cumsum<T, TValue>(IEnumerable<T> values, Func<T, int, IEnumerable<T>, TValue> valueof)
    {
        double sum = 0;
        var index = 0;
        return values.Select(v => sum += ArrayCumsum.OrZero(ArrayJs.ToNumber(valueof(v, index++, values)))).ToArray();
    }
}

internal static class ArrayCumsum
{
    /// <summary>JS <c>x || 0</c> for a number.</summary>
    public static double OrZero(double x) => ArrayJs.Truthy(x) ? x : 0;
}
