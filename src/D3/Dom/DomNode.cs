// Part of the C# element tree (src/D3/Dom) — mirrors DOM §4.4 Node (+ the ChildNode mixin §4.2.8).
using System.Text;

namespace D3Net;

/// <summary>What changed in a <see cref="DomDocument.Mutated"/> notification.</summary>
public enum DomMutationKind
{
    /// <summary>A child was inserted into or removed from <see cref="DomMutation.Target"/>.</summary>
    ChildList,
    /// <summary>An attribute of <see cref="DomMutation.Target"/> changed (<see cref="DomMutation.Name"/> is its qualified name).</summary>
    Attributes,
    /// <summary>The data of a text/comment node changed.</summary>
    CharacterData,
}

/// <summary>One change to the tree, reported by <see cref="DomDocument.Mutated"/> (a lightweight MutationObserver).</summary>
/// <param name="Kind">The kind of change.</param>
/// <param name="Target">The node whose children, attributes or data changed.</param>
/// <param name="Name">The attribute's qualified name for <see cref="DomMutationKind.Attributes"/>, else null.</param>
public readonly record struct DomMutation(DomMutationKind Kind, DomNode Target, string? Name);

/// <summary>
/// A node of the element tree (DOM <c>Node</c>): document, document type, document fragment, element, text or
/// comment. Children are kept in a doubly linked list, so sibling navigation and insertion are O(1);
/// <see cref="ChildNodes"/> and <see cref="DomParentNode.Children"/> are live views like their DOM counterparts.
/// <para>Not implemented: shadow DOM, attribute nodes as tree nodes,
/// ranges/iterators/tree walkers, MutationObserver (see <see cref="DomDocument.Mutated"/> for a simpler hook).</para>
/// </summary>
public abstract class DomNode : DomEventTarget
{
    /// <summary><see cref="NodeType"/> of an element.</summary>
    public const int ELEMENT_NODE = 1;
    /// <summary><see cref="NodeType"/> of an attribute.</summary>
    public const int ATTRIBUTE_NODE = 2;
    /// <summary><see cref="NodeType"/> of a text node.</summary>
    public const int TEXT_NODE = 3;
    /// <summary><see cref="NodeType"/> of a CDATA section (<see cref="DomCDATASection"/>).</summary>
    public const int CDATA_SECTION_NODE = 4;
    /// <summary><see cref="NodeType"/> of a processing instruction (<see cref="DomProcessingInstruction"/>).</summary>
    public const int PROCESSING_INSTRUCTION_NODE = 7;
    /// <summary><see cref="NodeType"/> of a comment.</summary>
    public const int COMMENT_NODE = 8;
    /// <summary><see cref="NodeType"/> of a document.</summary>
    public const int DOCUMENT_NODE = 9;
    /// <summary><see cref="NodeType"/> of a document type.</summary>
    public const int DOCUMENT_TYPE_NODE = 10;
    /// <summary><see cref="NodeType"/> of a document fragment.</summary>
    public const int DOCUMENT_FRAGMENT_NODE = 11;

    /// <summary><see cref="CompareDocumentPosition"/> bit: the nodes are in different trees.</summary>
    public const int DOCUMENT_POSITION_DISCONNECTED = 1;
    /// <summary><see cref="CompareDocumentPosition"/> bit: the other node precedes this one.</summary>
    public const int DOCUMENT_POSITION_PRECEDING = 2;
    /// <summary><see cref="CompareDocumentPosition"/> bit: the other node follows this one.</summary>
    public const int DOCUMENT_POSITION_FOLLOWING = 4;
    /// <summary><see cref="CompareDocumentPosition"/> bit: the other node is an ancestor of this one.</summary>
    public const int DOCUMENT_POSITION_CONTAINS = 8;
    /// <summary><see cref="CompareDocumentPosition"/> bit: the other node is a descendant of this one.</summary>
    public const int DOCUMENT_POSITION_CONTAINED_BY = 16;
    /// <summary><see cref="CompareDocumentPosition"/> bit: the order of disconnected nodes is implementation specific.</summary>
    public const int DOCUMENT_POSITION_IMPLEMENTATION_SPECIFIC = 32;

    internal DomDocument _nodeDocument;
    internal DomNode? _parent, _firstChild, _lastChild, _prev, _next;
    internal int _childCount;
    internal int _childVersion;
    private DomNode[]? _childCache;
    private int _childCacheVersion = -1;
    private DomNodeList? _childNodes;

