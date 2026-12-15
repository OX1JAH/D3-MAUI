namespace D3Net.Tests;

/// <summary>Tree shapes produced by the HTML parser (fixtures of the d3-selection tests + parser rules).</summary>
public class DomHtmlParserTest
{
    private static DomDocument Doc(string rootInnerHtml)
    {
        var doc = DomDocument.CreateHtmlDocument();
        doc.DocumentElement!.InnerHTML = rootInnerHtml;
        return doc;
    }

    private static string Html(DomDocument doc) => doc.DocumentElement!.InnerHTML;

    [Fact]
    public void EmptyStringYieldsHeadAndBody()
    {
        var doc = Doc("");
        Assert.Equal("<head></head><body></body>", Html(doc));
        Assert.NotNull(doc.Head);
        Assert.NotNull(doc.Body);
        Assert.Equal(2, doc.DocumentElement!.ChildNodes.Count);
    }

    [Fact]
    public void ContentGoesToImpliedBody()
    {
        var doc = Doc("<h1>hello</h1>");
        Assert.Equal("<head></head><body><h1>hello</h1></body>", Html(doc));
        var h1 = doc.Body!.FirstElementChild!;
        Assert.Equal("H1", h1.TagName);
        Assert.Equal(DomNamespaces.Xhtml, h1.NamespaceURI);
        Assert.Equal("hello", h1.TextContent);
    }

    [Fact]
    public void BodyStartTagAppliesAttributes()
    {
        var doc = Doc("<body class='foo'>");
        Assert.Equal("foo", doc.Body!.GetAttribute("class"));
        Assert.Equal("<head></head><body class=\"foo\"></body>", Html(doc));
    }

    [Fact]
    public void SvgInBodyIsSvgElement()
    {
        var doc = Doc("<body class='foo'><svg></svg>");
        var svg = doc.Body!.FirstElementChild!;
        Assert.IsType<DomSvgSvgElement>(svg);
        Assert.Equal(DomNamespaces.Svg, svg.NamespaceURI);
        Assert.Equal("svg", svg.TagName);
    }

    [Fact]
    public void UnclosedDivInBody()
    {
        var doc = Doc("<body class='foo'><div class='foo'>");
        var div = doc.Body!.FirstElementChild!;
        Assert.Equal("div", div.LocalName);
        Assert.Equal("foo", div.ClassName);
        Assert.Equal("<head></head><body class=\"foo\"><div class=\"foo\"></div></body>", Html(doc));
    }

    [Fact]
    public void VoidElements()
    {
        var doc = Doc("<input type='checkbox'>");
        var input = doc.Body!.FirstElementChild!;
        Assert.Equal("input", input.LocalName);
        Assert.Equal("checkbox", input.GetAttribute("type"));
        Assert.False(input.HasChildNodes());
        doc = Doc("<hr><p>x</p>");
        Assert.Equal("<hr><p>x</p>", doc.Body!.InnerHTML);
    }

    [Fact]
    public void NestedSpansWithText()
    {
        var doc = Doc("<h1><span>hello</span>, <span>world<span>!</span></span></h1>");
        var h1 = doc.Body!.FirstElementChild!;
        Assert.Equal(3, h1.ChildNodes.Count);
        Assert.Equal(", ", ((DomText)h1.ChildNodes[1]).Data);
        Assert.Equal(2, h1.Children.Count);
        Assert.Equal("world!", h1.Children[1].TextContent);
        Assert.Equal("span", h1.Children[1].FirstElementChild!.LocalName);
    }

    [Fact]
    public void UnknownElements()
    {
        var doc = Doc("<parent id='one'><child id='three'></child><child id='four'></child></parent><parent id='two'><child id='five'></child></parent>");
        var body = doc.Body!;
        Assert.Equal(2, body.Children.Count);
        Assert.Equal("one", body.Children[0].Id);
        Assert.Equal(new[] { "three", "four" }, body.Children[0].Children.Select(c => c.Id));
        Assert.Equal("five", body.Children[1].Children[0].Id);
        Assert.Equal("PARENT", body.Children[0].TagName);
    }

    [Fact]
    public void NullAndUndefinedElements()
    {
        var doc = Doc("<h1>hello</h1><null></null><undefined></undefined>");
        Assert.Equal(new[] { "h1", "null", "undefined" }, doc.Body!.Children.Select(c => c.LocalName));
    }

    [Fact]
    public void StyleAttributeFeedsInlineStyle()
    {
        var doc = Doc("<h1 id='one' style='color:red;' class='c1 c2'>hello</h1>");
        var h1 = doc.Body!.FirstElementChild!;
        Assert.Equal("red", h1.Style.GetPropertyValue("color"));
        Assert.Equal("c1 c2", h1.ClassName);
        Assert.Equal("color:red;", h1.GetAttribute("style"));
    }

