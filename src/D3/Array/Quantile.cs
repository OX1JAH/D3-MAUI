// Port of d3-array/src/quantile.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Returns the p-quantile of the given iterable of numbers, where p is in [0, 1], using the R-7 method (values are
    /// coerced to numbers; null and NaN are ignored; the input need not be sorted). Null (JS undefined) if there are
    /// no numbers or p is NaN.
    /// </summary>
    public static double? Quantile<T>(IEnumerable<T> values, double p) => ArrayQuantile.Quantile(ArrayNumber.Numbers(values), p);

    /// <summary>Returns the p-quantile of valueof(d) over the given iterable.</summary>
    public static double? Quantile<T, TValue>(IEnumerable<T> values, double p, Func<T, TValue> valueof) =>
        ArrayQuantile.Quantile(ArrayNumber.Numbers(values, ArrayJs.A(valueof)), p);

    /// <summary>Returns the p-quantile of valueof(d, i) over the given iterable.</summary>
    public static double? Quantile<T, TValue>(IEnumerable<T> values, double p, Func<T, int, TValue> valueof) =>
        ArrayQuantile.Quantile(ArrayNumber.Numbers(values, ArrayJs.A(valueof)), p);

    /// <summary>Returns the p-quantile of valueof(d, i, values) over the given iterable.</summary>
    public static double? Quantile<T, TValue>(IEnumerable<T> values, double p, Func<T, int, IEnumerable<T>, TValue> valueof) =>
        ArrayQuantile.Quantile(ArrayNumber.Numbers(values, valueof), p);

    /// <summary>
    /// Like <see cref="Quantile{T}(IEnumerable{T}, double)"/>, but expects the input to be a sorted list of values
    /// (not checked; null and NaN are not ignored).
    /// </summary>
    public static double? QuantileSorted<T>(IReadOnlyList<T> values, double p) =>
        ArrayQuantile.QuantileSorted(values, p, (d, _, _) => ArrayNumber.Number(d));

    /// <summary>Like <see cref="QuantileSorted{T}(IReadOnlyList{T}, double)"/> using valueof(d) (the values must be sorted by it).</summary>
    public static double? QuantileSorted<T, TValue>(IReadOnlyList<T> values, double p, Func<T, TValue> valueof) =>
        ArrayQuantile.QuantileSorted(values, p, (d, _, _) => valueof(d));

    /// <summary>Like <see cref="QuantileSorted{T}(IReadOnlyList{T}, double)"/> using valueof(d, i).</summary>
    public static double? QuantileSorted<T, TValue>(IReadOnlyList<T> values, double p, Func<T, int, TValue> valueof) =>
        ArrayQuantile.QuantileSorted(values, p, (d, i, _) => valueof(d, i));

    /// <summary>Like <see cref="QuantileSorted{T}(IReadOnlyList{T}, double)"/> using valueof(d, i, values).</summary>
    public static double? QuantileSorted<T, TValue>(IReadOnlyList<T> values, double p, Func<T, int, IReadOnlyList<T>, TValue> valueof) =>
        ArrayQuantile.QuantileSorted(values, p, valueof);

    /// <summary>
    /// Like <see cref="Quantile{T}(IEnumerable{T}, double)"/>, but returns the index of the element closest to the
    /// quantile (-1 for no numbers; null (JS undefined) if p is NaN).
    /// </summary>
    public static int? QuantileIndex<T>(IEnumerable<T> values, double p) =>
        ArrayQuantile.QuantileIndex(ArrayJs.AsList(values), p, (d, _, _) => d);

    /// <summary>Like <see cref="QuantileIndex{T}(IEnumerable{T}, double)"/> using valueof(d).</summary>
    public static int? QuantileIndex<T, TValue>(IEnumerable<T> values, double p, Func<T, TValue> valueof) =>
        ArrayQuantile.QuantileIndex(ArrayJs.AsList(values), p, (d, _, _) => valueof(d));

    /// <summary>Like <see cref="QuantileIndex{T}(IEnumerable{T}, double)"/> using valueof(d, i).</summary>
    public static int? QuantileIndex<T, TValue>(IEnumerable<T> values, double p, Func<T, int, TValue> valueof) =>
        ArrayQuantile.QuantileIndex(ArrayJs.AsList(values), p, (d, i, _) => valueof(d, i));

    /// <summary>Like <see cref="QuantileIndex{T}(IEnumerable{T}, double)"/> using valueof(d, i, values).</summary>
    public static int? QuantileIndex<T, TValue>(IEnumerable<T> values, double p, Func<T, int, IEnumerable<T>, TValue> valueof)
    {
        var list = ArrayJs.AsList(values);
        return ArrayQuantile.QuantileIndex(list, p, (d, i, _) => valueof(d, i, values));
    }
}

