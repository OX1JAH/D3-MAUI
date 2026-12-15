// Port of d3-selection/test/selection/index-test.js
namespace D3Net.Tests;

/// <summary>The C# form of JS <c>selection.prototype.checked = function(value) { … }</c>: extension methods.</summary>
internal static class SelectionIndexTestExtensions
{
    public static object? Checked(this Selection s) => s.Property("checked");

    public static Selection Checked(this Selection s, object? value) => s.Property("checked", Js.Truthy(value));
}

public class SelectionIndexTest : SelectionJsdomTest
{
    // it("selection() returns a selection of the document element")
    [Fact]
    public void SelectionReturnsASelectionOfTheDocumentElement()
    {
        Assert.Same(document.DocumentElement, D3.Selection().Node());
    }

    // it("selection.prototype can be extended")
    [Fact]
    public void SelectionPrototypeCanBeExtended()
    {
        document.DocumentElement!.InnerHTML = "<input type='checkbox'>";
        var s = D3.Select(document.QuerySelector("[type=checkbox]"));
        Assert.Equal(false, s.Checked());
        Assert.Same(s, s.Checked(true));
        Assert.Equal(true, s.Checked());
    }

    // it("selection() returns an instanceof selection")
    [Fact]
    public void SelectionReturnsAnInstanceofSelection()
    {
        Assert.IsType<Selection>(D3.Selection());
    }
}
