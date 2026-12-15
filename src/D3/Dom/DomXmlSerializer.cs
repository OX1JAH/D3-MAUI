// Part of the C# element tree (src/D3/Dom) — mirrors DOM Parsing §3 XML serialization (XMLSerializer.serializeToString).
using System.Text;

namespace D3Net;

/// <summary>
/// Serializes a node as well-formed XML (DOM Parsing <c>XMLSerializer.serializeToString</c>) — e.g. to save a chart's
/// <c>&lt;svg&gt;</c> as an .svg file. Namespace declarations are added where the output needs them: the outermost
/// element gets <c>xmlns="…"</c> for its namespace, and <c>xmlns:xlink</c> (or another prefix) is declared where a
/// namespaced attribute first needs it. Elements without children are self-closed (<c>&lt;rect/&gt;</c>), except
/// HTML-namespace elements, which use <c>&lt;br /&gt;</c> for void elements and an end tag otherwise. Text escapes
/// <c>&amp; &lt; &gt;</c>; attribute values escape <c>&amp; " &lt; &gt;</c>. CDATA sections are written as
/// <c>&lt;![CDATA[…]]&gt;</c> and processing instructions as <c>&lt;?target data?&gt;</c>. Simplifications: no well-formedness
/// checks (invalid names/characters are written as is), namespace prefixes of elements are kept as stored.
/// </summary>
public static class DomXmlSerializer
{
    private static readonly HashSet<string> Void = new()
    {
        "area", "base", "basefont", "bgsound", "br", "col", "embed", "frame", "hr", "img", "input", "keygen", "link",
        "meta", "param", "source", "track", "wbr",
    };

    /// <summary>The XML serialization of <paramref name="node"/>.</summary>
    public static string SerializeToString(DomNode node)
    {
        ArgumentNullException.ThrowIfNull(node);
        var sb = new StringBuilder();
        Write(sb, node, null, new Dictionary<string, string>(StringComparer.Ordinal) { ["xml"] = DomNamespaces.Xml });
        return sb.ToString();
    }

    private static void Write(StringBuilder sb, DomNode node, string? defaultNs, Dictionary<string, string> prefixes)
    {
        switch (node)
        {
            case DomElement e:
                WriteElement(sb, e, defaultNs, prefixes);
                return;
            case DomCDATASection cdata:
                sb.Append("<![CDATA[").Append(cdata.Data).Append("]]>");
                return;
            case DomProcessingInstruction pi:
                sb.Append("<?").Append(pi.Target).Append(' ').Append(pi.Data).Append("?>");
                return;
            case DomText t:
                foreach (char c in t.Data)
                    sb.Append(c switch { '&' => "&amp;", '<' => "&lt;", '>' => "&gt;", _ => c.ToString() });
                return;
            case DomComment c:
                sb.Append("<!--").Append(c.Data).Append("-->");
                return;
            case DomDocumentType d:
                sb.Append("<!DOCTYPE ").Append(d.Name);
                if (d.PublicId.Length > 0) sb.Append(" PUBLIC \"").Append(d.PublicId).Append('"');
                else if (d.SystemId.Length > 0) sb.Append(" SYSTEM");
                if (d.SystemId.Length > 0) sb.Append(" \"").Append(d.SystemId).Append('"');
                sb.Append('>');
                return;
            default:
                for (var ch = node.FirstChild; ch != null; ch = ch.NextSibling) Write(sb, ch, defaultNs, prefixes);
                return;
        }
    }

    private static void WriteElement(StringBuilder sb, DomElement e, string? defaultNs, Dictionary<string, string> inherited)
    {
        var prefixes = new Dictionary<string, string>(inherited, StringComparer.Ordinal);
        var decls = new StringBuilder();
        string? ns = e.NamespaceURI;
        string? childDefault = defaultNs;

        // Existing xmlns attributes are honoured (and not duplicated).
        string? declaredDefault = null;
        foreach (var a in e.Attributes)
        {
            if (a.NamespaceURI != DomNamespaces.Xmlns) continue;
            if (a.LocalName == "xmlns") declaredDefault = a.Value;
            else prefixes[a.LocalName] = a.Value;
        }

        string qname;
        if (e.Prefix != null)
        {
            qname = e.Prefix + ":" + e.LocalName;
            if (declaredDefault != null) childDefault = declaredDefault; // xmlns="…" on a prefixed element
            if (!prefixes.TryGetValue(e.Prefix, out var bound) || bound != ns)
            {
                prefixes[e.Prefix] = ns ?? "";
                decls.Append(" xmlns:").Append(e.Prefix).Append("=\"").Append(Escape(ns ?? "")).Append('"');
            }
        }
        else
        {
            qname = e.LocalName;
            if (declaredDefault != null) childDefault = declaredDefault;
            else if (ns != defaultNs)
            {
                decls.Append(" xmlns=\"").Append(Escape(ns ?? "")).Append('"');
                childDefault = ns;
            }
        }

        var attrs = new StringBuilder();
        int generated = 1;
        foreach (var a in e.Attributes)
        {
            attrs.Append(' ');
            if (a.NamespaceURI is null) attrs.Append(a.LocalName);
            else if (a.NamespaceURI == DomNamespaces.Xmlns) attrs.Append(a.LocalName == "xmlns" ? "xmlns" : "xmlns:" + a.LocalName);
            else if (a.NamespaceURI == DomNamespaces.Xml) attrs.Append("xml:").Append(a.LocalName);
            else
            {
                string? prefix = prefixes.FirstOrDefault(kv => kv.Value == a.NamespaceURI).Key;
                if (prefix is null)
                {
                    prefix = a.Prefix ?? (a.NamespaceURI == DomNamespaces.Xlink ? "xlink" : null);
                    while (prefix is null || prefixes.ContainsKey(prefix)) prefix = "ns" + generated++;
                    prefixes[prefix] = a.NamespaceURI;
                    decls.Append(" xmlns:").Append(prefix).Append("=\"").Append(Escape(a.NamespaceURI)).Append('"');
                }
                attrs.Append(prefix).Append(':').Append(a.LocalName);
            }
            attrs.Append("=\"").Append(Escape(a.Value)).Append('"');
        }

        sb.Append('<').Append(qname).Append(decls).Append(attrs);
        bool html = ns == DomNamespaces.Xhtml;
        if (e.FirstChild is null)
        {
            if (html && Void.Contains(e.LocalName)) { sb.Append(" />"); return; }
            if (!html) { sb.Append("/>"); return; }
        }
        sb.Append('>');
        if (!(html && Void.Contains(e.LocalName)))
            for (var c = e.FirstChild; c != null; c = c.NextSibling) Write(sb, c, childDefault, prefixes);
        sb.Append("</").Append(qname).Append('>');
    }

    private static string Escape(string s)
    {
        var sb = new StringBuilder(s.Length);
        foreach (char c in s)
            sb.Append(c switch { '&' => "&amp;", '"' => "&quot;", '<' => "&lt;", '>' => "&gt;", _ => c.ToString() });
        return sb.ToString();
    }
}
