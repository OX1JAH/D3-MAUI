// Port of d3-selection/test/selection/each-test.js
using static D3Net.Tests.SelectionAsserts;

namespace D3Net.Tests;

public class SelectionEachTest : SelectionJsdomTest
{
    // it("selection.each(function) calls the specified function for each selected element in order")
    [Fact]
    public void SelectionEachFunctionCallsTheSpecifiedFunctionForEachSelectedElementInOrder()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var result = new List<object?>();
        var one = document.QuerySelector("#one");
        var two = document.QuerySelector("#two");
        var selection = D3.SelectAll([one, two]).Datum((d, i) => "node-" + i);
        Assert.Same(selection, selection.Each((node, d, i, nodes) => result.AddRange([node, d, i, nodes])));
        Assert.True(DeepEqual(new object?[] { one, "node-0", 0, new[] { one, two }, two, "node-1", 1, new[] { one, two } }, result));
    }

    // it("selection.each(function) skips missing elements")
    [Fact]
    public void SelectionEachFunctionSkipsMissingElements()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var result = new List<object?>();
        var one = document.QuerySelector("#one");
        var two = document.QuerySelector("#two");
        var selection = D3.SelectAll([null, one, null, two]).Datum((d, i) => "node-" + i);
        Assert.Same(selection, selection.Each((node, d, i, nodes) => result.AddRange([node, d, i, nodes])));
        Assert.True(DeepEqual(new object?[] { one, "node-1", 1, new[] { null, one, null, two }, two, "node-3", 3, new[] { null, one, null, two } }, result));
    }
}
