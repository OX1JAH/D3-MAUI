// Port of d3-selection/test/selection/order-test.js
namespace D3Net.Tests;

public class SelectionOrderTest : SelectionJsdomTest
{
    // it("selection.order() moves selected elements so that they are before their next sibling")
    [Fact]
    public void OrderMovesSelectedElementsSoThatTheyAreBeforeTheirNextSibling()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var selection = D3.SelectAll([two, one]);
        Assert.Same(selection, selection.Order());
        Assert.Null(one.NextSibling);
        Assert.Same(one, two.NextSibling);
    }

    // it("selection.order() only orders within each group")
    [Fact]
    public void OrderOnlyOrdersWithinEachGroup()
    {
        document.DocumentElement!.InnerHTML = "<h1><span id='one'></span></h1><h1><span id='two'></span></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var selection = D3.Select(document).SelectAll("h1").SelectAll("span");
        Assert.Same(selection, selection.Order());
        Assert.Null(one.NextSibling);
        Assert.Null(two.NextSibling);
    }
}
