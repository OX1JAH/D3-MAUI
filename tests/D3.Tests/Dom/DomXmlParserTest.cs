using System.Text;
using System.Text.Json.Nodes;

namespace D3Net.Tests;

/// <summary>
/// XML parsing (DOMParser with the XML types), XML serialization round trips, CDATA sections and processing
/// instructions, and U+0000 handling of the HTML parser. Expected values: data/xml-parse.json, generated from
/// jsdom 21's DOMParser/XMLSerializer by .work/Cleanup3/dom/gen.mjs.
/// </summary>
public class DomXmlParserTest
{
    private static readonly Lazy<JsonObject> Expected = new(() =>
        JsonNode.Parse(File.ReadAllText(TestPaths.Data("Dom", "data", "xml-parse.json")))!.AsObject());

    public static TheoryData<string> XmlCases()
    {
        var data = new TheoryData<string>();
        foreach (var c in Expected.Value["xml"]!.AsArray()) data.Add((string)c!["name"]!);
        return data;
    }

    public static TheoryData<int> HtmlCases()
    {
        var data = new TheoryData<int>();
        for (int i = 0; i < Expected.Value["html"]!.AsArray().Count; i++) data.Add(i);
        return data;
    }

    // expected value from jsdom 21 (DOMParser.parseFromString + XMLSerializer.serializeToString)
    [Theory]
    [MemberData(nameof(XmlCases))]
    public void ParseXmlMatchesJsdom(string name)
    {
        var c = Expected.Value["xml"]!.AsArray().First(x => (string)x!["name"]! == name)!;
        string type = (string)c["type"]!;
        var doc = DomDocument.ParseFromString((string)c["text"]!, type);
        Assert.False(doc.IsHtml);
        Assert.Null(doc.DefaultView);
        Assert.Equal((string)c["contentType"]!, doc.ContentType);
        var root = doc.DocumentElement!;
        Assert.Equal((string)c["root"]!, root.LocalName);
        Assert.Equal((string?)c["rootNs"], root.NamespaceURI);
        if ((bool)c["error"]!)
        {
            // The message comes from System.Xml (jsdom: saxes); compare the structure only.
            Assert.Single(doc.ChildNodes);
            Assert.Equal(DomXmlParser.ParserErrorNamespace, root.NamespaceURI);
            Assert.False(string.IsNullOrEmpty(root.TextContent));
            return;
        }
        Assert.Equal(c["tree"]!.AsArray().Select(l => (string)l!), Dump(doc, 0, []));
        string xml = DomXmlSerializer.SerializeToString(doc);
        Assert.Equal((string)c["xml"]!, xml);
        Assert.Equal((string)c["reserialized"]!, DomXmlSerializer.SerializeToString(DomDocument.ParseXml(xml, type)));
        Assert.Equal((string)c["rootTextContent"]!, root.TextContent);
        Assert.Equal(KnownInnerHtmlDifferences.TryGetValue(name, out var own) ? own : (string)c["rootInnerHTML"]!, root.InnerHTML);
        Assert.Equal((string)c["rootOuterHTML"]!, root.OuterHTML);
    }

    // innerHTML of an XML element serializes each child on its own (no in-scope namespace declarations). There,
    // DomXmlSerializer differs from jsdom's w3c-xmlserializer in two documented ways: a namespaced attribute keeps its
    // own prefix ("xlink:href" + xmlns:xlink, as browsers write it; jsdom generates "ns1"), and an xmlns="" attribute
    // is written as is (jsdom drops the redundant declaration). Whole-document serialization matches jsdom.
    private static readonly Dictionary<string, string> KnownInnerHtmlDifferences = new()
    {
        ["svg-xlink"] = "<defs xmlns=\"http://www.w3.org/2000/svg\"><path id=\"a\" d=\"M0,0\"/></defs><use xmlns=\"http://www.w3.org/2000/svg\" xmlns:xlink=\"http://www.w3.org/1999/xlink\" xlink:href=\"#a\"/>",
        ["prefixes"] = "<a:x xmlns:a=\"urn:a\" a:attr=\"1\" b=\"2\"><y xmlns=\"urn:d\"/></a:x><z xmlns=\"\"/>",
    };

