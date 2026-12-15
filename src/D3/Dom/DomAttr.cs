// Part of the C# element tree (src/D3/Dom) — mirrors DOM §4.9.2 Attr and the attribute accessors D3 calls.
namespace D3Net;

/// <summary>
/// One attribute of an element (DOM <c>Attr</c>): a namespace, an optional prefix, a local name and a string value.
/// Attributes are not tree nodes here; read them through <see cref="DomElement.Attributes"/>.
/// </summary>
public sealed class DomAttr
{
    private string _value;

    internal DomAttr(string? namespaceURI, string? prefix, string localName, string value, DomElement? owner)
    {
        NamespaceURI = namespaceURI;
        Prefix = prefix;
        LocalName = localName;
        _value = value;
        OwnerElement = owner;
    }

    /// <summary>The namespace URI, or null.</summary>
    public string? NamespaceURI { get; }

    /// <summary>The namespace prefix (e.g. <c>"xlink"</c>), or null.</summary>
    public string? Prefix { get; }

    /// <summary>The local name (e.g. <c>"href"</c>).</summary>
    public string LocalName { get; }

    /// <summary>The qualified name: <c>prefix:localName</c> or just the local name.</summary>
    public string Name => Prefix is null ? LocalName : Prefix + ":" + LocalName;

    /// <summary>The element this attribute belongs to (null once removed).</summary>
    public DomElement? OwnerElement { get; internal set; }

    /// <summary>The value. Setting it updates the owner element like <c>setAttribute</c>.</summary>
    public string Value
    {
        get => _value;
        set
        {
            if (OwnerElement is { } e) e.ChangeAttribute(this, value ?? "");
            else _value = value ?? "";
        }
    }

    internal void SetValueRaw(string value) => _value = value;

    /// <inheritdoc/>
    public override string ToString() => Name + "=\"" + _value + "\"";
}

/// <summary>
/// The attribute accessors that d3-selection calls on the nodes it selects (<c>getAttribute</c>,
/// <c>setAttributeNS</c>, …). <see cref="DomElement"/> implements it; any other <see cref="DomEventTarget"/> can
/// implement it too (d3-selection's tests use such "mock" nodes, e.g. to exercise the <c>classList</c> fallback).
/// </summary>
public interface IDomAttributes
{
    /// <summary>The value of the attribute with the given qualified name, or null.</summary>
    string? GetAttribute(string qualifiedName);
    /// <summary>The value of the attribute with the given namespace and local name, or null.</summary>
    string? GetAttributeNS(string? namespaceURI, string localName);
    /// <summary>Sets (or adds) the attribute with the given qualified name.</summary>
    void SetAttribute(string qualifiedName, string value);
    /// <summary>Sets (or adds) the attribute with the given namespace and qualified name.</summary>
    void SetAttributeNS(string? namespaceURI, string qualifiedName, string value);
    /// <summary>Removes the attribute with the given qualified name, if present.</summary>
    void RemoveAttribute(string qualifiedName);
    /// <summary>Removes the attribute with the given namespace and local name, if present.</summary>
    void RemoveAttributeNS(string? namespaceURI, string localName);
    /// <summary>Whether the attribute with the given qualified name is present.</summary>
    bool HasAttribute(string qualifiedName);
}
