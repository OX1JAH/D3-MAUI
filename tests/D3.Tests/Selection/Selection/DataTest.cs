// Port of d3-selection/test/selection/data-test.js
using static D3Net.Tests.SelectionAsserts;

namespace D3Net.Tests;

public class SelectionDataTest : SelectionJsdomTest
{
    private DomElement Q(string selector) => document.Body!.QuerySelector(selector)!;

    private static object? Or(object? a, object? b) => Js.Truthy(a) ? a : b;

    private static IEnumerable<string> Iterable(params string[] values)
    {
        foreach (var v in values) yield return v;
    }

    // it("selection.data(values) binds the specified values to the selected elements by index")
    [Fact]
    public void DataValuesBindsTheSpecifiedValuesToTheSelectedElementsByIndex()
    {
        document.DocumentElement!.InnerHTML = "<div id='one'></div><div id='two'></div><div id='three'></div>";
        DomElement one = Q("#one"), two = Q("#two"), three = Q("#three");
        var selection = D3.Select(document.Body).SelectAll("div").Data(["foo", "bar", "baz"]);
        Assert.Equal("foo", one.Datum);
        Assert.Equal("bar", two.Datum);
        Assert.Equal("baz", three.Datum);
        AssertSelection(selection, [[one, two, three]], [document.Body], enter: [[null, null, null]], exit: [[null, null, null]]);
    }

    // it("selection.data(values) accepts an iterable")
    [Fact]
    public void DataValuesAcceptsAnIterable()
    {
        document.DocumentElement!.InnerHTML = "<div id='one'></div><div id='two'></div><div id='three'></div>";
        var selection = D3.Select(document.Body).SelectAll("div").Data(Iterable("foo", "bar", "baz"));
        Assert.Equal(["foo", "bar", "baz"], selection.Data());
    }

    // it("selection.data(null) is not allowed")
    [Fact]
    public void DataNullIsNotAllowed()
    {
        document.DocumentElement!.InnerHTML = "<div id='one'></div><div id='two'></div><div id='three'></div>";
        var e = Assert.ThrowsAny<Exception>(() => { D3.Select(document.Body).SelectAll("div").Data((IEnumerable<object?>)null!); });
        Assert.Matches("null", e.Message);
    }

    // it("selection.data() returns the bound data")
    [Fact]
    public void DataReturnsTheBoundData()
    {
        document.DocumentElement!.InnerHTML = "<div id='one'></div><div id='two'></div><div id='three'></div>";
        var selection = D3.Select(document.Body).SelectAll("div").Data(["foo", "bar", "baz"]);
        Assert.Equal(["foo", "bar", "baz"], selection.Data());
    }

    // it("selection.data(values) puts unbound data in the enter selection")
    [Fact]
    public void DataValuesPutsUnboundDataInTheEnterSelection()
    {
        document.DocumentElement!.InnerHTML = "<div id='one'></div><div id='two'></div>";
        DomElement one = Q("#one"), two = Q("#two");
        var selection = D3.Select(document.Body).SelectAll("div").Data(["foo", "bar", "baz"]);
        Assert.Equal("foo", one.Datum);
        Assert.Equal("bar", two.Datum);
        AssertSelection(selection, [[one, two, null]], [document.Body],
            enter: [[null, null, EnterNode(document.Body!, "baz")]],
            exit: [[null, null]]);
    }

    // it("selection.data(values) puts unbound elements in the exit selection")
    [Fact]
    public void DataValuesPutsUnboundElementsInTheExitSelection()
    {
        document.DocumentElement!.InnerHTML = "<div id='one'></div><div id='two'></div><div id='three'></div>";
        DomElement one = Q("#one"), two = Q("#two"), three = Q("#three");
        var selection = D3.Select(document.Body).SelectAll("div").Data(["foo", "bar"]);
        Assert.Equal("foo", one.Datum);
        Assert.Equal("bar", two.Datum);
        AssertSelection(selection, [[one, two]], [document.Body], enter: [[null, null]], exit: [[null, null, three]]);
    }

    // it("selection.data(values) binds the specified values to each group independently")
    [Fact]
    public void DataValuesBindsTheSpecifiedValuesToEachGroupIndependently()
    {
        document.DocumentElement!.InnerHTML = "<div id='zero'><span id='one'></span><span id='two'></span></div><div id='three'><span id='four'></span><span id='five'></span></div>";
        DomElement zero = Q("#zero"), one = Q("#one"), two = Q("#two"), three = Q("#three"), four = Q("#four"), five = Q("#five");
        var selection = D3.Select(document.Body).SelectAll("div").SelectAll("span").Data(["foo", "bar"]);
        Assert.Equal("foo", one.Datum);
        Assert.Equal("bar", two.Datum);
        Assert.Equal("foo", four.Datum);
        Assert.Equal("bar", five.Datum);
        AssertSelection(selection, [[one, two], [four, five]], [zero, three],
            enter: [[null, null], [null, null]],
            exit: [[null, null], [null, null]]);
    }

