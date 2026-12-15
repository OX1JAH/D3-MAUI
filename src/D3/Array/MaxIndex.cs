// Port of d3-array/src/maxIndex.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Returns the index of the maximum value in the given iterable using natural order, ignoring null (undefined),
    /// NaN and unorderable values; -1 if there are none.
    /// </summary>
    public static int MaxIndex<T>(IEnumerable<T> values)
    {
        T max = default!;
        var defined = false;
        var maxIndex = -1;
        var index = -1;
        foreach (var value in values)
        {
            ++index;
            if (value is not null
                && (defined ? ArrayJs.Lt(max, value) : ArrayJs.IsOrderable(value)))
            {
                max = value; maxIndex = index; defined = true;
            }
        }
        return maxIndex;
    }

    /// <summary>Returns the index of the maximum of valueof(d) over the given iterable; -1 if there is none.</summary>
    public static int MaxIndex<T, TValue>(IEnumerable<T> values, Func<T, TValue> valueof) => MaxIndex(values, ArrayJs.A(valueof));

    /// <summary>Returns the index of the maximum of valueof(d, i) over the given iterable; -1 if there is none.</summary>
    public static int MaxIndex<T, TValue>(IEnumerable<T> values, Func<T, int, TValue> valueof) => MaxIndex(values, ArrayJs.A(valueof));

    /// <summary>Returns the index of the maximum of valueof(d, i, values) over the given iterable; -1 if there is none.</summary>
    public static int MaxIndex<T, TValue>(IEnumerable<T> values, Func<T, int, IEnumerable<T>, TValue> valueof)
    {
        TValue max = default!;
        var defined = false;
        var maxIndex = -1;
        var index = -1;
        foreach (var d in values)
        {
            var value = valueof(d, ++index, values);
            if (value is not null
                && (defined ? ArrayJs.Lt(max, value) : ArrayJs.IsOrderable(value)))
            {
                max = value; maxIndex = index; defined = true;
            }
        }
        return maxIndex;
    }
}
