// Port of d3-selection/src/selection/enter.js
namespace D3Net;

public partial class Selection
{
    /// <summary>
    /// The enter selection (selection.enter): placeholders (<see cref="EnterNode"/>) for data that had no element
    /// in the last <see cref="Data(IEnumerable{object?})"/> join; empty (all missing) before a join.
    /// </summary>
    public Selection Enter() => new(_enter ?? Array.ConvertAll(_groups, SelectionSparse.Sparse), _parents);
}

/// <summary>
/// A placeholder in an enter selection for a datum that has no element yet (d3-selection's <c>EnterNode</c>).
/// Appending to it inserts into <see cref="Parent"/> before <see cref="Next"/>, so entering elements land in data
/// order.
/// </summary>
public sealed class EnterNode : DomEventTarget
{
    internal DomEventTarget? _next;
    internal readonly DomEventTarget _parent;

    /// <summary>Creates a placeholder under <paramref name="parent"/> holding <paramref name="datum"/>.</summary>
    public EnterNode(DomEventTarget? parent, object? datum)
    {
        if (parent is null) throw new InvalidOperationException("Cannot read properties of null (reading 'ownerDocument')");
        OwnerDocument = (parent as DomNode)?.OwnerDocument;
        NamespaceURI = (parent as DomElement)?.NamespaceURI;
        _next = null;
        _parent = parent;
        Datum = datum;
    }

    /// <summary>The parent's owner document (JS <c>ownerDocument</c>).</summary>
    public DomDocument? OwnerDocument { get; }

    /// <summary>The parent's namespace URI (JS <c>namespaceURI</c>), inherited by appended elements.</summary>
    public string? NamespaceURI { get; }

    /// <summary>The node the materialized element will be inserted before (JS <c>_next</c>), or null for "at the end".</summary>
    public DomEventTarget? Next => _next;

    /// <summary>The parent the materialized element will be inserted into (JS <c>_parent</c>).</summary>
    public DomEventTarget Parent => _parent;

    private DomNode ParentNode => _parent as DomNode ?? throw new InvalidOperationException("this._parent.insertBefore is not a function");

    /// <summary>Inserts <paramref name="child"/> into the parent before <see cref="Next"/>.</summary>
    public DomNode AppendChild(DomNode child) => ParentNode.InsertBefore(child, _next as DomNode);

    /// <summary>Inserts <paramref name="child"/> into the parent before <paramref name="next"/>.</summary>
    public DomNode InsertBefore(DomNode child, DomNode? next) => ParentNode.InsertBefore(child, next);

    /// <summary>Queries the parent.</summary>
    public DomElement? QuerySelector(string selector) => ((DomParentNode)ParentNode).QuerySelector(selector);

    /// <summary>Queries the parent.</summary>
    public IReadOnlyList<DomElement> QuerySelectorAll(string selector) => ((DomParentNode)ParentNode).QuerySelectorAll(selector);
}