    [Fact]
    public void TenSpans()
    {
        var doc = Doc("<div><span>0</span><span>1</span><span>2</span><span>3</span><span>4</span><span>5</span><span>6</span><span>7</span><span>8</span><span>9</span></div>");
        var div = doc.Body!.FirstElementChild!;
        Assert.Equal(10, div.Children.Count);
        Assert.Equal("0123456789", div.TextContent);
    }

    [Fact]
    public void SelfClosingSyntaxOnHtmlElementIsIgnored()
    {
        var doc = DomDocument.CreateHtmlDocument();
        doc.Body!.InnerHTML = "<h1 id='one'><child/></h1><h1 id='two'><child/></h1>";
        var body = doc.Body!;
        Assert.Equal(2, body.Children.Count);
        Assert.Equal("one", body.Children[0].Id);
        Assert.Equal("two", body.Children[1].Id);
        Assert.Equal("child", body.Children[0].FirstElementChild!.LocalName);
        Assert.False(body.Children[0].FirstElementChild!.HasChildNodes());
        Assert.Equal("<h1 id=\"one\"><child></child></h1><h1 id=\"two\"><child></child></h1>", body.InnerHTML);
    }

    [Fact]
    public void HeadOnlyElementsGoToHead()
    {
        var doc = Doc("<title>T &amp; t</title><style>p > a { }</style><h1>x</h1>");
        Assert.Equal("<head><title>T &amp; t</title><style>p > a { }</style></head><body><h1>x</h1></body>", Html(doc));
        Assert.Equal("T & t", doc.Head!.FirstElementChild!.TextContent);
    }

    [Fact]
    public void EntityDecoding()
    {
        var doc = DomDocument.CreateHtmlDocument();
        doc.Body!.InnerHTML = "&amp; &lt; &copy; &#169; &#x41; &#128512; &#0; &#x80; &notanentity; &amp";
        string expected = "& < " + (char)0xA9 + " " + (char)0xA9 + " A " + char.ConvertFromUtf32(0x1F600) + " " + (char)0xFFFD + " " + (char)0x20AC + " " + (char)0xAC + "anentity; &";
        Assert.Equal(expected, doc.Body.TextContent);
    }

    [Fact]
    public void AttributeEntityLegacyRule()
    {
        var doc = DomDocument.CreateHtmlDocument();
        doc.Body!.InnerHTML = "<a href='?a=1&copy=2&amp;b=3&lt'>x</a>";
        Assert.Equal("?a=1&copy=2&b=3<", doc.Body.FirstElementChild!.GetAttribute("href"));
    }

    [Fact]
    public void AttributesQuotingAndDuplicates()
    {
        var doc = DomDocument.CreateHtmlDocument();
        doc.Body!.InnerHTML = "<div A=1 b=\"two\" c='three' d e=x/ a=dup></div>";
        var div = doc.Body.FirstElementChild!;
        Assert.Equal(new[] { "a", "b", "c", "d", "e" }, div.GetAttributeNames());
        Assert.Equal("1", div.GetAttribute("a"));
        Assert.Equal("", div.GetAttribute("d"));
        Assert.Equal("x/", div.GetAttribute("e"));
    }

    [Fact]
    public void Comments()
    {
        var doc = DomDocument.CreateHtmlDocument();
        doc.Body!.InnerHTML = "a<!-- c -->b<!---->c<!-->d<?pi?>";
        var nodes = doc.Body.ChildNodes;
        Assert.Equal(" c ", ((DomComment)nodes[1]).Data);
        Assert.Equal("", ((DomComment)nodes[3]).Data);
        Assert.Equal("?pi?", ((DomComment)nodes[^1]).Data);
        Assert.Equal("a<!-- c -->b<!---->c<!---->d<!--?pi?-->", doc.Body.InnerHTML);
    }

    [Fact]
    public void AdjacentTextIsMerged()
    {
        var doc = DomDocument.CreateHtmlDocument();
        doc.Body!.InnerHTML = "a &amp; b < c";
        Assert.Single(doc.Body.ChildNodes);
        Assert.Equal("a & b < c", doc.Body.TextContent);
    }