    /// <summary>Creates a node owned by <paramref name="nodeDocument"/>. Documents pass null and own themselves.</summary>
    protected DomNode(DomDocument? nodeDocument) => _nodeDocument = nodeDocument ?? (DomDocument)this;

    /// <summary>The kind of node (<see cref="ELEMENT_NODE"/>, <see cref="TEXT_NODE"/>, …).</summary>
    public abstract int NodeType { get; }

    /// <summary>The node name: an element's <see cref="DomElement.TagName"/>, <c>"#text"</c>, <c>"#comment"</c>, <c>"#document"</c>…</summary>
    public abstract string NodeName { get; }

    /// <summary>The document this node belongs to; <c>null</c> for a document itself (as in the DOM).</summary>
    public DomDocument? OwnerDocument => this is DomDocument ? null : _nodeDocument;

    /// <summary>The document this node belongs to; the document itself for a document (DOM "node document").</summary>
    public DomDocument NodeDocument => _nodeDocument;

    /// <summary>The parent node, or null.</summary>
    public DomNode? ParentNode => _parent;

    /// <summary>The parent if it is an element, else null.</summary>
    public DomElement? ParentElement => _parent as DomElement;

    /// <summary>The first child, or null.</summary>
    public DomNode? FirstChild => _firstChild;

    /// <summary>The last child, or null.</summary>
    public DomNode? LastChild => _lastChild;

    /// <summary>The previous sibling, or null.</summary>
    public DomNode? PreviousSibling => _prev;

    /// <summary>The next sibling, or null.</summary>
    public DomNode? NextSibling => _next;

    /// <summary>The previous sibling that is an element, or null.</summary>
    public DomElement? PreviousElementSibling
    {
        get
        {
            for (var n = _prev; n != null; n = n._prev) if (n is DomElement e) return e;
            return null;
        }
    }

    /// <summary>The next sibling that is an element, or null.</summary>
    public DomElement? NextElementSibling
    {
        get
        {
            for (var n = _next; n != null; n = n._next) if (n is DomElement e) return e;
            return null;
        }
    }

    /// <summary>A live list of the children (DOM <c>childNodes</c>).</summary>
    public DomNodeList ChildNodes => _childNodes ??= new DomNodeList(this);

    /// <summary>Whether the node has children.</summary>
    public bool HasChildNodes() => _firstChild != null;

    /// <summary>The value of a text/comment node; null for other nodes (DOM <c>nodeValue</c>).</summary>
    public virtual string? NodeValue
    {
        get => null;
        set { }
    }

    /// <summary>
    /// The text content (DOM <c>textContent</c>): the concatenated text of all descendant text nodes for elements and
    /// fragments, the data for text/comment nodes, null for documents and doctypes. Setting it on an element replaces
    /// all children with a single text node (none for an empty string).
    /// </summary>
    public virtual string? TextContent
    {
        get
        {
            var sb = new StringBuilder();
            AppendDescendantText(this, sb);
            return sb.ToString();
        }
        set
        {
            string s = value ?? "";
            ReplaceAllChildren(s.Length == 0 ? null : _nodeDocument.CreateTextNode(s));
        }
    }

    private static void AppendDescendantText(DomNode node, StringBuilder sb)
    {
        for (var c = node._firstChild; c != null; c = c._next)
        {
            if (c is DomText t) sb.Append(t.Data);
            else if (c._firstChild != null) AppendDescendantText(c, sb);
        }
    }

    /// <summary>Whether the node is in a document (its root is a document).</summary>
    public bool IsConnected => GetRootNode() is DomDocument;

    /// <summary>The root of the tree this node is in (the node itself when it has no parent).</summary>
    public DomNode GetRootNode()
    {
        var n = this;
        while (n._parent != null) n = n._parent;
        return n;
    }

    /// <summary>Whether <paramref name="other"/> is this node or one of its descendants (DOM <c>contains</c>).</summary>
    public bool Contains(DomNode? other)
    {
        for (var n = other; n != null; n = n._parent)
            if (ReferenceEquals(n, this)) return true;
        return false;
    }

    /// <summary>Whether <paramref name="other"/> is this very node.</summary>
    public bool IsSameNode(DomNode? other) => ReferenceEquals(this, other);

    // ---------------------------------------------------------------------------------------------------------------
    // Children (live list support)
    // ---------------------------------------------------------------------------------------------------------------