    // expected value from jsdom 21 (DOMParser "text/html"): U+0000 is dropped from body/table/select text, and is
    // U+FFFD in attributes, tag names, comments, RCDATA/RAWTEXT/script/PLAINTEXT and foreign content.
    [Theory]
    [MemberData(nameof(HtmlCases))]
    public void HtmlParserNulHandlingMatchesJsdom(int index)
    {
        var c = Expected.Value["html"]!.AsArray()[index]!;
        var doc = DomDocument.ParseFromString((string)c["text"]!, "text/html");
        Assert.Equal("text/html", doc.ContentType);
        Assert.Equal((string)c["outerHTML"]!, doc.DocumentElement!.OuterHTML);
    }

    // expected values from jsdom 21
    [Fact]
    public void CDataSectionsAreTextNodesThatSerializeAsCData()
    {
        var doc = DomDocument.ParseXml("<r><![CDATA[<x>&]]>t</r>");
        var cdata = Assert.IsType<DomCDATASection>(doc.DocumentElement!.FirstChild);
        Assert.Equal(DomNode.CDATA_SECTION_NODE, cdata.NodeType);
        Assert.Equal("#cdata-section", cdata.NodeName);
        Assert.Equal("<x>&", cdata.Data);
        Assert.Equal("<x>&", cdata.NodeValue);
        Assert.Equal("<x>&", cdata.TextContent);
        Assert.Equal("<x>&t", cdata.WholeText);
        Assert.Equal("<x>&", cdata.GetProperty("data"));

        var clone = (DomCDATASection)cdata.CloneNode(true);
        Assert.Equal(DomNode.CDATA_SECTION_NODE, clone.NodeType);
        Assert.Equal("<x>&", clone.Data);
        Assert.True(cdata.IsEqualNode(doc.CreateCDATASection("<x>&")));
        Assert.False(cdata.IsEqualNode(doc.CreateTextNode("<x>&")));

        var e = doc.CreateElement("e");
        e.Append(doc.CreateTextNode("a"), doc.CreateCDATASection("b"), doc.CreateTextNode("c"));
        e.Normalize(); // CDATA sections are not exclusive Text nodes
        Assert.Equal(3, e.ChildNodes.Count);
        Assert.Equal("<e>a<![CDATA[b]]>c</e>", DomXmlSerializer.SerializeToString(e));
        Assert.Equal("c", ((DomText)e.LastChild!).WholeText);
        Assert.Equal("<e><![CDATA[a]]b]]></e>", DomXmlSerializer.SerializeToString(doc.CreateElement("e").Also(x => x.AppendChild(doc.CreateCDATASection("a]]b")))));

        var ex = Assert.Throws<DomException>(() => doc.CreateCDATASection("a]]>b"));
        Assert.Equal("InvalidCharacterError", ex.Name);
        ex = Assert.Throws<DomException>(() => DomDocument.CreateHtmlDocument().CreateCDATASection("x"));
        Assert.Equal("NotSupportedError", ex.Name);
        Assert.Throws<DomException>(() => doc.AppendChild(doc.CreateCDATASection("x"))); // text is never a document child
    }

    // expected values from jsdom 21
    [Fact]
    public void ProcessingInstructions()
    {
        var doc = DomDocument.ParseXml("<?pi before?><r><?target  some data ?></r>", "text/xml");
        var pi = Assert.IsType<DomProcessingInstruction>(doc.DocumentElement!.FirstChild);
        Assert.Equal(DomNode.PROCESSING_INSTRUCTION_NODE, pi.NodeType);
        Assert.Equal("target", pi.NodeName);
        Assert.Equal("target", pi.Target);
        Assert.Equal("target", pi.GetProperty("target"));
        Assert.Equal("some data ", pi.Data);
        Assert.Equal("some data ", pi.TextContent);
        Assert.Equal("", doc.DocumentElement.TextContent); // not text
        Assert.IsType<DomProcessingInstruction>(doc.FirstChild); // allowed as a document child
        var clone = (DomProcessingInstruction)pi.CloneNode();
        Assert.Equal("target", clone.Target);
        Assert.True(pi.IsEqualNode(clone));
        Assert.False(pi.IsEqualNode(doc.CreateProcessingInstruction("other", "some data ")));
        Assert.Equal("<?x ?>", DomXmlSerializer.SerializeToString(doc.CreateProcessingInstruction("x", "")));

        Assert.Equal("InvalidCharacterError", Assert.Throws<DomException>(() => doc.CreateProcessingInstruction("x", "a?>b")).Name);
        Assert.Equal("InvalidCharacterError", Assert.Throws<DomException>(() => doc.CreateProcessingInstruction("1x", "ab")).Name);
    }

