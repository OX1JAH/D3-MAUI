// Port of d3-hierarchy/test/treemap/resquarify-test.js
using static D3Net.Tests.HierarchyTestUtil;

namespace D3Net.Tests;

public class HierarchyTreemapResquarifyTest
{
    // it("treemapResquarify(parent, x0, y0, x1, y1) produces a stable update", ...)
    [Fact]
    public void TreemapResquarify_produces_a_stable_update()
    {
        TreemapTile tile = D3.TreemapResquarify;
        var root = TileRoot(20, 10, 10);
        tile(root, 0, 0, 20, 10);
        AssertRects(root.Children!,
            (0, 10, 0, 10),
            (10, 20, 0, 10));
        tile(root, 0, 0, 10, 20);
        AssertRects(root.Children!,
            (0, 5, 0, 20),
            (5, 10, 0, 20));
    }

    // it("treemapResquarify.ratio(ratio) observes the specified ratio", ...)
    [Fact]
    public void TreemapResquarify_ratio_observes_the_specified_ratio()
    {
        TreemapTile tile = D3.TreemapResquarify.Ratio(1);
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

    // it("treemapResquarify.ratio(ratio) is stable if the ratio is unchanged", ...)
    [Fact]
    public void TreemapResquarify_ratio_is_stable_if_the_ratio_is_unchanged()
    {
        var root = TileRoot(20, 10, 10);
        D3.TreemapResquarify.Invoke(root, 0, 0, 20, 10);
        AssertRects(root.Children!,
            (0, 10, 0, 10),
            (10, 20, 0, 10));
        D3.TreemapResquarify.Ratio((1 + Math.Sqrt(5)) / 2).Invoke(root, 0, 0, 10, 20);
        AssertRects(root.Children!,
            (0, 5, 0, 20),
            (5, 10, 0, 20));
    }

    // it("treemapResquarify.ratio(ratio) is unstable if the ratio is changed", ...)
    [Fact]
    public void TreemapResquarify_ratio_is_unstable_if_the_ratio_is_changed()
    {
        var root = TileRoot(20, 10, 10);
        D3.TreemapResquarify.Invoke(root, 0, 0, 20, 10);
        AssertRects(root.Children!,
            (0, 10, 0, 10),
            (10, 20, 0, 10));
        D3.TreemapResquarify.Ratio(1).Invoke(root, 0, 0, 10, 20);
        AssertRects(root.Children!,
            (0, 10, 0, 10),
            (0, 10, 10, 20));
    }

    // it("treemapResquarify does not break on 0-sized inputs", ...)
    [Fact]
    public void TreemapResquarify_does_not_break_on_0_sized_inputs()
    {
        var root = D3.Hierarchy(O(("children", new object[] { O(("children", new object[] { O(("value", 0.0)) })), O(("value", 1.0)) })));
        var treemapper = D3.Treemap().Tile(D3.TreemapResquarify);
        treemapper.Invoke(root.Sum(d => (double?)Prop(d, "value")));
        treemapper.Invoke(root.Sum(d => (double?)Prop(d, "sum")));
        var a = root.Leaves().Select(d => new[] { d.X0, d.X1, d.Y0, d.Y1 }).ToArray();
        Assert.Equal([[0, 1, 0, 0], [0, 1, 0, 0]], a);
    }
}