    internal DomNode[] ChildArray()
    {
        if (_childCacheVersion != _childVersion || _childCache is null)
        {
            var arr = _childCount == 0 ? Array.Empty<DomNode>() : new DomNode[_childCount];
            int i = 0;
            for (var c = _firstChild; c != null; c = c._next) arr[i++] = c;
            _childCache = arr;
            _childCacheVersion = _childVersion;
        }
        return _childCache;
    }

    internal int IndexInParent()
    {
        int i = 0;
        for (var n = _prev; n != null; n = n._prev) i++;
        return i;
    }

    // ---------------------------------------------------------------------------------------------------------------
    // Mutation
    // ---------------------------------------------------------------------------------------------------------------

    /// <summary>Appends <paramref name="node"/> as the last child (moving it if it is already in a tree) and returns it.
    /// A document fragment inserts its children instead.</summary>
    public T AppendChild<T>(T node) where T : DomNode
    {
        PreInsert(node, null);
        return node;
    }

    /// <summary>Inserts <paramref name="node"/> before <paramref name="child"/> (at the end when null) and returns it.</summary>
    public T InsertBefore<T>(T node, DomNode? child) where T : DomNode
    {
        PreInsert(node, child);
        return node;
    }

    /// <summary>Removes <paramref name="child"/> from this node and returns it; throws NotFoundError if it is not a child.</summary>
    public T RemoveChild<T>(T child) where T : DomNode
    {
        ArgumentNullException.ThrowIfNull(child);
        if (!ReferenceEquals(child._parent, this))
            throw DomException.NotFound("Failed to execute 'removeChild' on 'Node': The node to be removed is not a child of this node.");
        RemoveInternal(child);
        return child;
    }

    /// <summary>Replaces <paramref name="child"/> with <paramref name="node"/> and returns the removed child.</summary>
    public T ReplaceChild<T>(DomNode node, T child) where T : DomNode
    {
        ArgumentNullException.ThrowIfNull(node);
        ArgumentNullException.ThrowIfNull(child);
        if (!ReferenceEquals(child._parent, this))
            throw DomException.NotFound("Failed to execute 'replaceChild' on 'Node': The node to be replaced is not a child of this node.");
        if (ReferenceEquals(node, child)) return child;
        EnsurePreInsertionValidity(node, child, replacing: child);
        var reference = child._next;
        if (ReferenceEquals(reference, node)) reference = node._next;
        RemoveInternal(child);
        InsertInternal(node, reference);
        return child;
    }

    /// <summary>Removes this node from its parent, if any (DOM <c>remove()</c>).</summary>
    public void Remove() => _parent?.RemoveInternal(this);

    /// <summary>Inserts nodes (or strings, as text nodes) before this node (DOM <c>before()</c>).</summary>
    public void Before(params object[] nodes)
    {
        var parent = _parent;
        if (parent is null) return;
        var viablePrev = _prev;
        while (viablePrev != null && Array.IndexOf(nodes, viablePrev) >= 0) viablePrev = viablePrev._prev;
        var node = ConvertNodesIntoNode(nodes);
        parent.PreInsert(node, viablePrev is null ? parent._firstChild : viablePrev._next);
    }

    /// <summary>Inserts nodes (or strings, as text nodes) after this node (DOM <c>after()</c>).</summary>
    public void After(params object[] nodes)
    {
        var parent = _parent;
        if (parent is null) return;
        var viableNext = _next;
        while (viableNext != null && Array.IndexOf(nodes, viableNext) >= 0) viableNext = viableNext._next;
        var node = ConvertNodesIntoNode(nodes);
        parent.PreInsert(node, viableNext);
    }

    /// <summary>Replaces this node with nodes (or strings, as text nodes) (DOM <c>replaceWith()</c>).</summary>
    public void ReplaceWith(params object[] nodes)
    {
        var parent = _parent;
        if (parent is null) return;
        var viableNext = _next;
        while (viableNext != null && Array.IndexOf(nodes, viableNext) >= 0) viableNext = viableNext._next;
        var node = ConvertNodesIntoNode(nodes);
        if (ReferenceEquals(_parent, parent)) parent.ReplaceChild(node, this);
        else parent.PreInsert(node, viableNext);
    }

