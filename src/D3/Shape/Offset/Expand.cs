// Port of d3-shape/src/offset/expand.js
namespace D3Net;

/// <summary>Holder of <c>stackOffsetExpand</c>.</summary>
internal static class ShapeOffsetExpand
{
    internal static void Expand(IReadOnlyList<IReadOnlyList<SeriesPoint>> series, IReadOnlyList<int> order)
    {
        int n;
        if (!((n = series.Count) > 0)) return;
        double y;
        for (int i, j = 0, m = series[0].Count; j < m; ++j)
        {
            for (y = i = 0; i < n; ++i) y += Or0(series[i][j][1]);
            if (Js.Truthy(y)) for (i = 0; i < n; ++i) series[i][j][1] /= y;
        }
        ShapeOffsetNone.None(series, order);
    }

    // JS x || 0
    internal static double Or0(double x) => Js.Truthy(x) ? x : 0;

    internal static readonly StackOffset Instance = Expand;
}

public static partial class D3
{
    /// <summary>Applies a zero baseline and normalizes the values for each point such that the topline is always one.</summary>
    public static StackOffset StackOffsetExpand => ShapeOffsetExpand.Instance;
}
