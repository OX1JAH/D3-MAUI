// Port of d3-array/src/sum.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Returns the sum of the given iterable of numbers (values are coerced to numbers; null (undefined), NaN and
    /// non-numeric values are ignored); 0 if there are no numbers.
    /// </summary>
    public static double Sum<T>(IEnumerable<T> values)
    {
        double sum = 0;
        foreach (var d in values)
        {
            var value = ArrayJs.ToNumber(d);
            if (ArrayJs.Truthy(value))
            {
                sum += value;
            }
        }
        return sum;
    }

    /// <summary>Returns the sum of valueof(d) over the given iterable.</summary>
    public static double Sum<T, TValue>(IEnumerable<T> values, Func<T, TValue> valueof) => Sum(values, ArrayJs.A(valueof));

    /// <summary>Returns the sum of valueof(d, i) over the given iterable.</summary>
    public static double Sum<T, TValue>(IEnumerable<T> values, Func<T, int, TValue> valueof) => Sum(values, ArrayJs.A(valueof));

    /// <summary>Returns the sum of valueof(d, i, values) over the given iterable.</summary>
    public static double Sum<T, TValue>(IEnumerable<T> values, Func<T, int, IEnumerable<T>, TValue> valueof)
    {
        double sum = 0;
        var index = -1;
        foreach (var d in values)
        {
            var value = ArrayJs.ToNumber(valueof(d, ++index, values));
            if (ArrayJs.Truthy(value))
            {
                sum += value;
            }
        }
        return sum;
    }
}