    internal DomNode ConvertNodesIntoNode(object[] nodes)
    {
        DomNode Convert(object o) => o switch
        {
            DomNode n => n,
            null => _nodeDocument.CreateTextNode("null"),
            _ => _nodeDocument.CreateTextNode(Js.ToJsString(o)),
        };
        if (nodes.Length == 1) return Convert(nodes[0]);
        var fragment = _nodeDocument.CreateDocumentFragment();
        foreach (var o in nodes) fragment.AppendChild(Convert(o));
        return fragment;
    }

    internal void PreInsert(DomNode node, DomNode? child)
    {
        ArgumentNullException.ThrowIfNull(node);
        EnsurePreInsertionValidity(node, child, replacing: null);
        var reference = child;
        if (ReferenceEquals(reference, node)) reference = node._next;
        InsertInternal(node, reference);
    }

    private protected void EnsurePreInsertionValidity(DomNode node, DomNode? child, DomNode? replacing)
    {
        if (this is not (DomDocument or DomDocumentFragment or DomElement))
            throw DomException.Hierarchy($"Failed to execute 'insertBefore' on 'Node': This node type does not support this method.");
        for (DomNode? n = this; n != null; n = n._parent)
            if (ReferenceEquals(n, node))
                throw DomException.Hierarchy("Failed to execute 'insertBefore' on 'Node': The new child element contains the parent.");
        if (child != null && !ReferenceEquals(child._parent, this))
            throw DomException.NotFound("Failed to execute 'insertBefore' on 'Node': The node before which the new node is to be inserted is not a child of this node.");
        if (node is DomDocument)
            throw DomException.Hierarchy("Failed to execute 'insertBefore' on 'Node': Nodes of type '#document' may not be inserted inside nodes of type '" + NodeName + "'.");
        if (node is DomText && this is DomDocument)
            throw DomException.Hierarchy("Failed to execute 'insertBefore' on 'Node': Nodes of type '" + node.NodeName + "' may not be inserted inside nodes of type '#document'.");
        if (node is DomDocumentType && this is not DomDocument)
            throw DomException.Hierarchy("Failed to execute 'insertBefore' on 'Node': Nodes of type '#doctype' may not be inserted inside nodes of type '" + NodeName + "'.");
        if (this is DomDocument)
        {
            int elements = node is DomElement ? 1 : node is DomDocumentFragment f ? f.Children.Count : 0;
            if (elements > 1)
                throw DomException.Hierarchy("Failed to execute 'insertBefore' on 'Node': Only one element on document allowed.");
            if (elements == 1)
                for (var c = _firstChild; c != null; c = c._next)
                    if (c is DomElement && !ReferenceEquals(c, replacing) && !ReferenceEquals(c, node))
                        throw DomException.Hierarchy("Failed to execute 'insertBefore' on 'Node': Only one element on document allowed.");
        }
    }

    /// <summary>Inserts without validity checks (used by the parser and the mutation methods).</summary>
    internal void InsertInternal(DomNode node, DomNode? reference)
    {
        if (node is DomDocumentFragment fragment)
        {
            var kids = fragment.ChildArray();
            foreach (var k in kids) fragment.RemoveInternal(k);
            foreach (var k in kids) InsertInternal(k, reference);
            return;
        }
        node._parent?.RemoveInternal(node);
        if (!ReferenceEquals(node._nodeDocument, _nodeDocument)) node.Adopt(_nodeDocument);
        node._parent = this;
        if (reference is null)
        {
            node._prev = _lastChild;
            node._next = null;
            if (_lastChild != null) _lastChild._next = node; else _firstChild = node;
            _lastChild = node;
        }
        else
        {
            node._next = reference;
            node._prev = reference._prev;
            if (reference._prev != null) reference._prev._next = node; else _firstChild = node;
            reference._prev = node;
        }
        _childCount++;
        _childVersion++;
        ChildrenChanged();
        _nodeDocument.NotifyMutation(new DomMutation(DomMutationKind.ChildList, this, null));
    }

    internal void RemoveInternal(DomNode child)
    {
        if (child._prev != null) child._prev._next = child._next; else _firstChild = child._next;
        if (child._next != null) child._next._prev = child._prev; else _lastChild = child._prev;
        child._parent = child._prev = child._next = null;
        _childCount--;
        _childVersion++;
        ChildrenChanged();
        _nodeDocument.NotifyMutation(new DomMutation(DomMutationKind.ChildList, this, null));
    }