    // it("selection.data(function) binds the specified return values to the selected elements by index")
    [Fact]
    public void DataFunctionBindsTheSpecifiedReturnValuesToTheSelectedElementsByIndex()
    {
        document.DocumentElement!.InnerHTML = "<div id='one'></div><div id='two'></div><div id='three'></div>";
        DomElement one = Q("#one"), two = Q("#two"), three = Q("#three");
        var selection = D3.Select(document.Body).SelectAll("div").Data((p, d, j, ps) => new[] { "foo", "bar", "baz" });
        Assert.Equal("foo", one.Datum);
        Assert.Equal("bar", two.Datum);
        Assert.Equal("baz", three.Datum);
        AssertSelection(selection, [[one, two, three]], [document.Body], enter: [[null, null, null]], exit: [[null, null, null]]);
    }

    // it("selection.data(function) passes the values function datum, index and parents")
    [Fact]
    public void DataFunctionPassesTheValuesFunctionDatumIndexAndParents()
    {
        document.DocumentElement!.InnerHTML = "<parent id='one'><child></child><child></child></parent><parent id='two'><child></child></parent>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var results = new List<object?[]>();

        D3.SelectAll([one, two])
            .Datum((d, i) => "parent-" + i)
            .SelectAll("child")
            .Data((that, d, i, nodes) => { results.Add([that, d, i, nodes.ToList()]); return new[] { "foo", "bar" }; });

        object?[][] expected =
        [
            [one, "parent-0", 0, new DomEventTarget?[] { one, two }],
            [two, "parent-1", 1, new DomEventTarget?[] { one, two }],
        ];
        Assert.True(DeepEqual(expected, results));
    }

    // it("selection.data(values, function) joins data to element using the computed keys")
    [Fact]
    public void DataValuesFunctionJoinsDataToElementUsingTheComputedKeys()
    {
        document.DocumentElement!.InnerHTML = "<node id='one'></node><node id='two'></node><node id='three'></node>";
        DomElement one = Q("#one"), two = Q("#two"), three = Q("#three");
        var selection = D3.Select(document.Body).SelectAll("node")
            .Data(["one", "four", "three"], (that, d, i, nodes) => Or(d, ((DomElement)that!).Id));
        AssertSelection(selection, [[one, null, three]], [document.Body],
            enter: [[null, EnterNode(document.Body!, "four", "#three"), null]],
            exit: [[null, two, null]]);
    }

    // it("selection.data(values, function) puts elements with duplicate keys into update or exit")
    [Fact]
    public void DataValuesFunctionPutsElementsWithDuplicateKeysIntoUpdateOrExit()
    {
        document.DocumentElement!.InnerHTML = "<node id='one' name='foo'></node><node id='two' name='foo'></node><node id='three' name='bar'></node>";
        DomElement one = Q("#one"), two = Q("#two"), three = Q("#three");
        var selection = D3.Select(document.Body).SelectAll("node")
            .Data(["foo"], (that, d, i, nodes) => Or(d, ((DomElement)that!).GetAttribute("name")));
        AssertSelection(selection, [[one]], [document.Body], enter: [[null]], exit: [[null, two, three]]);
    }

    // it("selection.data(values, function) puts elements with duplicate keys into exit")
    [Fact]
    public void DataValuesFunctionPutsElementsWithDuplicateKeysIntoExit()
    {
        document.DocumentElement!.InnerHTML = "<node id='one' name='foo'></node><node id='two' name='foo'></node><node id='three' name='bar'></node>";
        DomElement one = Q("#one"), two = Q("#two"), three = Q("#three");
        var selection = D3.Select(document.Body).SelectAll("node")
            .Data(["bar"], (that, d, i, nodes) => Or(d, ((DomElement)that!).GetAttribute("name")));
        AssertSelection(selection, [[three]], [document.Body], enter: [[null]], exit: [[one, two, null]]);
    }

    // it("selection.data(values, function) puts data with duplicate keys into update and enter")
    [Fact]
    public void DataValuesFunctionPutsDataWithDuplicateKeysIntoUpdateAndEnter()
    {
        document.DocumentElement!.InnerHTML = "<node id='one'></node><node id='two'></node><node id='three'></node>";
        DomElement one = Q("#one"), two = Q("#two"), three = Q("#three");
        var selection = D3.Select(document.Body).SelectAll("node")
            .Data(["one", "one", "two"], (that, d, i, nodes) => Or(d, ((DomElement)that!).Id));
        AssertSelection(selection, [[one, null, two]], [document.Body],
            enter: [[null, EnterNode(document.Body!, "one", two), null]],
            exit: [[null, null, three]]);
    }

