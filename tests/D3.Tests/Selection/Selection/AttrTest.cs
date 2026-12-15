// Port of d3-selection/test/selection/attr-test.js

namespace D3Net.Tests;

[Collection("SelectionNamespaces")]
public class SelectionAttrTest : SelectionJsdomTest
{
    /// <summary>A JS object literal with (some of) the attribute methods; missing methods throw like calling undefined.</summary>
    private sealed class MockAttributes : DomEventTarget, IDomAttributes
    {
        public Func<string, string?>? GetAttributeFn;
        public Func<string?, string, string?>? GetAttributeNSFn;
        public Action<string, string>? SetAttributeFn;
        public Action<string?, string, string>? SetAttributeNSFn;
        public Action<string>? RemoveAttributeFn;
        public Action<string?, string>? RemoveAttributeNSFn;

        private static Exception NotAFunction(string name) => new InvalidOperationException($"this.{name} is not a function");

        public string? GetAttribute(string name) => (GetAttributeFn ?? throw NotAFunction("getAttribute"))(name);
        public string? GetAttributeNS(string? namespaceURI, string localName) => (GetAttributeNSFn ?? throw NotAFunction("getAttributeNS"))(namespaceURI, localName);
        public void SetAttribute(string name, string value) => (SetAttributeFn ?? throw NotAFunction("setAttribute"))(name, value);
        public void SetAttributeNS(string? namespaceURI, string qualifiedName, string value) => (SetAttributeNSFn ?? throw NotAFunction("setAttributeNS"))(namespaceURI, qualifiedName, value);
        public void RemoveAttribute(string name) => (RemoveAttributeFn ?? throw NotAFunction("removeAttribute"))(name);
        public void RemoveAttributeNS(string? namespaceURI, string localName) => (RemoveAttributeNSFn ?? throw NotAFunction("removeAttributeNS"))(namespaceURI, localName);
        public bool HasAttribute(string name) => throw NotAFunction("hasAttribute");
    }

    private sealed class ToStringObject(string value)
    {
        public override string ToString() => value;
    }

    // it("selection.attr(name) returns the value of the attribute with the specified name on the first selected element")
    [Fact]
    public void AttrName_ReturnsTheValueOfTheAttributeWithTheSpecifiedNameOnTheFirstSelectedElement()
    {
        document.DocumentElement!.InnerHTML = "<h1 class='c1 c2'>hello</h1><h1 class='c3'></h1>";
        Assert.Equal("c1 c2", D3.Select(document).Select("h1").Attr("class"));
        Assert.Equal("c1 c2", D3.SelectAll([null, document]).Select("h1").Attr("class"));
    }

    // it("selection.attr(name) coerces the specified name to a string")
    [Fact]
    public void AttrName_CoercesTheSpecifiedNameToAString()
    {
        document.DocumentElement!.InnerHTML = "<h1 class='c1 c2'>hello</h1><h1 class='c3'></h1>";
        Assert.Equal("c1 c2", D3.Select(document).Select("h1").Attr(new ToStringObject("class")));
    }

    // it("selection.attr(name) observes the namespace prefix, if any")
    [Fact]
    public void AttrName_ObservesTheNamespacePrefixIfAny()
    {
        var selection = D3.Select(new MockAttributes
        {
            GetAttributeFn = name => name == "foo" ? "bar" : null,
            GetAttributeNSFn = (url, name) => url == "http://www.w3.org/2000/svg" && name == "foo" ? "svg:bar" : null,
        });
        Assert.Equal("bar", selection.Attr("foo"));
        Assert.Equal("svg:bar", selection.Attr("svg:foo"));
    }

    // it("selection.attr(name) observes a custom namespace prefix, if any")
    [Fact]
    public void AttrName_ObservesACustomNamespacePrefixIfAny()
    {
        var selection = D3.Select(new MockAttributes
        {
            GetAttributeNSFn = (url, name) => url == "https://d3js.org/2016/namespace" && name == "pie" ? "tasty" : null,
        });
        try
        {
            D3.Namespaces["d3js"] = "https://d3js.org/2016/namespace";
            Assert.Equal("tasty", selection.Attr("d3js:pie"));
        }
        finally
        {
            D3.Namespaces.Remove("d3js");
        }
    }

