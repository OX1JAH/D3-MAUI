// Port of d3-shape/src/order/reverse.js
namespace D3Net;

/// <summary>Holder of <c>stackOrderReverse</c>.</summary>
internal static class ShapeOrderReverse
{
    internal static int[] Reverse(IReadOnlyList<IReadOnlyList<SeriesPoint>> series)
    {
        int[] o = ShapeOrderNone.None(series);
        System.Array.Reverse(o);
        return o;
    }

    internal static readonly StackOrder Instance = Reverse;
}

public static partial class D3
{
    /// <summary>Returns the reverse of the given series order [n - 1, n - 2, … 0].</summary>
    public static StackOrder StackOrderReverse => ShapeOrderReverse.Instance;
}
