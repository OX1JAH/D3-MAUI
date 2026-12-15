// Port of d3-hierarchy/test/hierarchy/each-test.js
using static D3Net.Tests.HierarchyTestUtil;

namespace D3Net.Tests;

public class HierarchyEachTest
{
    private static readonly Dictionary<string, object?> tree = O(("id", "root"), ("children", new object[]
    {
        O(("id", "a"), ("children", new object[] { O(("id", "ab")) })),
        O(("id", "b"), ("children", new object[] { O(("id", "ba")) })),
    }));

    // it("node.each() traverses a hierarchy in breadth-first order", ...)
    [Fact]
    public void Node_each_traverses_a_hierarchy_in_breadth_first_order()
    {
        var root = D3.Hierarchy(tree);
        var a = new List<object?>();
        root.Each(d => a.Add(d.Data["id"]));
        Assert.Equal(["root", "a", "b", "ab", "ba"], a);
    }

    // it("node.eachBefore() traverses a hierarchy in pre-order traversal", ...)
    [Fact]
    public void Node_eachBefore_traverses_a_hierarchy_in_pre_order_traversal()
    {
        var root = D3.Hierarchy(tree);
        var a = new List<object?>();
        root.EachBefore(d => a.Add(d.Data["id"]));
        Assert.Equal(["root", "a", "ab", "b", "ba"], a);
    }

    // it("node.eachAfter() traverses a hierarchy in post-order traversal", ...)
    [Fact]
    public void Node_eachAfter_traverses_a_hierarchy_in_post_order_traversal()
    {
        var root = D3.Hierarchy(tree);
        var a = new List<object?>();
        root.EachAfter(d => a.Add(d.Data["id"]));
        Assert.Equal(["ab", "a", "ba", "b", "root"], a);
    }

    // it("a hierarchy is an iterable equivalent to *node*.each()", ...)
    [Fact]
    public void A_hierarchy_is_an_iterable_equivalent_to_node_each()
    {
        var root = D3.Hierarchy(tree);
        var a = root.Select(d => d.Data["id"]).ToList();
        Assert.Equal(["root", "a", "b", "ab", "ba"], a);
    }
}
