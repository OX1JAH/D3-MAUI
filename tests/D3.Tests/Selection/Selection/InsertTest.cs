// Port of d3-selection/test/selection/insert-test.js
using static D3Net.Tests.SelectionAsserts;

namespace D3Net.Tests;

public class SelectionInsertTest : SelectionJsdomTest
{
    // it("selection.insert(name, before) inserts a new element of the specified name before the specified child of each selected element")
    [Fact]
    public void InsertNameBefore_InsertsANewElementOfTheSpecifiedNameBeforeTheSpecifiedChildOfEachSelectedElement()
    {
        document.DocumentElement!.InnerHTML = "<div id='one'><span class='before'></span></div><div id='two'><span class='before'></span></div>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var selection = D3.SelectAll([one, two]).Insert("span", ".before");
        var three = one.QuerySelector("span:first-child");
        var four = two.QuerySelector("span:first-child");
        AssertSelection(selection, [[three, four]], [null]);
    }

    // it("selection.insert(function, function) inserts the returned element before the specified child of each selected element")
    [Fact]
    public void InsertFunctionFunction_InsertsTheReturnedElementBeforeTheSpecifiedChildOfEachSelectedElement()
    {
        document.DocumentElement!.InnerHTML = "<div id='one'><span class='before'></span></div><div id='two'><span class='before'></span></div>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var selection = D3.SelectAll([one, two]).Insert(() => document.CreateElement("SPAN"), (node, d, i, nodes) => ((DomNode)node).FirstChild);
        var three = one.QuerySelector("span:first-child");
        var four = two.QuerySelector("span:first-child");
        AssertSelection(selection, [[three, four]], [null]);
    }

    // it("selection.insert(function, function) inserts the returned element as the last child if the selector function returns null")
    [Fact]
    public void InsertFunctionFunction_InsertsTheReturnedElementAsTheLastChildIfTheSelectorFunctionReturnsNull()
    {
        document.DocumentElement!.InnerHTML = "<div id='one'><span class='before'></span></div><div id='two'><span class='before'></span></div>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var selection = D3.SelectAll([one, two]).Insert(() => document.CreateElement("SPAN"), (node, d, i, nodes) => null);
        var three = one.QuerySelector("span:last-child");
        var four = two.QuerySelector("span:last-child");
        AssertSelection(selection, [[three, four]], [null]);
    }

    // it("selection.insert(name, function) passes the selector function data, index and group")
    [Fact]
    public void InsertNameFunction_PassesTheSelectorFunctionDataIndexAndGroup()
    {
        document.DocumentElement!.InnerHTML = "<parent id='one'><child id='three'></child><child id='four'></child></parent><parent id='two'><child id='five'></child></parent>";
        var one = document.QuerySelector("#one");
        var two = document.QuerySelector("#two");
        var three = document.QuerySelector("#three");
        var four = document.QuerySelector("#four");
        var five = document.QuerySelector("#five");
        var results = new List<(DomEventTarget, object?, int, DomEventTarget?[])>();

        D3.SelectAll([one, two])
            .Datum((d, i) => "parent-" + i)
            .SelectAll("child")
            .Data((d, i) => new[] { 0, 1 }.Select(j => "child-" + i + "-" + j).ToArray())
            .Insert("span", (node, d, i, nodes) => { results.Add((node, d, i, nodes.ToArray())); return null; });

        SelectionCallRecords.AssertCalls(
        [
            (three!, "child-0-0", 0, [three, four]),
            (four!, "child-0-1", 1, [three, four]),
            (five!, "child-1-0", 0, [five, null]),
        ], results);
    }
}
