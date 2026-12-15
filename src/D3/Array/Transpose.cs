// Port of d3-array/src/transpose.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Uses the zip operator as a two-dimensional matrix transpose: returns a list of rows where row i contains the
    /// i-th element of each input row; extra elements of longer rows are ignored.
    /// </summary>
    public static List<List<T>> Transpose<T>(IReadOnlyList<IReadOnlyList<T>> matrix)
    {
        int n;
        if ((n = matrix.Count) == 0) return [];
        var m = (int)Min(matrix, (IReadOnlyList<T> d) => ArrayTranspose.Length(d))!.Value;
        var transpose = new List<List<T>>(m);
        for (var i = -1; ++i < m;)
        {
            var row = new List<T>(n);
            transpose.Add(row);
            for (var j = -1; ++j < n;)
            {
                row.Add(matrix[j][i]);
            }
        }
        return transpose;
    }
}

internal static class ArrayTranspose
{
    public static int Length<T>(IReadOnlyList<T> d) => d.Count;
}
