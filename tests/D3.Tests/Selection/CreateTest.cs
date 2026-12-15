// Port of d3-selection/test/create-test.js
namespace D3Net.Tests;

public class SelectionCreateTest : SelectionJsdomTest
{
    // it("create(name) returns a new HTML element with the given name")
    [Fact]
    public void CreateNameReturnsANewHtmlElementWithTheGivenName()
    {
        var h1 = D3.Create("h1");
        Assert.Equal("http://www.w3.org/1999/xhtml", ((DomElement)h1._groups[0][0]!).NamespaceURI);
        Assert.Equal("H1", ((DomElement)h1._groups[0][0]!).TagName);
        Assert.Equal(new DomEventTarget?[] { null }, h1._parents);
    }

    // it("create(name) returns a new SVG element with the given name")
    [Fact]
    public void CreateNameReturnsANewSvgElementWithTheGivenName()
    {
        var svg = D3.Create("svg");
        Assert.Equal("http://www.w3.org/2000/svg", ((DomElement)svg._groups[0][0]!).NamespaceURI);
        Assert.Equal("svg", ((DomElement)svg._groups[0][0]!).TagName);
        Assert.Equal(new DomEventTarget?[] { null }, svg._parents);
    }
}
