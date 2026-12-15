// Port of d3-selection/test/selection/join-test.js
namespace D3Net.Tests;

public class SelectionJoinTest : SelectionJsdomTest
{
    // it("selection.join(name) enter-appends elements")
    [Fact]
    public void JoinNameEnterAppendsElements()
    {
        var p = D3.Select(document.Body).SelectAll("p");
        p = p.Data([1, 3]).Join("p").Text(d => d);
        Assert.Equal("<p>1</p><p>3</p>", document.Body!.InnerHTML);
    }

    // it("selection.join(name) exit-removes elements")
    [Fact]
    public void JoinNameExitRemovesElements()
    {
        document.DocumentElement!.InnerHTML = "<p>1</p><p>2</p><p>3</p>";
        var p = D3.Select(document.Body).SelectAll("p");
        p = p.Data([1, 3]).Join("p").Text(d => d);
        Assert.Equal("<p>1</p><p>3</p>", document.Body!.InnerHTML);
    }

    // it("selection.join(enter, update, exit) calls the specified functions")
    [Fact]
    public void JoinEnterUpdateExitCallsTheSpecifiedFunctions()
    {
        document.DocumentElement!.InnerHTML = "<p>1</p><p>2</p>";
        var p = D3.Select(document.Body).SelectAll("p").Datum((that, d, i, nodes) => ((DomNode)that).TextContent);
        p = p.Data(new object?[] { 1, 3 }, (object? d) => d).Join(
            enter => enter.Append("p").Attr("class", "enter").Text(d => d),
            update => update.Attr("class", "update"),
            exit => exit.Attr("class", "exit"));
        Assert.Equal("<p class=\"update\">1</p><p class=\"exit\">2</p><p class=\"enter\">3</p>", document.Body!.InnerHTML);
    }

    // it("selection.join(…) reorders nodes to match the data")
    [Fact]
    public void JoinReordersNodesToMatchTheData()
    {
        var p = D3.Select(document.Body).SelectAll("p");
        p = p.Data([1, 3], (object? d) => d).Join(enter => enter.Append("p").Text(d => d));
        Assert.Equal("<p>1</p><p>3</p>", document.Body!.InnerHTML);
        p = p.Data([0, 3, 1, 2, 4], (object? d) => d).Join(enter => enter.Append("p").Text(d => d));
        Assert.Equal("<p>0</p><p>3</p><p>1</p><p>2</p><p>4</p>", document.Body!.InnerHTML);
    }

    // it("selection.join(enter, update, exit) allows callbacks to return a transition")
    [Fact]
    public void JoinEnterUpdateExitAllowsCallbacksToReturnATransition()
    {
        document.DocumentElement!.InnerHTML = "<p>1</p><p>2</p>";
        var p = D3.Select(document.Body).SelectAll("p").Datum((that, d, i, nodes) => ((DomNode)that).TextContent);
        p = p.Data(new object?[] { 1, 3 }, (object? d) => d).Join(
            enter => MockTransition(enter.Append("p").Attr("class", "enter").Text(d => d)),
            update => MockTransition(update.Attr("class", "update")),
            exit => MockTransition(exit.Attr("class", "exit")));
        Assert.Equal("<p class=\"update\">1</p><p class=\"exit\">2</p><p class=\"enter\">3</p>", document.Body!.InnerHTML);
    }

    private static ISelectionSource MockTransition(Selection selection) => new Mock(selection);

    private sealed class Mock(Selection selection) : ISelectionSource
    {
        public Selection Selection() => selection;
    }
}
