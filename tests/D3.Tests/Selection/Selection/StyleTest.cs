// Port of d3-selection/test/selection/style-test.js

namespace D3Net.Tests;

public class SelectionStyleTest : SelectionJsdomTest
{
    /// <summary>JS <c>{getPropertyValue: …}</c>: an inline style whose values come from a function.</summary>
    private sealed class MockStyle(Func<string, string> getPropertyValue) : DomStyleDeclaration
    {
        public override string GetPropertyValue(string name) => getPropertyValue(name);
    }

    /// <summary>JS <c>{style: …}</c>: an element whose inline style is a <see cref="MockStyle"/>.</summary>
    private sealed class MockElement(DomDocument document, DomStyleDeclaration style) : DomElement(document, DomNamespaces.Xhtml, null, "div")
    {
        public override DomStyleDeclaration Style => style;
    }

    private MockElement InlineRedNode() => new(document, new MockStyle(name => name == "color" ? "red" : ""));

    /// <summary>
    /// JS <c>{style: {getPropertyValue: () =&gt; ""}, ownerDocument: {defaultView: {getComputedStyle: n =&gt; n === node ? styles : null}}}</c>:
    /// the computed value comes from the window's style resolver, which answers only for this node.
    /// </summary>
    private MockElement ComputedRedNode()
    {
        var node = new MockElement(document, new MockStyle(_ => ""));
        document.DefaultView!.StyleResolver = new DomStyleResolver((n, name) => n == node ? (name == "color" ? "rgb(255, 0, 0)" : "") : null);
        return node;
    }

    // it("style(node, name) returns the inline value of the style property with the specified name on the first selected element, if present")
    [Fact]
    public void StyleNodeName_ReturnsTheInlineValueOfTheStylePropertyWithTheSpecifiedNameOnTheFirstSelectedElementIfPresent()
    {
        var node = InlineRedNode();
        Assert.Equal("red", D3.Style(node, "color"));
    }

    // it("style(node, name) returns the computed value of the style property with the specified name on the first selected element, if there is no inline style")
    [Fact]
    public void StyleNodeName_ReturnsTheComputedValueOfTheStylePropertyWithTheSpecifiedNameOnTheFirstSelectedElementIfThereIsNoInlineStyle()
    {
        var node = ComputedRedNode();
        Assert.Equal("rgb(255, 0, 0)", D3.Style(node, "color"));
    }

    // it("selection.style(name) returns the inline value of the style property with the specified name on the first selected element, if present")
    [Fact]
    public void StyleName_ReturnsTheInlineValueOfTheStylePropertyWithTheSpecifiedNameOnTheFirstSelectedElementIfPresent()
    {
        var node = InlineRedNode();
        Assert.Equal("red", D3.Select(node).Style("color"));
        Assert.Equal("red", D3.SelectAll([null, node]).Style("color"));
    }

    // it("selection.style(name) returns the computed value of the style property with the specified name on the first selected element, if there is no inline style")
    [Fact]
    public void StyleName_ReturnsTheComputedValueOfTheStylePropertyWithTheSpecifiedNameOnTheFirstSelectedElementIfThereIsNoInlineStyle()
    {
        var node = ComputedRedNode();
        Assert.Equal("rgb(255, 0, 0)", D3.Select(node).Style("color"));
        Assert.Equal("rgb(255, 0, 0)", D3.SelectAll([null, node]).Style("color"));
    }

    // it("selection.style(name, value) sets the value of the style property with the specified name on the selected elements")
    [Fact]
    public void StyleNameValue_SetsTheValueOfTheStylePropertyWithTheSpecifiedNameOnTheSelectedElements()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one' class='c1 c2'>hello</h1><h1 id='two' class='c3'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var s = D3.SelectAll([one, two]);
        Assert.Same(s, s.Style("color", "red"));
        Assert.Equal("red", one.Style.GetPropertyValue("color"));
        Assert.Equal("", one.Style.GetPropertyPriority("color"));
        Assert.Equal("red", two.Style.GetPropertyValue("color"));
        Assert.Equal("", two.Style.GetPropertyPriority("color"));
    }

    // it("selection.style(name, value, priority) sets the value and priority of the style property with the specified name on the selected elements")
    [Fact]
    public void StyleNameValuePriority_SetsTheValueAndPriorityOfTheStylePropertyWithTheSpecifiedNameOnTheSelectedElements()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one' class='c1 c2'>hello</h1><h1 id='two' class='c3'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var s = D3.SelectAll([one, two]);
        Assert.Same(s, s.Style("color", "red", "important"));
        Assert.Equal("red", one.Style.GetPropertyValue("color"));
        Assert.Equal("important", one.Style.GetPropertyPriority("color"));
        Assert.Equal("red", two.Style.GetPropertyValue("color"));
        Assert.Equal("important", two.Style.GetPropertyPriority("color"));
    }

    // it("selection.style(name, null) removes the attribute with the specified name on the selected elements")
    [Fact]
    public void StyleNameNull_RemovesTheAttributeWithTheSpecifiedNameOnTheSelectedElements()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one' style='color:red;' class='c1 c2'>hello</h1><h1 id='two' style='color:red;' class='c3'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var s = D3.SelectAll([one, two]);
        Assert.Same(s, s.Style("color", null));
        Assert.Equal("", one.Style.GetPropertyValue("color"));
        Assert.Equal("", one.Style.GetPropertyPriority("color"));
        Assert.Equal("", two.Style.GetPropertyValue("color"));
        Assert.Equal("", two.Style.GetPropertyPriority("color"));
    }

    // it("selection.style(name, function) sets the value of the style property with the specified name on the selected elements")
    [Fact]
    public void StyleNameFunction_SetsTheValueOfTheStylePropertyWithTheSpecifiedNameOnTheSelectedElements()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one' class='c1 c2'>hello</h1><h1 id='two' class='c3'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var s = D3.SelectAll([one, two]);
        Assert.Same(s, s.Style("color", (d, i) => i != 0 ? "red" : null));
        Assert.Equal("", one.Style.GetPropertyValue("color"));
        Assert.Equal("", one.Style.GetPropertyPriority("color"));
        Assert.Equal("red", two.Style.GetPropertyValue("color"));
        Assert.Equal("", two.Style.GetPropertyPriority("color"));
    }

    // it("selection.style(name, function, priority) sets the value and priority of the style property with the specified name on the selected elements")
    [Fact]
    public void StyleNameFunctionPriority_SetsTheValueAndPriorityOfTheStylePropertyWithTheSpecifiedNameOnTheSelectedElements()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one' class='c1 c2'>hello</h1><h1 id='two' class='c3'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var s = D3.SelectAll([one, two]);
        Assert.Same(s, s.Style("color", (d, i) => i != 0 ? "red" : null, "important"));
        Assert.Equal("", one.Style.GetPropertyValue("color"));
        Assert.Equal("", one.Style.GetPropertyPriority("color"));
        Assert.Equal("red", two.Style.GetPropertyValue("color"));
        Assert.Equal("important", two.Style.GetPropertyPriority("color"));
    }

    // it("selection.style(name, function) passes the value function data, index and group")
    [Fact]
    public void StyleNameFunction_PassesTheValueFunctionDataIndexAndGroup()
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
            .Style("color", (node, d, i, nodes) => { results.Add((node, d, i, nodes.ToArray())); return null; });

        SelectionCallRecords.AssertCalls(
        [
            (three!, "child-0-0", 0, [three, four]),
            (four!, "child-0-1", 1, [three, four]),
            (five!, "child-1-0", 0, [five, null]),
        ], results);
    }
}
