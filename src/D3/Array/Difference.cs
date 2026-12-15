// Port of d3-array/src/difference.js
namespace D3Net;

public static partial class D3
{
    /// <summary>Returns a new InternSet containing every value in values that is not in any of the others iterables.</summary>
    public static InternSet<T> Difference<T>(IEnumerable<T> values, params IEnumerable<T>[] others)
    {
        var set = new InternSet<T>(values);
        foreach (var other in others)
        {
            foreach (var value in other)
            {
                set.Delete(value);
            }
        }
        return set;
    }
}
