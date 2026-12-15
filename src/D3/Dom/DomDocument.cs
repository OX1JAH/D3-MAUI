// Part of the C# element tree (src/D3/Dom) — mirrors DOM §4.5 Document (+ HTML document accessors, createEvent,
// and the "global document" that browser JS reaches as `document`).
namespace D3Net;

/// <summary>
/// A document (DOM <c>Document</c>): the root of an element tree and the factory of its nodes. Create one with
/// <see cref="CreateHtmlDocument"/> (an empty <c>&lt;html&gt;&lt;head&gt;&lt;/head&gt;&lt;body&gt;&lt;/body&gt;&lt;/html&gt;</c>
/// page) or <see cref="ParseHtml"/> (what <c>new JSDOM(html)</c> does). Every document made by these factories has a
/// <see cref="DomWindow"/> (<see cref="DefaultView"/>), which supplies computed styles and viewport values.
/// <para>
/// <b>Global document.</b> Browser code (and D3: <c>d3.select("body")</c>, <c>d3.create("svg")</c>) uses the global
/// <c>document</c>. Here that is <see cref="Global"/> (also <c>D3.Document</c>): a process-wide default that can be
/// overridden for the current async flow with <see cref="UseGlobal"/> — tests use
/// <c>using (DomDocument.UseGlobal(doc)) { … }</c> so parallel tests do not interfere.
/// </para>
/// <para><b>Extension points:</b> <see cref="Layout"/> (geometry for getBoundingClientRect/getScreenCTM/getBBox),
/// <see cref="ElementFactory"/> (custom element classes), <see cref="Mutated"/> (change notifications for renderers),
/// and the window's <see cref="DomWindow.StyleResolver"/> (computed styles).</para>
/// </summary>
public class DomDocument : DomParentNode
{
    private static readonly AsyncLocal<DomDocument?> Scoped = new();
    private static DomDocument? _default;
    private static readonly object DefaultLock = new();

    /// <summary>
    /// Creates an empty document (no children). <paramref name="isHtml"/> selects HTML name rules (lower-cased tag
    /// names, <c>createElement</c> in the XHTML namespace); <paramref name="withWindow"/> attaches a
    /// <see cref="DomWindow"/> as <see cref="DefaultView"/>.
    /// </summary>
    public DomDocument(bool isHtml = true, bool withWindow = true) : base(null)
    {
        IsHtml = isHtml;
        if (withWindow) DefaultView = new DomWindow(this);
    }

    /// <summary>Whether this is an HTML document (as opposed to an XML document).</summary>
    public bool IsHtml { get; }

    private string? _contentType;

    /// <summary>
    /// The document's MIME type (DOM <c>contentType</c>): by default <c>"text/html"</c> for an HTML document and
    /// <c>"application/xml"</c> otherwise. <see cref="ParseFromString"/>/<see cref="ParseXml"/> set it to the type the
    /// document was parsed as (<c>"image/svg+xml"</c>, <c>"text/xml"</c>…), as DOMParser does; a loader may set it too.
    /// </summary>
    public string ContentType
    {
        get => _contentType ?? (IsHtml ? "text/html" : "application/xml");
        set => _contentType = value;
    }

    /// <summary>The window of this document, or null (DOM <c>defaultView</c>).</summary>
    public DomWindow? DefaultView { get; internal set; }

    /// <summary>
    /// The geometry provider behind <see cref="DomElement.GetBoundingClientRect"/>, client sizes,
    /// <see cref="DomSvgElement.GetScreenCTM"/> and <see cref="DomSvgElement.GetBBox"/>. Defaults to
    /// <see cref="DomLayout.Default"/>; a renderer (or a test stub) replaces it with real values.
    /// </summary>
    public IDomLayout Layout { get; set; } = DomLayout.Default;

    /// <summary>
    /// Optional factory for custom element classes: called for every element creation with (document, namespace,
    /// prefix, localName); return null to get the default class.
    /// </summary>
    public Func<DomDocument, string?, string?, string, DomElement?>? ElementFactory { get; set; }

    /// <inheritdoc/>
    public override int NodeType => DOCUMENT_NODE;

    /// <inheritdoc/>
    public override string NodeName => "#document";

    /// <inheritdoc/>
    public override string? TextContent { get => null; set { } }

    /// <summary>The document type node, or null.</summary>
    public DomDocumentType? Doctype
    {
        get
        {
            for (var c = _firstChild; c != null; c = c._next) if (c is DomDocumentType d) return d;
            return null;
        }
    }

