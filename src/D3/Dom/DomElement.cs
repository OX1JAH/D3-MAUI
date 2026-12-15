// Part of the C# element tree (src/D3/Dom) — mirrors DOM §4.9 Element (+ the HTML/CSSOM members D3 touches:
// innerHTML/outerHTML, style, classList, id/className reflection, getBoundingClientRect/client*).
namespace D3Net;

/// <summary>
/// An element (DOM <c>Element</c>): a namespace, a local name, attributes and children. Elements in the
/// <see cref="DomNamespaces.Svg"/> namespace are <see cref="DomSvgElement"/>s (and <c>&lt;svg&gt;</c> is a
/// <see cref="DomSvgSvgElement"/>); every other element is a plain <see cref="DomElement"/>.
/// <para>
/// Attribute methods, <see cref="Style"/> and <see cref="CreateStyleDeclaration"/> are virtual so tests and
/// extensions can intercept them. Geometry (<see cref="GetBoundingClientRect"/>, <see cref="ClientWidth"/>…) comes
/// from the document's <see cref="DomDocument.Layout"/> provider, because there is no layout engine here.
/// </para>
/// </summary>
public class DomElement : DomParentNode, IDomAttributes
{
    private readonly List<DomAttr> _attrs = new();
    private DomTokenList? _classList;
    private DomStyleDeclaration? _style;

    /// <summary>
    /// Creates an element owned by <paramref name="ownerDocument"/>. Normally use
    /// <see cref="DomDocument.CreateElement"/> or <see cref="DomDocument.CreateElementNS"/>; this constructor exists
    /// for subclasses (custom element types, test doubles).
    /// </summary>
    public DomElement(DomDocument ownerDocument, string? namespaceURI, string? prefix, string localName) : base(ownerDocument)
    {
        NamespaceURI = string.IsNullOrEmpty(namespaceURI) ? null : namespaceURI;
        Prefix = string.IsNullOrEmpty(prefix) ? null : prefix;
        LocalName = localName;
    }

    /// <inheritdoc/>
    public override int NodeType => ELEMENT_NODE;

    /// <summary>The namespace URI, e.g. <see cref="DomNamespaces.Svg"/>, or null.</summary>
    public string? NamespaceURI { get; }

    /// <summary>The namespace prefix, or null.</summary>
    public string? Prefix { get; }

    /// <summary>The local name, e.g. <c>"rect"</c>.</summary>
    public string LocalName { get; }

    /// <summary>The qualified name: <c>prefix:localName</c> or just the local name.</summary>
    public string QualifiedName => Prefix is null ? LocalName : Prefix + ":" + LocalName;

    /// <summary>Whether this is an HTML-namespace element in an HTML document (affects name case rules).</summary>
    internal bool IsHtmlInHtmlDocument => NamespaceURI == DomNamespaces.Xhtml && _nodeDocument.IsHtml;

    /// <summary>The tag name: the upper-cased qualified name for HTML elements in an HTML document (<c>"H1"</c>),
    /// the qualified name otherwise (<c>"svg"</c>, <c>"foreignObject"</c>).</summary>
    public string TagName => IsHtmlInHtmlDocument ? QualifiedName.ToUpperInvariant() : QualifiedName;

    /// <inheritdoc/>
    public override string NodeName => TagName;

    // ---------------------------------------------------------------------------------------------------------------
    // Attributes
    // ---------------------------------------------------------------------------------------------------------------

    /// <summary>The attributes in order (DOM <c>attributes</c>, read-only view).</summary>
    public IReadOnlyList<DomAttr> Attributes => _attrs;

    /// <summary>Whether the element has any attribute.</summary>
    public bool HasAttributes() => _attrs.Count > 0;

    /// <summary>The qualified names of the attributes, in order.</summary>
    public IReadOnlyList<string> GetAttributeNames() => _attrs.Select(a => a.Name).ToArray();

    private string NormalizeAttrName(string qualifiedName) =>
        IsHtmlInHtmlDocument ? qualifiedName.ToLowerInvariant() : qualifiedName;

