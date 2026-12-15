// Port of d3-selection/test/matcher-test.js
namespace D3Net.Tests;

public class SelectionMatcherTest : SelectionJsdomTest
{
    private static bool Call(SelectionFn<bool> f, DomEventTarget that) => f(that, null, 0, []);

    // it("matcher(selector).call(element) returns true if the element matches the selector")
    [Fact]
    public void MatcherSelectorCallElementReturnsTrueIfTheElementMatchesTheSelector()
    {
        document.DocumentElement!.InnerHTML = "<body class='foo'>";
        Assert.True(Call(D3.Matcher("body"), document.Body!));
        Assert.True(Call(D3.Matcher(".foo"), document.Body!));
        Assert.True(Call(D3.Matcher("body.foo"), document.Body!));
        Assert.False(Call(D3.Matcher("h1"), document.Body!));
        Assert.False(Call(D3.Matcher("body.bar"), document.Body!));
    }
}
