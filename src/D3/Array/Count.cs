// Port of d3-array/src/count.js
namespace D3Net;

public static partial class D3
{
    /// <summary>Returns the number of valid number values (not null, NaN or undefined) in the given iterable (values are coerced to numbers).</summary>
    public static int Count<T>(IEnumerable<T> values)
    {
        var count = 0;
        foreach (var value in values)
        {
            double v;
            if (value is not null && (v = ArrayJs.ToNumber(value)) >= v)
            {
                ++count;
            }
        }
        return count;
    }

    /// <summary>Returns the number of valid numbers among valueof(d) for the given iterable.</summary>
    public static int Count<T, TValue>(IEnumerable<T> values, Func<T, TValue> valueof) => Count(values, ArrayJs.A(valueof));

    /// <summary>Returns the number of valid numbers among valueof(d, i) for the given iterable.</summary>
    public static int Count<T, TValue>(IEnumerable<T> values, Func<T, int, TValue> valueof) => Count(values, ArrayJs.A(valueof));

    /// <summary>Returns the number of valid numbers among valueof(d, i, values) for the given iterable.</summary>
    public static int Count<T, TValue>(IEnumerable<T> values, Func<T, int, IEnumerable<T>, TValue> valueof)
    {
        var count = 0;
        var index = -1;
        foreach (var d in values)
        {
            var value = valueof(d, ++index, values);
            double v;
            if (value is not null && (v = ArrayJs.ToNumber(value)) >= v)
            {
                ++count;
            }
        }
        return count;
    }
}
