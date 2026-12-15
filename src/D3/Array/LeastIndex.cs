// Port of d3-array/src/leastIndex.js
namespace D3Net;

public static partial class D3
{
    /// <summary>Returns the index of the least element of the given iterable according to natural order; -1 if there is none.</summary>
    public static int LeastIndex<T>(IEnumerable<T> values) => LeastIndex(values, (Func<T, T, double>)Ascending);

    /// <summary>Returns the index of the least element according to the specified comparator(a, b); -1 if there is none.</summary>
    public static int LeastIndex<T>(IEnumerable<T> values, Func<T, T, double> compare)
    {
        T minValue = default!;
        var min = -1;
        var index = -1;
        foreach (var value in values)
        {
            ++index;
            if (min < 0
                ? compare(value, value) == 0
                : compare(value, minValue) < 0)
            {
                minValue = value;
                min = index;
            }
        }
        return min;
    }

    /// <summary>Returns the index of the element whose accessor(d) value is least (same as <c>MinIndex</c>); -1 if there is none.</summary>
    public static int LeastIndex<T, TValue>(IEnumerable<T> values, Func<T, TValue> accessor) => MinIndex(values, accessor);
}
