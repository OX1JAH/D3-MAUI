// Port of d3-selection/test/selection/size-test.js
namespace D3Net.Tests;

public class SelectionSizeTest : SelectionJsdomTest
{
    // it("selection.size() returns the number of selected elements")
    [Fact]
    public void SelectionSizeReturnsTheNumberOfSelectedElements()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var one = document.QuerySelector("#one");
        var two = document.QuerySelector("#two");
        Assert.Equal(0, D3.SelectAll(Array.Empty<DomEventTarget?>()).Size());
        Assert.Equal(1, D3.SelectAll([one]).Size());
        Assert.Equal(2, D3.SelectAll([one, two]).Size());
    }

    // it("selection.size() skips missing elements")
    [Fact]
    public void SelectionSizeSkipsMissingElements()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var one = document.QuerySelector("#one");
        var two = document.QuerySelector("#two");
        Assert.Equal(2, D3.SelectAll([null, one, null, two]).Size());
    }
}
