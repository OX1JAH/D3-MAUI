// Port of d3-selection/src/creator.js
namespace D3Net;

/// <summary>d3-selection's creator helpers (internal).</summary>
internal static class SelectionCreator
{
    internal static DomDocument? OwnerDocument(DomEventTarget that) => that switch
    {
        DomNode n => n.OwnerDocument,
        EnterNode e => e.OwnerDocument,
        _ => null,
    };

    internal static string? NamespaceURI(DomEventTarget that) => that switch
    {
        DomElement e => e.NamespaceURI,
        EnterNode e => e.NamespaceURI,
        _ => null,
    };

    public static SelectionFn<DomElement> CreatorInherit(string name) => (that, _, _, _) =>
    {
        var document = OwnerDocument(that) ?? throw new InvalidOperationException("Cannot read properties of null (reading 'documentElement')");
        var uri = NamespaceURI(that);
        return uri == DomNamespaces.Xhtml && document.DocumentElement?.NamespaceURI == DomNamespaces.Xhtml
            ? document.CreateElement(name)
            : document.CreateElementNS(uri, name);
    };

    public static SelectionFn<DomElement> CreatorFixed(NamespaceName fullname) => (that, _, _, _) =>
        (OwnerDocument(that) ?? throw new InvalidOperationException("Cannot read properties of null (reading 'createElementNS')"))
            .CreateElementNS(fullname.Space, fullname.Local);
}

public static partial class D3
{
    /// <summary>
    /// Returns a function that creates an element with the given name in the document of JS <c>this</c> (d3.creator).
    /// With a namespace prefix (<c>"svg:g"</c>) or a known name (<c>"svg"</c>) the element is created in that
    /// namespace; otherwise it inherits the namespace of <c>this</c> (an <c>&lt;svg&gt;</c> parent gives SVG children)
    /// and uses <c>createElement</c> when that namespace is XHTML in an XHTML document.
    /// </summary>
    public static SelectionFn<DomElement> Creator(string name)
    {
        var fullname = Namespace(name);
        return fullname.Space != null
            ? SelectionCreator.CreatorFixed(fullname)
            : SelectionCreator.CreatorInherit(fullname.Local);
    }
}
