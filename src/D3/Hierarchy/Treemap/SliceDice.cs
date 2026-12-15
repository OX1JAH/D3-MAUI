// Port of d3-hierarchy/src/treemap/sliceDice.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// If the specified node has odd depth, delegates to <see cref="TreemapSlice"/>; otherwise delegates to
    /// <see cref="TreemapDice"/>. Port of <c>d3.treemapSliceDice</c>.
    /// </summary>
    public static void TreemapSliceDice(HierarchyNode parent, double x0, double y0, double x1, double y1)
    {
        if ((parent.Depth & 1) != 0) TreemapSlice(parent, x0, y0, x1, y1);
        else TreemapDice(parent, x0, y0, x1, y1);
    }
}
