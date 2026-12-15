// Port of d3-array/src/rank.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Returns a <c>Float64Array</c> (double[]) with the rank of each value in natural order: ties get the same
    /// (lowest) rank; null (undefined) and NaN values get rank NaN.
    /// </summary>
    public static double[] Rank<T>(IEnumerable<T> values) => ArrayRank.Rank(ArrayRank.From(values), Ascending, true);

    /// <summary>Returns the rank of each element by the natural order of accessor(d).</summary>
    public static double[] Rank<T, TValue>(IEnumerable<T> values, Func<T, TValue> valueof) =>
        ArrayRank.Rank(ArrayRank.From(values).Select(valueof).ToList(), Ascending, true);

    /// <summary>Returns the rank of each element according to the specified comparator(a, b).</summary>
    public static double[] Rank<T>(IEnumerable<T> values, Func<T, T, double> valueof) =>
        ArrayRank.Rank(ArrayRank.From(values), valueof, ArrayBisector.IsAscending(valueof));
}

internal static class ArrayRank
{
    public static List<T> From<T>(IEnumerable<T> values)
    {
        if (values is null) throw new ArgumentException("values is not iterable");
        return values.ToList();
    }

    public static double[] Rank<T>(List<T> V, Func<T, T, double> valueof, bool ascending)
    {
        var R = new double[V.Count];
        double compareIndex(int i, int j) => valueof(V[i], V[j]);
        int? k = null;
        var r = 0;
        var values = new int[V.Count];
        for (var i = 0; i < values.Length; ++i) values[i] = i;
        // Risky chaining due to Safari 14 https://github.com/d3/d3-array/issues/123
        ArraySort.TypedSort(values, ascending ? (i, j) => ArraySort.AscendingDefined(V[i], V[j]) : ArraySort.CompareDefined<int>(compareIndex));
        for (var i = 0; i < values.Length; ++i)
        {
            var j = values[i];
            var c = compareIndex(j, k ?? j);
            if (c >= 0)
            {
                if (k is null || c > 0) { k = j; r = i; }
                R[j] = r;
            }
            else
            {
                R[j] = double.NaN;
            }
        }
        return R;
    }
}
