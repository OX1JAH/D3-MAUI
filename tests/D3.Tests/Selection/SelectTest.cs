// Port of d3-selection/test/select-test.js
using static D3Net.Tests.SelectionAsserts;

namespace D3Net.Tests;

public class SelectionSelectTest : SelectionJsdomTest
{
    // it("select(…) returns an instanceof selection")
    [Fact]
    public void SelectReturnsAnInstanceofSelection()
    {
        document.DocumentElement!.InnerHTML = "<h1>hello</h1>";
        Assert.IsType<Selection>(D3.Select(document));
    }

    // it("select(string) selects the first element that matches the selector string")
    [Fact]
    public void SelectStringSelectsTheFirstElementThatMatchesTheSelectorString()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one'>foo</h1><h1 id='two'>bar</h1>";
        AssertSelection(D3.Select("h1"), [[document.QuerySelector("h1")]], [document.DocumentElement]);
    }

    // it("select(element) selects the given element")
    [Fact]
    public void SelectElementSelectsTheGivenElement()
    {
        document.DocumentElement!.InnerHTML = "<h1>hello</h1>";
        AssertSelection(D3.Select(document.Body), [[document.Body]]);
        AssertSelection(D3.Select(document.DocumentElement), [[document.DocumentElement]]);
    }

    // it("select(window) selects the given window")
    [Fact]
    public void SelectWindowSelectsTheGivenWindow()
    {
        document.DocumentElement!.InnerHTML = "<h1>hello</h1>";
        AssertSelection(D3.Select(document.DefaultView), [[document.DefaultView]]);
    }

    // it("select(document) selects the given document")
    [Fact]
    public void SelectDocumentSelectsTheGivenDocument()
    {
        document.DocumentElement!.InnerHTML = "<h1>hello</h1>";
        AssertSelection(D3.Select(document), [[document]]);
    }

    // it("select(null) selects null")
    [Fact]
    public void SelectNullSelectsNull()
    {
        document.DocumentElement!.InnerHTML = "<h1>hello</h1><null></null><undefined></undefined>";
        AssertSelection(D3.Select(null), [[null]]);
        AssertSelection(D3.Select((DomEventTarget?)null), [[null]]); // select(undefined)
        AssertSelection(D3.Select(), [[null]]);
    }

    // it("select(object) selects an arbitrary object")
    [Fact]
    public void SelectObjectSelectsAnArbitraryObject()
    {
        var @object = new DomEventTarget();
        AssertSelection(D3.Select(@object), [[@object]]);
    }
}
