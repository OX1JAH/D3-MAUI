// Tests of the element tree (no JS counterpart: expected values follow the DOM standard).
namespace D3Net.Tests;

public class DomTreeTest
{
    private static DomDocument Doc() => DomDocument.CreateHtmlDocument();

    [Fact]
    public void CreateHtmlDocumentHasHtmlHeadAndBody()
    {
        var doc = Doc();
        Assert.Equal("HTML", doc.DocumentElement!.TagName);
        Assert.NotNull(doc.Head);
        Assert.NotNull(doc.Body);
        Assert.Same(doc, doc.Body!.OwnerDocument);
        Assert.Null(doc.OwnerDocument);
        Assert.True(doc.Body.IsConnected);
    }

    [Fact]
    public void AppendChildMovesANodeAndKeepsSiblingLinks()
    {
        var doc = Doc();
        var a = doc.CreateElement("a");
        var b = doc.CreateElement("b");
        var c = doc.CreateElement("c");
        doc.Body!.Append(a, b, c);
        Assert.Equal([a, b, c], doc.Body.ChildNodes.ToArray());
        doc.Body.AppendChild(a);
        Assert.Equal([b, c, a], doc.Body.ChildNodes.ToArray());
        Assert.Same(c, a.PreviousSibling);
        Assert.Null(a.NextSibling);
        Assert.Same(b, doc.Body.FirstChild);
        Assert.Same(a, doc.Body.LastChild);
    }

    [Fact]
    public void InsertBeforeNullAppends()
    {
        var doc = Doc();
        var a = doc.CreateElement("a");
        var b = doc.CreateElement("b");
        doc.Body!.InsertBefore(a, null);
        doc.Body.InsertBefore(b, a);
        Assert.Equal([b, a], doc.Body.ChildNodes.ToArray());
    }

    [Fact]
    public void InsertBeforeANonChildThrowsNotFoundError()
    {
        var doc = Doc();
        var a = doc.CreateElement("a");
        var ex = Assert.Throws<DomException>(() => doc.Body!.InsertBefore(doc.CreateElement("b"), a));
        Assert.Equal("NotFoundError", ex.Name);
    }

    [Fact]
    public void InsertingAnAncestorThrowsHierarchyRequestError()
    {
        var doc = Doc();
        var div = doc.CreateElement("div");
        doc.Body!.AppendChild(div);
        var ex = Assert.Throws<DomException>(() => div.AppendChild(doc.Body));
        Assert.Equal("HierarchyRequestError", ex.Name);
    }

    [Fact]
    public void RemoveChildDetachesTheNode()
    {
        var doc = Doc();
        var a = doc.Body!.AppendChild(doc.CreateElement("a"));
        doc.Body.RemoveChild(a);
        Assert.Null(a.ParentNode);
        Assert.False(a.IsConnected);
        Assert.Empty(doc.Body.ChildNodes);
        Assert.Throws<DomException>(() => doc.Body.RemoveChild(a));
    }

    [Fact]
    public void ChildNodesAndChildrenAreLive()
    {
        var doc = Doc();
        var nodes = doc.Body!.ChildNodes;
        var children = doc.Body.Children;
        doc.Body.AppendChild(doc.CreateTextNode("x"));
        doc.Body.AppendChild(doc.CreateElement("p"));
        Assert.Equal(2, nodes.Count);
        Assert.Single(children);
        Assert.Equal("P", children[0].TagName);
    }

    [Fact]
    public void DocumentFragmentsInsertTheirChildren()
    {
        var doc = Doc();
        var fragment = doc.CreateDocumentFragment();
        fragment.Append(doc.CreateElement("a"), "text", doc.CreateElement("b"));
        doc.Body!.AppendChild(fragment);
        Assert.Equal(3, doc.Body.ChildNodes.Count);
        Assert.Empty(fragment.ChildNodes);
        Assert.Equal("text", doc.Body.ChildNodes[1].TextContent);
    }

    [Fact]
    public void TextContentConcatenatesDescendantTextAndReplacesChildren()
    {
        var doc = Doc();
        doc.Body!.InnerHTML = "<p>a<b>b</b>c</p>";
        Assert.Equal("abc", doc.Body.TextContent);
        doc.Body.TextContent = "z";
        Assert.Single(doc.Body.ChildNodes);
        Assert.IsType<DomText>(doc.Body.FirstChild);
        doc.Body.TextContent = "";
        Assert.Null(doc.Body.FirstChild);
    }

