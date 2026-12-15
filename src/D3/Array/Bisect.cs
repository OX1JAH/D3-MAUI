// Port of d3-array/src/bisect.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Returns the insertion point for x in the sorted list a (natural order) to maintain sorted order, after any
    /// existing entries equivalent to x. Alias of <see cref="BisectRight{T}"/>.
    /// </summary>
    public static int Bisect<T>(IReadOnlyList<T> a, T x, int lo = 0, int? hi = null) => BisectRight(a, x, lo, hi);

    /// <summary>
    /// Returns the insertion point for x in the sorted list a (natural order) to maintain sorted order, after any
    /// existing entries equivalent to x. Values that are not orderable (null, NaN) are kept to the right.
    /// </summary>
    public static int BisectRight<T>(IReadOnlyList<T> a, T x, int lo = 0, int? hi = null) =>
        ArrayBisect<T>.AscendingBisect.Right(a, x, lo, hi);

    /// <summary>
    /// Returns the insertion point for x in the sorted list a (natural order) to maintain sorted order, before any
    /// existing entries equivalent to x.
    /// </summary>
    public static int BisectLeft<T>(IReadOnlyList<T> a, T x, int lo = 0, int? hi = null) =>
        ArrayBisect<T>.AscendingBisect.Left(a, x, lo, hi);

    /// <summary>Returns the index of the value closest to x in the sorted list a, comparing values as numbers.</summary>
    public static int BisectCenter<T>(IReadOnlyList<T> a, double x, int lo = 0, int? hi = null) =>
        ArrayBisect<T>.NumberBisect.Center(a, x, lo, hi);
}

internal static class ArrayBisect<T>
{
    /// <summary>bisector(ascending)</summary>
    public static readonly Bisector<T, T> AscendingBisect = D3.Bisector<T, T>(D3.Ascending);

    /// <summary>bisector(number)</summary>
    public static readonly Bisector<T, double> NumberBisect = D3.Bisector<T, double>(ArrayNumber.Number);
}
