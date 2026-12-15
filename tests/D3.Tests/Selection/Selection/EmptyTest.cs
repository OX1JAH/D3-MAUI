// Port of d3-selection/test/selection/empty-test.js
namespace D3Net.Tests;

public class SelectionEmptyTest : SelectionJsdomTest
{
    // it("selection.empty() return false if the selection is not empty")
    [Fact]
    public void SelectionEmptyReturnFalseIfTheSelectionIsNotEmpty()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        Assert.False(D3.Select(document).Empty());
    }

    // it("selection.empty() return true if the selection is empty")
    [Fact]
    public void SelectionEmptyReturnTrueIfTheSelectionIsEmpty()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        Assert.True(D3.Select(null).Empty());
        Assert.True(D3.SelectAll(Array.Empty<DomEventTarget?>()).Empty());
        Assert.True(D3.SelectAll(new DomEventTarget?[1]).Empty());
    }
}