    [Fact]
    public void SvgCaseFixesAndForeignAttributes()
    {
        var doc = DomDocument.CreateHtmlDocument();
        doc.Body!.InnerHTML = "<svg viewbox='0 0 10 10'><lineargradient gradientunits='userSpaceOnUse'></lineargradient><use xlink:href='#a'/><g/><text xml:space='preserve'>t</text></svg>";
        var svg = (DomSvgSvgElement)doc.Body.FirstElementChild!;
        Assert.Equal("0 0 10 10", svg.GetAttribute("viewBox"));
        var children = svg.Children;
        Assert.Equal(new[] { "linearGradient", "use", "g", "text" }, children.Select(c => c.LocalName));
        Assert.All(children, c => Assert.Equal(DomNamespaces.Svg, c.NamespaceURI));
        Assert.Equal("userSpaceOnUse", children[0].GetAttribute("gradientUnits"));
        Assert.Equal("#a", children[1].GetAttributeNS(DomNamespaces.Xlink, "href"));
        Assert.Equal("xlink", children[1].Attributes[0].Prefix);
        Assert.False(children[2].HasChildNodes());
        Assert.Equal("preserve", children[3].GetAttributeNS(DomNamespaces.Xml, "space"));
        Assert.Equal("<svg viewBox=\"0 0 10 10\"><linearGradient gradientUnits=\"userSpaceOnUse\"></linearGradient><use xlink:href=\"#a\"></use><g></g><text xml:space=\"preserve\">t</text></svg>", doc.Body.InnerHTML);
    }

    [Fact]
    public void ForeignObjectIsHtmlIntegrationPoint()
    {
        var doc = DomDocument.CreateHtmlDocument();
        doc.Body!.InnerHTML = "<svg><foreignObject><div>hi</div></foreignObject><circle></circle></svg>";
        var svg = doc.Body.FirstElementChild!;
        var fo = svg.FirstElementChild!;
        Assert.Equal("foreignObject", fo.LocalName);
        Assert.Equal(DomNamespaces.Xhtml, fo.FirstElementChild!.NamespaceURI);
        Assert.Equal(DomNamespaces.Svg, svg.Children[1].NamespaceURI);
    }

    [Fact]
    public void HtmlBreakoutClosesSvg()
    {
        var doc = DomDocument.CreateHtmlDocument();
        doc.Body!.InnerHTML = "<svg><g><p>x</p></g></svg>";
        Assert.Equal("<svg><g></g></svg><p>x</p>", doc.Body.InnerHTML);
        Assert.Equal(DomNamespaces.Xhtml, doc.Body.Children[1].NamespaceURI);
    }

    [Fact]
    public void MathIsMathML()
    {
        var doc = DomDocument.CreateHtmlDocument();
        doc.Body!.InnerHTML = "<math><mi>x</mi></math>";
        Assert.Equal(DomNamespaces.MathML, doc.Body.FirstElementChild!.NamespaceURI);
        Assert.Equal(DomNamespaces.MathML, doc.Body.FirstElementChild!.FirstElementChild!.NamespaceURI);
    }

    [Fact]
    public void InnerHtmlOnSvgElementParsesSvg()
    {
        var doc = DomDocument.CreateHtmlDocument();
        var g = doc.CreateElementNS(DomNamespaces.Svg, "g");
        g.InnerHTML = "<rect width='2'/><circle></circle>";
        Assert.Equal(2, g.Children.Count);
        Assert.IsType<DomSvgElement>(g.Children[0]);
        Assert.Equal("<rect width=\"2\"></rect><circle></circle>", g.InnerHTML);
    }

    [Fact]
    public void TableImpliesTbodyAndRow()
    {
        var doc = DomDocument.CreateHtmlDocument();
        doc.Body!.InnerHTML = "<table><tr><td>1<td>2</table>";
        Assert.Equal("<table><tbody><tr><td>1</td><td>2</td></tr></tbody></table>", doc.Body.InnerHTML);
        doc.Body.InnerHTML = "<table><td>x</td></table>";
        Assert.Equal("<table><tbody><tr><td>x</td></tr></tbody></table>", doc.Body.InnerHTML);
    }

    [Fact]
    public void ImpliedEndTags()
    {
        var doc = DomDocument.CreateHtmlDocument();
        doc.Body!.InnerHTML = "<ul><li>a<li>b</ul><p>one<p>two<div>three</div>";
        Assert.Equal("<ul><li>a</li><li>b</li></ul><p>one</p><p>two</p><div>three</div>", doc.Body.InnerHTML);
        doc.Body.InnerHTML = "<dl><dt>a<dd>b<dt>c</dl><h1>x<h2>y";
        Assert.Equal("<dl><dt>a</dt><dd>b</dd><dt>c</dt></dl><h1>x</h1><h2>y</h2>", doc.Body.InnerHTML);
        doc.Body.InnerHTML = "<select><option>a<option>b</select>";
        Assert.Equal("<select><option>a</option><option>b</option></select>", doc.Body.InnerHTML);
    }

    [Fact]
    public void EndTagQuirks()
    {
        var doc = DomDocument.CreateHtmlDocument();
        doc.Body!.InnerHTML = "a</p>b</br>c</span>d";
        Assert.Equal("a<p></p>b<br>cd", doc.Body.InnerHTML);
        doc.Body.InnerHTML = "<div><span>x</div>y";
        Assert.Equal("<div><span>x</span></div>y", doc.Body.InnerHTML);
        doc.Body.InnerHTML = "<a href=1>x<a href=2>y</a>";
        Assert.Equal("<a href=\"1\">x</a><a href=\"2\">y</a>", doc.Body.InnerHTML);
    }

