// Port of d3-selection/test/selection/html-test.js

namespace D3Net.Tests;

public class SelectionHtmlTest : SelectionJsdomTest
{
    /// <summary>A JS object literal <c>{innerHTML: value}</c>.</summary>
    private static DomEventTarget Obj(string value)
    {
        var o = new DomEventTarget();
        o.SetProperty("innerHTML", value);
        return o;
    }

    // it("selection.html() returns the inner HTML on the first selected element")
    [Fact]
    public void Html_ReturnsTheInnerHTMLOnTheFirstSelectedElement()
    {
        var node = Obj("hello");
        Assert.Equal("hello", D3.Select(node).Html());
        Assert.Equal("hello", D3.SelectAll([null, node]).Html());
    }

    // it("selection.html(value) sets inner HTML on the selected elements")
    [Fact]
    public void HtmlValue_SetsInnerHTMLOnTheSelectedElements()
    {
        var one = Obj("");
        var two = Obj("");
        var selection = D3.SelectAll([one, two]);
        Assert.Same(selection, selection.Html("bar"));
        Assert.Equal("bar", one.GetProperty("innerHTML"));
        Assert.Equal("bar", two.GetProperty("innerHTML"));
    }

    // it("selection.html(null) clears the inner HTML on the selected elements")
    [Fact]
    public void HtmlNull_ClearsTheInnerHTMLOnTheSelectedElements()
    {
        var one = Obj("bar");
        var two = Obj("bar");
        var selection = D3.SelectAll([one, two]);
        Assert.Same(selection, selection.Html(null));
        Assert.Equal("", one.GetProperty("innerHTML"));
        Assert.Equal("", two.GetProperty("innerHTML"));
    }

    // it("selection.html(function) sets the value of the inner HTML on the selected elements")
    [Fact]
    public void HtmlFunction_SetsTheValueOfTheInnerHTMLOnTheSelectedElements()
    {
        var one = Obj("bar");
        var two = Obj("bar");
        var selection = D3.SelectAll([one, two]);
        Assert.Same(selection, selection.Html((d, i) => i != 0 ? "baz" : null));
        Assert.Equal("", one.GetProperty("innerHTML"));
        Assert.Equal("baz", two.GetProperty("innerHTML"));
    }

    // it("selection.html(function) passes the value function data, index and group")
    [Fact]
    public void HtmlFunction_PassesTheValueFunctionDataIndexAndGroup()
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
            .Html((node, d, i, nodes) => { results.Add((node, d, i, nodes.ToArray())); return null; });

        SelectionCallRecords.AssertCalls(
        [
            (three!, "child-0-0", 0, [three, four]),
            (four!, "child-0-1", 1, [three, four]),
            (five!, "child-1-0", 0, [five, null]),
        ], results);
    }
}