    private DomAttr? FindByName(string qualifiedName)
    {
        string name = NormalizeAttrName(qualifiedName);
        foreach (var a in _attrs) if (a.Name == name) return a;
        return null;
    }

    private DomAttr? FindByNS(string? namespaceURI, string localName)
    {
        string? ns = string.IsNullOrEmpty(namespaceURI) ? null : namespaceURI;
        foreach (var a in _attrs) if (a.NamespaceURI == ns && a.LocalName == localName) return a;
        return null;
    }

    /// <summary>The attribute object with the given qualified name, or null.</summary>
    public DomAttr? GetAttributeNode(string qualifiedName) => FindByName(qualifiedName);

    /// <summary>The value of the attribute with the given qualified name, or null (DOM <c>getAttribute</c>).</summary>
    public virtual string? GetAttribute(string qualifiedName) => FindByName(qualifiedName)?.Value;

    /// <summary>The value of the attribute with the given namespace and local name, or null.</summary>
    public virtual string? GetAttributeNS(string? namespaceURI, string localName) => FindByNS(namespaceURI, localName)?.Value;

    /// <summary>Whether the attribute with the given qualified name is present.</summary>
    public virtual bool HasAttribute(string qualifiedName) => FindByName(qualifiedName) != null;

    /// <summary>Whether the attribute with the given namespace and local name is present.</summary>
    public virtual bool HasAttributeNS(string? namespaceURI, string localName) => FindByNS(namespaceURI, localName) != null;

    /// <summary>
    /// Sets the attribute with the given qualified name (DOM <c>setAttribute</c>); HTML elements lower-case the
    /// name. Throws InvalidCharacterError for an invalid name.
    /// </summary>
    public virtual void SetAttribute(string qualifiedName, string value)
    {
        DomNames.ValidateName(qualifiedName, "setAttribute", "Element");
        string name = NormalizeAttrName(qualifiedName);
        var attr = FindByName(name);
        if (attr is null) AppendAttribute(new DomAttr(null, null, name, value ?? "", this));
        else ChangeAttribute(attr, value ?? "");
    }

    /// <summary>
    /// Sets the attribute with the given namespace and qualified name (DOM <c>setAttributeNS</c>), e.g.
    /// <c>SetAttributeNS(DomNamespaces.Xlink, "xlink:href", "#a")</c>. Throws NamespaceError for inconsistent
    /// namespace/prefix combinations, as the DOM does.
    /// </summary>
    public virtual void SetAttributeNS(string? namespaceURI, string qualifiedName, string value)
    {
        var (ns, prefix, local) = DomNames.ValidateAndExtract(namespaceURI, qualifiedName, "setAttributeNS", "Element");
        var attr = FindByNS(ns, local);
        if (attr is null) AppendAttribute(new DomAttr(ns, prefix, local, value ?? "", this));
        else ChangeAttribute(attr, value ?? "");
    }

    /// <summary>Removes the attribute with the given qualified name, if present (DOM <c>removeAttribute</c>).</summary>
    public virtual void RemoveAttribute(string qualifiedName)
    {
        var attr = FindByName(qualifiedName);
        if (attr != null) RemoveAttr(attr);
    }

    /// <summary>Removes the attribute with the given namespace and local name, if present.</summary>
    public virtual void RemoveAttributeNS(string? namespaceURI, string localName)
    {
        var attr = FindByNS(namespaceURI, localName);
        if (attr != null) RemoveAttr(attr);
    }

    /// <summary>Adds the attribute (value "") if absent, removes it if present; <paramref name="force"/> forces
    /// one way. Returns whether the attribute is present afterwards (DOM <c>toggleAttribute</c>).</summary>
    public bool ToggleAttribute(string qualifiedName, bool? force = null)
    {
        DomNames.ValidateName(qualifiedName, "toggleAttribute", "Element");
        var attr = FindByName(qualifiedName);
        if (attr is null)
        {
            if (force == false) return false;
            AppendAttribute(new DomAttr(null, null, NormalizeAttrName(qualifiedName), "", this));
            return true;
        }
        if (force == true) return true;
        RemoveAttr(attr);
        return false;
    }

