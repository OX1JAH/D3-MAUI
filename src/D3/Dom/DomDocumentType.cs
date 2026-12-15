// Part of the C# element tree (src/D3/Dom) — mirrors DOM §4.6 DocumentType and §4.7 DocumentFragment.
namespace D3Net;

/// <summary>A document type node, e.g. <c>&lt;!DOCTYPE html&gt;</c> (DOM <c>DocumentType</c>).</summary>
public sealed class DomDocumentType : DomNode
{
    /// <summary>Creates a doctype owned by <paramref name="nodeDocument"/>.</summary>
    public DomDocumentType(DomDocument nodeDocument, string name, string publicId = "", string systemId = "") : base(nodeDocument)
    {
        Name = name;
        PublicId = publicId;
        SystemId = systemId;
    }

    /// <summary>The doctype name, e.g. <c>"html"</c>.</summary>
    public string Name { get; }
    /// <summary>The public identifier.</summary>
    public string PublicId { get; }
    /// <summary>The system identifier.</summary>
    public string SystemId { get; }

    /// <inheritdoc/>
    public override int NodeType => DOCUMENT_TYPE_NODE;

    /// <inheritdoc/>
    public override string NodeName => Name;

    /// <inheritdoc/>
    public override string? TextContent { get => null; set { } }

    private protected override DomNode CloneSelf(DomDocument document) => new DomDocumentType(document, Name, PublicId, SystemId);
}

/// <summary>
/// A lightweight container of nodes that is not part of the document (DOM <c>DocumentFragment</c>). Inserting a
/// fragment inserts its children instead.
/// </summary>
public sealed class DomDocumentFragment : DomParentNode
{
    /// <summary>Creates an empty fragment owned by <paramref name="nodeDocument"/>.</summary>
    public DomDocumentFragment(DomDocument nodeDocument) : base(nodeDocument) { }

    /// <inheritdoc/>
    public override int NodeType => DOCUMENT_FRAGMENT_NODE;

    /// <inheritdoc/>
    public override string NodeName => "#document-fragment";

    /// <summary>The element whose id is <paramref name="elementId"/>, or null.</summary>
    public DomElement? GetElementById(string elementId) =>
        elementId.Length == 0 ? null : DescendantElements().FirstOrDefault(e => e.Id == elementId);

    private protected override DomNode CloneSelf(DomDocument document) => new DomDocumentFragment(document);
}
