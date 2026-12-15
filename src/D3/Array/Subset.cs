// Port of d3-array/src/subset.js
namespace D3Net;

public static partial class D3
{
    /// <summary>Returns true if values is a subset of other: every value in values is also in other.</summary>
    public static bool Subset<T>(IEnumerable<T> values, IEnumerable<T> other)
    {
        return Superset(other, values);
    }
}
