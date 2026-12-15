// Port of d3-shape/src/offset/diverging.js
namespace D3Net;

/// <summary>Holder of <c>stackOffsetDiverging</c>.</summary>
internal static class ShapeOffsetDiverging
{
    internal static void Diverging(IReadOnlyList<IReadOnlyList<SeriesPoint>> series, IReadOnlyList<int> order)
    {
        int n;
        if (!((n = series.Count) > 0)) return;
        SeriesPoint d;
        double dy, yp, yn;
        for (int i, j = 0, m = series[order[0]].Count; j < m; ++j)
        {
            for (yp = yn = 0, i = 0; i < n; ++i)
            {
                if ((dy = (d = series[order[i]][j])[1] - d[0]) > 0)
                {
                    d[0] = yp; d[1] = yp += dy;
                }
                else if (dy < 0)
                {
                    d[1] = yn; d[0] = yn += dy;
                }
                else
                {
                    d[0] = 0; d[1] = dy;
                }
            }
        }
    }

    internal static readonly StackOffset Instance = Diverging;
}

public static partial class D3
{
    /// <summary>Positive values are stacked above zero, negative values are stacked below zero, and zero values are stacked at zero.</summary>
    public static StackOffset StackOffsetDiverging => ShapeOffsetDiverging.Instance;
}
