// Port of d3-array/src/groupSort.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Groups the specified iterable of elements according to the given key function, sorts the groups by the
    /// natural order of reduce(group) (ties broken by the natural order of the keys), and returns the sorted keys.
    /// </summary>
    public static List<K> GroupSort<T, K, R>(IEnumerable<T> values, Func<List<T>, R> reduce, Func<T, K> key)
    {
        return Sort(ArrayGroup.Entries(Rollup(values, reduce, key)), ((K, R) a, (K, R) b) =>
            ArrayGroupSort.Or(Ascending(a.Item2, b.Item2), () => Ascending(a.Item1, b.Item1)))
            .Select(e => e.Item1).ToList();
    }

    /// <summary>
    /// Groups the specified iterable of elements according to the given key function, sorts the groups using the
    /// comparator(groupA, groupB) (ties broken by the natural order of the keys), and returns the sorted keys.
    /// </summary>
    public static List<K> GroupSort<T, K>(IEnumerable<T> values, Func<List<T>, List<T>, double> reduce, Func<T, K> key)
    {
        return Sort(ArrayGroup.Entries(Group(values, key)), ((K, List<T>) a, (K, List<T>) b) =>
            ArrayGroupSort.Or(reduce(a.Item2, b.Item2), () => Ascending(a.Item1, b.Item1)))
            .Select(e => e.Item1).ToList();
    }
}

internal static class ArrayGroupSort
{
    /// <summary>JS <c>x || y()</c> for numbers.</summary>
    public static double Or(double x, Func<double> y) => ArrayJs.Truthy(x) ? x : y();
}
