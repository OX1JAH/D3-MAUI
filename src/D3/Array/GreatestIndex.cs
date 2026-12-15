// Port of d3-array/src/greatestIndex.js
namespace D3Net;

public static partial class D3
{
    /// <summary>Returns the index of the greatest element of the given iterable according to natural order; -1 if there is none.</summary>
    public static int GreatestIndex<T>(IEnumerable<T> values) => GreatestIndex(values, (Func<T, T, double>)Ascending);

    /// <summary>Returns the index of the greatest element according to the specified comparator(a, b); -1 if there is none.</summary>
    public static int GreatestIndex<T>(IEnumerable<T> values, Func<T, T, double> compare)
    {
        T maxValue = default!;
        var max = -1;
        var index = -1;
        foreach (var value in values)
        {
            ++index;
            if (max < 0
                ? compare(value, value) == 0
                : compare(value, maxValue) > 0)
            {
                maxValue = value;
                max = index;
            }
        }
        return max;
    }

    /// <summary>Returns the index of the element whose accessor(d) value is greatest (same as <c>MaxIndex</c>); -1 if there is none.</summary>
    public static int GreatestIndex<T, TValue>(IEnumerable<T> values, Func<T, TValue> accessor) => MaxIndex(values, accessor);
}
