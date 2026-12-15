// Port of d3-selection/test/selection/merge-test.js
using static D3Net.Tests.SelectionAsserts;

namespace D3Net.Tests;

public class SelectionMergeTest : SelectionJsdomTest
{
    // it("selection.merge(selection) returns a new selection, merging the two selections")
    [Fact]
    public void SelectionMergeSelectionReturnsANewSelectionMergingTheTwoSelections()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one'>one</h1><h1 id='two'>two</h1>";
        var one = document.QuerySelector("#one");
        var two = document.QuerySelector("#two");
        var selection0 = D3.Select(document.Body).SelectAll("h1");
        var selection1 = selection0.Select((node, d, i, nodes) => (i & 1) != 0 ? node : null);
        var selection2 = selection0.Select((node, d, i, nodes) => (i & 1) != 0 ? null : node);
        AssertSelection(selection1.Merge(selection2), [[one, two]], [document.Body]);
        AssertSelection(selection1, [[null, two]], [document.Body]);
        AssertSelection(selection2, [[one, null]], [document.Body]);
    }

    // it("selection.merge(selection) returns a selection with the same size and parents as this selection")
    [Fact]
    public void SelectionMergeSelectionReturnsASelectionWithTheSameSizeAndParentsAsThisSelection()
    {
        document.DocumentElement!.InnerHTML = "<div id='body0'><h1 name='one'>one</h1><h1 name='two'>two</h1></div><div id='body1'><h1 name='one'>one</h1><h1 name='two'>two</h1><h1 name='three'>three</h1></div>";
        var body0 = document.QuerySelector("#body0")!;
        var body1 = document.QuerySelector("#body1")!;
        var one0 = body0.QuerySelector("[name='one']");
        var one1 = body1.QuerySelector("[name='one']");
        var two0 = body0.QuerySelector("[name='two']");
        var two1 = body1.QuerySelector("[name='two']");
        var three1 = body1.QuerySelector("[name='three']");
        AssertSelection(D3.Select(body0).SelectAll("h1").Merge(D3.Select(body1).SelectAll("h1")), [[one0, two0]], [body0]);
        AssertSelection(D3.Select(body1).SelectAll("h1").Merge(D3.Select(body0).SelectAll("h1")), [[one1, two1, three1]], [body1]);
    }

    // it("selection.merge(selection) reuses groups from this selection if the other selection has fewer groups")
    [Fact]
    public void SelectionMergeSelectionReusesGroupsFromThisSelectionIfTheOtherSelectionHasFewerGroups()
    {
        document.DocumentElement!.InnerHTML = "<parent><child></child><child></child></parent><parent><child></child><child></child></parent>";
        var selection0 = D3.SelectAll("parent").SelectAll("child");
        var selection1 = D3.SelectAll("parent:first-child").SelectAll("child");
        var selection01 = selection0.Merge(selection1);
        var selection10 = selection1.Merge(selection0);
        AssertSelection(selection01, selection0);
        AssertSelection(selection10, selection1);
        Assert.Same(selection0._groups[1], selection01._groups[1]);
    }

    // it("selection.merge(selection) reuses this selection’s parents")
    [Fact]
    public void SelectionMergeSelectionReusesThisSelectionSParents()
    {
        document.DocumentElement!.InnerHTML = "<parent><child></child><child></child></parent><parent><child></child><child></child></parent>";
        var selection0 = D3.SelectAll("parent").SelectAll("child");
        var selection1 = D3.SelectAll("parent:first-child").SelectAll("child");
        var selection01 = selection0.Merge(selection1);
        var selection10 = selection1.Merge(selection0);
        Assert.Same(selection0._parents, selection01._parents);
        Assert.Same(selection1._parents, selection10._parents);
    }

    // it("selection.merge(transition) returns a new selection, merging the two selections")
    [Fact]
    public void SelectionMergeTransitionReturnsANewSelectionMergingTheTwoSelections()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one'>one</h1><h1 id='two'>two</h1>";
        var one = document.QuerySelector("#one");
        var two = document.QuerySelector("#two");
        var selection0 = D3.Select(document.Body).SelectAll("h1");
        var selection1 = selection0.Select((node, d, i, nodes) => (i & 1) != 0 ? node : null);
        var selection2 = selection0.Select((node, d, i, nodes) => (i & 1) != 0 ? null : node);
        AssertSelection(selection1.Merge(new MockTransition(selection2)), [[one, two]], [document.Body]);
    }

    private sealed class MockTransition(Selection selection) : ISelectionSource
    {
        public Selection Selection() => selection;
    }
}
