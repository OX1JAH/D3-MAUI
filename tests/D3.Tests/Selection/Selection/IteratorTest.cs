// Port of d3-selection/test/selection/iterator-test.js
namespace D3Net.Tests;

public class SelectionIteratorTest : SelectionJsdomTest
{
    // it("selection are iterable over the selected nodes")
    [Fact]
    public void SelectionAreIterableOverTheSelectedNodes()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        Assert.Equal([one, two], [.. D3.SelectAll([one, two])]);
    }

    // it("selection iteration merges nodes from all groups into a single array")
    [Fact]
    public void SelectionIterationMergesNodesFromAllGroupsIntoASingleArray()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        Assert.Equal([one, two], [.. D3.SelectAll([one, two]).SelectAll((node, d, i, nodes) => [node])]);
    }

    // it("selection iteration skips missing elements")
    [Fact]
    public void SelectionIterationSkipsMissingElements()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        Assert.Equal([one, two], [.. D3.SelectAll([null, one, null, two])]);
    }
}
