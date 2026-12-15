// Port of d3-hierarchy/src/treemap/slice.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Divides the rectangular area specified by x0, y0, x1, y1 vertically according to the value of each of the
    /// specified node's children, in order. Port of <c>d3.treemapSlice</c>.
    /// </summary>
    public static void TreemapSlice(HierarchyNode parent, double x0, double y0, double x1, double y1)
    {
        var nodes = parent.Children!;
        HierarchyNode node;
        int i = -1, n = nodes.Count;
        var pv = parent.Value ?? double.NaN;
        var k = Js.Truthy(pv) ? (y1 - y0) / pv : pv; // parent.value && (y1 - y0) / parent.value

        while (++i < n)
        {
            node = nodes[i]; node.X0 = x0; node.X1 = x1;
            node.Y0 = y0; node.Y1 = y0 += (node.Value ?? double.NaN) * k;
        }
    }
}
