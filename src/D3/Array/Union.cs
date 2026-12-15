// Port of d3-array/src/union.js
namespace D3Net;

public static partial class D3
{
    /// <summary>Returns a new InternSet containing every (distinct) value that appears in any of the given iterables, in order of first occurrence.</summary>
    public static InternSet<T> Union<T>(params IEnumerable<T>[] others)
    {
        var set = new InternSet<T>();
        foreach (var other in others)
        {
            foreach (var o in other)
            {
                set.Add(o);
            }
        }
        return set;
    }
}
