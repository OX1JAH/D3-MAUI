// Port of d3-hierarchy/test/hierarchy/find-test.js
using static D3Net.Tests.HierarchyTestUtil;

namespace D3Net.Tests;

public class HierarchyFindTest
{
    // it("node.find() finds nodes", ...)
    [Fact]
    public void Node_find_finds_nodes()
    {
        var root = D3.Hierarchy(O(("id", "root"), ("children", new object[] { O(("id", "a")), O(("id", "b"), ("children", new object[] { O(("id", "ba")) })) }))).Count();
        Assert.Equal("b", root.Find(d => (string?)d.Data["id"] == "b")!.Data["id"]);
        Assert.Equal("root", root.Find((d, i) => i == 0)!.Data["id"]);
        Assert.Equal("a", root.Find((d, i, e) => d != e)!.Data["id"]);
    }
}
