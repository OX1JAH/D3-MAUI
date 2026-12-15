// Port of d3-shape/src/offset/none.js
namespace D3Net;

/// <summary>Holder of <c>stackOffsetNone</c>.</summary>
internal static class ShapeOffsetNone
{
    internal static void None(IReadOnlyList<IReadOnlyList<SeriesPoint>> series, IReadOnlyList<int> order)
    {
        int n;
        if (!((n = series.Count) > 1)) return;
        IReadOnlyList<SeriesPoint> s0, s1 = series[order[0]];
        for (int i = 1, j, m = s1.Count; i < n; ++i)
        {
            s0 = s1; s1 = series[order[i]];
            for (j = 0; j < m; ++j)
            {
                s1[j][1] += s1[j][0] = double.IsNaN(s0[j][1]) ? s0[j][0] : s0[j][1];
            }
        }
    }

    internal static readonly StackOffset Instance = None;
}

public static partial class D3
{
    /// <summary>Applies a zero baseline (stacks each series on the previous one, in order).</summary>
    public static StackOffset StackOffsetNone => ShapeOffsetNone.Instance;
}
