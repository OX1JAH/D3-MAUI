// Port of d3-selection/test/selection/select-test.js
using static D3Net.Tests.SelectionAsserts;

namespace D3Net.Tests;

public class SelectionSelectionSelectTest : SelectionJsdomTest
{
    // it("selection.select(…) returns a selection")
    [Fact]
    public void SelectionSelectReturnsASelection()
    {
        document.DocumentElement!.InnerHTML = "<h1>hello</h1>";
        Assert.IsType<Selection>(D3.Select(document).Select("h1"));
    }

    // it("selection.select(string) selects the first descendant that matches the selector string for each selected element")
    [Fact]
    public void SelectionSelectStringSelectsTheFirstDescendantThatMatchesTheSelectorStringForEachSelectedElement()
    {
        document.DocumentElement!.InnerHTML = "<h1><span id='one'></span><span id='two'></span></h1><h1><span id='three'></span><span id='four'></span></h1>";
        var one = document.QuerySelector("#one");
        var three = document.QuerySelector("#three");
        AssertSelection(D3.Select(document).SelectAll("h1").Select("span"), [[one, three]], [document]);
    }

    // it("selection.select(function) selects the return value of the given function for each selected element")
    [Fact]
    public void SelectionSelectFunctionSelectsTheReturnValueOfTheGivenFunctionForEachSelectedElement()
    {
        document.DocumentElement!.InnerHTML = "<span id='one'></span>";
        var one = document.QuerySelector("#one");
        AssertSelection(D3.Select(document).Select((node, d, i, nodes) => one), [[one]], [null]);
    }

    // it("selection.select(function) passes the selector function data, index and group")
    [Fact]
    public void SelectionSelectFunctionPassesTheSelectorFunctionDataIndexAndGroup()
    {
        document.DocumentElement!.InnerHTML = "<parent id='one'><child id='three'></child><child id='four'></child></parent><parent id='two'><child id='five'></child></parent>";
        var one = document.QuerySelector("#one");
        var two = document.QuerySelector("#two");
        var three = document.QuerySelector("#three");
        var four = document.QuerySelector("#four");
        var five = document.QuerySelector("#five");
        var results = new List<SelectionCall>();

        D3.SelectAll([one, two])
            .Datum((d, i) => "parent-" + i)
            .SelectAll("child")
            .Data((d, i) => SelectionCallAssert.ChildData(i))
            .Select((node, d, i, nodes) => { results.Add(new(node, d, i, [.. nodes])); return null; });

        SelectionCallAssert.Equal([
            (three, "child-0-0", 0, [three, four]),
            (four, "child-0-1", 1, [three, four]),
            (five, "child-1-0", 0, [five, null]),
        ], results);
    }

    // it("selection.select(…) propagates data if defined on the originating element")
    [Fact]
    public void SelectionSelectPropagatesDataIfDefinedOnTheOriginatingElement()
    {
        document.DocumentElement!.InnerHTML = "<parent><child>hello</child></parent>";
        var parent = document.QuerySelector("parent")!;
        var child = document.QuerySelector("child")!;
        parent.Datum = 0; // still counts as data even though falsey
        child.Datum = 42;
        D3.Select(parent).Select("child");
        Assert.Equal(0, child.Datum);
    }

    // it("selection.select(…) will not propagate data if not defined on the originating element")
    [Fact]
    public void SelectionSelectWillNotPropagateDataIfNotDefinedOnTheOriginatingElement()
    {
        document.DocumentElement!.InnerHTML = "<parent><child>hello</child></parent>";
        var parent = document.QuerySelector("parent")!;
        var child = document.QuerySelector("child")!;
        child.Datum = 42;
        D3.Select(parent).Select("child");
        Assert.Equal(42, child.Datum);
    }

    // it("selection.select(…) propagates parents from the originating selection")
    [Fact]
    public void SelectionSelectPropagatesParentsFromTheOriginatingSelection()
    {
        document.DocumentElement!.InnerHTML = "<parent><child>1</child></parent><parent><child>2</child></parent>";
        var parents = D3.Select(document).SelectAll("parent");
        var childs = parents.Select("child");
        AssertSelection(parents, [[.. document.QuerySelectorAll("parent")]], [document]);
        AssertSelection(childs, [[.. document.QuerySelectorAll("child")]], [document]);
        Assert.Same(parents._parents, childs._parents); // Not copied!
    }

    // it("selection.select(…) can select elements when the originating selection is nested")
    [Fact]
    public void SelectionSelectCanSelectElementsWhenTheOriginatingSelectionIsNested()
    {
        document.DocumentElement!.InnerHTML = "<parent id='one'><child><span id='three'></span></child></parent><parent id='two'><child><span id='four'></span></child></parent>";
        var one = document.QuerySelector("#one");
        var two = document.QuerySelector("#two");
        var three = document.QuerySelector("#three");
        var four = document.QuerySelector("#four");
        AssertSelection(D3.SelectAll([one, two]).SelectAll("child").Select("span"), [[three], [four]], [one, two]);
    }

    // it("selection.select(…) skips missing originating elements")
    [Fact]
    public void SelectionSelectSkipsMissingOriginatingElements()
    {
        document.DocumentElement!.InnerHTML = "<h1><span>hello</span></h1>";
        var h1 = document.QuerySelector("h1");
        var span = document.QuerySelector("span");
        AssertSelection(D3.SelectAll(new DomEventTarget?[] { null, h1 }).Select("span"), [[null, span]], [null]); // [, h1]
        AssertSelection(D3.SelectAll([null, h1]).Select("span"), [[null, span]], [null]);
        AssertSelection(D3.SelectAll([null, h1]).Select("span"), [[null, span]], [null]); // [undefined, h1]
    }

    // it("selection.select(…) skips missing originating elements when the originating selection is nested")
    [Fact]
    public void SelectionSelectSkipsMissingOriginatingElementsWhenTheOriginatingSelectionIsNested()
    {
        document.DocumentElement!.InnerHTML = "<parent id='one'><child></child><child><span id='three'></span></child></parent><parent id='two'><child></child><child><span id='four'></span></child></parent>";
        var one = document.QuerySelector("#one");
        var two = document.QuerySelector("#two");
        var three = document.QuerySelector("#three");
        var four = document.QuerySelector("#four");
        AssertSelection(D3.SelectAll([one, two]).SelectAll("child").Select((node, d, i, nodes) => (i & 1) != 0 ? node : null).Select("span"),
            [[null, three], [null, four]], [one, two]);
    }

    // it("selection.selection() returns itself")
    [Fact]
    public void SelectionSelectionReturnsItself()
    {
        document.DocumentElement!.InnerHTML = "<h1>hello</h1>";
        var sel = D3.Select(document).Select("h1");
        ISelectionSource source = sel;
        Assert.Same(sel, source.Selection());
        Assert.Same(sel, ((ISelectionSource)source.Selection()).Selection());
    }
}