    /// <summary>The root element (<c>&lt;html&gt;</c>), or null.</summary>
    public DomElement? DocumentElement => FirstElementChild;

    /// <summary>The <c>&lt;head&gt;</c> element (first <c>head</c> child of the HTML root), or null.</summary>
    public DomElement? Head => ChildOfRoot("head");

    /// <summary>The <c>&lt;body&gt;</c> element (first <c>body</c> child of the HTML root), or null.</summary>
    public DomElement? Body => ChildOfRoot("body");

    private DomElement? ChildOfRoot(string name)
    {
        var root = DocumentElement;
        if (root is null || root.LocalName != "html" || root.NamespaceURI != DomNamespaces.Xhtml) return null;
        foreach (var c in root.Children)
            if (c.LocalName == name && c.NamespaceURI == DomNamespaces.Xhtml) return c;
        return null;
    }

    /// <summary>The text of the first <c>&lt;title&gt;</c> element, whitespace-collapsed ("" when none).</summary>
    public string Title
    {
        get
        {
            var t = DescendantElements().FirstOrDefault(e => e.LocalName == "title");
            return t is null ? "" : string.Join(" ", (t.TextContent ?? "").Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        }
    }

    // ---------------------------------------------------------------------------------------------------------------
    // Factories
    // ---------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Creates an element (DOM <c>createElement</c>): in an HTML document the name is lower-cased and the element is
    /// in the XHTML namespace. Throws InvalidCharacterError for an invalid name.
    /// </summary>
    public virtual DomElement CreateElement(string localName)
    {
        DomNames.ValidateName(localName, "createElement", "Document");
        return IsHtml
            ? CreateElementInternal(DomNamespaces.Xhtml, null, localName.ToLowerInvariant())
            : CreateElementInternal(null, null, localName);
    }

    /// <summary>
    /// Creates an element in a namespace (DOM <c>createElementNS</c>), e.g.
    /// <c>CreateElementNS(DomNamespaces.Svg, "rect")</c>. SVG-namespace elements are <see cref="DomSvgElement"/>s.
    /// </summary>
    public virtual DomElement CreateElementNS(string? namespaceURI, string qualifiedName)
    {
        var (ns, prefix, local) = DomNames.ValidateAndExtract(namespaceURI, qualifiedName, "createElementNS", "Document");
        return CreateElementInternal(ns, prefix, local);
    }

    internal DomElement CreateElementInternal(string? ns, string? prefix, string localName)
    {
        if (ElementFactory?.Invoke(this, ns, prefix, localName) is { } custom) return custom;
        if (ns == DomNamespaces.Svg)
            return localName == "svg" ? new DomSvgSvgElement(this, prefix) : new DomSvgElement(this, prefix, localName);
        return new DomElement(this, ns, prefix, localName);
    }

    /// <summary>Creates a text node.</summary>
    public DomText CreateTextNode(string data) => new(this, data);

    /// <summary>Creates a comment node.</summary>
    public DomComment CreateComment(string data) => new(this, data);

    /// <summary>
    /// Creates a CDATA section (DOM <c>createCDATASection</c>). Throws NotSupportedError in an HTML document and
    /// InvalidCharacterError when <paramref name="data"/> contains <c>"]]&gt;"</c>.
    /// </summary>
    public DomCDATASection CreateCDATASection(string data)
    {
        if (IsHtml) throw new DomException("Cannot create CDATA sections in HTML documents", "NotSupportedError");
        if ((data ?? "").Contains("]]>", StringComparison.Ordinal))
            throw DomException.InvalidCharacter("CDATA section data cannot contain the string \"]]>\"");
        return new(this, data ?? "");
    }

    /// <summary>
    /// Creates a processing instruction (DOM <c>createProcessingInstruction</c>). Throws InvalidCharacterError when
    /// <paramref name="target"/> is not an XML Name or <paramref name="data"/> contains <c>"?&gt;"</c>.
    /// </summary>
    public DomProcessingInstruction CreateProcessingInstruction(string target, string data)
    {
        if (!DomNames.IsValidName(target ?? ""))
            throw DomException.InvalidCharacter("\"" + target + "\" did not match the Name production");
        if ((data ?? "").Contains("?>", StringComparison.Ordinal))
            throw DomException.InvalidCharacter("Processing instruction data cannot contain the string \"?>\"");
        return new(this, target!, data ?? "");
    }

    /// <summary>Creates an empty document fragment.</summary>
    public DomDocumentFragment CreateDocumentFragment() => new(this);

    /// <summary>
    /// Creates an uninitialized event of the given interface (DOM <c>createEvent</c>): <c>"Event"</c>/<c>"Events"</c>/
    /// <c>"HTMLEvents"</c>, <c>"CustomEvent"</c>, <c>"UIEvent(s)"</c>, <c>"MouseEvent(s)"</c>, <c>"KeyboardEvent"</c>,
    /// <c>"TouchEvent"</c>. Call <see cref="DomEvent.InitEvent"/> before dispatching it.
    /// </summary>
    public DomEvent CreateEvent(string interfaceName) => interfaceName.ToLowerInvariant() switch
    {
        "event" or "events" or "htmlevents" or "svgevents" => new DomEvent(),
        "customevent" => new DomCustomEvent(),
        "uievent" or "uievents" => new DomUIEvent(),
        "mouseevent" or "mouseevents" => new DomMouseEvent(),
        "keyboardevent" => new DomKeyboardEvent(),
        "touchevent" => new DomTouchEvent(),
        _ => throw new DomException($"Failed to execute 'createEvent' on 'Document': The provided event type ('{interfaceName}') is invalid.", "NotSupportedError"),
    };

    /// <summary>Copies a node from another document into this one (DOM <c>importNode</c>).</summary>
    public DomNode ImportNode(DomNode node, bool deep = false)
    {
        if (node is DomDocument) throw new DomException("Failed to execute 'importNode' on 'Document': The node provided is a document, which may not be imported.", "NotSupportedError");
        return node.CloneInto(this, deep);
    }

    /// <summary>Moves a node (and its subtree) into this document, removing it from its parent (DOM <c>adoptNode</c>).</summary>
    public T AdoptNode<T>(T node) where T : DomNode
    {
        if (node is DomDocument) throw new DomException("Failed to execute 'adoptNode' on 'Document': The node provided is a document, which may not be adopted.", "NotSupportedError");
        node.Remove();
        var holder = CreateDocumentFragment();
        holder.InsertInternal(node, null); // re-homes the subtree
        holder.RemoveInternal(node);
        return node;
    }

    /// <summary>The first element (in document order) whose id is <paramref name="elementId"/>, or null.</summary>
    public DomElement? GetElementById(string elementId) =>
        elementId.Length == 0 ? null : DescendantElements().FirstOrDefault(e => e.Id == elementId);

    // ---------------------------------------------------------------------------------------------------------------
    // Mutation notifications
    // ---------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Raised after every change to a node of this document: child list, attribute (including <c>style</c>, which
    /// inline-style changes write back), or text data. Renderers use it to invalidate. Not raised for expando
    /// properties (<c>__data__</c> etc.).
    /// </summary>
    public event Action<DomMutation>? Mutated;

    /// <summary>Incremented on every mutation (a cheap "has anything changed?" check for renderers).</summary>
    public long MutationVersion { get; private set; }

    internal void NotifyMutation(DomMutation mutation)
    {
        MutationVersion++;
        Mutated?.Invoke(mutation);
    }

    // ---------------------------------------------------------------------------------------------------------------
    // Construction helpers
    // ---------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Creates an HTML document <c>&lt;!DOCTYPE html&gt;&lt;html&gt;&lt;head&gt;[&lt;title&gt;]&lt;/head&gt;&lt;body&gt;&lt;/body&gt;&lt;/html&gt;</c>
    /// with a window (DOM <c>implementation.createHTMLDocument</c>, plus a window as in a browser page).
    /// </summary>
    public static DomDocument CreateHtmlDocument(string? title = null)
    {
        var doc = new DomDocument();
        doc.InsertInternal(new DomDocumentType(doc, "html"), null);
        var html = doc.CreateElement("html");
        doc.InsertInternal(html, null);
        var head = doc.CreateElement("head");
        html.InsertInternal(head, null);
        if (title != null)
        {
            var t = doc.CreateElement("title");
            t.InsertInternal(doc.CreateTextNode(title), null);
            head.InsertInternal(t, null);
        }
        html.InsertInternal(doc.CreateElement("body"), null);
        return doc;
    }

    /// <summary>
    /// Parses an XML document as DOMParser does with an XML type (<c>new DOMParser().parseFromString(text,
    /// contentType)</c>): a non-HTML document without a window whose <see cref="ContentType"/> is
    /// <paramref name="contentType"/>. Elements and attributes keep their namespaces and prefixes, CDATA sections and
    /// processing instructions become <see cref="DomCDATASection"/>/<see cref="DomProcessingInstruction"/> nodes,
    /// internal-subset entities are expanded and external DTDs are never loaded. Malformed input does not throw: the
    /// document then holds a single <c>parsererror</c> element (namespace
    /// <c>http://www.mozilla.org/newlayout/xml/parsererror.xml</c>) whose text is the error message (the wording comes
    /// from System.Xml, not from jsdom's saxes).
    /// </summary>
    public static DomDocument ParseXml(string text, string contentType = "application/xml") =>
        DomXmlParser.Parse(text ?? "", contentType);

    /// <summary>
    /// JS <c>new DOMParser().parseFromString(text, type)</c>: <c>"text/html"</c> parses HTML (<see cref="ParseHtml"/>);
    /// <c>"text/xml"</c>, <c>"application/xml"</c>, <c>"application/xhtml+xml"</c> and <c>"image/svg+xml"</c> parse
    /// XML (<see cref="ParseXml"/>); any other type throws <see cref="ArgumentException"/> (JS TypeError). The
    /// document's <see cref="ContentType"/> is <paramref name="type"/>.
    /// </summary>
    public static DomDocument ParseFromString(string text, string type) => type switch
    {
        "text/html" => ParseHtml(text ?? ""),
        "text/xml" or "application/xml" or "application/xhtml+xml" or "image/svg+xml" => ParseXml(text ?? "", type),
        _ => throw new ArgumentException("Invalid contentType", nameof(type)),
    };

    /// <summary>
    /// Parses a complete HTML page (what <c>new JSDOM(html)</c> or a browser does): missing <c>html</c>, <c>head</c>
    /// and <c>body</c> elements are implied, so <c>ParseHtml("&lt;h1&gt;hi&lt;/h1&gt;")</c> yields
    /// <c>&lt;html&gt;&lt;head&gt;&lt;/head&gt;&lt;body&gt;&lt;h1&gt;hi&lt;/h1&gt;&lt;/body&gt;&lt;/html&gt;</c>. The document has a window.
    /// </summary>
    public static DomDocument ParseHtml(string html)
    {
        var doc = new DomDocument();
        DomHtmlParser.ParseDocument(doc, html ?? "");
        return doc;
    }

    // ---------------------------------------------------------------------------------------------------------------
    // Global ("ambient") document
    // ---------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// The global document — what browser JS calls <c>document</c>. Returns the document installed for the current
    /// async flow by <see cref="UseGlobal"/>, else the process-wide default (created on first use as
    /// <see cref="CreateHtmlDocument"/>). Setting it replaces the process-wide default.
    /// </summary>
    public static DomDocument Global
    {
        get
        {
            if (Scoped.Value is { } scoped) return scoped;
            lock (DefaultLock) return _default ??= CreateHtmlDocument();
        }
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            lock (DefaultLock) _default = value;
        }
    }