    /// <summary>Removes all children and inserts <paramref name="node"/> (if any) — DOM "replace all".</summary>
    internal void ReplaceAllChildren(DomNode? node)
    {
        while (_lastChild != null) RemoveInternal(_lastChild);
        if (node != null) InsertInternal(node, null);
    }

    /// <summary>Called after this node's child list changed (hook for subclasses).</summary>
    private protected virtual void ChildrenChanged() { }

    private void Adopt(DomDocument document)
    {
        _nodeDocument = document;
        if (this is DomElement e) e.AdoptAttributes(document);
        for (var c = _firstChild; c != null; c = c._next) c.Adopt(document);
    }

    // ---------------------------------------------------------------------------------------------------------------
    // Cloning, comparison
    // ---------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Copies this node (DOM <c>cloneNode</c>): attributes are copied, children only when <paramref name="deep"/>.
    /// Event listeners and expando properties (including <c>__data__</c>) are not copied, as in the DOM.
    /// </summary>
    public DomNode CloneNode(bool deep = false) => CloneInto(_nodeDocument, deep);

    internal DomNode CloneInto(DomDocument document, bool deep)
    {
        var copy = CloneSelf(document);
        if (deep)
            for (var c = _firstChild; c != null; c = c._next)
                copy.InsertInternal(c.CloneInto(copy is DomDocument d ? d : document, true), null);
        return copy;
    }

    /// <summary>Creates a shallow copy of this node in <paramref name="document"/> (without children).</summary>
    private protected abstract DomNode CloneSelf(DomDocument document);

    /// <summary>
    /// Where <paramref name="other"/> is relative to this node (DOM <c>compareDocumentPosition</c>): a bit mask of
    /// the <c>DOCUMENT_POSITION_*</c> constants.
    /// </summary>
    public int CompareDocumentPosition(DomNode other)
    {
        ArgumentNullException.ThrowIfNull(other);
        if (ReferenceEquals(this, other)) return 0;
        var chain1 = AncestorChain(this);
        var chain2 = AncestorChain(other);
        if (!ReferenceEquals(chain1[^1], chain2[^1]))
        {
            // Consistent but arbitrary order for disconnected nodes.
            int order = System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(chain1[^1])
                .CompareTo(System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(chain2[^1]));
            return DOCUMENT_POSITION_DISCONNECTED | DOCUMENT_POSITION_IMPLEMENTATION_SPECIFIC
                | (order < 0 ? DOCUMENT_POSITION_FOLLOWING : DOCUMENT_POSITION_PRECEDING);
        }
        if (other.Contains(this)) return DOCUMENT_POSITION_CONTAINS | DOCUMENT_POSITION_PRECEDING;
        if (Contains(other)) return DOCUMENT_POSITION_CONTAINED_BY | DOCUMENT_POSITION_FOLLOWING;
        // Walk down from the common root until the chains diverge; compare the diverging siblings.
        int i1 = chain1.Count - 1, i2 = chain2.Count - 1;
        while (ReferenceEquals(chain1[i1 - 1], chain2[i2 - 1])) { i1--; i2--; }
        var a = chain1[i1 - 1];
        var b = chain2[i2 - 1];
        for (var n = a._next; n != null; n = n._next)
            if (ReferenceEquals(n, b)) return DOCUMENT_POSITION_FOLLOWING;
        return DOCUMENT_POSITION_PRECEDING;
    }

    private static List<DomNode> AncestorChain(DomNode node)
    {
        var list = new List<DomNode>();
        for (DomNode? n = node; n != null; n = n._parent) list.Add(n);
        return list;
    }

    /// <summary>
    /// Whether <paramref name="other"/> has the same type, name, attributes, data and (recursively) children
    /// (DOM <c>isEqualNode</c>).
    /// </summary>
    public bool IsEqualNode(DomNode? other)
    {
        if (other is null || other.NodeType != NodeType) return false;
        switch (this)
        {
            case DomDocumentType dt:
                var odt = (DomDocumentType)other;
                if (dt.Name != odt.Name || dt.PublicId != odt.PublicId || dt.SystemId != odt.SystemId) return false;
                break;
            case DomElement e:
                var oe = (DomElement)other;
                if (e.NamespaceURI != oe.NamespaceURI || e.Prefix != oe.Prefix || e.LocalName != oe.LocalName) return false;
                if (e.Attributes.Count != oe.Attributes.Count) return false;
                foreach (var a in e.Attributes)
                    if (oe.GetAttributeNS(a.NamespaceURI, a.LocalName) != a.Value) return false;
                break;
            case DomProcessingInstruction pi:
                var opi = (DomProcessingInstruction)other;
                if (pi.Target != opi.Target || pi.Data != opi.Data) return false;
                break;
            case DomCharacterData cd:
                if (cd.Data != ((DomCharacterData)other).Data) return false;
                break;
        }
        if (_childCount != other._childCount) return false;
        for (DomNode? a = _firstChild, b = other._firstChild; a != null; a = a._next, b = b!._next)
            if (!a.IsEqualNode(b)) return false;
        return true;
    }

