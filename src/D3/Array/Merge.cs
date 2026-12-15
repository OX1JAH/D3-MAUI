// Port of d3-array/src/merge.js
namespace D3Net;

public static partial class D3
{
    /// <summary>Merges the specified iterable of iterables into a single new list (like a one-level flatten).</summary>
    public static List<T> Merge<T>(IEnumerable<IEnumerable<T>> arrays)
    {
        return ArrayMerge.Flatten(arrays).ToList();
    }
}

internal static class ArrayMerge
{
    public static IEnumerable<T> Flatten<T>(IEnumerable<IEnumerable<T>> arrays)
    {
        foreach (var array in arrays)
        {
            foreach (var value in array) yield return value;
        }
    }
}
