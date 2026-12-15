// Port of d3-shape/src/order/descending.js
namespace D3Net;

/// <summary>Holder of <c>stackOrderDescending</c>.</summary>
internal static class ShapeOrderDescending
{
    internal static int[] Descending(IReadOnlyList<IReadOnlyList<SeriesPoint>> series)
    {
        int[] o = ShapeOrderAscending.Ascending(series);
        System.Array.Reverse(o);
        return o;
    }

    internal static readonly StackOrder Instance = Descending;
}

public static partial class D3
{
    /// <summary>Returns a series order such that the largest series (according to the sum of values) is at the bottom.</summary>
    public static StackOrder StackOrderDescending => ShapeOrderDescending.Instance;
}