    private void AppendAttribute(DomAttr attr)
    {
        _attrs.Add(attr);
        AttributeChanged(attr.LocalName, attr.NamespaceURI, null, attr.Value);
    }

    internal void ChangeAttribute(DomAttr attr, string value)
    {
        string old = attr.Value;
        attr.SetValueRaw(value);
        AttributeChanged(attr.LocalName, attr.NamespaceURI, old, value);
    }

    private void RemoveAttr(DomAttr attr)
    {
        _attrs.Remove(attr);
        attr.OwnerElement = null;
        AttributeChanged(attr.LocalName, attr.NamespaceURI, attr.Value, null);
    }

    /// <summary>Used by the HTML parser: appends an attribute without validation (first one wins on duplicates).</summary>
    internal void ParserAppendAttribute(string? ns, string? prefix, string localName, string value)
    {
        foreach (var a in _attrs) if (a.NamespaceURI == ns && a.LocalName == localName) return;
        AppendAttribute(new DomAttr(ns, prefix, localName, value, this));
    }

    internal void AdoptAttributes(DomDocument document) { }

    private Dictionary<string, object?>? _state;

    /// <summary>Internal per-element state that is not an attribute (form control "dirty" value/checkedness).</summary>
    internal bool ReadState(string key, out object? value)
    {
        value = null;
        return _state != null && _state.TryGetValue(key, out value);
    }

    internal void WriteState(string key, object? value) => (_state ??= new Dictionary<string, object?>())[key] = value;

    /// <summary>
    /// Called after an attribute was added (<paramref name="oldValue"/> null), changed, or removed
    /// (<paramref name="newValue"/> null). Keeps <see cref="Style"/> in sync with the <c>style</c> attribute and
    /// reports the change through <see cref="DomDocument.Mutated"/>. Override to react to attributes; call base.
    /// </summary>
    protected virtual void AttributeChanged(string localName, string? namespaceURI, string? oldValue, string? newValue)
    {
        if (namespaceURI is null && localName == "style") _style?.AttributeChanged(newValue);
        _nodeDocument.NotifyMutation(new DomMutation(DomMutationKind.Attributes, this,
            namespaceURI is null ? localName : (_attrs.FirstOrDefault(a => a.LocalName == localName && a.NamespaceURI == namespaceURI)?.Name ?? localName)));
    }

    // ---------------------------------------------------------------------------------------------------------------
    // Reflected attributes, classList, style
    // ---------------------------------------------------------------------------------------------------------------

    /// <summary>The <c>id</c> attribute ("" when absent).</summary>
    public string Id
    {
        get => GetAttributeNS(null, "id") ?? "";
        set => SetAttributeNS(null, "id", value ?? "");
    }

    /// <summary>The <c>class</c> attribute ("" when absent) (DOM <c>className</c>).</summary>
    public string ClassName
    {
        get => GetAttributeNS(null, "class") ?? "";
        set => SetAttributeNS(null, "class", value ?? "");
    }

    /// <summary>The live token list of the <c>class</c> attribute (DOM <c>classList</c>).</summary>
    public DomTokenList ClassList => _classList ??= new DomTokenList(this, "class");

    /// <summary>The inline style, bound to the <c>style</c> attribute (CSSOM <c>element.style</c>).</summary>
    public virtual DomStyleDeclaration Style => _style ??= CreateStyleDeclaration();

    /// <summary>Creates the object returned by <see cref="Style"/> (override to supply a custom declaration).</summary>
    protected virtual DomStyleDeclaration CreateStyleDeclaration() => new(this);

    // ---------------------------------------------------------------------------------------------------------------
    // Markup
    // ---------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// The serialized children (DOM <c>innerHTML</c>, HTML serialization as browsers/jsdom print it; in an XML
    /// document, the XML serialization of each child, as jsdom does). Setting it parses the string as an HTML fragment
    /// in the context of this element and replaces the children.
    /// </summary>
    public string InnerHTML
    {
        get
        {
            if (_nodeDocument.IsHtml) return DomHtmlSerializer.SerializeChildren(this);
            var sb = new System.Text.StringBuilder();
            for (var c = FirstChild; c != null; c = c.NextSibling) sb.Append(DomXmlSerializer.SerializeToString(c));
            return sb.ToString();
        }
        set
        {
            var fragment = DomHtmlParser.ParseFragment(this, value ?? "");
            ReplaceAllChildren(fragment);
        }
    }

