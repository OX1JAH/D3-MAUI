// Port of d3-shape/src/order/insideOut.js
namespace D3Net;

/// <summary>Holder of <c>stackOrderInsideOut</c>.</summary>
internal static class ShapeOrderInsideOut
{
    internal static int[] InsideOut(IReadOnlyList<IReadOnlyList<SeriesPoint>> series)
    {
        int n = series.Count,
            i,
            j;
        double[] sums = series.Select(ShapeOrderAscending.Sum).ToArray();
        int[] order = ShapeOrderAppearance.Appearance(series);
        double top = 0,
            bottom = 0;
        List<int> tops = [],
            bottoms = [];

        for (i = 0; i < n; ++i)
        {
            j = order[i];
            if (top < bottom)
            {
                top += sums[j];
                tops.Add(j);
            }
            else
            {
                bottom += sums[j];
                bottoms.Add(j);
            }
        }

        bottoms.Reverse();
        return [.. bottoms, .. tops];
    }

    internal static readonly StackOrder Instance = InsideOut;
}

public static partial class D3
{
    /// <summary>Returns a series order such that the earliest series (according to the maximum value) are on the inside and the later series are on the outside. Recommended for streamgraphs in conjunction with <see cref="StackOffsetWiggle"/>.</summary>
    public static StackOrder StackOrderInsideOut => ShapeOrderInsideOut.Instance;
}
