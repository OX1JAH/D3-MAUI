// Port of d3-selection/test/selection/node-test.js
namespace D3Net.Tests;

public class SelectionNodeTest : SelectionJsdomTest
{
    // it("selection.node() returns the first element in a selection")
    [Fact]
    public void SelectionNodeReturnsTheFirstElementInASelection()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var one = document.QuerySelector("#one");
        var two = document.QuerySelector("#two");
        Assert.Same(one, D3.SelectAll([one, two]).Node());
    }

    // it("selection.node() skips missing elements")
    [Fact]
    public void SelectionNodeSkipsMissingElements()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var one = document.QuerySelector("#one");
        var two = document.QuerySelector("#two");
        Assert.Same(one, D3.SelectAll([null, one, null, two]).Node());
    }

    // it("selection.node() skips empty groups")
    [Fact]
    public void SelectionNodeSkipsEmptyGroups()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var one = document.QuerySelector("#one");
        var two = document.QuerySelector("#two");
        Assert.Same(two, D3.SelectAll([one, two]).SelectAll((node, d, i, nodes) => i != 0 ? [node] : []).Node());
    }

    // it("selection.node() returns null for an empty selection")
    [Fact]
    public void SelectionNodeReturnsNullForAnEmptySelection()
    {
        Assert.Null(D3.Select(null).Node());
        Assert.Null(D3.SelectAll(Array.Empty<DomEventTarget?>()).Node());
        Assert.Null(D3.SelectAll(new DomEventTarget?[2]).Node());
    }
}
