// Port of d3-array/src/bisector.js
namespace D3Net;

/// <summary>
/// The result of <c>d3.bisector(f)</c>: binary search functions <see cref="Left"/>, <see cref="Right"/> and
/// <see cref="Center"/> over a sorted list of <typeparamref name="T"/> for a search value of type
/// <typeparamref name="TValue"/>.
/// </summary>
public sealed class Bisector<T, TValue>
{
    private readonly Func<TValue, TValue, double> _compare1;
    private readonly Func<T, TValue, double> _compare2;
    private readonly Func<T, TValue, double> _delta;

    internal Bisector(Func<TValue, TValue, double> compare1, Func<T, TValue, double> compare2, Func<T, TValue, double> delta)
    {
        _compare1 = compare1;
        _compare2 = compare2;
        _delta = delta;
    }

    /// <summary>
    /// Returns the insertion point for x in a (between lo inclusive and hi exclusive, hi defaulting to a.Count) to
    /// maintain sorted order; if x is already present, the insertion point is before (to the left of) any existing
    /// entries.
    /// </summary>
    public int Left(IReadOnlyList<T> a, TValue x, int lo = 0, int? hi = null)
    {
        var h = hi ?? a.Count;
        if (lo < h)
        {
            if (_compare1(x, x) != 0) return h;
            do
            {
                var mid = (int)(((uint)lo + (uint)h) >> 1);
                if (_compare2(a[mid], x) < 0) lo = mid + 1;
                else h = mid;
            } while (lo < h);
        }
        return lo;
    }

    /// <summary>
    /// Like <see cref="Left"/>, but returns an insertion point which comes after (to the right of) any existing
    /// entries equivalent to x.
    /// </summary>
    public int Right(IReadOnlyList<T> a, TValue x, int lo = 0, int? hi = null)
    {
        var h = hi ?? a.Count;
        if (lo < h)
        {
            if (_compare1(x, x) != 0) return h;
            do
            {
                var mid = (int)(((uint)lo + (uint)h) >> 1);
                if (_compare2(a[mid], x) <= 0) lo = mid + 1;
                else h = mid;
            } while (lo < h);
        }
        return lo;
    }

    /// <summary>Returns the index of the value closest to x in a (between lo and hi), according to the accessor.</summary>
    public int Center(IReadOnlyList<T> a, TValue x, int lo = 0, int? hi = null)
    {
        var h = hi ?? a.Count;
        var i = Left(a, x, lo, h - 1);
        return i > lo && _delta(a[i - 1], x) > -_delta(a[i], x) ? i - 1 : i;
    }
}

public static partial class D3
{
    /// <summary>
    /// Returns a new bisector using the specified accessor function: the elements are compared to the search value
    /// by <c>ascending(accessor(d), x)</c>, and <see cref="Bisector{T,TValue}.Center"/> uses
    /// <c>accessor(d) - x</c>. Like JS, the search value itself is tested for orderability.
    /// </summary>
    public static Bisector<T, TValue> Bisector<T, TValue>(Func<T, TValue> accessor)
    {
        return new Bisector<T, TValue>(
            Ascending,
            (d, x) => Ascending(accessor(d), x),
            (d, x) => ArrayJs.ToNumber(accessor(d)) - ArrayJs.ToNumber(x));
    }

    /// <summary>
    /// Returns a new bisector using the specified comparator(d, x), which may be asymmetric (element vs search
    /// value). The comparator is also used as the delta for <see cref="Bisector{T,TValue}.Center"/>.
    /// </summary>
    public static Bisector<T, TValue> Bisector<T, TValue>(Func<T, TValue, double> comparator)
    {
        // f === ascending || f === descending ? f : zero
        Func<TValue, TValue, double> compare1 = ArrayBisector.IsAscendingOrDescending(comparator) && typeof(T) == typeof(TValue)
            ? (Func<TValue, TValue, double>)(object)comparator
            : ArrayBisector.Zero;
        return new Bisector<T, TValue>(compare1, comparator, comparator);
    }
}

internal static class ArrayBisector
{
    public static double Zero<TValue>(TValue a, TValue b) => 0;

    /// <summary>JS <c>f === ascending</c> for the C# D3.Ascending overloads.</summary>
    public static bool IsAscending(Delegate f)
    {
        return f.Target is null && f.Method.DeclaringType == typeof(D3) && f.Method.Name == nameof(D3.Ascending);
    }

    /// <summary>JS <c>f === ascending || f === descending</c> for the C# D3.Ascending / D3.Descending overloads.</summary>
    public static bool IsAscendingOrDescending(Delegate f)
    {
        return f.Target is null
            && f.Method.DeclaringType == typeof(D3)
            && f.Method.Name is nameof(D3.Ascending) or nameof(D3.Descending);
    }
}
