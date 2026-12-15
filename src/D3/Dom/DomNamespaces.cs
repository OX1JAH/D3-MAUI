// Part of the C# element tree (src/D3/Dom) — no D3 source file; mirrors the namespace URIs of the DOM / Infra specs.
namespace D3Net;

/// <summary>
/// The XML namespace URIs the element tree knows about. An element created with <see cref="Svg"/> is an SVG element
/// (<see cref="DomSvgElement"/>); <see cref="Xhtml"/> is the HTML namespace used by <c>createElement</c> in an HTML
/// document. These are the same strings as <c>d3.namespaces</c>.
/// </summary>
public static class DomNamespaces
{
    /// <summary>The HTML namespace, <c>http://www.w3.org/1999/xhtml</c>.</summary>
    public const string Xhtml = "http://www.w3.org/1999/xhtml";

    /// <summary>The SVG namespace, <c>http://www.w3.org/2000/svg</c>.</summary>
    public const string Svg = "http://www.w3.org/2000/svg";

    /// <summary>The XLink namespace, <c>http://www.w3.org/1999/xlink</c> (e.g. <c>xlink:href</c>).</summary>
    public const string Xlink = "http://www.w3.org/1999/xlink";

    /// <summary>The XML namespace, <c>http://www.w3.org/XML/1998/namespace</c> (e.g. <c>xml:lang</c>).</summary>
    public const string Xml = "http://www.w3.org/XML/1998/namespace";

    /// <summary>The XMLNS namespace, <c>http://www.w3.org/2000/xmlns/</c> (namespace declarations).</summary>
    public const string Xmlns = "http://www.w3.org/2000/xmlns/";

    /// <summary>The MathML namespace, <c>http://www.w3.org/1998/Math/MathML</c> (only used by the HTML parser).</summary>
    public const string MathML = "http://www.w3.org/1998/Math/MathML";
}
