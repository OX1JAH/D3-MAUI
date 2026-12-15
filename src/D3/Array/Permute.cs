// Port of d3-array/src/permute.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Returns a list of the elements of source at the given keys (indexes), in order; an index outside the source
    /// yields default (JS undefined).
    /// </summary>
    public static List<T?> Permute<T>(IReadOnlyList<T> source, IEnumerable<int> keys)
    {
        return keys.Select(key => key >= 0 && key < source.Count ? source[key] : default).ToList();
    }

    /// <summary>
    /// Returns a list of the values of the source object (a dictionary) at the given keys, in order; a missing key
    /// yields default (JS undefined).
    /// </summary>
    public static List<TValue?> Permute<TKey, TValue>(IReadOnlyDictionary<TKey, TValue> source, IEnumerable<TKey> keys)
    {
        return keys.Select(key => source.TryGetValue(key, out var value) ? value : default).ToList();
    }
}
