// Port of d3-array/src/array.js
namespace D3Net;

/// <summary>Port of array.js (<c>Array.prototype.slice</c> / <c>map</c> shortcuts).</summary>
internal static class ArrayArray
{
    /// <summary>JS <c>slice.call(array)</c>: a shallow copy as a new array.</summary>
    public static T[] Slice<T>(IEnumerable<T> array) => array.ToArray();

    /// <summary>JS <c>map.call(array, f)</c>.</summary>
    public static List<TResult> Map<T, TResult>(IEnumerable<T> array, Func<T, int, TResult> f) => array.Select(f).ToList();
}
