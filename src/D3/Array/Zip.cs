// Port of d3-array/src/zip.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Returns a list of lists, where the i-th list contains the i-th element from each of the argument lists; the
    /// result is truncated to the shortest argument.
    /// </summary>
    public static List<List<T>> Zip<T>(params IReadOnlyList<T>[] arrays)
    {
        return Transpose(arrays);
    }
}
