// Port of d3-selection/test/selection/nodes-test.js
namespace D3Net.Tests;

public class SelectionNodesTest : SelectionJsdomTest
{
    // it("selection.nodes() returns an array containing all selected nodes")
    [Fact]
    public void SelectionNodesReturnsAnArrayContainingAllSelectedNodes()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        Assert.Equal([one, two], D3.SelectAll([one, two]).Nodes());
    }

    // it("selection.nodes() merges nodes from all groups into a single array")
    [Fact]
    public void SelectionNodesMergesNodesFromAllGroupsIntoASingleArray()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        Assert.Equal([one, two], D3.SelectAll([one, two]).SelectAll((node, d, i, nodes) => [node]).Nodes());
    }

    // it("selection.nodes() skips missing elements")
    [Fact]
    public void SelectionNodesSkipsMissingElements()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        Assert.Equal([one, two], D3.SelectAll([null, one, null, two]).Nodes());
    }
}
