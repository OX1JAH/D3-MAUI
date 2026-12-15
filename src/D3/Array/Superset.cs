// Port of d3-array/src/superset.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Returns true if values is a superset of other: every value in other is also in values. Either iterable may be
    /// infinite as long as the result can be determined.
    /// </summary>
    public static bool Superset<T>(IEnumerable<T> values, IEnumerable<T> other)
    {
        using var iterator = values.GetEnumerator();
        var set = new InternSet<object?>(v => v);
        foreach (var o in other)
        {
            var io = ArraySuperset.Intern(o);
            if (set.Has(io)) continue;
            while (true)
            {
                if (!iterator.MoveNext()) return false;
                var ivalue = ArraySuperset.Intern(iterator.Current);
                set.Add(ivalue);
                if (ArrayJs.ObjectIs(io, ivalue)) break;
            }
        }
        return true;
    }
}

internal static class ArraySuperset
{
    public static object? Intern<T>(T value) => InternMapKey.KeyOf(value);
}
