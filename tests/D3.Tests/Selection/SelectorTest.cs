// Port of d3-selection/test/selector-test.js
namespace D3Net.Tests;

public class SelectionSelectorTest : SelectionJsdomTest
{
    private static DomElement? Call(SelectionFn<DomElement?> f, DomEventTarget that) => f(that, null, 0, []);

    // it("selector(selector).call(element) returns the first element that matches the selector")
    [Fact]
    public void SelectorSelectorCallElementReturnsTheFirstElementThatMatchesTheSelector()
    {
        document.DocumentElement!.InnerHTML = "<body class='foo'>";
        Assert.Same(document.Body, Call(D3.Selector("body"), document.DocumentElement));
        Assert.Same(document.Body, Call(D3.Selector(".foo"), document.DocumentElement));
        Assert.Same(document.Body, Call(D3.Selector("body.foo"), document.DocumentElement));
        Assert.Null(Call(D3.Selector("h1"), document.DocumentElement));
        Assert.Null(Call(D3.Selector("body.bar"), document.DocumentElement));
    }

    // it("selector(null).call(element) always returns undefined")
    [Fact]
    public void SelectorNullCallElementAlwaysReturnsUndefined()
    {
        document.DocumentElement!.InnerHTML = "<body class='foo'><undefined></undefined><null></null>";
        Assert.Null(Call(D3.Selector(null), document.DocumentElement)); // selector()
        Assert.Null(Call(D3.Selector(null), document.DocumentElement)); // selector(null)
        Assert.Null(Call(D3.Selector(null), document.DocumentElement)); // selector(undefined)
    }
}
