// Port of d3-selection/test/window-test.js
namespace D3Net.Tests;

public class SelectionWindowTest : SelectionJsdomTest
{
    // it("window(node) returns node.ownerDocument.defaultView")
    [Fact]
    public void WindowNodeReturnsNodeOwnerDocumentDefaultView()
    {
        Assert.Same(document.DefaultView, D3.Window(document.Body!));
    }

    // it("window(document) returns document.defaultView")
    [Fact]
    public void WindowDocumentReturnsDocumentDefaultView()
    {
        Assert.Same(document.DefaultView, D3.Window(document));
    }

    // it("window(window) returns window")
    [Fact]
    public void WindowWindowReturnsWindow()
    {
        var window = document.DefaultView!;
        Assert.Same(window, D3.Window(window));
    }
}
