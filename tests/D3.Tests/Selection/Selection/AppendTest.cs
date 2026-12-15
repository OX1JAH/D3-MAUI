// Port of d3-selection/test/selection/append-test.js
using static D3Net.Tests.SelectionAsserts;

namespace D3Net.Tests;

[Collection("SelectionNamespaces")]
public class SelectionAppendTest : SelectionJsdomTest
{
    private sealed class CountingDocument : DomDocument
    {
        public int Pass;
        public bool Counting;

        public override DomElement CreateElement(string localName)
        {
            if (Counting) ++Pass;
            return base.CreateElement(localName);
        }
    }

    // it("selection.append(…) returns a selection")
    [Fact]
    public void Append_ReturnsASelection()
    {
        Assert.IsType<Selection>(D3.Select(document.Body).Append("h1"));
    }

    // it("selection.append(name) appends a new element of the specified name as the last child of each selected element")
    [Fact]
    public void AppendName_AppendsANewElementOfTheSpecifiedNameAsTheLastChildOfEachSelectedElement()
    {
        document.DocumentElement!.InnerHTML = "<div id='one'><span class='before'></span></div><div id='two'><span class='before'></span></div>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var s = D3.SelectAll([one, two]).Append("span");
        var three = one.QuerySelector("span:last-child");
        var four = two.QuerySelector("span:last-child");
        AssertSelection(s, [[three, four]]);
    }

    // it("selection.append(name) observes the specified namespace, if any")
    [Fact]
    public void AppendName_ObservesTheSpecifiedNamespaceIfAny()
    {
        document.DocumentElement!.InnerHTML = "<div id='one'></div><div id='two'></div>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var s = D3.SelectAll([one, two]).Append("svg:g");
        var three = one.QuerySelector("g")!;
        var four = two.QuerySelector("g")!;
        Assert.Equal("http://www.w3.org/2000/svg", three.NamespaceURI);
        Assert.Equal("http://www.w3.org/2000/svg", four.NamespaceURI);
        AssertSelection(s, [[three, four]]);
    }

    // it("selection.append(name) uses createElement, not createElementNS, if the implied namespace is the same as the document")
    [Fact]
    public void AppendName_UsesCreateElementNotCreateElementNSIfTheImpliedNamespaceIsTheSameAsTheDocument()
    {
        // JS replaces document.createElement with a counting wrapper; here a document subclass counts the calls.
        var doc = new CountingDocument();
        doc.AppendChild(doc.CreateElement("html"));
        doc.DocumentElement!.InnerHTML = "<div id='one'></div><div id='two'></div>";
        using var scope = DomDocument.UseGlobal(doc);
        var one = doc.QuerySelector("#one")!;
        var two = doc.QuerySelector("#two")!;
        doc.Counting = true;

        var selection = D3.SelectAll([one, two]).Append("P");
        var three = one.QuerySelector("p");
        var four = two.QuerySelector("p");
        Assert.Equal(2, doc.Pass);
        AssertSelection(selection, [[three, four]]);
    }

    // it("selection.append(name) observes the implicit namespace, if any")
    [Fact]
    public void AppendName_ObservesTheImplicitNamespaceIfAny()
    {
        document.DocumentElement!.InnerHTML = "<div id='one'></div><div id='two'></div>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var selection = D3.SelectAll([one, two]).Append("svg");
        var three = one.QuerySelector("svg")!;
        var four = two.QuerySelector("svg")!;
        Assert.Equal("http://www.w3.org/2000/svg", three.NamespaceURI);
        Assert.Equal("http://www.w3.org/2000/svg", four.NamespaceURI);
        AssertSelection(selection, [[three, four]]);
    }

    // it("selection.append(name) observes the inherited namespace, if any")
    [Fact]
    public void AppendName_ObservesTheInheritedNamespaceIfAny()
    {
        document.DocumentElement!.InnerHTML = "<div id='one'></div><div id='two'></div>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var selection = D3.SelectAll([one, two]).Append("svg").Append("g");
        var three = one.QuerySelector("g")!;
        var four = two.QuerySelector("g")!;
        Assert.Equal("http://www.w3.org/2000/svg", three.NamespaceURI);
        Assert.Equal("http://www.w3.org/2000/svg", four.NamespaceURI);
        AssertSelection(selection, [[three, four]]);
    }

    // it("selection.append(name) observes a custom namespace, if any")
    [Fact]
    public void AppendName_ObservesACustomNamespaceIfAny()
    {
        document.DocumentElement!.InnerHTML = "<div id='one'></div><div id='two'></div>";
        try
        {
            D3.Namespaces["d3js"] = "https://d3js.org/2016/namespace";
            var one = document.QuerySelector("#one")!;
            var two = document.QuerySelector("#two")!;
            var selection = D3.SelectAll([one, two]).Append("d3js");
            var three = one.QuerySelector("d3js")!;
            var four = two.QuerySelector("d3js")!;
            Assert.Equal("https://d3js.org/2016/namespace", three.NamespaceURI);
            Assert.Equal("https://d3js.org/2016/namespace", four.NamespaceURI);
            AssertSelection(selection, [[three, four]]);
        }
        finally
        {
            D3.Namespaces.Remove("d3js");
        }
    }

