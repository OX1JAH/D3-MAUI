// Port of d3-hierarchy/test/treemap/slice-test.js
using static D3Net.Tests.HierarchyTestUtil;

namespace D3Net.Tests;

public class HierarchyTreemapSliceTest
{
    // it("treemapSlice(parent, x0, y0, x1, y1) generates a sliced layout", ...)
    [Fact]
    public void TreemapSlice_generates_a_sliced_layout()
    {
        TreemapTile tile = D3.TreemapSlice;
        var root = TileRoot(24, 6, 6, 4, 3, 2, 2, 1);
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

    // it("treemapSlice(parent, x0, y0, x1, y1) handles a degenerate empty parent", ...)
    [Fact]
    public void TreemapSlice_handles_a_degenerate_empty_parent()
    {
        TreemapTile tile = D3.TreemapSlice;
        var root = TileRoot(0, 0, 0);
        tile(root, 0, 0, 4, 0);
        AssertRects(root.Children!,
            (0.00, 4.00, 0.00, 0.00),
            (0.00, 4.00, 0.00, 0.00));
    }
}
