// Port of d3-hierarchy/test/treemap/sliceDice-test.js
using static D3Net.Tests.HierarchyTestUtil;

namespace D3Net.Tests;

public class HierarchyTreemapSliceDiceTest
{
    // it("treemapSliceDice(parent, x0, y0, x1, y1) uses slice for odd depth", ...)
    [Fact]
    public void TreemapSliceDice_uses_slice_for_odd_depth()
    {
        TreemapTile tile = D3.TreemapSliceDice;
        var root = TileRoot(24, 6, 6, 4, 3, 2, 2, 1);
        root.Depth = 1;
        tile(root, 0, 0, 6, 4);
        AssertRects(root.Children!,
            (0.00, 6.00, 0.00, 1.00),
            (0.00, 6.00, 1.00, 2.00),
            (0.00, 6.00, 2.00, 2.67),
            (0.00, 6.00, 2.67, 3.17),
            (0.00, 6.00, 3.17, 3.50),
            (0.00, 6.00, 3.50, 3.83),
            (0.00, 6.00, 3.83, 4.00));
    }

    // it("treemapSliceDice(parent, x0, y0, x1, y1) uses dice for even depth", ...)
    [Fact]
    public void TreemapSliceDice_uses_dice_for_even_depth()
    {
        TreemapTile tile = D3.TreemapSliceDice;
        var root = TileRoot(24, 6, 6, 4, 3, 2, 2, 1);
        root.Depth = 2;
        tile(root, 0, 0, 4, 6);
        AssertRects(root.Children!,
            (0.00, 1.00, 0.00, 6.00),
            (1.00, 2.00, 0.00, 6.00),
            (2.00, 2.67, 0.00, 6.00),
            (2.67, 3.17, 0.00, 6.00),
            (3.17, 3.50, 0.00, 6.00),
            (3.50, 3.83, 0.00, 6.00),
            (3.83, 4.00, 0.00, 6.00));
    }
}
