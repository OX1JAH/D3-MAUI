// Port of d3-selection/test/creator-test.js
namespace D3Net.Tests;

public class SelectionCreatorTest : SelectionJsdomTest
{
    private static (string? Namespace, string Name) Type(DomElement element) => (element.NamespaceURI, element.TagName);

    private static DomElement Call(SelectionFn<DomElement> f, DomEventTarget that) => f(that, null, 0, []);

    // it("creator(name).call(element) returns a new element with the given name")
    [Fact]
    public void CreatorNameCallElementReturnsANewElementWithTheGivenName()
    {
        document.DocumentElement!.InnerHTML = "<body class='foo'>";
        Assert.Equal(("http://www.w3.org/1999/xhtml", "H1"), Type(Call(D3.Creator("h1"), document.Body!)));
        Assert.Equal(("http://www.w3.org/1999/xhtml", "H1"), Type(Call(D3.Creator("xhtml:h1"), document.Body!)));
        Assert.Equal(("http://www.w3.org/2000/svg", "svg"), Type(Call(D3.Creator("svg"), document.Body!)));
        Assert.Equal(("http://www.w3.org/1999/xhtml", "G"), Type(Call(D3.Creator("g"), document.Body!)));
    }

    // it("creator(name).call(element) can inherit the namespace from the given element")
    [Fact]
    public void CreatorNameCallElementCanInheritTheNamespaceFromTheGivenElement()
    {
        document.DocumentElement!.InnerHTML = "<body class='foo'><svg></svg>";
        var svg = document.QuerySelector("svg")!;
        Assert.Equal(("http://www.w3.org/1999/xhtml", "G"), Type(Call(D3.Creator("g"), document.Body!)));
        Assert.Equal(("http://www.w3.org/2000/svg", "g"), Type(Call(D3.Creator("g"), svg)));
    }
}
