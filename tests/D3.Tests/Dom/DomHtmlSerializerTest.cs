namespace D3Net.Tests;

/// <summary>HTML/XML serialization (innerHTML/outerHTML as jsdom 21 prints them; XMLSerializer).</summary>
public class DomHtmlSerializerTest
{
    private static DomDocument NewDoc()
    {
        var doc = DomDocument.CreateHtmlDocument();
        doc.DocumentElement!.InnerHTML = "";
        return doc;
    }

    [Fact]
    public void AppendedParagraphs()
    {
        var doc = NewDoc();
        for (int i = 0; i < 5; i++)
        {
            var p = doc.CreateElement("p");
            p.TextContent = i.ToString(System.Globalization.CultureInfo.InvariantCulture);
            doc.Body!.AppendChild(p);
        }
        Assert.Equal("<p>0</p><p>1</p><p>2</p><p>3</p><p>4</p>", doc.Body!.InnerHTML);
    }

    [Fact]
    public void AttributesAreDoubleQuoted()
    {
        var doc = NewDoc();
        doc.Body!.InnerHTML = "<p>1</p><p>2</p>";
        doc.Body.Children[0].SetAttribute("class", "update");
        doc.Body.Children[1].SetAttribute("class", "exit");
        Assert.Equal("<p class=\"update\">1</p><p class=\"exit\">2</p>", doc.Body.InnerHTML);
    }

    [Fact]
    public void VoidElementHasNoEndTag()
    {
        var doc = NewDoc();
        doc.Body!.InnerHTML = "<hr>";
        var p = doc.CreateElement("p");
        p.TextContent = "1";
        doc.Body.InsertBefore(p, doc.Body.FirstChild);
        Assert.Equal("<p>1</p><hr>", doc.Body.InnerHTML);
        var br = doc.CreateElement("br");
        Assert.Equal("<br>", br.OuterHTML);
        Assert.Equal("", br.InnerHTML);
    }

    [Fact]
    public void SvgElementsAreNeverSelfClosed()
    {
        var doc = NewDoc();
        var svg = doc.CreateElementNS(DomNamespaces.Svg, "svg");
        var g = doc.CreateElementNS(DomNamespaces.Svg, "g");
        g.SetAttribute("fill", "none");
        var line = doc.CreateElementNS(DomNamespaces.Svg, "line");
        line.SetAttribute("x2", "-6");
        g.AppendChild(line);
        svg.AppendChild(g);
        doc.Body!.AppendChild(svg);
        Assert.Equal("<svg><g fill=\"none\"><line x2=\"-6\"></line></g></svg>", doc.Body.InnerHTML);
        Assert.Equal("<svg><g fill=\"none\"><line x2=\"-6\"></line></g></svg>", svg.OuterHTML);
    }

    [Fact]
    public void CamelCaseSvgNamesArePreserved()
    {
        var doc = NewDoc();
        var fo = doc.CreateElementNS(DomNamespaces.Svg, "foreignObject");
        var lg = doc.CreateElementNS(DomNamespaces.Svg, "linearGradient");
        lg.SetAttribute("gradientUnits", "userSpaceOnUse");
        Assert.Equal("<foreignObject></foreignObject>", fo.OuterHTML);
        Assert.Equal("<linearGradient gradientUnits=\"userSpaceOnUse\"></linearGradient>", lg.OuterHTML);
    }

    [Fact]
    public void XlinkHrefRoundTrip()
    {
        var doc = NewDoc();
        var use = doc.CreateElementNS(DomNamespaces.Svg, "use");
        use.SetAttributeNS(DomNamespaces.Xlink, "xlink:href", "#a");
        use.SetAttributeNS(DomNamespaces.Xml, "xml:lang", "en");
        use.SetAttributeNS(DomNamespaces.Xmlns, "xmlns:xlink", DomNamespaces.Xlink);
        string html = use.OuterHTML;
        Assert.Equal("<use xlink:href=\"#a\" xml:lang=\"en\" xmlns:xlink=\"http://www.w3.org/1999/xlink\"></use>", html);
        var svg = doc.CreateElementNS(DomNamespaces.Svg, "svg");
        svg.InnerHTML = html;
        var parsed = svg.FirstElementChild!;
        Assert.Equal("#a", parsed.GetAttributeNS(DomNamespaces.Xlink, "href"));
        Assert.Equal("en", parsed.GetAttributeNS(DomNamespaces.Xml, "lang"));
        Assert.Equal(html, parsed.OuterHTML);
    }

    [Fact]
    public void AttributeEscaping()
    {
        var doc = NewDoc();
        var div = doc.CreateElement("div");
        div.SetAttribute("title", "a & \"b\" <c> " + (char)0xA0 + "'");
        Assert.Equal("<div title=\"a &amp; &quot;b&quot; <c> &nbsp;'\"></div>", div.OuterHTML);
    }

    [Fact]
    public void TextEscaping()
    {
        var doc = NewDoc();
        var div = doc.CreateElement("div");
        div.TextContent = "a < b > c & d \"e\" " + (char)0xA0;
        Assert.Equal("a &lt; b &gt; c &amp; d \"e\" &nbsp;", div.InnerHTML);
    }

