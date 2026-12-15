// Port of d3-array/src/sort.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Returns a sorted copy of the given iterable in natural order (not lexicographic like the JS default sort):
    /// non-orderable values (NaN) after orderable ones, null (JS undefined) last.
    /// </summary>
    public static List<T> Sort<T>(IEnumerable<T> values) => Sort(values, (Func<T, T, double>)Ascending);

    /// <summary>
    /// Returns a sorted copy of the given iterable using the specified comparator(a, b); values for which the
    /// comparator is not reflexive (e.g. NaN) are put after the others, and null (JS undefined) values last.
    /// </summary>
    public static List<T> Sort<T>(IEnumerable<T> values, Func<T, T, double> compare)
    {
        if (values is null) throw new ArgumentException("values is not iterable");
        var array = values.ToList();
        ArraySort.JsSort(array, ArraySort.CompareDefined(compare));
        return array;
    }

    /// <summary>
    /// Returns a copy of the given iterable sorted by the natural order of accessor(d) (unlike the comparator form,
    /// null values are not moved to the end; non-orderable keys go last).
    /// </summary>
    public static List<T> Sort<T, TValue>(IEnumerable<T> values, Func<T, TValue> accessor)
    {
        if (values is null) throw new ArgumentException("values is not iterable");
        if (accessor is null) throw new ArgumentException("compare is not a function");
        var array = values.ToList();
        var index = new int[array.Count];
        for (var i = 0; i < index.Length; ++i) index[i] = i;
        var f = array.Select(accessor).ToList();
        ArraySort.TypedSort(index, (i, j) => ArraySort.AscendingDefined(f[i], f[j]));
        return Permute(array, index)!;
    }

    /// <summary>
    /// Returns a copy of the given iterable sorted by several accessors: by the natural order of the first one, ties
    /// broken by the second one, etc.
    /// </summary>
    public static List<T> Sort<T>(IEnumerable<T> values, params Func<T, object?>[] accessors)
    {
        if (values is null) throw new ArgumentException("values is not iterable");
        var array = values.ToList();
        if (accessors.Length == 1) return Sort(array, accessors[0]);
        var index = new int[array.Count];
        for (var i = 0; i < index.Length; ++i) index[i] = i;
        var F = accessors.Select(f => array.Select(f).ToList()).ToList();
        ArraySort.TypedSort(index, (i, j) =>
        {
            foreach (var f in F)
            {
                var c = ArraySort.AscendingDefined(f[i], f[j]);
                if (c != 0) return c;
            }
            return double.NaN; // undefined
        });
        return Permute(array, index)!;
    }
}

internal static class ArraySort
{
    /// <summary>
    /// Port of <c>compareDefined(compare)</c>: wraps a comparator so that values for which the comparator returns
    /// NaN (not reflexive) are ordered after the others.
    /// </summary>
    public static Func<T, T, double> CompareDefined<T>(Func<T, T, double> compare)
    {
        if (compare is null) throw new ArgumentException("compare is not a function");
        if (ArrayBisector.IsAscending(compare)) return AscendingDefined;
        return (a, b) =>
        {
            var x = compare(a, b);
            if (!double.IsNaN(x)) return x;
            return (compare(b, b) == 0 ? 1 : 0) - (compare(a, a) == 0 ? 1 : 0);
        };
    }

    /// <summary>Port of <c>ascendingDefined(a, b)</c>: natural order with null (undefined) and NaN last.</summary>
    public static double AscendingDefined<T>(T a, T b)
    {
        var x = (a is null || !ArrayJs.Ge(a, a) ? 1 : 0) - (b is null || !ArrayJs.Ge(b, b) ? 1 : 0);
        if (x != 0) return x;
        var c = ArrayJs.Compare(a, b);
        return c < 0 ? -1 : c > 0 ? 1 : 0;
    }

    /// <summary>
    /// JS <c>Array.prototype.sort(compare)</c> in place: stable; undefined (C# null) elements are not passed to the
    /// comparator and are moved to the end; a NaN comparator result counts as 0.
    /// </summary>
    public static void JsSort<T>(List<T> array, Func<T, T, double> compare)
    {
        var defined = new List<T>(array.Count);
        var undefinedCount = 0;
        foreach (var value in array)
        {
            if (value is null) ++undefinedCount;
            else defined.Add(value);
        }
        var sorted = StableSort(defined, compare);
        array.Clear();
        array.AddRange(sorted);
        for (var i = 0; i < undefinedCount; ++i) array.Add(default!);
    }

    /// <summary>JS <c>TypedArray.prototype.sort(compare)</c> in place (stable; a NaN comparator result counts as 0).</summary>
    public static void TypedSort<T>(T[] array, Func<T, T, double> compare)
    {
        var sorted = StableSort(array, compare);
        for (var i = 0; i < array.Length; ++i) array[i] = sorted[i];
    }

    private static List<T> StableSort<T>(IEnumerable<T> values, Func<T, T, double> compare)
    {
        // LINQ OrderBy is a stable sort.
        return values.OrderBy(v => v, Comparer<T>.Create((a, b) =>
        {
            var c = compare(a, b);
            return c < 0 ? -1 : c > 0 ? 1 : 0;
        })).ToList();
    }
}
