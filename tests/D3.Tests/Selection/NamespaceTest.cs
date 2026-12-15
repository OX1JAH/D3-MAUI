// Port of d3-selection/test/namespace-test.js
namespace D3Net.Tests;

[Collection("SelectionNamespaces")]
public class SelectionNamespaceTest
{
    private sealed class Named(string name)
    {
        public override string ToString() => name;
    }

    // it("namespace(name) returns name if there is no namespace prefix")
    [Fact]
    public void NamespaceNameReturnsNameIfThereIsNoNamespacePrefix()
    {
        Assert.Equal(new NamespaceName(null, "foo"), D3.Namespace("foo"));
        Assert.Equal(new NamespaceName(null, "bar"), D3.Namespace("foo:bar"));
    }

    // it("namespace(name) coerces name to a string")
    [Fact]
    public void NamespaceNameCoercesNameToAString()
    {
        Assert.Equal(new NamespaceName(null, "foo"), D3.Namespace(new Named("foo")));
        Assert.Equal(new NamespaceName("http://www.w3.org/2000/svg", "svg"), D3.Namespace(new Named("svg")));
    }

    // it("namespace(name) returns the expected values for built-in namespaces")
    [Fact]
    public void NamespaceNameReturnsTheExpectedValuesForBuiltInNamespaces()
    {
        Assert.Equal(new NamespaceName("http://www.w3.org/2000/svg", "svg"), D3.Namespace("svg"));
        Assert.Equal(new NamespaceName("http://www.w3.org/1999/xhtml", "xhtml"), D3.Namespace("xhtml"));
        Assert.Equal(new NamespaceName("http://www.w3.org/1999/xlink", "xlink"), D3.Namespace("xlink"));
        Assert.Equal(new NamespaceName("http://www.w3.org/XML/1998/namespace", "xml"), D3.Namespace("xml"));
        Assert.Equal(new NamespaceName("http://www.w3.org/2000/svg", "g"), D3.Namespace("svg:g"));
        Assert.Equal(new NamespaceName("http://www.w3.org/1999/xhtml", "b"), D3.Namespace("xhtml:b"));
        Assert.Equal(new NamespaceName("http://www.w3.org/1999/xlink", "href"), D3.Namespace("xlink:href"));
        Assert.Equal(new NamespaceName("http://www.w3.org/XML/1998/namespace", "lang"), D3.Namespace("xml:lang"));
    }

    // it("namespace(\"xmlns:…\") treats the whole name as the local name")
    [Fact]
    public void NamespaceXmlnsTreatsTheWholeNameAsTheLocalName()
    {
        Assert.Equal(new NamespaceName("http://www.w3.org/2000/xmlns/", "xmlns:xlink"), D3.Namespace("xmlns:xlink"));
    }

    // it("namespace(name) observes modifications to namespaces")
    [Fact]
    public void NamespaceNameObservesModificationsToNamespaces()
    {
        D3.Namespaces["d3js"] = "https://d3js.org/2016/namespace";
        try
        {
            Assert.Equal(new NamespaceName("https://d3js.org/2016/namespace", "pie"), D3.Namespace("d3js:pie"));
        }
        finally
        {
            D3.Namespaces.Remove("d3js");
        }
        Assert.Equal(new NamespaceName(null, "pie"), D3.Namespace("d3js:pie"));
    }
}
