// Port of d3-hierarchy/test/hierarchy/index-test.js
using static D3Net.Tests.HierarchyTestUtil;

namespace D3Net.Tests;

public class HierarchyIndexTest
{
    // it("d3.hierarchy(data, children) supports iterable children", ...)
    [Fact]
    public void Hierarchy_supports_iterable_children()
    {
        var root = D3.Hierarchy<object?>(O(("id", "root"), ("children", new HashSet<object> { O(("id", "a")), O(("id", "b"), ("children", new HashSet<object> { O(("id", "ba")) })) })));
        var a = root.Children![0];
        var b = root.Children[1];
        var ba = root.Children[1].Children![0];
        Assert.Equal(
        [
            new HierarchyLink<object?>(root, a),
            new HierarchyLink<object?>(root, b),
            new HierarchyLink<object?>(b, ba),
        ], root.Links());
    }

    // it("d3.hierarchy(data, children) ignores non-iterable children", ...)
    [Fact]
    public void Hierarchy_ignores_non_iterable_children()
    {
        var root = D3.Hierarchy<object?>(O(("id", "root"), ("children", new object[] { O(("id", "a"), ("children", null)), O(("id", "b"), ("children", 42)) })));
        var a = root.Children![0];
        var b = root.Children[1];
        Assert.Equal(
        [
            new HierarchyLink<object?>(root, a),
            new HierarchyLink<object?>(root, b),
        ], root.Links());
        Assert.Null(a.Children);
        Assert.Null(b.Children);
    }
}
