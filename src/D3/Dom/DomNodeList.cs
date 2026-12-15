// Part of the C# element tree (src/D3/Dom) — mirrors DOM §4.2.10 NodeList and §4.2.10.2 HTMLCollection (live forms).
using System.Collections;

namespace D3Net;

/// <summary>
/// A live list of a node's children (DOM <c>NodeList</c> as returned by <c>childNodes</c>): it always reflects the
/// current children. Index with <c>[i]</c> (throws when out of range) or <see cref="Item"/> (null when out of range).
/// </summary>
public sealed class DomNodeList : IReadOnlyList<DomNode>
{
    private readonly DomNode _parent;

    internal DomNodeList(DomNode parent) => _parent = parent;

    /// <summary>The number of children (JS <c>length</c>).</summary>
    public int Length => _parent._childCount;

    /// <inheritdoc/>
    public int Count => _parent._childCount;

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.IndexerName("ItemAt")]

    public DomNode this[int index] => _parent.ChildArray()[index];

    /// <summary>The child at <paramref name="index"/>, or null (DOM <c>item()</c>).</summary>
    public DomNode? Item(int index)
    {
        var a = _parent.ChildArray();
        return index >= 0 && index < a.Length ? a[index] : null;
    }

    /// <inheritdoc/>
    public IEnumerator<DomNode> GetEnumerator() => ((IEnumerable<DomNode>)_parent.ChildArray()).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

/// <summary>
/// A live list of a node's element children (DOM <c>HTMLCollection</c> as returned by <c>children</c>).
/// </summary>
public sealed class DomHtmlCollection : IReadOnlyList<DomElement>
{
    private readonly DomNode _parent;
    private DomElement[]? _cache;
    private int _version = -1;

    internal DomHtmlCollection(DomNode parent) => _parent = parent;

    private DomElement[] Items()
    {
        if (_cache is null || _version != _parent._childVersion)
        {
            var list = new List<DomElement>();
            for (var c = _parent._firstChild; c != null; c = c._next) if (c is DomElement e) list.Add(e);
            _cache = list.ToArray();
            _version = _parent._childVersion;
        }
        return _cache;
    }

    /// <summary>The number of element children (JS <c>length</c>).</summary>
    public int Length => Items().Length;

    /// <inheritdoc/>
    public int Count => Items().Length;

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.IndexerName("ItemAt")]

    public DomElement this[int index] => Items()[index];

    /// <summary>The element at <paramref name="index"/>, or null (DOM <c>item()</c>).</summary>
    public DomElement? Item(int index)
    {
        var a = Items();
        return index >= 0 && index < a.Length ? a[index] : null;
    }

    /// <summary>The first element whose id (or, for HTML elements, name attribute) is <paramref name="key"/> (DOM <c>namedItem()</c>).</summary>
    public DomElement? NamedItem(string key)
    {
        if (key.Length == 0) return null;
        foreach (var e in Items())
            if (e.GetAttribute("id") == key || (e.NamespaceURI == DomNamespaces.Xhtml && e.GetAttribute("name") == key)) return e;
        return null;
    }

    /// <inheritdoc/>
    public IEnumerator<DomElement> GetEnumerator() => ((IEnumerable<DomElement>)Items()).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
