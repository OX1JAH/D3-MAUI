// Port of d3-selection/test/selection/enter-test.js
using static D3Net.Tests.SelectionAsserts;

namespace D3Net.Tests;

public class SelectionEnterTest : SelectionJsdomTest
{
    private static object? Or(object? a, object? b) => Js.Truthy(a) ? a : b;

    // it("selection.enter() returns an empty selection before a data-join")
    [Fact]
    public void EnterReturnsAnEmptySelectionBeforeADataJoin()
    {
        document.DocumentElement!.InnerHTML = "<h1>hello</h1>";
        var s = D3.Select(document.Body);
        AssertSelection(s.Enter(), [[null]], [null]);
    }

    // it("selection.enter() contains EnterNodes")
    [Fact]
    public void EnterContainsEnterNodes()
    {
        var s = D3.Select(document.Body).SelectAll("div").Data([1, 2, 3]);
        Assert.Same(document.Body, ((EnterNode)s.Enter().Node()!).Parent);
    }

    // it("selection.enter() shares the update selection’s parents")
    [Fact]
    public void EnterSharesTheUpdateSelectionSParents()
    {
        document.DocumentElement!.InnerHTML = "<h1>hello</h1>";
        var s = D3.Select(document.Body);
        Assert.Same(s._parents, s.Enter()._parents);
    }

    // it("selection.enter() returns the same selection each time")
    [Fact]
    public void EnterReturnsTheSameSelectionEachTime()
    {
        document.DocumentElement!.InnerHTML = "<h1>hello</h1>";
        var s = D3.Select(document.Body);
        AssertSelection(s.Enter(), s.Enter());
    }

    // it("selection.enter() contains unbound data after a data-join")
    [Fact]
    public void EnterContainsUnboundDataAfterADataJoin()
    {
        document.DocumentElement!.InnerHTML = "<div id='one'></div><div id='two'></div>";
        var s = D3.Select(document.Body).SelectAll("div").Data(["foo", "bar", "baz"]);
        AssertSelection(s.Enter(), [[null, null, EnterNode(document.Body!, "baz")]], [document.Body]);
    }

    // it("selection.enter() uses the order of the data")
    [Fact]
    public void EnterUsesTheOrderOfTheData()
    {
        document.DocumentElement!.InnerHTML = "<div id='one'></div><div id='two'></div><div id='three'></div>";
        var selection = D3.Select(document.Body).SelectAll("div")
            .Data(["one", "four", "three", "five"], (that, d, i, nodes) => Or(d, ((DomElement)that!).Id));
        AssertSelection(selection.Enter(),
            [[null, EnterNode(document.Body!, "four", "#three"), null, EnterNode(document.Body!, "five")]],
            [document.Body]);
    }

    // it("enter.append(…) inherits the namespaceURI from the parent")
    [Fact]
    public void EnterAppendInheritsTheNamespaceURIFromTheParent()
    {
        var root = D3.Select(document.Body).Append("div");
        var svg = root.Append("svg");
        var g = svg.SelectAll("g").Data(["foo"]).Enter().Append("g");
        Assert.Equal("http://www.w3.org/1999/xhtml", root.Node<DomElement>()!.NamespaceURI);
        Assert.Equal("http://www.w3.org/2000/svg", svg.Node<DomElement>()!.NamespaceURI);
        Assert.Equal("http://www.w3.org/2000/svg", g.Node<DomElement>()!.NamespaceURI);
    }

    // it("enter.append(…) does not override an explicit namespace")
    [Fact]
    public void EnterAppendDoesNotOverrideAnExplicitNamespace()
    {
        var root = D3.Select(document.Body).Append("div");
        var svg = root.Append("svg");
        var g = svg.SelectAll("g").Data(["foo"]).Enter().Append("xhtml:g");
        Assert.Equal("http://www.w3.org/1999/xhtml", root.Node<DomElement>()!.NamespaceURI);
        Assert.Equal("http://www.w3.org/2000/svg", svg.Node<DomElement>()!.NamespaceURI);
        Assert.Equal("http://www.w3.org/1999/xhtml", g.Node<DomElement>()!.NamespaceURI);
    }

    // it("enter.append(…) inserts entering nodes before the next node in the update selection")
    [Fact]
    public void EnterAppendInsertsEnteringNodesBeforeTheNextNodeInTheUpdateSelection()
    {
        Func<object?, object?> identity = d => d;
        var p = D3.Select(document.Body).SelectAll("p");
        p = p.Data([1, 3], identity);
        p = p.Enter().Append("p").Text(identity).Merge(p);
        p = p.Data([0, 1, 2, 3, 4], identity);
        p = p.Enter().Append("p").Text(identity).Merge(p);
        Assert.Equal("<p>0</p><p>1</p><p>2</p><p>3</p><p>4</p>", document.Body!.InnerHTML);
    }

    // it("enter.insert(…, before) inserts entering nodes before the sibling matching the specified selector")
    [Fact]
    public void EnterInsertBeforeInsertsEnteringNodesBeforeTheSiblingMatchingTheSpecifiedSelector()
    {
        document.DocumentElement!.InnerHTML = "<hr>";
        Func<object?, object?> identity = d => d;
        var p = D3.Select(document.Body).SelectAll("p");
        p = p.Data([1, 3], identity);
        p = p.Enter().Insert("p", "hr").Text(identity).Merge(p);
        p = p.Data([0, 1, 2, 3, 4], identity);
        p = p.Enter().Insert("p", "hr").Text(identity).Merge(p);
        Assert.Equal("<p>1</p><p>3</p><p>0</p><p>2</p><p>4</p><hr>", document.Body!.InnerHTML);
    }

    // it("enter.insert(…, null) inserts entering nodes after the last child")
    [Fact]
    public void EnterInsertNullInsertsEnteringNodesAfterTheLastChild()
    {
        Func<object?, object?> identity = d => d;
        var p = D3.Select(document.Body).SelectAll("p");
        p = p.Data([1, 3], identity);
        p = p.Enter().Insert("p", (string?)null).Text(identity).Merge(p);
        p = p.Data([0, 1, 2, 3, 4], identity);
        p = p.Enter().Insert("p", (string?)null).Text(identity).Merge(p);
        Assert.Equal("<p>1</p><p>3</p><p>0</p><p>2</p><p>4</p>", document.Body!.InnerHTML);
    }
}
