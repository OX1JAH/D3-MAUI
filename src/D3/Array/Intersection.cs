// Port of d3-array/src/intersection.js
namespace D3Net;

public static partial class D3
{
    /// <summary>Returns a new InternSet containing every (distinct) value that appears in all of the given iterables, in the order of values.</summary>
    public static InternSet<T> Intersection<T>(IEnumerable<T> values, params IEnumerable<T>[] others)
    {
        var set = new InternSet<T>(values);
        var sets = others.Select(ArrayIntersection.Set).ToArray();
        foreach (var value in set)
        {
            foreach (var other in sets)
            {
                if (!other.Has(value))
                {
                    set.Delete(value);
                    break;
                }
            }
        }
        return set;
    }
}

internal static class ArrayIntersection
{
    public static InternSet<T> Set<T>(IEnumerable<T> values) => values as InternSet<T> ?? new InternSet<T>(values);
}
