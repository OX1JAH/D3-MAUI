// Port of d3-shape/src/offset/wiggle.js
namespace D3Net;

/// <summary>Holder of <c>stackOffsetWiggle</c>.</summary>
internal static class ShapeOffsetWiggle
{
    internal static void Wiggle(IReadOnlyList<IReadOnlyList<SeriesPoint>> series, IReadOnlyList<int> order)
    {
        int n, m;
        IReadOnlyList<SeriesPoint> s0;
        if (!((n = series.Count) > 0) || !((m = (s0 = series[order[0]]).Count) > 0)) return;
        double y = 0;
        int j;
        for (j = 1; j < m; ++j)
        {
            double s1 = 0, s2 = 0;
            for (int i = 0; i < n; ++i)
            {
                IReadOnlyList<SeriesPoint> si = series[order[i]];
                double sij0 = ShapeOffsetExpand.Or0(si[j][1]),
                    sij1 = ShapeOffsetExpand.Or0(si[j - 1][1]),
                    s3 = (sij0 - sij1) / 2;
                for (int k = 0; k < i; ++k)
                {
                    IReadOnlyList<SeriesPoint> sk = series[order[k]];
                    double skj0 = ShapeOffsetExpand.Or0(sk[j][1]),
                        skj1 = ShapeOffsetExpand.Or0(sk[j - 1][1]);
                    s3 += skj0 - skj1;
                }
                s1 += sij0; s2 += s3 * sij0;
            }
            s0[j - 1][1] += s0[j - 1][0] = y;
            if (Js.Truthy(s1)) y -= s2 / s1;
        }
        s0[j - 1][1] += s0[j - 1][0] = y;
        ShapeOffsetNone.None(series, order);
    }

    internal static readonly StackOffset Instance = Wiggle;
}

public static partial class D3
{
    /// <summary>Shifts the baseline so as to minimize the weighted wiggle of layers (streamgraphs; use with <see cref="StackOrderInsideOut"/>).</summary>
    public static StackOffset StackOffsetWiggle => ShapeOffsetWiggle.Instance;
}
