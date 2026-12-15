// Port of d3-shape/src/order/ascending.js
namespace D3Net;

/// <summary>Holder of <c>stackOrderAscending</c> and the exported <c>sum(series)</c>.</summary>
internal static class ShapeOrderAscending
{
    internal static int[] Ascending(IReadOnlyList<IReadOnlyList<SeriesPoint>> series)
    {
        double[] sums = series.Select(Sum).ToArray();
        int[] o = ShapeOrderNone.None(series);
        Js.StableSort(o, (int a, int b) => sums[a] - sums[b]);
        return o;
    }

    // export function sum(series)
    internal static double Sum(IReadOnlyList<SeriesPoint> series)
    {
        double s = 0, v;
        int i = -1, n = series.Count;
        while (++i < n) if (Js.Truthy(v = series[i][1])) s += v;
        return s;
    }

    internal static readonly StackOrder Instance = Ascending;
}

public static partial class D3
{
    /// <summary>Returns a series order such that the smallest series (according to the sum of values) is at the bottom.</summary>
    public static StackOrder StackOrderAscending => ShapeOrderAscending.Instance;
}
