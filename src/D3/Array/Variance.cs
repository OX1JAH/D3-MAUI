// Port of d3-array/src/variance.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Returns an unbiased estimator of the population variance of the given iterable of numbers using Welford's
    /// algorithm; null (JS undefined) if there are fewer than two numbers. Null and NaN values are ignored.
    /// </summary>
    public static double? Variance<T>(IEnumerable<T> values)
    {
        var count = 0;
        double delta;
        double mean = 0;
        double sum = 0;
        foreach (var d in values)
        {
            double value;
            if (d is not null && (value = ArrayJs.ToNumber(d)) >= value)
            {
                delta = value - mean;
                mean += delta / ++count;
                sum += delta * (value - mean);
            }
        }
        if (count > 1) return sum / (count - 1);
        return null;
    }

    /// <summary>Returns the variance of valueof(d) over the given iterable.</summary>
    public static double? Variance<T, TValue>(IEnumerable<T> values, Func<T, TValue> valueof) => Variance(values, ArrayJs.A(valueof));

    /// <summary>Returns the variance of valueof(d, i) over the given iterable.</summary>
    public static double? Variance<T, TValue>(IEnumerable<T> values, Func<T, int, TValue> valueof) => Variance(values, ArrayJs.A(valueof));

    /// <summary>Returns the variance of valueof(d, i, values) over the given iterable.</summary>
    public static double? Variance<T, TValue>(IEnumerable<T> values, Func<T, int, IEnumerable<T>, TValue> valueof)
    {
        var count = 0;
        double delta;
        double mean = 0;
        double sum = 0;
        var index = -1;
        foreach (var d in values)
        {
            var v = valueof(d, ++index, values);
            double value;
            if (v is not null && (value = ArrayJs.ToNumber(v)) >= value)
            {
                delta = value - mean;
                mean += delta / ++count;
                sum += delta * (value - mean);
            }
        }
        if (count > 1) return sum / (count - 1);
        return null;
    }
}
