// Port of d3-hierarchy/src/treemap/dice.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Divides the rectangular area specified by x0, y0, x1, y1 horizontally according to the value of each of the
    /// specified node's children, in order. Port of <c>d3.treemapDice</c>.
    /// </summary>
    public static void TreemapDice(HierarchyNode parent, double x0, double y0, double x1, double y1)
    {
        var nodes = parent.Children!;
        HierarchyNode node;
        int i = -1, n = nodes.Count;
        var pv = parent.Value ?? double.NaN;
        var k = Js.Truthy(pv) ? (x1 - x0) / pv : pv; // parent.value && (x1 - x0) / parent.value

        while (++i < n)
        {
            node = nodes[i]; node.Y0 = y0; node.Y1 = y1;
            node.X0 = x0; node.X1 = x0 += (node.Value ?? double.NaN) * k;
        }
    }
}