internal static class ArrayQuantile
{
    public static double? Quantile(IEnumerable<double> numbers, double p)
    {
        var values = numbers.ToArray();
        int n;
        if ((n = values.Length) == 0 || double.IsNaN(p)) return null;
        if (p <= 0 || n < 2) return Min(values, 0, n);
        if (p >= 1) return Max(values, 0, n);
        double i = (n - 1) * p,
            i0 = Math.Floor(i),
            value0 = Max(D3.Quickselect(values, i0), 0, (int)i0 + 1),
            value1 = Min(values, (int)i0 + 1, n);
        return value0 + (value1 - value0) * (i - i0);
    }

    public static double? QuantileSorted<T, TValue>(IReadOnlyList<T> values, double p, Func<T, int, IReadOnlyList<T>, TValue> valueof)
    {
        int n;
        if ((n = values.Count) == 0 || double.IsNaN(p)) return null;
        if (p <= 0 || n < 2) return ArrayJs.ToNumber(valueof(values[0], 0, values));
        if (p >= 1) return ArrayJs.ToNumber(valueof(values[n - 1], n - 1, values));
        double i = (n - 1) * p,
            i0 = Math.Floor(i),
            value0 = ArrayJs.ToNumber(valueof(values[(int)i0], (int)i0, values)),
            value1 = ArrayJs.ToNumber(valueof(values[(int)i0 + 1], (int)i0 + 1, values));
        return value0 + (value1 - value0) * (i - i0);
    }

    public static int? QuantileIndex<T, TValue>(IReadOnlyList<T> values, double p, Func<T, int, IReadOnlyList<T>, TValue> valueof)
    {
        if (double.IsNaN(p)) return null;
        var numbers = new double[values.Count];
        for (var k = 0; k < numbers.Length; ++k) numbers[k] = ArrayNumber.Number(valueof(values[k], k, values));
        if (p <= 0) return D3.MinIndex(numbers);
        if (p >= 1) return D3.MaxIndex(numbers);
        var index = new int[values.Count];
        for (var k = 0; k < index.Length; ++k) index[k] = k;
        var j = numbers.Length - 1;
        var i = Math.Floor(j * p);
        D3.Quickselect(index, i, 0, j, (a, b) => ArraySort.AscendingDefined(numbers[a], numbers[b]));
        // i = greatest(index.subarray(0, i + 1), (i) => numbers[i]);
        int? g = null;
        double gValue = 0;
        for (var k = 0; k < (int)i + 1; ++k)
        {
            var element = index[k];
            var value = numbers[element];
            if (g is not null
                ? D3.Ascending(value, gValue) > 0
                : D3.Ascending(value, value) == 0)
            {
                g = element;
                gValue = value;
            }
        }
        return g >= 0 ? g : -1;
    }

    // max(values) / min(values) over a subarray of finite-or-infinite numbers (no NaN after numbers()).
    private static double Max(double[] values, int start, int end)
    {
        double? max = null;
        for (var k = start; k < end; ++k)
        {
            var value = values[k];
            if (max < value || (max is null && !double.IsNaN(value))) max = value;
        }
        return max ?? double.NaN;
    }

    private static double Min(double[] values, int start, int end)
    {
        double? min = null;
        for (var k = start; k < end; ++k)
        {
            var value = values[k];
            if (min > value || (min is null && !double.IsNaN(value))) min = value;
        }
        return min ?? double.NaN;
    }
}
