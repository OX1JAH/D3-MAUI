// Port of d3-selection/test/selection/property-test.js

namespace D3Net.Tests;

public class SelectionPropertyTest : SelectionJsdomTest
{
    /// <summary>A JS object literal with one property (<c>{name: value}</c>).</summary>
    private static DomEventTarget Obj(string name, object? value)
    {
        var o = new DomEventTarget();
        o.SetProperty(name, value);
        return o;
    }

    // it("selection.property(name) returns the property with the specified name on the first selected element")
    [Fact]
    public void PropertyName_ReturnsThePropertyWithTheSpecifiedNameOnTheFirstSelectedElement()
    {
        var node = Obj("foo", 42);
        Assert.Equal(42, D3.Select(node).Property("foo"));
        Assert.Equal(42, D3.SelectAll([null, node]).Property("foo"));
    }

    // it("selection.property(name, value) sets property with the specified name on the selected elements")
    [Fact]
    public void PropertyNameValue_SetsPropertyWithTheSpecifiedNameOnTheSelectedElements()
    {
        var one = new DomEventTarget();
        var two = new DomEventTarget();
        var selection = D3.SelectAll([one, two]);
        Assert.Same(selection, selection.Property("foo", "bar"));
        Assert.Equal("bar", one.GetProperty("foo"));
        Assert.Equal("bar", two.GetProperty("foo"));
    }

    // it("selection.property(name, null) removes the property with the specified name on the selected elements")
    [Fact]
    public void PropertyNameNull_RemovesThePropertyWithTheSpecifiedNameOnTheSelectedElements()
    {
        var one = Obj("foo", "bar");
        var two = Obj("foo", "bar");
        var selection = D3.SelectAll([one, two]);
        Assert.Same(selection, selection.Property("foo", null));
        Assert.False(one.HasProperty("foo"));
        Assert.False(two.HasProperty("foo"));
    }

    // it("selection.property(name, function) sets the value of the property with the specified name on the selected elements")
    [Fact]
    public void PropertyNameFunction_SetsTheValueOfThePropertyWithTheSpecifiedNameOnTheSelectedElements()
    {
        var one = Obj("foo", "bar");
        var two = Obj("foo", "bar");
        var selection = D3.SelectAll([one, two]);
        Assert.Same(selection, selection.Property("foo", (d, i) => i != 0 ? "baz" : null));
        Assert.False(one.HasProperty("foo"));
        Assert.Equal("baz", two.GetProperty("foo"));
    }

    // it("selection.property(name, function) passes the value function data, index and group")
    [Fact]
    public void PropertyNameFunction_PassesTheValueFunctionDataIndexAndGroup()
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
            .Property("color", (node, d, i, nodes) => { results.Add((node, d, i, nodes.ToArray())); return null; });

        SelectionCallRecords.AssertCalls(
        [
            (three!, "child-0-0", 0, [three, four]),
            (four!, "child-0-1", 1, [three, four]),
            (five!, "child-1-0", 0, [five, null]),
        ], results);
    }
}
