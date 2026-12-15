// Part of the C# element tree (src/D3/Dom) — mirrors HTML §13.3 serializing HTML fragments.
using System.Text;

namespace D3Net;

/// <summary>
/// The HTML fragment serialization algorithm behind <see cref="DomElement.InnerHTML"/> and
/// <see cref="DomElement.OuterHTML"/>, printing exactly what jsdom 21 / browsers print: HTML elements by local name,
/// SVG/MathML elements by their (case-preserved) local name, other namespaces by qualified name; void HTML elements
/// without end tag; foreign elements always with an explicit end tag (never <c>&lt;g/&gt;</c>); attribute values
/// escaping <c>&amp;</c>, U+00A0 and <c>"</c> (not <c>&lt;</c>/<c>&gt;</c>, like jsdom 21); text escaping
/// <c>&amp;</c>, U+00A0, <c>&lt;</c>, <c>&gt;</c> except inside raw-text elements (style, script, xmp, iframe,
/// noembed, noframes, plaintext, noscript). Not implemented: <c>template</c> contents, shadow roots.
/// </summary>
internal static class DomHtmlSerializer
{
    private static readonly HashSet<string> Void = new()
    {
        "area", "base", "basefont", "bgsound", "br", "col", "embed", "frame", "hr", "img", "input", "keygen", "link",
        "meta", "param", "source", "track", "wbr",
    };

    private static readonly HashSet<string> Raw = new()
    {
        "style", "script", "xmp", "iframe", "noembed", "noframes", "plaintext", "noscript",
    };

    /// <summary>The serialization of <paramref name="node"/>'s children (innerHTML).</summary>
    public static string SerializeChildren(DomNode node)
    {
        var sb = new StringBuilder();
        if (node is DomElement e && e.NamespaceURI == DomNamespaces.Xhtml && Void.Contains(e.LocalName)) return "";
        for (var c = node.FirstChild; c != null; c = c.NextSibling) Write(sb, c);
        return sb.ToString();
    }

    /// <summary>The serialization of <paramref name="node"/> itself (outerHTML for elements; the children for
    /// documents and fragments; escaped data for text).</summary>
    public static string Serialize(DomNode node)
    {
        if (node is DomDocument or DomDocumentFragment) return SerializeChildren(node);
        var sb = new StringBuilder();
        Write(sb, node);
        return sb.ToString();
    }

    private static string TagName(DomElement e) =>
        e.NamespaceURI is DomNamespaces.Xhtml or DomNamespaces.Svg or DomNamespaces.MathML ? e.LocalName : e.QualifiedName;

    internal static string AttributeName(DomAttr a) => a.NamespaceURI switch
    {
        null => a.LocalName,
        DomNamespaces.Xml => "xml:" + a.LocalName,
        DomNamespaces.Xmlns => a.LocalName == "xmlns" ? "xmlns" : "xmlns:" + a.LocalName,
        DomNamespaces.Xlink => "xlink:" + a.LocalName,
        _ => a.Name,
    };

    private static void Write(StringBuilder sb, DomNode node)
    {
        switch (node)
        {
            case DomElement e:
            {
                string tag = TagName(e);
                sb.Append('<').Append(tag);
                foreach (var a in e.Attributes)
                {
                    sb.Append(' ').Append(AttributeName(a)).Append("=\"");
                    EscapeAttribute(sb, a.Value);
                    sb.Append('"');
                }
                sb.Append('>');
                if (e.NamespaceURI == DomNamespaces.Xhtml && Void.Contains(e.LocalName)) return;
                for (var c = e.FirstChild; c != null; c = c.NextSibling) Write(sb, c);
                sb.Append("</").Append(tag).Append('>');
                return;
            }
            case DomCDATASection:
            case DomProcessingInstruction:
                // jsdom 21 (parse5's serializer) writes nothing for CDATA sections and processing instructions.
                return;
            case DomText t:
                if (t.ParentNode is DomElement p && p.NamespaceURI == DomNamespaces.Xhtml && Raw.Contains(p.LocalName)) sb.Append(t.Data);
                else EscapeText(sb, t.Data);
                return;
            case DomComment c:
                sb.Append("<!--").Append(c.Data).Append("-->");
                return;
            case DomDocumentType d:
                sb.Append("<!DOCTYPE ").Append(d.Name).Append('>');
                return;
            default:
                for (var c = node.FirstChild; c != null; c = c.NextSibling) Write(sb, c);
                return;
        }
    }

    private static void EscapeAttribute(StringBuilder sb, string s)
    {
        foreach (char c in s)
        {
            switch (c)
            {
                case '&': sb.Append("&amp;"); break;
                case '"': sb.Append("&quot;"); break;
                case (char)0xA0: sb.Append("&nbsp;"); break;
                default: sb.Append(c); break;
            }
        }
    }

    private static void EscapeText(StringBuilder sb, string s)
    {
        foreach (char c in s)
        {
            switch (c)
            {
                case '&': sb.Append("&amp;"); break;
                case '<': sb.Append("&lt;"); break;
                case '>': sb.Append("&gt;"); break;
                case (char)0xA0: sb.Append("&nbsp;"); break;
                default: sb.Append(c); break;
            }
        }
    }
}