    /// <summary>
    /// Makes <paramref name="document"/> the global document for the current async flow (and the flows it starts)
    /// until the returned scope is disposed; scopes nest. Use with <c>using</c>.
    /// </summary>
    public static IDisposable UseGlobal(DomDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);
        var previous = Scoped.Value;
        Scoped.Value = document;
        return new GlobalScope(previous);
    }

    private sealed class GlobalScope(DomDocument? previous) : IDisposable
    {
        private bool _disposed;

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            Scoped.Value = previous;
        }
    }

    // ---------------------------------------------------------------------------------------------------------------
    // Node overrides
    // ---------------------------------------------------------------------------------------------------------------

    /// <inheritdoc/>
    protected internal override DomEventTarget? GetTheParent(DomEvent evt) => evt.Type == "load" ? null : DefaultView;

    private protected override DomNode CloneSelf(DomDocument document) => new DomDocument(IsHtml, withWindow: false) { Layout = Layout };

    /// <inheritdoc/>
    public override object? GetProperty(string name) => name switch
    {
        "documentElement" => DocumentElement,
        "body" => Body,
        "head" => Head,
        "defaultView" => DefaultView,
        "title" => Title,
        "doctype" => Doctype,
        "children" => Children,
        _ => base.GetProperty(name),
    };

    /// <inheritdoc/>
    public override bool HasProperty(string name) =>
        name is "documentElement" or "body" or "head" or "defaultView" or "title" or "doctype" or "children"
        || DomEventHandlers.IsSupported(name, DefaultView) || base.HasProperty(name);
}
