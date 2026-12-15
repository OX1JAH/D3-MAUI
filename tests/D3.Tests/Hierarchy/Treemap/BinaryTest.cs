// Port of d3-hierarchy/test/treemap/binary-test.js
using static D3Net.Tests.HierarchyTestUtil;

namespace D3Net.Tests;

public class HierarchyTreemapBinaryTest
{
    // it("treemapBinary(parent, x0, y0, x1, y1) generates a binary treemap layout", ...)
    [Fact]
    public void TreemapBinary_generates_a_binary_treemap_layout()
    {
        TreemapTile tile = D3.TreemapBinary;
        var root = TileRoot(24, 6, 6, 4, 3, 2, 2, 1);
        tile(root, 0, 0, 6, 4);
        AssertRects(root.Children!,
            (0.00, 3.00, 0.00, 2.00),
            (0.00, 3.00, 2.00, 4.00),
            (3.00, 4.71, 0.00, 2.33),
            (4.71, 6.00, 0.00, 2.33),
            (3.00, 4.20, 2.33, 4.00),
            (4.20, 5.40, 2.33, 4.00),
            (5.40, 6.00, 2.33, 4.00));
    }

    // it("treemapBinary does not break on 0-sized inputs", ...)
    [Fact]
    public void TreemapBinary_does_not_break_on_0_sized_inputs()
    {
        var data = O(("children", new object[] { O(("value", 0.0)), O(("value", 0.0)), O(("value", 1.0)) }));
        var root = D3.Hierarchy(data).Sum(d => (double?)Prop(d, "value"));
        var treemapper = D3.Treemap().Tile(D3.TreemapBinary);
        treemapper.Invoke(root);
        var a = root.Leaves().Select(d => new[] { d.X0, d.X1, d.Y0, d.Y1 }).ToArray();
        Assert.Equal([[0, 1, 0, 0], [1, 1, 0, 0], [0, 1, 0, 1]], a);
    }
}