    /// <summary>
    /// Merges adjacent text nodes and removes empty ones in this subtree (DOM <c>normalize()</c>); CDATA sections are
    /// not exclusive text nodes, so they are neither merged nor removed.
    /// </summary>
    public void Normalize()
    {
        var c = _firstChild;
        while (c != null)
        {
            var next = c._next;
            if (c is DomText t && c is not DomCDATASection)
            {
                if (t.Data.Length == 0) { RemoveInternal(t); c = next; continue; }
                var sb = new StringBuilder(t.Data);
                while (next is DomText nt && next is not DomCDATASection)
                {
                    sb.Append(nt.Data);
                    var after = nt._next;
                    RemoveInternal(nt);
                    next = after;
                }
                if (sb.Length != t.Data.Length) t.Data = sb.ToString();
            }
            else c.Normalize();
            c = next;
        }
    }

    // ---------------------------------------------------------------------------------------------------------------
    // Traversal helpers
    // ---------------------------------------------------------------------------------------------------------------

    /// <summary>All descendant elements in tree (document) order, not including this node.</summary>
    public IEnumerable<DomElement> DescendantElements()
    {
        DomNode? n = _firstChild;
        while (n != null)
        {
            if (n is DomElement e) yield return e;
            if (n._firstChild != null) { n = n._firstChild; continue; }
            while (n != null && n._next == null)
            {
                n = n._parent;
                if (ReferenceEquals(n, this)) yield break;
            }
            n = n?._next;
        }
    }

    // ---------------------------------------------------------------------------------------------------------------
    // Events & properties
    // ---------------------------------------------------------------------------------------------------------------

    /// <inheritdoc/>
    protected internal override DomEventTarget? GetTheParent(DomEvent evt) => _parent;

    /// <inheritdoc/>
    public override object? GetProperty(string name) => name switch
    {
        "textContent" => TextContent,
        "nodeType" => (double)NodeType,
        "nodeName" => NodeName,
        "nodeValue" => NodeValue,
        "parentNode" => ParentNode,
        "parentElement" => ParentElement,
        "ownerDocument" => OwnerDocument,
        "firstChild" => FirstChild,
        "lastChild" => LastChild,
        "previousSibling" => PreviousSibling,
        "nextSibling" => NextSibling,
        "childNodes" => ChildNodes,
        "isConnected" => IsConnected,
        _ => base.GetProperty(name),
    };

    /// <inheritdoc/>
    public override void SetProperty(string name, object? value)
    {
        switch (name)
        {
            case "textContent": TextContent = value is null ? null : Js.ToJsString(value); return;
            case "nodeValue": NodeValue = value is null ? null : Js.ToJsString(value); return;
            case "nodeType" or "nodeName" or "parentNode" or "parentElement" or "ownerDocument" or "firstChild"
                or "lastChild" or "previousSibling" or "nextSibling" or "childNodes" or "isConnected":
                throw new InvalidOperationException($"Cannot set property {name} of {NodeName} which has only a getter");
        }
        base.SetProperty(name, value);
    }

    /// <inheritdoc/>
    public override bool DeleteProperty(string name) => IsNodeProperty(name) || base.DeleteProperty(name);

    /// <inheritdoc/>
    public override bool HasProperty(string name) => IsNodeProperty(name) || base.HasProperty(name);

    private static bool IsNodeProperty(string name) => name is "textContent" or "nodeType" or "nodeName" or "nodeValue"
        or "parentNode" or "parentElement" or "ownerDocument" or "firstChild" or "lastChild" or "previousSibling"
        or "nextSibling" or "childNodes" or "isConnected";

    /// <summary>A short description for debugging, e.g. <c>&lt;h1 id="one"&gt;</c>.</summary>
    public override string ToString() => NodeName;
}
