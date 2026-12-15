// Port of d3-hierarchy/test/hierarchy/copy-test.js
using static D3Net.Tests.HierarchyTestUtil;

namespace D3Net.Tests;

public class HierarchyCopyTest
{
    // it("node.copy() copies values", ...)
    [Fact]
    public void Node_copy_copies_values()
    {
        var root = D3.Hierarchy(O(("id", "root"), ("children", new object[] { O(("id", "a")), O(("id", "b"), ("children", new object[] { O(("id", "ba")) })) }))).Count();
        Assert.Equal(2, root.Copy().Value);
    }
}