    // it("selection.attr(name, value) observes the namespace prefix, if any")
    [Fact]
    public void AttrNameValue_ObservesTheNamespacePrefixIfAny()
    {
        string? result = null;
        var selection = D3.Select(new MockAttributes
        {
            SetAttributeFn = (name, value) => result = name == "foo" ? value : null,
            SetAttributeNSFn = (url, name, value) => result = url == "http://www.w3.org/2000/svg" && name == "foo" ? value : null,
        });
        result = null; selection.Attr("foo", "bar"); Assert.Equal("bar", result);
        result = null; selection.Attr("svg:foo", "svg:bar"); Assert.Equal("svg:bar", result);
        result = null; selection.Attr("foo", d => "bar"); Assert.Equal("bar", result);
        result = null; selection.Attr("svg:foo", d => "svg:bar"); Assert.Equal("svg:bar", result);
    }

    // it("selection.attr(name, null) observes the namespace prefix, if any")
    [Fact]
    public void AttrNameNull_ObservesTheNamespacePrefixIfAny()
    {
        string? result = null;
        var selection = D3.Select(new MockAttributes
        {
            RemoveAttributeFn = name => result = name == "foo" ? "foo" : null,
            RemoveAttributeNSFn = (url, name) => result = url == "http://www.w3.org/2000/svg" && name == "foo" ? "svg:foo" : null,
        });
        result = null; selection.Attr("foo", null); Assert.Equal("foo", result);
        result = null; selection.Attr("svg:foo", null); Assert.Equal("svg:foo", result);
        result = null; selection.Attr("foo", d => null); Assert.Equal("foo", result);
        result = null; selection.Attr("svg:foo", d => null); Assert.Equal("svg:foo", result);
    }

    // it("selection.attr(name, value) sets the value of the attribute with the specified name on the selected elements")
    [Fact]
    public void AttrNameValue_SetsTheValueOfTheAttributeWithTheSpecifiedNameOnTheSelectedElements()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one' class='c1 c2'>hello</h1><h1 id='two' class='c3'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var s = D3.SelectAll([one, two]);
        Assert.Same(s, s.Attr("foo", "bar"));
        Assert.Equal("bar", one.GetAttribute("foo"));
        Assert.Equal("bar", two.GetAttribute("foo"));
    }

    // it("selection.attr(name, null) removes the attribute with the specified name on the selected elements")
    [Fact]
    public void AttrNameNull_RemovesTheAttributeWithTheSpecifiedNameOnTheSelectedElements()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one' foo='bar' class='c1 c2'>hello</h1><h1 id='two' foo='bar' class='c3'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var s = D3.SelectAll([one, two]);
        Assert.Same(s, s.Attr("foo", null));
        Assert.False(one.HasAttribute("foo"));
        Assert.False(two.HasAttribute("foo"));
    }

    // it("selection.attr(name, function) sets the value of the attribute with the specified name on the selected elements")
    [Fact]
    public void AttrNameFunction_SetsTheValueOfTheAttributeWithTheSpecifiedNameOnTheSelectedElements()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one' class='c1 c2'>hello</h1><h1 id='two' class='c3'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var selection = D3.SelectAll([one, two]);
        Assert.Same(selection, selection.Attr("foo", (d, i) => i != 0 ? "bar-" + i : null));
        Assert.False(one.HasAttribute("foo"));
        Assert.Equal("bar-1", two.GetAttribute("foo"));
    }

    // it("selection.attr(name, function) passes the value function data, index and group")
    [Fact]
    public void AttrNameFunction_PassesTheValueFunctionDataIndexAndGroup()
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
            .Attr("foo", (node, d, i, nodes) => { results.Add((node, d, i, nodes.ToArray())); return null; });

        SelectionCallRecords.AssertCalls(
        [
            (three!, "child-0-0", 0, [three, four]),
            (four!, "child-0-1", 1, [three, four]),
            (five!, "child-1-0", 0, [five, null]),
        ], results);
    }
}