    [Fact]
    public void CloneNodeCopiesAttributesAndOptionallyDescendants()
    {
        var doc = Doc();
        doc.Body!.InnerHTML = "<div id='x' class='a b'><span>t</span></div>";
        var div = (DomElement)doc.Body.FirstChild!;
        var shallow = (DomElement)div.CloneNode(false);
        var deep = (DomElement)div.CloneNode(true);
        Assert.Equal("x", shallow.Id);
        Assert.Equal("a b", shallow.ClassName);
        Assert.Null(shallow.FirstChild);
        Assert.Equal("<div id=\"x\" class=\"a b\"><span>t</span></div>", deep.OuterHTML);
        Assert.Null(deep.ParentNode);
        Assert.True(div.IsEqualNode(deep));
        Assert.False(div.IsEqualNode(shallow));
    }

    [Fact]
    public void CompareDocumentPositionFollowsTheStandard()
    {
        var doc = Doc();
        doc.Body!.InnerHTML = "<a><b></b></a><c></c>";
        var a = doc.QuerySelector("a")!;
        var b = doc.QuerySelector("b")!;
        var c = doc.QuerySelector("c")!;
        Assert.Equal(DomNode.DOCUMENT_POSITION_FOLLOWING, a.CompareDocumentPosition(c));
        Assert.Equal(DomNode.DOCUMENT_POSITION_PRECEDING, c.CompareDocumentPosition(a));
        Assert.Equal(DomNode.DOCUMENT_POSITION_CONTAINED_BY | DomNode.DOCUMENT_POSITION_FOLLOWING, a.CompareDocumentPosition(b));
        Assert.Equal(DomNode.DOCUMENT_POSITION_CONTAINS | DomNode.DOCUMENT_POSITION_PRECEDING, b.CompareDocumentPosition(a));
        Assert.Equal(0, a.CompareDocumentPosition(a));
        var detached = doc.CreateElement("d");
        Assert.NotEqual(0, a.CompareDocumentPosition(detached) & DomNode.DOCUMENT_POSITION_DISCONNECTED);
    }

    [Fact]
    public void ContainsIncludesTheNodeItself()
    {
        var doc = Doc();
        Assert.True(doc.Body!.Contains(doc.Body));
        Assert.True(doc.DocumentElement!.Contains(doc.Body));
        Assert.False(doc.Body.Contains(doc.DocumentElement));
        Assert.False(doc.Body.Contains(null));
    }

    [Fact]
    public void AdoptingANodeChangesItsOwnerDocument()
    {
        var one = Doc();
        var two = Doc();
        var p = one.CreateElement("p");
        two.Body!.AppendChild(p);
        Assert.Same(two, p.OwnerDocument);
    }

    [Fact]
    public void BeforeAfterReplaceWithAndRemove()
    {
        var doc = Doc();
        doc.Body!.InnerHTML = "<b></b>";
        var b = doc.Body.FirstElementChild!;
        b.Before(doc.CreateElement("a"));
        b.After("t", doc.CreateElement("c"));
        Assert.Equal("<a></a><b></b>t<c></c>", doc.Body.InnerHTML);
        b.ReplaceWith(doc.CreateElement("x"));
        Assert.Equal("<a></a><x></x>t<c></c>", doc.Body.InnerHTML);
        doc.Body.FirstElementChild!.Remove();
        Assert.Equal("<x></x>t<c></c>", doc.Body.InnerHTML);
    }

    [Fact]
    public void ElementSiblingNavigationSkipsText()
    {
        var doc = Doc();
        doc.Body!.InnerHTML = "<a></a> <b></b> ";
        var a = doc.Body.FirstElementChild!;
        Assert.Equal("b", a.NextElementSibling!.LocalName);
        Assert.Same(a, a.NextElementSibling.PreviousElementSibling);
        Assert.Equal(2, doc.Body.ChildElementCount);
        Assert.Equal("b", doc.Body.LastElementChild!.LocalName);
    }

    [Fact]
    public void SvgElementsAreCreatedInTheSvgNamespace()
    {
        var doc = Doc();
        var svg = doc.CreateElementNS(DomNamespaces.Svg, "svg");
        var rect = doc.CreateElementNS(DomNamespaces.Svg, "rect");
        Assert.IsType<DomSvgSvgElement>(svg);
        Assert.IsType<DomSvgElement>(rect, exactMatch: false);
        svg.AppendChild(rect);
        Assert.Same(svg, ((DomSvgElement)rect).OwnerSVGElement);
        Assert.Equal("rect", rect.TagName);
        Assert.Equal("DIV", doc.CreateElement("div").TagName);
    }

    [Fact]
    public void MutationsAreReported()
    {
        var doc = Doc();
        var kinds = new List<DomMutationKind>();
        doc.Mutated += m => kinds.Add(m.Kind);
        var p = doc.CreateElement("p");
        doc.Body!.AppendChild(p);
        p.SetAttribute("x", "1");
        p.Remove();
        Assert.Contains(DomMutationKind.ChildList, kinds);
        Assert.Contains(DomMutationKind.Attributes, kinds);
    }
}
