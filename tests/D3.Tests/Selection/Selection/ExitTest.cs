// Port of d3-selection/test/selection/exit-test.js
using static D3Net.Tests.SelectionAsserts;

namespace D3Net.Tests;

public class SelectionExitTest : SelectionJsdomTest
{
    // it("selection.exit() returns an empty selection before a data-join")
    [Fact]
    public void ExitReturnsAnEmptySelectionBeforeADataJoin()
    {
        document.DocumentElement!.InnerHTML = "<h1>hello</h1>";
        var selection = D3.Select(document.Body);
        AssertSelection(selection.Exit(), [[null]]);
    }

    // it("selection.exit() shares the update selection’s parents")
    [Fact]
    public void ExitSharesTheUpdateSelectionSParents()
    {
        document.DocumentElement!.InnerHTML = "<h1>hello</h1>";
        var selection = D3.Select(document.Body);
        Assert.Same(selection._parents, selection.Exit()._parents);
    }

    // it("selection.exit() returns the same selection each time")
    [Fact]
    public void ExitReturnsTheSameSelectionEachTime()
    {
        document.DocumentElement!.InnerHTML = "<h1>hello</h1>";
        var selection = D3.Select(document.Body);
        AssertSelection(selection.Exit(), selection.Exit());
    }

    // it("selection.exit() contains unbound elements after a data-join")
    [Fact]
    public void ExitContainsUnboundElementsAfterADataJoin()
    {
        document.DocumentElement!.InnerHTML = "<div id='one'></div><div id='two'></div>";
        var selection = D3.Select(document.Body).SelectAll("div").Data(["foo"]);
        AssertSelection(selection.Exit(), [[null, document.Body!.QuerySelector("#two")]], [document.Body]);
    }

    // it("selection.exit() uses the order of the originating selection")
    [Fact]
    public void ExitUsesTheOrderOfTheOriginatingSelection()
    {
        document.DocumentElement!.InnerHTML = "<div id='one'></div><div id='two'></div><div id='three'></div>";
        var selection = D3.Select(document.Body).SelectAll("div")
            .Data(["three", "one"], (that, d, i, nodes) => Js.Truthy(d) ? d : ((DomElement)that!).Id);
        AssertSelection(selection.Exit(), [[null, document.Body!.QuerySelector("#two"), null]], [document.Body]);
    }
}
