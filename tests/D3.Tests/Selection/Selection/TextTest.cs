// Port of d3-selection/test/selection/text-test.js

namespace D3Net.Tests;

public class SelectionTextTest : SelectionJsdomTest
{
    /// <summary>A JS object literal <c>{textContent: value}</c>.</summary>
    private static DomEventTarget Obj(string value)
    {
        var o = new DomEventTarget();
        o.SetProperty("textContent", value);
        return o;
    }

    // it("selection.text() returns the text content on the first selected element")
    [Fact]
    public void Text_ReturnsTheTextContentOnTheFirstSelectedElement()
    {
        var node = Obj("hello");
        Assert.Equal("hello", D3.Select(node).Text());
        Assert.Equal("hello", D3.SelectAll([null, node]).Text());
    }

    // it("selection.text(value) sets text content on the selected elements")
    [Fact]
    public void TextValue_SetsTextContentOnTheSelectedElements()
    {
        var one = Obj("");
        var two = Obj("");
        var selection = D3.SelectAll([one, two]);
        Assert.Same(selection, selection.Text("bar"));
        Assert.Equal("bar", one.GetProperty("textContent"));
        Assert.Equal("bar", two.GetProperty("textContent"));
    }

    // it("selection.text(null) clears the text content on the selected elements")
    [Fact]
    public void TextNull_ClearsTheTextContentOnTheSelectedElements()
    {
        var one = Obj("bar");
        var two = Obj("bar");
        var selection = D3.SelectAll([one, two]);
        Assert.Same(selection, selection.Text(null));
        Assert.Equal("", one.GetProperty("textContent"));
        Assert.Equal("", two.GetProperty("textContent"));
    }

    // it("selection.text(function) sets the value of the text content on the selected elements")
    [Fact]
    public void TextFunction_SetsTheValueOfTheTextContentOnTheSelectedElements()
    {
        var one = Obj("bar");
        var two = Obj("bar");
        var selection = D3.SelectAll([one, two]);
        Assert.Same(selection, selection.Text((d, i) => i != 0 ? "baz" : null));
        Assert.Equal("", one.GetProperty("textContent"));
        Assert.Equal("baz", two.GetProperty("textContent"));
    }

    // it("selection.text(function) passes the value function data, index and group")
    [Fact]
    public void TextFunction_PassesTheValueFunctionDataIndexAndGroup()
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
            .Text((node, d, i, nodes) => { results.Add((node, d, i, nodes.ToArray())); return null; });

        SelectionCallRecords.AssertCalls(
        [
            (three!, "child-0-0", 0, [three, four]),
            (four!, "child-0-1", 1, [three, four]),
            (five!, "child-1-0", 0, [five, null]),
        ], results);
    }
}