    [Fact]
    public void RawTextElementsAreNotEscaped()
    {
        var doc = NewDoc();
        var style = doc.CreateElement("style");
        style.TextContent = "a > b { content: \"&\"; }";
        Assert.Equal("<style>a > b { content: \"&\"; }</style>", style.OuterHTML);
        var svgStyle = doc.CreateElementNS(DomNamespaces.Svg, "style");
        svgStyle.TextContent = "a > b";
        Assert.Equal("<style>a &gt; b</style>", svgStyle.OuterHTML);
    }

    [Fact]
    public void CommentsAndDoctype()
    {
        var doc = DomDocument.CreateHtmlDocument("T");
        doc.Body!.AppendChild(doc.CreateComment(" hi "));
        Assert.Equal("<!DOCTYPE html><html><head><title>T</title></head><body><!-- hi --></body></html>", DomHtmlSerializer.Serialize(doc));
    }

    [Fact]
    public void ParseSerializeRoundTrip()
    {
        string[] cases =
        {
            "<p class=\"a b\" id=\"x\">t <b>bold</b> &amp; <i>it</i></p>",
            "<ul><li>a</li><li>b</li></ul>",
            "<svg viewBox=\"0 0 10 10\"><g transform=\"translate(1,2)\"><rect width=\"1\" height=\"2\"></rect><text x=\"1\">a&lt;b</text></g></svg>",
            "<table><tbody><tr><td>1</td></tr></tbody></table>",
            "<input type=\"checkbox\" checked=\"\"><br><img src=\"a.png\" alt=\"\">",
            "<!--c--><div><span></span></div>",
        };
        foreach (var html in cases)
        {
            var doc = NewDoc();
            doc.Body!.InnerHTML = html;
            Assert.Equal(html, doc.Body.InnerHTML);
        }
    }

    [Fact]
    public void OuterHtmlSetterReplacesElement()
    {
        var doc = NewDoc();
        doc.Body!.InnerHTML = "<div><span id='a'>x</span><i>y</i></div>";
        var span = doc.Body.FirstElementChild!.FirstElementChild!;
        span.OuterHTML = "<b>1</b><b>2</b>";
        Assert.Equal("<div><b>1</b><b>2</b><i>y</i></div>", doc.Body.InnerHTML);
        Assert.Null(span.ParentNode);
    }

    [Fact]
    public void InsertAdjacentHtml()
    {
        var doc = NewDoc();
        doc.Body!.InnerHTML = "<div id='d'><i>x</i></div>";
        var div = doc.Body.FirstElementChild!;
        div.InsertAdjacentHTML("beforebegin", "<p>1</p>");
        div.InsertAdjacentHTML("afterbegin", "<p>2</p>");
        div.InsertAdjacentHTML("beforeend", "<p>3</p>");
        div.InsertAdjacentHTML("afterend", "<p>4</p>");
        Assert.Equal("<p>1</p><div id=\"d\"><p>2</p><i>x</i><p>3</p></div><p>4</p>", doc.Body.InnerHTML);
    }

    [Fact]
    public void XmlSerializerSvgSubtree()
    {
        var doc = NewDoc();
        doc.Body!.InnerHTML = "<svg width='10' height='10'><g fill='none'><rect width='1'/><use xlink:href='#r'/><text>a &amp; b</text></g></svg>";
        var svg = doc.Body.FirstElementChild!;
        Assert.Equal(
            "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"10\" height=\"10\"><g fill=\"none\"><rect width=\"1\"/><use xmlns:xlink=\"http://www.w3.org/1999/xlink\" xlink:href=\"#r\"/><text>a &amp; b</text></g></svg>",
            DomXmlSerializer.SerializeToString(svg));
    }

    [Fact]
    public void XmlSerializerHtmlElements()
    {
        var doc = NewDoc();
        doc.Body!.InnerHTML = "<div title='a<b'>x<br></div><p></p>";
        Assert.Equal("<div xmlns=\"http://www.w3.org/1999/xhtml\" title=\"a&lt;b\">x<br /></div>", DomXmlSerializer.SerializeToString(doc.Body.FirstElementChild!));
        Assert.Equal("<p xmlns=\"http://www.w3.org/1999/xhtml\"></p>", DomXmlSerializer.SerializeToString(doc.Body.Children[1]));
    }

    [Fact]
    public void XmlSerializerExistingDeclarationsNotDuplicated()
    {
        var doc = NewDoc();
        var svg = doc.CreateElementNS(DomNamespaces.Svg, "svg");
        svg.SetAttributeNS(DomNamespaces.Xmlns, "xmlns", DomNamespaces.Svg);
        svg.AppendChild(doc.CreateElementNS(DomNamespaces.Svg, "circle"));
        Assert.Equal("<svg xmlns=\"http://www.w3.org/2000/svg\"><circle/></svg>", DomXmlSerializer.SerializeToString(svg));
    }
}
