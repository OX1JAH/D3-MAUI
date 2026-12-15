// Port of d3-shape/src/order/appearance.js
namespace D3Net;

/// <summary>Holder of <c>stackOrderAppearance</c>.</summary>
internal static class ShapeOrderAppearance
{
    internal static int[] Appearance(IReadOnlyList<IReadOnlyList<SeriesPoint>> series)
    {
        int[] peaks = series.Select(Peak).ToArray();
        int[] o = ShapeOrderNone.None(series);
        Js.StableSort(o, (int a, int b) => (double)(peaks[a] - peaks[b]));
        return o;
    }

    private static int Peak(IReadOnlyList<SeriesPoint> series)
    {
        int i = -1, j = 0, n = series.Count;
        double vi, vj = double.NegativeInfinity;
        while (++i < n) if ((vi = series[i][1]) > vj) { vj = vi; j = i; }
        return j;
    }

    internal static readonly StackOrder Instance = Appearance;
}

public static partial class D3
{
    /// <summary>Returns a series order such that the earliest series (according to the maximum value) is at the bottom.</summary>
    public static StackOrder StackOrderAppearance => ShapeOrderAppearance.Instance;
}
