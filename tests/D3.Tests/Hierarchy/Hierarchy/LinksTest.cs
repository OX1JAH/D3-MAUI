// Port of d3-hierarchy/test/hierarchy/links-test.js
using static D3Net.Tests.HierarchyTestUtil;

namespace D3Net.Tests;

public class HierarchyLinksTest
{
    // it("node.links() returns an array of {source, target}", ...)
    [Fact]
    public void Node_links_returns_an_array_of_source_target()
    {
        var root = D3.Hierarchy(O(("id", "root"), ("children", new object[] { O(("id", "a")), O(("id", "b"), ("children", new object[] { O(("id", "ba")) })) })));
        var a = root.Children![0];
        var b = root.Children[1];
        var ba = root.Children[1].Children![0];
        var links = root.Links();
        Assert.Equal(3, links.Count);
        Assert.Same(root, links[0].Source); Assert.Same(a, links[0].Target);
        Assert.Same(root, links[1].Source); Assert.Same(b, links[1].Target);
        Assert.Same(b, links[2].Source); Assert.Same(ba, links[2].Target);
    }
}
