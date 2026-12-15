// Part of the C# element tree (src/D3/Dom) — mirrors DOM §4.2.6 the ParentNode mixin (+ getElementsBy*).
namespace D3Net;

/// <summary>
/// A node that can have element children: <see cref="DomDocument"/>, <see cref="DomDocumentFragment"/> and
/// <see cref="DomElement"/> (the DOM <c>ParentNode</c> mixin as a base class). Provides <see cref="Children"/>,
/// <see cref="Append"/>/<see cref="Prepend"/>/<see cref="ReplaceChildren"/> and the selector queries
/// <see cref="QuerySelector"/>/<see cref="QuerySelectorAll"/>.
/// </summary>
public abstract class DomParentNode : DomNode
{
    private DomHtmlCollection? _children;

    /// <summary>Creates a parent node owned by <paramref name="nodeDocument"/> (null for a document).</summary>
    protected DomParentNode(DomDocument? nodeDocument) : base(nodeDocument) { }

    /// <summary>A live list of the element children (DOM <c>children</c>).</summary>
    public DomHtmlCollection Children => _children ??= new DomHtmlCollection(this);

    /// <summary>The first element child, or null.</summary>
    public DomElement? FirstElementChild
    {
        get
        {
            for (var c = _firstChild; c != null; c = c._next) if (c is DomElement e) return e;
            return null;
        }
    }

    /// <summary>The last element child, or null.</summary>
    public DomElement? LastElementChild
    {
        get
        {
            for (var c = _lastChild; c != null; c = c._prev) if (c is DomElement e) return e;
            return null;
        }
    }

    /// <summary>The number of element children.</summary>
    public int ChildElementCount
    {
        get
        {
            int n = 0;
            for (var c = _firstChild; c != null; c = c._next) if (c is DomElement) n++;
            return n;
        }
    }

    /// <summary>Appends nodes (strings become text nodes) after the last child (DOM <c>append()</c>).</summary>
    public void Append(params object[] nodes) => PreInsert(ConvertNodesIntoNode(nodes), null);

    /// <summary>Inserts nodes (strings become text nodes) before the first child (DOM <c>prepend()</c>).</summary>
    public void Prepend(params object[] nodes) => PreInsert(ConvertNodesIntoNode(nodes), _firstChild);

    /// <summary>Replaces all children with nodes (strings become text nodes) (DOM <c>replaceChildren()</c>).</summary>
    public void ReplaceChildren(params object[] nodes)
    {
        var node = nodes.Length == 0 ? null : ConvertNodesIntoNode(nodes);
        if (node != null) EnsurePreInsertionValidity(node, null, replacing: null);
        ReplaceAllChildren(node);
    }

    /// <summary>
    /// The first descendant element matching the CSS <paramref name="selectors"/>, in document order, or null
    /// (DOM <c>querySelector</c>). Throws a <see cref="DomException"/> named "SyntaxError" for an invalid selector.
    /// </summary>
    public DomElement? QuerySelector(string selectors) => DomSelectorEngine.QueryFirst(this, selectors);

    /// <summary>
    /// All descendant elements matching the CSS <paramref name="selectors"/>, in document order (DOM
    /// <c>querySelectorAll</c>; the result is a static snapshot).
    /// </summary>
    public IReadOnlyList<DomElement> QuerySelectorAll(string selectors) => DomSelectorEngine.QueryAll(this, selectors);

    /// <summary>All descendant elements with the given qualified name (<c>"*"</c> for all), in document order
    /// (a static snapshot, unlike the live DOM <c>getElementsByTagName</c>).</summary>
    public IReadOnlyList<DomElement> GetElementsByTagName(string qualifiedName)
    {
        var list = new List<DomElement>();
        bool all = qualifiedName == "*";
        string lower = qualifiedName.ToLowerInvariant();
        foreach (var e in DescendantElements())
        {
            if (all) { list.Add(e); continue; }
            string name = e.QualifiedName;
            if (e.NamespaceURI == DomNamespaces.Xhtml && e.NodeDocument.IsHtml ? name == lower : name == qualifiedName) list.Add(e);
        }
        return list;
    }

    /// <summary>All descendant elements that have all the given classes, in document order (a static snapshot).</summary>
    public IReadOnlyList<DomElement> GetElementsByClassName(string classNames)
    {
        var wanted = DomTokenList.ParseOrderedSet(classNames);
        var list = new List<DomElement>();
        if (wanted.Count == 0) return list;
        foreach (var e in DescendantElements())
        {
            var have = DomTokenList.ParseOrderedSet(e.GetAttribute("class") ?? "");
            if (wanted.All(have.Contains)) list.Add(e);
        }
        return list;
    }
}