    /// <summary>
    /// The serialized element including itself (DOM <c>outerHTML</c>; XML serialization in an XML document, as in
    /// jsdom). Setting it replaces this element with the parsed nodes (throws NoModificationAllowedError when the
    /// parent is a document).
    /// </summary>
    public string OuterHTML
    {
        get => _nodeDocument.IsHtml ? DomHtmlSerializer.Serialize(this) : DomXmlSerializer.SerializeToString(this);
        set
        {
            var parent = ParentNode;
            if (parent is null) return;
            if (parent is DomDocument) throw DomException.NoModification("Failed to set the 'outerHTML' property on 'Element': This element's parent is of type '#document'.");
            var context = parent as DomElement ?? _nodeDocument.CreateElement("body");
            var fragment = DomHtmlParser.ParseFragment(context, value ?? "");
            parent.ReplaceChild(fragment, this);
        }
    }

    /// <summary>
    /// Parses <paramref name="text"/> as HTML and inserts the nodes at <paramref name="position"/>:
    /// <c>"beforebegin"</c>, <c>"afterbegin"</c>, <c>"beforeend"</c> or <c>"afterend"</c> (DOM <c>insertAdjacentHTML</c>).
    /// </summary>
    public void InsertAdjacentHTML(string position, string text)
    {
        string pos = position.ToLowerInvariant();
        DomElement context = pos is "beforebegin" or "afterend"
            ? ParentNode as DomElement ?? throw DomException.NoModification("The element has no parent.")
            : this;
        var fragment = DomHtmlParser.ParseFragment(context, text ?? "");
        switch (pos)
        {
            case "beforebegin": ParentNode!.InsertBefore(fragment, this); break;
            case "afterbegin": InsertBefore(fragment, FirstChild); break;
            case "beforeend": AppendChild(fragment); break;
            case "afterend": ParentNode!.InsertBefore(fragment, NextSibling); break;
            default: throw DomException.Syntax($"The value provided ('{position}') is not one of 'beforeBegin', 'afterBegin', 'beforeEnd', or 'afterEnd'.");
        }
    }

    // ---------------------------------------------------------------------------------------------------------------
    // Selectors
    // ---------------------------------------------------------------------------------------------------------------

    /// <summary>Whether this element matches the CSS <paramref name="selectors"/> (DOM <c>matches</c>).</summary>
    public bool Matches(string selectors) => DomSelectorEngine.Matches(this, selectors);

    /// <summary>The closest inclusive ancestor matching <paramref name="selectors"/>, or null (DOM <c>closest</c>).</summary>
    public DomElement? Closest(string selectors) => DomSelectorEngine.Closest(this, selectors);

    // ---------------------------------------------------------------------------------------------------------------
    // Geometry (delegated to the document's layout provider)
    // ---------------------------------------------------------------------------------------------------------------

    /// <summary>The border box in viewport coordinates (CSSOM View <c>getBoundingClientRect</c>), from <see cref="DomDocument.Layout"/>.</summary>
    public virtual DomRect GetBoundingClientRect() => _nodeDocument.Layout.GetBoundingClientRect(this);

    /// <summary>The width of the left border (CSSOM View <c>clientLeft</c>), from <see cref="DomDocument.Layout"/>.</summary>
    public virtual double ClientLeft => _nodeDocument.Layout.GetClientLeft(this);

    /// <summary>The width of the top border (CSSOM View <c>clientTop</c>), from <see cref="DomDocument.Layout"/>.</summary>
    public virtual double ClientTop => _nodeDocument.Layout.GetClientTop(this);

    /// <summary>The inner (padding-box) width (CSSOM View <c>clientWidth</c>), from <see cref="DomDocument.Layout"/>.</summary>
    public virtual double ClientWidth => _nodeDocument.Layout.GetClientWidth(this);