    // it("selection.append(function) appends the returned element as the last child of each selected element")
    [Fact]
    public void AppendFunction_AppendsTheReturnedElementAsTheLastChildOfEachSelectedElement()
    {
        document.DocumentElement!.InnerHTML = "<div id='one'><span class='before'></span></div><div id='two'><span class='before'></span></div>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var selection = D3.SelectAll([one, two]).Append(() => document.CreateElement("SPAN"));
        var three = one.QuerySelector("span:last-child");
        var four = two.QuerySelector("span:last-child");
        AssertSelection(selection, [[three, four]]);
    }

    // it("selection.append(function) passes the creator function data, index and group")
    [Fact]
    public void AppendFunction_PassesTheCreatorFunctionDataIndexAndGroup()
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
            .Append((node, d, i, nodes) => { results.Add((node, d, i, nodes.ToArray())); return document.CreateElement("SPAN"); });

        SelectionCallRecords.AssertCalls(
        [
            (three!, "child-0-0", 0, [three, four]),
            (four!, "child-0-1", 1, [three, four]),
            (five!, "child-1-0", 0, [five, null]),
        ], results);
    }

    // it("selection.append(…) propagates data if defined on the originating element")
    [Fact]
    public void Append_PropagatesDataIfDefinedOnTheOriginatingElement()
    {
        document.DocumentElement!.InnerHTML = "<parent><child>hello</child></parent>";
        var parent = document.QuerySelector("parent")!;
        parent.Datum = 0; // still counts as data even though falsey
        Assert.Equal(0, D3.Select(parent).Append("child").Datum());
    }

    // it("selection.append(…) will not propagate data if not defined on the originating element")
    [Fact]
    public void Append_WillNotPropagateDataIfNotDefinedOnTheOriginatingElement()
    {
        document.DocumentElement!.InnerHTML = "<parent><child>hello</child></parent>";
        var parent = document.QuerySelector("parent")!;
        var child = document.QuerySelector("child")!;
        child.Datum = 42;
        D3.Select(parent).Append(() => child);
        Assert.Equal(42, child.Datum);
    }

    // it("selection.append(…) propagates parents from the originating selection")
    [Fact]
    public void Append_PropagatesParentsFromTheOriginatingSelection()
    {
        document.DocumentElement!.InnerHTML = "<parent></parent><parent></parent>";
        var parents = D3.Select(document).SelectAll("parent");
        var childs = parents.Append("child");
        AssertSelection(parents, [[.. document.QuerySelectorAll("parent")]], [document]);
        AssertSelection(childs, [[.. document.QuerySelectorAll("child")]], [document]);
        Assert.Same(parents._parents, childs._parents); // Not copied!
    }

    // it("selection.append(…) can select elements when the originating selection is nested")
    [Fact]
    public void Append_CanSelectElementsWhenTheOriginatingSelectionIsNested()
    {
        document.DocumentElement!.InnerHTML = "<parent id='one'><child></child></parent><parent id='two'><child></child></parent>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var selection = D3.SelectAll([one, two]).SelectAll("child").Append("span");
        var three = one.QuerySelector("span");
        var four = two.QuerySelector("span");
        AssertSelection(selection, [[three], [four]], [one, two]);
    }

    // it("selection.append(…) skips missing originating elements")
    [Fact]
    public void Append_SkipsMissingOriginatingElements()
    {
        document.DocumentElement!.InnerHTML = "<h1></h1>";
        var h1 = document.QuerySelector("h1")!;
        var selection = D3.SelectAll([null, h1]).Append("span");
        var span = h1.QuerySelector("span");
        AssertSelection(selection, [[null, span]]);
    }
}

/// <summary>Records of value-function calls (JS <c>results.push([this, d, i, nodes])</c>) and their deep comparison.</summary>
internal static class SelectionCallRecords
{
    public static void AssertCalls(
        IReadOnlyList<(DomEventTarget Node, object? D, int I, DomEventTarget?[] Nodes)> expected,
        IReadOnlyList<(DomEventTarget Node, object? D, int I, DomEventTarget?[] Nodes)> actual)
    {
        Assert.Equal(expected.Count, actual.Count);
        for (int k = 0; k < expected.Count; k++)
        {
            Assert.Same(expected[k].Node, actual[k].Node);
            Assert.Equal(expected[k].D, actual[k].D);
            Assert.Equal(expected[k].I, actual[k].I);
            Assert.Equal(expected[k].Nodes.Length, actual[k].Nodes.Length);
            for (int m = 0; m < expected[k].Nodes.Length; m++) Assert.Same(expected[k].Nodes[m], actual[k].Nodes[m]);
        }
    }
}
