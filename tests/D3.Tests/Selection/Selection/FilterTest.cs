// Port of d3-selection/test/selection/filter-test.js
using static D3Net.Tests.SelectionAsserts;

namespace D3Net.Tests;

public class SelectionFilterTest : SelectionJsdomTest
{
    // it("selection.filter(…) returns a selection")
    [Fact]
    public void SelectionFilterReturnsASelection()
    {
        document.DocumentElement!.InnerHTML = "<h1>hello</h1>";
        Assert.IsType<Selection>(D3.Select(document.Body).Filter("body"));
    }

    // it("selection.filter(string) retains the selected elements that matches the selector string")
    [Fact]
    public void SelectionFilterStringRetainsTheSelectedElementsThatMatchesTheSelectorString()
    {
        document.DocumentElement!.InnerHTML = "<h1><span id='one'></span><span id='two'></span></h1><h1><span id='three'></span><span id='four'></span></h1>";
        var one = document.QuerySelector("#one");
        var three = document.QuerySelector("#three");
        AssertSelection(D3.Select(document).SelectAll("span").Filter("#one,#three"), [[one, three]], [document]);
    }

    // it("selection.filter(function) retains elements for which the given function returns true")
    [Fact]
    public void SelectionFilterFunctionRetainsElementsForWhichTheGivenFunctionReturnsTrue()
    {
        document.DocumentElement!.InnerHTML = "<h1><span id='one'></span><span id='two'></span></h1><h1><span id='three'></span><span id='four'></span></h1>";
        var one = document.QuerySelector("#one");
        var two = document.QuerySelector("#two");
        var three = document.QuerySelector("#three");
        var four = document.QuerySelector("#four");
        AssertSelection(D3.SelectAll([one, two, three, four]).Filter((d, i) => i & 1), [[two, four]], [null]);
    }

    // it("selection.filter(function) passes the selector function data, index and group")
    [Fact]
    public void SelectionFilterFunctionPassesTheSelectorFunctionDataIndexAndGroup()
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
            .Filter((node, d, i, nodes) => { results.Add(new(node, d, i, [.. nodes])); return null; });

        SelectionCallAssert.Equal([
            (three, "child-0-0", 0, [three, four]),
            (four, "child-0-1", 1, [three, four]),
            (five, "child-1-0", 0, [five, null]),
        ], results);
    }

    // it("selection.filter(…) propagates parents from the originating selection")
    [Fact]
    public void SelectionFilterPropagatesParentsFromTheOriginatingSelection()
    {
        document.DocumentElement!.InnerHTML = "<parent><child>1</child></parent><parent><child>2</child></parent>";
        var parents = D3.Select(document).SelectAll("parent");
        var parents2 = parents.Filter((node, d, i, nodes) => true);
        AssertSelection(parents, [[.. document.QuerySelectorAll("parent")]], [document]);
        AssertSelection(parents2, [[.. document.QuerySelectorAll("parent")]], [document]);
        Assert.Same(parents._parents, parents2._parents); // Not copied!
    }

    // it("selection.filter(…) can filter elements when the originating selection is nested")
    [Fact]
    public void SelectionFilterCanFilterElementsWhenTheOriginatingSelectionIsNested()
    {
        document.DocumentElement!.InnerHTML = "<parent id='one'><child><span id='three'></span></child></parent><parent id='two'><child><span id='four'></span></child></parent>";
        var one = document.QuerySelector("#one");
        var two = document.QuerySelector("#two");
        var three = document.QuerySelector("#three");
        var four = document.QuerySelector("#four");
        AssertSelection(D3.SelectAll([one, two]).SelectAll("span").Filter("*"), [[three], [four]], [one, two]);
    }

    // it("selection.filter(…) skips missing originating elements and does not retain the original indexes")
    [Fact]
    public void SelectionFilterSkipsMissingOriginatingElementsAndDoesNotRetainTheOriginalIndexes()
    {
        document.DocumentElement!.InnerHTML = "<h1>hello</h1>";
        var h1 = document.QuerySelector("h1");
        AssertSelection(D3.SelectAll(new DomEventTarget?[] { null, h1 }).Filter("*"), [[h1]], [null]); // [, h1]
        AssertSelection(D3.SelectAll([null, h1]).Filter("*"), [[h1]], [null]);
        AssertSelection(D3.SelectAll([null, h1]).Filter("*"), [[h1]], [null]); // [undefined, h1]
    }

    // it("selection.filter(…) skips missing originating elements when the originating selection is nested")
    [Fact]
    public void SelectionFilterSkipsMissingOriginatingElementsWhenTheOriginatingSelectionIsNested()
    {
        document.DocumentElement!.InnerHTML = "<parent id='one'><child></child><child id='three'></child></parent><parent id='two'><child></child><child id='four'></child></parent>";
        var one = document.QuerySelector("#one");
        var two = document.QuerySelector("#two");
        var three = document.QuerySelector("#three");
        var four = document.QuerySelector("#four");
        AssertSelection(D3.SelectAll([one, two]).SelectAll("child").Select((node, d, i, nodes) => (i & 1) != 0 ? node : null).Filter("*"),
            [[three], [four]], [one, two]);
    }
}
