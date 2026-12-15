// Port of d3-hierarchy/test/treemap/squarify-test.js
using static D3Net.Tests.HierarchyTestUtil;

namespace D3Net.Tests;

public class HierarchyTreemapSquarifyTest
{
    // it("treemapSquarify(parent, x0, y0, x1, y1) generates a squarified layout", ...)
    [Fact]
    public void TreemapSquarify_generates_a_squarified_layout()
    {
        TreemapTile tile = D3.TreemapSquarify;
        var root = TileRoot(24, 6, 6, 4, 3, 2, 2, 1);
        tile(root, 0, 0, 6, 4);
        AssertRects(root.Children!,
            (0.00, 3.00, 0.00, 2.00),
            (0.00, 3.00, 2.00, 4.00),
            (3.00, 4.71, 0.00, 2.33),
            (4.71, 6.00, 0.00, 2.33),
            (3.00, 5.40, 2.33, 3.17),
            (3.00, 5.40, 3.17, 4.00),
            (5.40, 6.00, 2.33, 4.00));
    }

    // it("treemapSquarify(parent, x0, y0, x1, y1) does not produce a stable update", ...)
    [Fact]
    public void TreemapSquarify_does_not_produce_a_stable_update()
    {
        TreemapTile tile = D3.TreemapSquarify;
        var root = TileRoot(20, 10, 10);
        tile(root, 0, 0, 20, 10);
        AssertRects(root.Children!,
            (0, 10, 0, 10),
            (10, 20, 0, 10));
        tile(root, 0, 0, 10, 20);
        AssertRects(root.Children!,
            (0, 10, 0, 10),
            (0, 10, 10, 20));
    }

    // it("treemapSquarify.ratio(ratio) observes the specified ratio", ...)
    [Fact]
    public void TreemapSquarify_ratio_observes_the_specified_ratio()
    {
        TreemapTile tile = D3.TreemapSquarify.Ratio(1);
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

    // it("treemapSquarify(parent, x0, y0, x1, y1) handles a degenerate tall empty parent", ...)
    [Fact]
    public void TreemapSquarify_handles_a_degenerate_tall_empty_parent()
    {
        TreemapTile tile = D3.TreemapSquarify;
        var root = TileRoot(0, 0, 0);
        tile(root, 0, 0, 0, 4);
        AssertRects(root.Children!,
            (0.00, 0.00, 0.00, 4.00),
            (0.00, 0.00, 0.00, 4.00));
    }

    // it("treemapSquarify(parent, x0, y0, x1, y1) handles a degenerate wide empty parent", ...)
    [Fact]
    public void TreemapSquarify_handles_a_degenerate_wide_empty_parent()
    {
        TreemapTile tile = D3.TreemapSquarify;
        var root = TileRoot(0, 0, 0);
        tile(root, 0, 0, 4, 0);
        AssertRects(root.Children!,
            (0.00, 4.00, 0.00, 0.00),
            (0.00, 4.00, 0.00, 0.00));
    }

    // it("treemapSquarify(parent, x0, y0, x1, y1) handles a leading zero value", ...)
    [Fact]
    public void TreemapSquarify_handles_a_leading_zero_value()
    {
        TreemapTile tile = D3.TreemapSquarify;
        var root = TileRoot(24, 0, 6, 6, 4, 3, 2, 2, 1);
        tile(root, 0, 0, 6, 4);
        AssertRects(root.Children!,
            (0.00, 3.00, 0.00, 0.00),
            (0.00, 3.00, 0.00, 2.00),
            (0.00, 3.00, 2.00, 4.00),
            (3.00, 4.71, 0.00, 2.33),
            (4.71, 6.00, 0.00, 2.33),
            (3.00, 5.40, 2.33, 3.17),
            (3.00, 5.40, 3.17, 4.00),
            (5.40, 6.00, 2.33, 4.00));
    }
}