    /// <summary>The inner (padding-box) height (CSSOM View <c>clientHeight</c>), from <see cref="DomDocument.Layout"/>.</summary>
    public virtual double ClientHeight => _nodeDocument.Layout.GetClientHeight(this);

    /// <summary>Dispatches a bubbling, cancelable <c>click</c> mouse event at this element (HTML <c>click()</c>).</summary>
    public void Click() => DispatchEvent(new DomMouseEvent("click", new DomEventInit { Bubbles = true, Cancelable = true, Composed = true })
    {
        View = _nodeDocument.DefaultView,
        Detail = 1,
    });

    // ---------------------------------------------------------------------------------------------------------------
    // Cloning & JS property access
    // ---------------------------------------------------------------------------------------------------------------

    private protected override DomNode CloneSelf(DomDocument document)
    {
        var copy = document.CreateElementInternal(NamespaceURI, Prefix, LocalName);
        foreach (var a in _attrs) copy._attrs.Add(new DomAttr(a.NamespaceURI, a.Prefix, a.LocalName, a.Value, copy));
        return copy;
    }

    /// <inheritdoc/>
    public override object? GetProperty(string name)
    {
        switch (name)
        {
            case "id": return Id;
            case "className": return ClassName;
            case "classList": return ClassList;
            case "style": return Style;
            case "innerHTML": return InnerHTML;
            case "outerHTML": return OuterHTML;
            case "tagName": return TagName;
            case "localName": return LocalName;
            case "namespaceURI": return NamespaceURI;
            case "prefix": return Prefix;
            case "attributes": return Attributes;
            case "children": return Children;
            case "firstElementChild": return FirstElementChild;
            case "lastElementChild": return LastElementChild;
            case "childElementCount": return (double)ChildElementCount;
            case "nextElementSibling": return NextElementSibling;
            case "previousElementSibling": return PreviousElementSibling;
        }
        if (DomElementProperties.TryGet(this, name, out var value)) return value;
        return base.GetProperty(name);
    }

    /// <inheritdoc/>
    public override void SetProperty(string name, object? value)
    {
        switch (name)
        {
            case "id": Id = Js.ToJsString(value); return;
            case "className": ClassName = Js.ToJsString(value); return;
            case "innerHTML": InnerHTML = value is null ? "" : Js.ToJsString(value); return;
            case "outerHTML": OuterHTML = value is null ? "" : Js.ToJsString(value); return;
            case "style": Style.CssText = value is null ? "" : Js.ToJsString(value); return;
            case "classList": ClassList.Value = Js.ToJsString(value); return;
            case "tagName" or "localName" or "namespaceURI" or "prefix" or "attributes" or "children"
                or "firstElementChild" or "lastElementChild" or "childElementCount" or "nextElementSibling"
                or "previousElementSibling":
                throw new InvalidOperationException($"Cannot set property {name} of {NodeName} which has only a getter");
        }
        if (DomElementProperties.TrySet(this, name, value)) return;
        base.SetProperty(name, value);
    }

    /// <inheritdoc/>
    public override bool DeleteProperty(string name) =>
        IsElementProperty(name) || DomElementProperties.Has(this, name) ? DomElementProperties.Delete(this, name) : base.DeleteProperty(name);

    /// <inheritdoc/>
    public override bool HasProperty(string name) => IsElementProperty(name) || DomElementProperties.Has(this, name)
        || DomEventHandlers.IsSupported(name, _nodeDocument.DefaultView) || base.HasProperty(name);

    private static bool IsElementProperty(string name) => name is "id" or "className" or "classList" or "style"
        or "innerHTML" or "outerHTML" or "tagName" or "localName" or "namespaceURI" or "prefix" or "attributes"
        or "children" or "firstElementChild" or "lastElementChild" or "childElementCount" or "nextElementSibling"
        or "previousElementSibling";

    /// <summary>A short description for debugging, e.g. <c>&lt;h1 id="one"&gt;</c>.</summary>
    public override string ToString()
    {
        var sb = new System.Text.StringBuilder("<").Append(QualifiedName);
        foreach (var a in _attrs) sb.Append(' ').Append(a.Name).Append("=\"").Append(a.Value).Append('"');
        return sb.Append('>').ToString();
    }
}