    [Fact]
    public void RawTextAndRcdata()
    {
        var doc = DomDocument.CreateHtmlDocument();
        doc.Body!.InnerHTML = "<textarea>\n<b>&amp;</b></textarea><script>if (a < b && c) {}</script><pre>\n\nx</pre>";
        var ta = doc.Body.Children[0];
        Assert.Equal("<b>&</b>", ta.TextContent);
        Assert.Equal("if (a < b && c) {}", doc.Body.Children[1].TextContent);
        Assert.Equal("\nx", doc.Body.Children[2].TextContent);
        Assert.Equal("<textarea>&lt;b&gt;&amp;&lt;/b&gt;</textarea><script>if (a < b && c) {}</script><pre>\nx</pre>", doc.Body.InnerHTML);
    }

    // expected value from jsdom 21 (Cleanup 3: a U+0000 character token is ignored in body; it was U+FFFD before)
    [Fact]
    public void LineEndingsAndNul()
    {
        var doc = DomDocument.CreateHtmlDocument();
        doc.Body!.InnerHTML = "a\r\nb\rc\0";
        Assert.Equal("a\nb\nc", doc.Body.TextContent);
    }

    [Fact]
    public void ImageBecomesImg()
    {
        var doc = DomDocument.CreateHtmlDocument();
        doc.Body!.InnerHTML = "<image src=x>";
        Assert.Equal("<img src=\"x\">", doc.Body.InnerHTML);
    }

    [Fact]
    public void ParseHtmlFullDocument()
    {
        var doc = DomDocument.ParseHtml("<h1 id='one'>foo</h1>");
        Assert.Equal("<html><head></head><body><h1 id=\"one\">foo</h1></body></html>", DomHtmlSerializer.Serialize(doc));
        Assert.NotNull(doc.DefaultView);
        Assert.Null(doc.Doctype);
    }

    [Fact]
    public void ParseHtmlWithDoctypeAndHead()
    {
        var doc = DomDocument.ParseHtml("<!DOCTYPE html>\n<!-- c --><html lang='en'><head><meta charset='utf-8'><title>T</title></head>\n<body class='b'><p>x</p></body></html>\n");
        Assert.Equal("html", doc.Doctype!.Name);
        Assert.Equal("en", doc.DocumentElement!.GetAttribute("lang"));
        Assert.Equal("T", doc.Title);
        Assert.Equal("b", doc.Body!.ClassName);
        Assert.Equal("<!DOCTYPE html><!-- c --><html lang=\"en\"><head><meta charset=\"utf-8\"><title>T</title></head>\n<body class=\"b\"><p>x</p>\n</body></html>", DomHtmlSerializer.Serialize(doc));
    }

    [Fact]
    public void ParseHtmlEmpty()
    {
        var doc = DomDocument.ParseHtml("");
        Assert.Equal("<html><head></head><body></body></html>", DomHtmlSerializer.Serialize(doc));
    }

    [Fact]
    public void HtmlStartTagInFragmentIsIgnored()
    {
        var doc = Doc("<html class='x'><p>y</p>");
        Assert.Null(doc.DocumentElement!.GetAttribute("class"));
        Assert.Equal("<head></head><body><p>y</p></body>", Html(doc));
    }

    [Fact]
    public void LeadingWhitespaceBeforeBodyIsDropped()
    {
        var doc = Doc("  \n<p>x</p>  ");
        Assert.Equal("<head></head><body><p>x</p>  </body>", Html(doc));
    }

    [Fact]
    public void SecondBodyMergesAttributes()
    {
        var doc = Doc("<body a=1><p>x</p><body a=2 b=3>");
        Assert.Equal("1", doc.Body!.GetAttribute("a"));
        Assert.Equal("3", doc.Body.GetAttribute("b"));
    }

    [Fact]
    public void NodesBelongToContextDocument()
    {
        var doc = DomDocument.CreateHtmlDocument();
        doc.Body!.InnerHTML = "<p><b>x</b></p>";
        var b = doc.Body.FirstElementChild!.FirstElementChild!;
        Assert.Same(doc, b.OwnerDocument);
        Assert.True(b.IsConnected);
    }

    [Fact]
    public void TextareaContextIsRcdata()
    {
        var doc = DomDocument.CreateHtmlDocument();
        var ta = doc.CreateElement("textarea");
        ta.InnerHTML = "<b>&amp;</b>";
        Assert.Single(ta.ChildNodes);
        Assert.Equal("<b>&</b>", ta.TextContent);
    }
}
