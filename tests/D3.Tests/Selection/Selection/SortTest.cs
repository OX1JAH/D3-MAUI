// Port of d3-selection/test/selection/sort-test.js
using static D3Net.Tests.SelectionAsserts;

namespace D3Net.Tests;

public class SelectionSortTest : SelectionJsdomTest
{
    // JS: function() { return +this.getAttribute("data-value"); }
    private static readonly SelectionFn<object?> DataValue = (that, d, i, nodes) =>
        Js.ToNumber(((DomElement)that).GetAttribute("data-value"));

    // it("selection.sort(…) returns a new selection, sorting each group’s data, and then ordering the elements to match")
    [Fact]
    public void SortReturnsANewSelectionSortingEachGroupSDataAndThenOrderingTheElementsToMatch()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one' data-value='1'></h1><h1 id='two' data-value='0'></h1><h1 id='three' data-value='2'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var three = document.QuerySelector("#three")!;
        var selection0 = D3.SelectAll([two, three, one]).Datum(DataValue);
        var selection1 = selection0.Sort((double a, double b) => a - b);
        AssertSelection(selection0, [[two, three, one]], [null]);
        AssertSelection(selection1, [[two, one, three]], [null]);
        Assert.Same(one, two.NextSibling);
        Assert.Same(three, one.NextSibling);
        Assert.Null(three.NextSibling);
    }

    // it("selection.sort(…) sorts each group separately")
    [Fact]
    public void SortSortsEachGroupSeparately()
    {
        document.DocumentElement!.InnerHTML = "<div id='one'><h1 id='three' data-value='1'></h1><h1 id='four' data-value='0'></h1></div><div id='two'><h1 id='five' data-value='3'></h1><h1 id='six' data-value='-1'></h1></div>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var three = document.QuerySelector("#three")!;
        var four = document.QuerySelector("#four")!;
        var five = document.QuerySelector("#five")!;
        var six = document.QuerySelector("#six")!;
        var selection = D3.SelectAll([one, two]).SelectAll("h1").Datum(DataValue);
        AssertSelection(selection.Sort((a, b) => Js.ToNumber(a) - Js.ToNumber(b)), [[four, three], [six, five]], [one, two]);
        Assert.Same(three, four.NextSibling);
        Assert.Null(three.NextSibling);
        Assert.Same(five, six.NextSibling);
        Assert.Null(five.NextSibling);
    }

    // it("selection.sort() uses natural ascending order")
    [Fact]
    public void SortUsesNaturalAscendingOrder()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var selection = D3.SelectAll([two, one]).Datum((that, d, i, nodes) => null); // JS: function(d, i) { i; } returns undefined
        AssertSelection(selection.Sort(), [[two, one]], [null]);
        Assert.Null(one.NextSibling);
        Assert.Same(one, two.NextSibling);
    }

    // it("selection.sort() puts missing elements at the end of each group")
    [Fact]
    public void SortPutsMissingElementsAtTheEndOfEachGroup()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        D3.SelectAll([two, one]).Datum((that, d, i, nodes) => i);
        AssertSelection(D3.SelectAll([null, one, null, two]).Sort(), [[two, one, null, null]], [null]);
        Assert.Same(one, two.NextSibling);
        Assert.Null(one.NextSibling);
    }

    // it("selection.sort(function) puts missing elements at the end of each group")
    [Fact]
    public void SortFunctionPutsMissingElementsAtTheEndOfEachGroup()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        D3.SelectAll([two, one]).Datum((that, d, i, nodes) => i);
        AssertSelection(D3.SelectAll([null, one, null, two]).Sort((int a, int b) => b - a), [[one, two, null, null]], [null]);
        Assert.Same(two, one.NextSibling);
        Assert.Null(two.NextSibling);
    }

    // it("selection.sort(function) uses the specified data comparator function")
    [Fact]
    public void SortFunctionUsesTheSpecifiedDataComparatorFunction()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var selection = D3.SelectAll([two, one]).Datum((that, d, i, nodes) => i);
        AssertSelection(selection.Sort((int a, int b) => b - a), [[one, two]], [null]);
        Assert.Same(two, one.NextSibling);
        Assert.Null(two.NextSibling);
    }

    // it("selection.sort(function) returns a new selection, and does not modify the groups array in-place")
    [Fact]
    public void SortFunctionReturnsANewSelectionAndDoesNotModifyTheGroupsArrayInPlace()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var selection0 = D3.SelectAll([one, two]).Datum((that, d, i, nodes) => i);
        var selection1 = selection0.Sort((int a, int b) => b - a);
        var selection2 = selection1.Sort();
        AssertSelection(selection0, [[one, two]], [null]);
        AssertSelection(selection1, [[two, one]], [null]);
        AssertSelection(selection2, [[one, two]], [null]);
    }
}
