// Port of d3-selection/test/namespaces-test.js
namespace D3Net.Tests;

/// <summary>Tests that mutate or read the whole of <see cref="D3.Namespaces"/> run sequentially.</summary>
[CollectionDefinition("SelectionNamespaces")]
public class SelectionNamespacesCollection;

[Collection("SelectionNamespaces")]
public class SelectionNamespacesTest
{
    // it("namespaces has the expected value")
    [Fact]
    public void NamespacesHasTheExpectedValue()
    {
        var expected = new Dictionary<string, string>
        {
            ["svg"] = "http://www.w3.org/2000/svg",
            ["xhtml"] = "http://www.w3.org/1999/xhtml",
            ["xlink"] = "http://www.w3.org/1999/xlink",
            ["xml"] = "http://www.w3.org/XML/1998/namespace",
            ["xmlns"] = "http://www.w3.org/2000/xmlns/",
        };
        Assert.Equal(expected.OrderBy(p => p.Key), D3.Namespaces.OrderBy(p => p.Key));
    }
}
