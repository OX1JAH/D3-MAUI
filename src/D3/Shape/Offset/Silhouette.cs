// Port of d3-shape/src/offset/silhouette.js
namespace D3Net;

/// <summary>Holder of <c>stackOffsetSilhouette</c>.</summary>
internal static class ShapeOffsetSilhouette
{
    internal static void Silhouette(IReadOnlyList<IReadOnlyList<SeriesPoint>> series, IReadOnlyList<int> order)
    {
        int n;
        if (!((n = series.Count) > 0)) return;
        IReadOnlyList<SeriesPoint> s0 = series[order[0]];
        for (int j = 0, m = s0.Count; j < m; ++j)
        {
            double y = 0;
            for (int i = 0; i < n; ++i) y += ShapeOffsetExpand.Or0(series[i][j][1]);
            s0[j][1] += s0[j][0] = -y / 2;
        }
        ShapeOffsetNone.None(series, order);
    }

    internal static readonly StackOffset Instance = Silhouette;
}

public static partial class D3
{
    /// <summary>Shifts the baseline down such that the center of the streamgraph is always at zero.</summary>
    public static StackOffset StackOffsetSilhouette => ShapeOffsetSilhouette.Instance;
}