    // jsdom 21's HTML serializer (parse5) writes nothing for CDATA sections and processing instructions.
    // expected values from jsdom 21
    [Fact]
    public void HtmlSerializationOmitsCDataAndProcessingInstructions()
    {
        var page = DomDocument.ParseHtml("<p></p>");
        var p = (DomElement)page.QuerySelector("p")!;
        var xml = DomDocument.ParseXml("<r><![CDATA[<a>]]></r>");
        p.AppendChild(page.AdoptNode(xml.DocumentElement!.FirstChild!));
        p.AppendChild(page.CreateProcessingInstruction("t", "d"));
        p.AppendChild(page.CreateTextNode("<b>"));
        Assert.Equal("<p>&lt;b&gt;</p>", p.OuterHTML);
        Assert.Equal("<a><b>", p.TextContent);
        Assert.Equal("<p xmlns=\"http://www.w3.org/1999/xhtml\"><![CDATA[<a>]]><?t d?>&lt;b&gt;</p>", DomXmlSerializer.SerializeToString(p));
    }

    private static List<string> Dump(DomNode node, int depth, List<string> lines)
    {
        for (var n = node.FirstChild; n != null; n = n.NextSibling)
        {
            var s = new StringBuilder();
            s.Append(depth).Append(' ').Append(n.NodeType).Append(' ').Append(n.NodeName).Append(' ').Append(Json(n.NodeValue));
            if (n is DomElement e)
            {
                s.Append(" ns=").Append(e.NamespaceURI ?? "null").Append(" prefix=").Append(e.Prefix ?? "null")
                    .Append(" local=").Append(e.LocalName).Append(" attrs=[");
                bool first = true;
                foreach (var a in e.Attributes)
                {
                    if (!first) s.Append(',');
                    first = false;
                    s.Append('[').Append(Json(a.NamespaceURI)).Append(',').Append(Json(a.Prefix)).Append(',')
                        .Append(Json(a.LocalName)).Append(',').Append(Json(a.Value)).Append(']');
                }
                s.Append(']');
            }
            if (n is DomDocumentType d) s.Append(" [").Append(Json(d.PublicId)).Append(',').Append(Json(d.SystemId)).Append(']');
            lines.Add(s.ToString());
            Dump(n, depth + 1, lines);
        }
        return lines;
    }

    // JS JSON.stringify for a string or null.
    private static string Json(string? v)
    {
        if (v is null) return "null";
        var sb = new StringBuilder("\"");
        foreach (char ch in v)
        {
            switch (ch)
            {
                case '"': sb.Append("\\\""); break;
                case '\\': sb.Append("\\\\"); break;
                case '\n': sb.Append("\\n"); break;
                case '\r': sb.Append("\\r"); break;
                case '\t': sb.Append("\\t"); break;
                case '\b': sb.Append("\\b"); break;
                case '\f': sb.Append("\\f"); break;
                default:
                    if (ch < 0x20) sb.Append("\\u").Append(((int)ch).ToString("x4", System.Globalization.CultureInfo.InvariantCulture));
                    else sb.Append(ch);
                    break;
            }
        }
        return sb.Append('"').ToString();
    }
}

internal static class DomXmlParserTestExtensions
{
    public static T Also<T>(this T value, Action<T> action)
    {
        action(value);
        return value;
    }
}
