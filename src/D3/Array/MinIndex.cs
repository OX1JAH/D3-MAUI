// Port of d3-array/src/minIndex.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Returns the index of the minimum value in the given iterable using natural order, ignoring null (undefined),
    /// NaN and unorderable values; -1 if there are none.
    /// </summary>
    public static int MinIndex<T>(IEnumerable<T> values)
    {
        T min = default!;
        var defined = false;
        var minIndex = -1;
        var index = -1;
        foreach (var value in values)
        {
            ++index;
            if (value is not null
                && (defined ? ArrayJs.Gt(min, value) : ArrayJs.IsOrderable(value)))
            {
                min = value; minIndex = index; defined = true;
            }
        }
        return minIndex;
    }

    /// <summary>Returns the index of the minimum of valueof(d) over the given iterable; -1 if there is none.</summary>
    public static int MinIndex<T, TValue>(IEnumerable<T> values, Func<T, TValue> valueof) => MinIndex(values, ArrayJs.A(valueof));

    /// <summary>Returns the index of the minimum of valueof(d, i) over the given iterable; -1 if there is none.</summary>
    public static int MinIndex<T, TValue>(IEnumerable<T> values, Func<T, int, TValue> valueof) => MinIndex(values, ArrayJs.A(valueof));

    /// <summary>Returns the index of the minimum of valueof(d, i, values) over the given iterable; -1 if there is none.</summary>
    public static int MinIndex<T, TValue>(IEnumerable<T> values, Func<T, int, IEnumerable<T>, TValue> valueof)
    {
        TValue min = default!;
        var defined = false;
        var minIndex = -1;
        var index = -1;
        foreach (var d in values)
        {
            var value = valueof(d, ++index, values);
            if (value is not null
                && (defined ? ArrayJs.Gt(min, value) : ArrayJs.IsOrderable(value)))
            {
                min = value; minIndex = index; defined = true;
            }
        }
        return minIndex;
    }
}