    // it("selection.data(values, function) puts data with duplicate keys into enter")
    [Fact]
    public void DataValuesFunctionPutsDataWithDuplicateKeysIntoEnter()
    {
        document.DocumentElement!.InnerHTML = "<node id='one'></node><node id='two'></node><node id='three'></node>";
        DomElement one = Q("#one"), two = Q("#two"), three = Q("#three");
        var selection = D3.Select(document.Body).SelectAll("node")
            .Data(["foo", "foo", "two"], (that, d, i, nodes) => Or(d, ((DomElement)that!).Id));
        AssertSelection(selection, [[null, null, two]], [document.Body],
            enter: [[EnterNode(document.Body!, "foo", two), EnterNode(document.Body!, "foo", two), null]],
            exit: [[one, null, three]]);
    }

    // it("selection.data(values, function) passes the key function datum, index and nodes or data")
    [Fact]
    public void DataValuesFunctionPassesTheKeyFunctionDatumIndexAndNodesOrData()
    {
        document.DocumentElement!.InnerHTML = "<node id='one'></node><node id='two'></node>";
        DomElement one = Q("#one"), two = Q("#two");
        var results = new List<object?[]>();

        D3.Select(one)
            .Datum("foo");

        D3.Select(document.Body).SelectAll("node")
            .Data(["foo", "bar"], (that, d, i, nodes) => { results.Add([that, d, i, nodes.ToList()]); return Or(d, ((DomElement)that!).Id); });

        object?[][] expected =
        [
            [one, "foo", 0, new object?[] { one, two }],
            [two, null, 1, new object?[] { one, two }],
            [document.Body, "foo", 0, new object?[] { "foo", "bar" }],
            [document.Body, "bar", 1, new object?[] { "foo", "bar" }],
        ];
        Assert.True(DeepEqual(expected, results));
    }

    // it("selection.data(values, function) applies the order of the data")
    [Fact]
    public void DataValuesFunctionAppliesTheOrderOfTheData()
    {
        document.DocumentElement!.InnerHTML = "<div id='one'></div><div id='two'></div><div id='three'></div>";
        DomElement one = Q("#one"), two = Q("#two"), three = Q("#three");
        var selection = D3.Select(document.Body).SelectAll("div")
            .Data(["four", "three", "one", "five", "two"], (that, d, i, nodes) => Or(d, ((DomElement)that!).Id));
        AssertSelection(selection, [[null, three, one, null, two]], [document.Body],
            enter: [[EnterNode(document.Body!, "four", three), null, null, EnterNode(document.Body!, "five", two), null]],
            exit: [[null, null, null]]);
    }

    // it("selection.data(values) returns a new selection, and does not modify the original selection")
    [Fact]
    public void DataValuesReturnsANewSelectionAndDoesNotModifyTheOriginalSelection()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var root = document.DocumentElement;
        var one = document.QuerySelector("#one");
        var two = document.QuerySelector("#two");
        var selection0 = D3.Select(root).SelectAll("h1");
        var selection1 = selection0.Data([1, 2, 3]);
        var selection2 = selection1.Data([1]);
        AssertSelection(selection0, [[one, two]], [root]);
        AssertSelection(selection1, [[one, two, null]], [root], enter: [[null, null, EnterNode(root, 3)]], exit: [[null, null]]);
        AssertSelection(selection2, [[one]], [root], enter: [[null]], exit: [[null, two, null]]);
    }

    // it("selection.data(values, key) does not modify the groups array in-place")
    [Fact]
    public void DataValuesKeyDoesNotModifyTheGroupsArrayInPlace()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var root = document.DocumentElement;
        var one = document.QuerySelector("#one");
        var two = document.QuerySelector("#two");
        SelectionKeyFn key = (that, d, i, nodes) => i;
        var selection0 = D3.Select(root).SelectAll("h1");
        var selection1 = selection0.Data([1, 2, 3], key);
        var selection2 = selection1.Data([1], key);
        AssertSelection(selection0, [[one, two]], [root]);
        AssertSelection(selection1, [[one, two, null]], [root], enter: [[null, null, EnterNode(root, 3)]], exit: [[null, null]]);
        AssertSelection(selection2, [[one]], [root], enter: [[null]], exit: [[null, two, null]]);
    }
}
