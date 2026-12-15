// Port of d3-array/src/mean.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Returns the mean of the given iterable of numbers (values are coerced to numbers; null (undefined) and NaN are
    /// ignored); null (JS undefined) if there are no numbers.
    /// </summary>
    public static double? Mean<T>(IEnumerable<T> values)
    {
        var count = 0;
        double sum = 0;
        foreach (var d in values)
        {
            double value;
            if (d is not null && (value = ArrayJs.ToNumber(d)) >= value)
            {
                ++count; sum += value;
            }
        }
        if (count != 0) return sum / count;
        return null;
    }

    /// <summary>Returns the mean of valueof(d) over the given iterable; null (JS undefined) if there are no numbers.</summary>
    public static double? Mean<T, TValue>(IEnumerable<T> values, Func<T, TValue> valueof) => Mean(values, ArrayJs.A(valueof));

    /// <summary>Returns the mean of valueof(d, i) over the given iterable; null (JS undefined) if there are no numbers.</summary>
    public static double? Mean<T, TValue>(IEnumerable<T> values, Func<T, int, TValue> valueof) => Mean(values, ArrayJs.A(valueof));

    /// <summary>Returns the mean of valueof(d, i, values) over the given iterable; null (JS undefined) if there are no numbers.</summary>
    public static double? Mean<T, TValue>(IEnumerable<T> values, Func<T, int, IEnumerable<T>, TValue> valueof)
    {
        var count = 0;
        double sum = 0;
        var index = -1;
        foreach (var d in values)
        {
            var v = valueof(d, ++index, values);
            double value;
            if (v is not null && (value = ArrayJs.ToNumber(v)) >= value)
            {
                ++count; sum += value;
            }
        }
        if (count != 0) return sum / count;
        return null;
    }
}
