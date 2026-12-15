// Port of d3-array/src/disjoint.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Returns true if a and b are disjoint (contain no shared value). Either iterable may be infinite as long as the
    /// result can be determined.
    /// </summary>
    public static bool Disjoint<T>(IEnumerable<T> values, IEnumerable<T> other)
    {
        using var iterator = other.GetEnumerator();
        var set = new InternSet<T>();
        foreach (var v in values)
        {
            if (set.Has(v)) return false;
            while (iterator.MoveNext())
            {
                var value = iterator.Current;
                if (ArrayJs.ObjectIs(v, value)) return false;
                set.Add(value);
            }
        }
        return true;
    }
}
