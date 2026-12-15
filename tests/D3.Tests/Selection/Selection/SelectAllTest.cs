// Port of d3-selection/test/selection/selectAll-test.js
using static D3Net.Tests.SelectionAsserts;

namespace D3Net.Tests;

public class SelectionSelectionSelectAllTest : SelectionJsdomTest
{
    // it("selection.selectAll(…) returns a selection")
    [Fact]
    public void SelectionSelectAllReturnsASelection()
    {
        document.DocumentElement!.InnerHTML = "<h1>hello</h1>";
        Assert.IsType<Selection>(D3.Select(document).SelectAll("h1"));
    }

    // it("selection.selectAll(string) selects all descendants that match the selector string for each selected element")
    [Fact]
    public void SelectionSelectAllStringSelectsAllDescendantsThatMatchTheSelectorStringForEachSelectedElement()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one'><span></span><span></span></h1><h1 id='two'><span></span><span></span></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        AssertSelection(D3.SelectAll([one, two]).SelectAll("span"),
            [[.. one.QuerySelectorAll("span")], [.. two.QuerySelectorAll("span")]], [one, two]);
    }

    // it("selection.selectAll(function) selects the return values of the given function for each selected element")
    [Fact]
    public void SelectionSelectAllFunctionSelectsTheReturnValuesOfTheGivenFunctionForEachSelectedElement()
    {
        document.DocumentElement!.InnerHTML = "<span id='one'></span>";
        var one = document.QuerySelector("#one");
        AssertSelection(D3.Select(document).SelectAll((node, d, i, nodes) => [one]), [[one]], [document]);
    }

    // it("selection.selectAll(function) passes the selector function data, index and group")
    [Fact]
    public void SelectionSelectAllFunctionPassesTheSelectorFunctionDataIndexAndGroup()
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
            .SelectAll((node, d, i, nodes) => { results.Add(new(node, d, i, [.. nodes])); return null; });

        SelectionCallAssert.Equal([
            (three, "child-0-0", 0, [three, four]),
            (four, "child-0-1", 1, [three, four]),
            (five, "child-1-0", 0, [five, null]),
        ], results);
    }

    // it("selection.selectAll(…) will not propagate data")
    [Fact]
    public void SelectionSelectAllWillNotPropagateData()
    {
        document.DocumentElement!.InnerHTML = "<parent><child>hello</child></parent>";
        var parent = document.QuerySelector("parent")!;
        var child = document.QuerySelector("child")!;
        parent.Datum = 42;
        D3.Select(parent).SelectAll("child");
        Assert.False(child.HasDatum);
    }

    // it("selection.selectAll(…) groups selected elements by their parent in the originating selection")
    [Fact]
    public void SelectionSelectAllGroupsSelectedElementsByTheirParentInTheOriginatingSelection()
    {
        document.DocumentElement!.InnerHTML = "<parent id='one'><child id='three'></child></parent><parent id='two'><child id='four'></child></parent>";
        var one = document.QuerySelector("#one");
        var two = document.QuerySelector("#two");
        var three = document.QuerySelector("#three");
        var four = document.QuerySelector("#four");
        AssertSelection(D3.Select(document).SelectAll("parent").SelectAll("child"), [[three], [four]], [one, two]);
        AssertSelection(D3.Select(document).SelectAll("child"), [[three, four]], [document]);
    }

    // it("selection.selectAll(…) can select elements when the originating selection is nested")
    [Fact]
    public void SelectionSelectAllCanSelectElementsWhenTheOriginatingSelectionIsNested()
    {
        document.DocumentElement!.InnerHTML = "<parent id='one'><child id='three'><span id='five'></span></child></parent><parent id='two'><child id='four'><span id='six'></span></child></parent>";
        var one = document.QuerySelector("#one");
        var two = document.QuerySelector("#two");
        var three = document.QuerySelector("#three");
        var four = document.QuerySelector("#four");
        var five = document.QuerySelector("#five");
        var six = document.QuerySelector("#six");
        AssertSelection(D3.SelectAll([one, two]).SelectAll("child").SelectAll("span"), [[five], [six]], [three, four]);
    }

    // it("selection.selectAll(…) skips missing originating elements")
    [Fact]
    public void SelectionSelectAllSkipsMissingOriginatingElements()
    {
        document.DocumentElement!.InnerHTML = "<h1><span>hello</span></h1>";
        var h1 = document.QuerySelector("h1");
        var span = document.QuerySelector("span");
        AssertSelection(D3.SelectAll(new DomEventTarget?[] { null, h1 }).SelectAll("span"), [[span]], [h1]); // [, h1]
        AssertSelection(D3.SelectAll([null, h1]).SelectAll("span"), [[span]], [h1]);
        AssertSelection(D3.SelectAll([null, h1]).SelectAll("span"), [[span]], [h1]); // [undefined, h1]
    }

    // it("selection.selectAll(…) skips missing originating elements when the originating selection is nested")
    [Fact]
    public void SelectionSelectAllSkipsMissingOriginatingElementsWhenTheOriginatingSelectionIsNested()
    {
        document.DocumentElement!.InnerHTML = "<parent id='one'><child></child><child id='three'><span id='five'></span></child></parent><parent id='two'><child></child><child id='four'><span id='six'></span></child></parent>";
        var one = document.QuerySelector("#one");
        var two = document.QuerySelector("#two");
        var three = document.QuerySelector("#three");
        var four = document.QuerySelector("#four");
        var five = document.QuerySelector("#five");
        var six = document.QuerySelector("#six");
        AssertSelection(D3.SelectAll([one, two]).SelectAll("child").Select((node, d, i, nodes) => (i & 1) != 0 ? node : null).SelectAll("span"),
            [[five], [six]], [three, four]);
    }
}
