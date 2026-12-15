// Port of d3-shape/src/array.js
namespace D3Net;

/// <summary>Internal helpers of d3-shape/src/array.js.</summary>
internal static class ShapeArray
{
    // export default function(x) { return typeof x === "object" && "length" in x ? x : Array.from(x); }
    /// <summary>Returns <paramref name="x"/> itself when it is already an indexable list (JS array-like); otherwise
    /// materializes it (JS <c>Array.from</c>).</summary>
    internal static IReadOnlyList<T> From<T>(IEnumerable<T> x) => x as IReadOnlyList<T> ?? x.ToList();

    // export var slice = Array.prototype.slice;  (used by link.js to copy `arguments`; see Link.cs)
}
