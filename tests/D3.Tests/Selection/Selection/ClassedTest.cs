// Port of d3-selection/test/selection/classed-test.js

namespace D3Net.Tests;

public class SelectionClassedTest : SelectionJsdomTest
{
    private sealed class ToStringObject(string value)
    {
        public override string ToString() => value;
    }

    /// <summary>JS <c>class MockNode</c>: an object with getAttribute/setAttribute but no classList.</summary>
    private sealed class MockNode(string? classes) : DomEventTarget, IDomAttributes
    {
        private string? _classes = classes;

        public string? GetAttribute(string name) => name == "class" ? _classes : null;
        public void SetAttribute(string name, string value) { if (name == "class") _classes = value; }
        public string? GetAttributeNS(string? namespaceURI, string localName) => throw new InvalidOperationException("this.getAttributeNS is not a function");
        public void SetAttributeNS(string? namespaceURI, string qualifiedName, string value) => throw new InvalidOperationException("this.setAttributeNS is not a function");
        public void RemoveAttribute(string name) => throw new InvalidOperationException("this.removeAttribute is not a function");
        public void RemoveAttributeNS(string? namespaceURI, string localName) => throw new InvalidOperationException("this.removeAttributeNS is not a function");
        public bool HasAttribute(string name) => throw new InvalidOperationException("this.hasAttribute is not a function");
    }

    // it("selection.classed(classes) returns true if and only if the first element has the specified classes")
    [Fact]
    public void ClassedClasses_ReturnsTrueIfAndOnlyIfTheFirstElementHasTheSpecifiedClasses()
    {
        document.DocumentElement!.InnerHTML = "<h1 class='c1 c2'>hello</h1><h1 class='c3'></h1>";
        Assert.True(D3.Select(document).Select("h1").Classed(""));
        Assert.True(D3.Select(document).Select("h1").Classed("c1"));
        Assert.True(D3.Select(document).Select("h1").Classed("c2"));
        Assert.False(D3.Select(document).Select("h1").Classed("c3"));
        Assert.True(D3.Select(document).Select("h1").Classed("c1 c2"));
        Assert.True(D3.Select(document).Select("h1").Classed("c2 c1"));
        Assert.False(D3.Select(document).Select("h1").Classed("c1 c3"));
        Assert.True(D3.SelectAll([null, document]).Select("h1").Classed("c1"));
        Assert.True(D3.SelectAll([null, document]).Select("h1").Classed("c2"));
        Assert.False(D3.SelectAll([null, document]).Select("h1").Classed("c3"));
    }

    // it("selection.classed(classes) coerces the specified classes to a string")
    [Fact]
    public void ClassedClasses_CoercesTheSpecifiedClassesToAString()
    {
        document.DocumentElement!.InnerHTML = "<h1 class='c1 c2'>hello</h1><h1 class='c3'></h1>";
        Assert.True(D3.Select(document).Select("h1").Classed(new ToStringObject("c1 c2")));
    }

    // it("selection.classed(classes) gets the class attribute if classList is not supported")
    [Fact]
    public void ClassedClasses_GetsTheClassAttributeIfClassListIsNotSupported()
    {
        var node = new MockNode("c1 c2");
        Assert.True(D3.Select(node).Classed(""));
        Assert.True(D3.Select(node).Classed("c1"));
        Assert.True(D3.Select(node).Classed("c2"));
        Assert.False(D3.Select(node).Classed("c3"));
        Assert.True(D3.Select(node).Classed("c1 c2"));
        Assert.True(D3.Select(node).Classed("c2 c1"));
        Assert.False(D3.Select(node).Classed("c1 c3"));
    }

    // it("selection.classed(classes, value) sets whether the selected elements have the specified classes")
    [Fact]
    public void ClassedClassesValue_SetsWhetherTheSelectedElementsHaveTheSpecifiedClasses()
    {
        var s = D3.Select(document.Body);
        AssertSetSequence(s);
    }

    private static void AssertSetSequence(Selection s)
    {
        Assert.False(s.Classed("c1"));
        Assert.Null(s.Attr("class"));
        Assert.Same(s, s.Classed("c1", true));
        Assert.True(s.Classed("c1"));
        Assert.Equal("c1", s.Attr("class"));
        Assert.Same(s, s.Classed("c1 c2", true));
        Assert.True(s.Classed("c1"));
        Assert.True(s.Classed("c2"));
        Assert.True(s.Classed("c1 c2"));
        Assert.Equal("c1 c2", s.Attr("class"));
        Assert.Same(s, s.Classed("c1", false));
        Assert.False(s.Classed("c1"));
        Assert.True(s.Classed("c2"));
        Assert.False(s.Classed("c1 c2"));
        Assert.Equal("c2", s.Attr("class"));
        Assert.Same(s, s.Classed("c1 c2", false));
        Assert.False(s.Classed("c1"));
        Assert.False(s.Classed("c2"));
        Assert.Equal("", s.Attr("class"));
    }

    // it("selection.classed(classes, function) sets whether the selected elements have the specified classes")
    [Fact]
    public void ClassedClassesFunction_SetsWhetherTheSelectedElementsHaveTheSpecifiedClasses()
    {
        var s = D3.Select(document.Body);
        Assert.Same(s, s.Classed("c1 c2", d => true));
        Assert.Equal("c1 c2", s.Attr("class"));
        Assert.Same(s, s.Classed("c1 c2", d => false));
        Assert.Equal("", s.Attr("class"));
    }

    // it("selection.classed(classes, function) passes the value function data, index and group")
    [Fact]
    public void ClassedClassesFunction_PassesTheValueFunctionDataIndexAndGroup()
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
            .Classed("c1 c2", (node, d, i, nodes) => { results.Add((node, d, i, nodes.ToArray())); return null; });

        SelectionCallRecords.AssertCalls(
        [
            (three!, "child-0-0", 0, [three, four]),
            (four!, "child-0-1", 1, [three, four]),
            (five!, "child-1-0", 0, [five, null]),
        ], results);
    }

    // it("selection.classed(classes, value) sets the class attribute if classList is not supported")
    [Fact]
    public void ClassedClassesValue_SetsTheClassAttributeIfClassListIsNotSupported()
    {
        var node = new MockNode(null);
        var s = D3.Select(node);
        AssertSetSequence(s);
    }

    // it("selection.classed(classes, value) coerces the specified classes to a string")
    [Fact]
    public void ClassedClassesValue_CoercesTheSpecifiedClassesToAString()
    {
        document.DocumentElement!.InnerHTML = "<h1>hello</h1>";
        var s = D3.Select(document).Select("h1");
        Assert.False(s.Classed("c1 c2"));
        Assert.Same(s, s.Classed(new ToStringObject("c1 c2"), true));
        Assert.True(s.Classed("c1 c2"));
    }
}
