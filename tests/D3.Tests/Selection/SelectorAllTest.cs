// Port of d3-selection/test/selectorAll-test.js
namespace D3Net.Tests;

public class SelectionSelectorAllTest : SelectionJsdomTest
{
    private static List<DomEventTarget?> Call(SelectionFn<IEnumerable<DomEventTarget?>> f, DomEventTarget? that) =>
        [.. f(that!, null, 0, [])];

    // it("selectorAll(selector).call(element) returns all elements that match the selector")
    [Fact]
    public void SelectorAllSelectorCallElementReturnsAllElementsThatMatchTheSelector()
    {
        document.DocumentElement!.InnerHTML = "<body class='foo'><div class='foo'>";
        var body = document.Body;
        var div = document.QuerySelector("div");
        var root = document.DocumentElement;
        Assert.Equal([body], Call(D3.SelectorAll("body"), root));
        Assert.Equal([body, div], Call(D3.SelectorAll(".foo"), root));
        Assert.Equal([div], Call(D3.SelectorAll("div.foo"), root));
        Assert.Equal([div], Call(D3.SelectorAll("div"), root));
        Assert.Equal([body, div], Call(D3.SelectorAll("div,body"), root));
        Assert.Empty(Call(D3.SelectorAll("h1"), root));
        Assert.Empty(Call(D3.SelectorAll("body.bar"), root));
    }

    // it("selectorAll(null).call(element) always returns the empty array")
    [Fact]
    public void SelectorAllNullCallElementAlwaysReturnsTheEmptyArray()
    {
        document.DocumentElement!.InnerHTML = "<body class='foo'><undefined></undefined><null></null>";
        Assert.Empty(Call(D3.SelectorAll(null), document.DocumentElement)); // selectorAll()
        Assert.Empty(Call(D3.SelectorAll(null), document.DocumentElement)); // selectorAll(null)
        Assert.Empty(Call(D3.SelectorAll(null), document.DocumentElement)); // selectorAll(undefined)
    }

    // it("selectorAll(null).call(element) returns a new empty array each time")
    [Fact]
    public void SelectorAllNullCallElementReturnsANewEmptyArrayEachTime()
    {
        // JS calls selectorAll()() without this; C# passes a null node, which the null selector ignores.
        var one = D3.SelectorAll(null)(null!, null, 0, []);
        var two = D3.SelectorAll(null)(null!, null, 0, []);
        Assert.False(ReferenceEquals(one, two));
        ((List<DomEventTarget?>)one).Add(new DomEventTarget());
        Assert.Empty(D3.SelectorAll(null)(null!, null, 0, []));
    }
}
