// Port of d3-selection/test/selection/datum-test.js

namespace D3Net.Tests;

public class SelectionDatumTest : SelectionJsdomTest
{
    // it("selection.datum() returns the datum on the first selected element")
    [Fact]
    public void Datum_ReturnsTheDatumOnTheFirstSelectedElement()
    {
        var node = new DomEventTarget { Datum = "hello" };
        Assert.Equal("hello", D3.Select(node).Datum());
        Assert.Equal("hello", D3.SelectAll([null, node]).Datum());
    }

    // it("selection.datum(value) sets datum on the selected elements")
    [Fact]
    public void DatumValue_SetsDatumOnTheSelectedElements()
    {
        var one = new DomEventTarget { Datum = "" };
        var two = new DomEventTarget { Datum = "" };
        var selection = D3.SelectAll([one, two]);
        Assert.Same(selection, selection.Datum("bar"));
        Assert.Equal("bar", one.Datum);
        Assert.Equal("bar", two.Datum);
    }

    // it("selection.datum(null) clears the datum on the selected elements")
    [Fact]
    public void DatumNull_ClearsTheDatumOnTheSelectedElements()
    {
        var one = new DomEventTarget { Datum = "bar" };
        var two = new DomEventTarget { Datum = "bar" };
        var selection = D3.SelectAll([one, two]);
        Assert.Same(selection, selection.Datum(null));
        Assert.False(one.HasProperty("__data__"));
        Assert.False(two.HasProperty("__data__"));
    }

    // it("selection.datum(function) sets the value of the datum on the selected elements")
    [Fact]
    public void DatumFunction_SetsTheValueOfTheDatumOnTheSelectedElements()
    {
        var one = new DomEventTarget { Datum = "bar" };
        var two = new DomEventTarget { Datum = "bar" };
        var selection = D3.SelectAll([one, two]);
        Assert.Same(selection, selection.Datum((d, i) => i != 0 ? "baz" : null));
        Assert.False(one.HasProperty("__data__"));
        Assert.Equal("baz", two.Datum);
    }

    // it("selection.datum(function) passes the value function data, index and group")
    [Fact]
    public void DatumFunction_PassesTheValueFunctionDataIndexAndGroup()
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
            .Datum((node, d, i, nodes) => { results.Add((node, d, i, nodes.ToArray())); return null; });

        SelectionCallRecords.AssertCalls(
        [
            (three!, "child-0-0", 0, [three, four]),
            (four!, "child-0-1", 1, [three, four]),
            (five!, "child-1-0", 0, [five, null]),
        ], results);
    }
}
