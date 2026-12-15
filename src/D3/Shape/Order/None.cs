// Port of d3-shape/src/order/none.js
namespace D3Net;

/// <summary>Holder of <c>stackOrderNone</c>.</summary>
internal static class ShapeOrderNone
{
    internal static int[] None(IReadOnlyList<IReadOnlyList<SeriesPoint>> series)
    {
        int n = series.Count;
        int[] o = new int[n];
        while (--n >= 0) o[n] = n;
        return o;
    }

    internal static readonly StackOrder Instance = None;
}

public static partial class D3
{
    /// <summary>Returns the given series order [0, 1, … n - 1] where n is the number of elements in series (the order given by the keys).</summary>
    public static StackOrder StackOrderNone => ShapeOrderNone.Instance;
}
