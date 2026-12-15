// Part of the C# element tree (src/D3/Dom) — mirrors HTML §13.2 parsing (pragmatic subset): §13.2.6 tree construction
// and §13.4 parsing HTML fragments.
namespace D3Net;

/// <summary>
/// The HTML parser behind <see cref="DomElement.InnerHTML"/>, <see cref="DomElement.OuterHTML"/>,
/// <see cref="DomElement.InsertAdjacentHTML"/> and <see cref="DomDocument.ParseHtml"/>.
/// <para><b>Supported:</b> implied <c>html</c>/<c>head</c>/<c>body</c> (always present after parsing a document or an
/// <c>html</c>-context fragment), head-only elements going to <c>head</c>, attribute merging for repeated
/// <c>&lt;html&gt;</c>/<c>&lt;body&gt;</c>, void elements, ignored <c>/&gt;</c> on HTML elements, implied end tags for
/// <c>p</c>, <c>li</c>, <c>dd</c>/<c>dt</c>, headings, <c>option</c>/<c>optgroup</c> and table parts, implied
/// <c>tbody</c>/<c>tr</c>, <c>&lt;/p&gt;</c> and <c>&lt;/br&gt;</c> quirks, end tags matched within scope (special
/// elements block "any other end tag"), RAWTEXT/RCDATA/PLAINTEXT elements, foreign content (SVG and MathML namespaces,
/// tag- and attribute-name case fixes, <c>xlink:</c>/<c>xml:</c>/<c>xmlns</c> attributes, self-closing foreign
/// elements, HTML integration points <c>foreignObject</c>/<c>desc</c>/<c>title</c> and the MathML text integration
/// points, breakout of HTML tags), dropping the first newline after <c>pre</c>/<c>listing</c>/<c>textarea</c>.</para>
/// <para><b>Not implemented</b> (simplified): the adoption agency algorithm (a nested <c>&lt;a&gt;</c> just closes the
/// open one; misnested formatting elements are closed, not reconstructed), the list of active formatting elements,
/// foster parenting of misplaced table content, frameset, the <c>template</c> contents fragment, quirks mode, form
/// element pointer, and <c>select</c>/<c>table</c> insertion-mode details beyond the implied elements above.</para>
/// </summary>
internal static class DomHtmlParser
{
    /// <summary>HTML fragment parsing algorithm: the nodes <paramref name="html"/> produces in the context of
    /// <paramref name="context"/>, owned by the context's document.</summary>
    public static DomDocumentFragment ParseFragment(DomElement context, string html)
    {
        var doc = context.NodeDocument;
        var root = doc.CreateElementInternal(DomNamespaces.Xhtml, null, "html");
        var builder = new TreeBuilder(doc, html, root, context);
        builder.Run();
        var fragment = doc.CreateDocumentFragment();
        while (root.FirstChild is { } c) fragment.InsertInternal(c, null);
        return fragment;
    }

    /// <summary>Parses a whole document into the empty <paramref name="document"/>.</summary>
    public static void ParseDocument(DomDocument document, string html)
    {
        var builder = new TreeBuilder(document, html, null, null);
        builder.Run();
    }

    private enum Phase { Initial, BeforeHead, InHead, AfterHead, InBody, AfterBody }

    private static readonly HashSet<string> Void = new()
    {
        "area", "base", "br", "col", "embed", "hr", "img", "input", "link", "meta", "source", "track", "wbr", "param",
        "keygen", "basefont", "bgsound", "frame",
    };

    private static readonly HashSet<string> HeadOnly = new()
    {
        "base", "basefont", "bgsound", "link", "meta", "noframes", "script", "style", "template", "title",
    };

    private static readonly HashSet<string> RawText = new() { "style", "script", "xmp", "iframe", "noembed", "noframes", "noscript" };

    private static readonly HashSet<string> ClosesP = new()
    {
        "address", "article", "aside", "blockquote", "center", "details", "dialog", "dir", "div", "dl", "fieldset",
        "figcaption", "figure", "footer", "form", "header", "hgroup", "main", "menu", "nav", "ol", "p", "search",
        "section", "summary", "ul", "h1", "h2", "h3", "h4", "h5", "h6", "pre", "listing", "hr", "table", "xmp",
        "plaintext", "li", "dd", "dt",
    };

    private static readonly HashSet<string> Headings = new() { "h1", "h2", "h3", "h4", "h5", "h6" };

    private static readonly HashSet<string> Special = new()
    {
        "address", "applet", "area", "article", "aside", "base", "basefont", "bgsound", "blockquote", "body", "br",
        "button", "caption", "center", "col", "colgroup", "dd", "details", "dir", "div", "dl", "dt", "embed",
        "fieldset", "figcaption", "figure", "footer", "form", "frame", "frameset", "h1", "h2", "h3", "h4", "h5", "h6",
        "head", "header", "hgroup", "hr", "html", "iframe", "img", "input", "keygen", "li", "link", "listing", "main",
        "marquee", "menu", "meta", "nav", "noembed", "noframes", "noscript", "object", "ol", "p", "param", "plaintext",
        "pre", "script", "search", "section", "select", "source", "style", "summary", "table", "tbody", "td",
        "template", "textarea", "tfoot", "th", "thead", "title", "tr", "track", "ul", "wbr", "xmp",
    };

    private static readonly HashSet<string> ImpliedEnd = new()
    {
        "dd", "dt", "li", "optgroup", "option", "p", "rb", "rp", "rt", "rtc",
    };

    private static readonly HashSet<string> Breakout = new()
    {
        "b", "big", "blockquote", "body", "br", "center", "code", "dd", "div", "dl", "dt", "em", "embed", "h1", "h2",
        "h3", "h4", "h5", "h6", "head", "hr", "i", "img", "li", "listing", "menu", "meta", "nobr", "ol", "p", "pre",
        "ruby", "s", "small", "span", "strong", "strike", "sub", "sup", "table", "tt", "u", "ul", "var",
    };

    private static readonly HashSet<string> DefaultScope = new()
    {
        "applet", "caption", "html", "table", "td", "th", "marquee", "object", "template",
    };

    private sealed class TreeBuilder
    {
        private readonly DomDocument _doc;
        private readonly DomHtmlTokenizer _tok;
        private readonly DomElement? _fragmentRoot;
        private readonly DomElement? _context;
        private readonly bool _htmlMode;
        private readonly List<DomElement> _stack = new();
        private DomElement? _html, _head, _body;
        private Phase _phase;
        private bool _skipNewline;

        public TreeBuilder(DomDocument doc, string html, DomElement? fragmentRoot, DomElement? context)
        {
            _doc = doc;
            _tok = new DomHtmlTokenizer(html);
            _fragmentRoot = fragmentRoot;
            _context = context;
            if (fragmentRoot != null)
            {
                _stack.Add(fragmentRoot);
                _html = fragmentRoot;
                bool htmlContext = context!.NamespaceURI == DomNamespaces.Xhtml && context.LocalName == "html";
                _htmlMode = htmlContext;
                _phase = htmlContext ? Phase.BeforeHead : Phase.InBody;
                if (context.NamespaceURI == DomNamespaces.Xhtml)
                {
                    string n = context.LocalName;
                    if (n is "title" or "textarea") _tok.SetRawText(n, rcdata: true);
                    else if (RawText.Contains(n)) _tok.SetRawText(n, rcdata: false);
                    else if (n == "plaintext") _tok.SetPlaintext();
                }
            }
            else
            {
                _htmlMode = true;
                _phase = Phase.Initial;
            }
        }

        private DomNode CurrentTarget => _stack.Count > 0 ? _stack[^1] : _doc;
        private DomElement? Current => _stack.Count > 0 ? _stack[^1] : null;

        /// <summary>The adjusted current node: the context element when only the fragment root is open.</summary>
        private DomElement? Adjusted => _fragmentRoot != null && _stack.Count == 1 ? _context : Current;

        private static bool IsHtml(DomElement e) => e.NamespaceURI == DomNamespaces.Xhtml;
        private static bool Is(DomElement e, string name) => IsHtml(e) && e.LocalName == name;

        public void Run()
        {
            while (_tok.Next() is { } t)
            {
                if (_skipNewline)
                {
                    _skipNewline = false;
                    if (t.Kind == HtmlTokenKind.Text && t.Data.StartsWith('\n'))
                    {
                        t.Data = t.Data.Substring(1);
                        if (t.Data.Length == 0) continue;
                    }
                }
                Dispatch(t);
            }
            Finish();
        }

        private void Finish()
        {
            if (!_htmlMode) return;
            EnsureHtml();
            if (_head is null) { _head = CreateHtml("head", null); _html!.InsertInternal(_head, null); }
            if (_body is null) { _body = CreateHtml("body", null); _html!.InsertInternal(_body, null); }
        }

        // -----------------------------------------------------------------------------------------------------------
        // Dispatch: foreign content vs HTML
        // -----------------------------------------------------------------------------------------------------------

        private void Dispatch(HtmlToken t)
        {
            var adjusted = Adjusted;
            bool foreign = adjusted != null && !IsHtml(adjusted) && t.Kind != HtmlTokenKind.Doctype && !(t.Kind is HtmlTokenKind.StartTag or HtmlTokenKind.Text && IsIntegrationPoint(adjusted, t));
            _tok.AllowCData = foreign || (adjusted != null && !IsHtml(adjusted));
            if (foreign) Foreign(t);
            else Html(t);
            var after = Adjusted;
            _tok.AllowCData = after != null && !IsHtml(after);
        }

        private static bool IsIntegrationPoint(DomElement e, HtmlToken t)
        {
            if (e.NamespaceURI == DomNamespaces.Svg) return e.LocalName is "foreignObject" or "desc" or "title";
            if (e.NamespaceURI == DomNamespaces.MathML)
            {
                if (e.LocalName is "mi" or "mo" or "mn" or "ms" or "mtext")
                    return t.Kind == HtmlTokenKind.Text || t.Name is not ("mglyph" or "malignmark");
                if (e.LocalName == "annotation-xml")
                {
                    if (t.Kind == HtmlTokenKind.StartTag && t.Name == "svg") return false;
                    string enc = (e.GetAttribute("encoding") ?? "").ToLowerInvariant();
                    return enc is "text/html" or "application/xhtml+xml";
                }
            }
            return false;
        }

        private void Foreign(HtmlToken t)
        {
            switch (t.Kind)
            {
                case HtmlTokenKind.Text:
                    InsertText(DomHtmlTokenizer.Nul(t.Data)); // foreign content: U+0000 → U+FFFD
                    return;
                case HtmlTokenKind.Comment:
                    InsertNode(_doc.CreateComment(t.Data));
                    return;
                case HtmlTokenKind.StartTag:
                    if (Breakout.Contains(t.Name) || (t.Name == "font" && (t.Attr("color") != null || t.Attr("face") != null || t.Attr("size") != null)))
                    {
                        while (_stack.Count > (_fragmentRoot != null ? 1 : 0) && Current is { } c && !IsHtml(c) && !IsIntegrationPoint(c, t)) Pop();
                        Html(t);
                        return;
                    }
                    InsertForeign(t, Adjusted!.NamespaceURI!);
                    return;
                case HtmlTokenKind.EndTag:
                    for (int i = _stack.Count - 1; i >= 0; i--)
                    {
                        var node = _stack[i];
                        if (ReferenceEquals(node, _fragmentRoot)) return;
                        if (i < _stack.Count - 1 && IsHtml(node)) { Html(t); return; }
                        if (node.LocalName.ToLowerInvariant() == t.Name)
                        {
                            while (_stack.Count > i) Pop();
                            return;
                        }
                    }
                    return;
            }
        }

        private void InsertForeign(HtmlToken t, string ns)
        {
            string name = t.Name;
            if (ns == DomNamespaces.Svg && DomHtmlForeignNames.SvgTags.TryGetValue(name, out var fixedName)) name = fixedName;
            var e = _doc.CreateElementInternal(ns, null, name);
            foreach (var (an, av) in t.Attributes)
            {
                if (DomHtmlForeignNames.ForeignAttributes.TryGetValue(an, out var fa))
                {
                    e.ParserAppendAttribute(fa.Namespace, fa.Prefix, fa.Local, av);
                    continue;
                }
                string local = an;
                if (ns == DomNamespaces.Svg && DomHtmlForeignNames.SvgAttributes.TryGetValue(an, out var fixedAttr)) local = fixedAttr;
                else if (ns == DomNamespaces.MathML && an == "definitionurl") local = "definitionURL";
                e.ParserAppendAttribute(null, null, local, av);
            }
            InsertNode(e);
            if (!t.SelfClosing) _stack.Add(e);
        }

        // -----------------------------------------------------------------------------------------------------------
        // HTML content
        // -----------------------------------------------------------------------------------------------------------

        private void Html(HtmlToken t)
        {
            switch (t.Kind)
            {
                case HtmlTokenKind.Doctype:
                    if (_phase == Phase.Initial && _fragmentRoot is null)
                        _doc.InsertInternal(new DomDocumentType(_doc, t.Name, t.PublicId, t.SystemId), null);
                    return;
                case HtmlTokenKind.Comment:
                    InsertNode(_doc.CreateComment(t.Data));
                    return;
                case HtmlTokenKind.Text:
                    HtmlText(t.Data);
                    return;
                case HtmlTokenKind.StartTag:
                    StartTag(t);
                    return;
                case HtmlTokenKind.EndTag:
                    EndTag(t);
                    return;
            }
        }

        private static int LeadingWhitespace(string s)
        {
            int i = 0;
            while (i < s.Length && s[i] is ' ' or '\t' or '\n' or '\f' or '\r') i++;
            return i;
        }

        private void HtmlText(string data)
        {
            if (_htmlMode && _phase != Phase.InBody && _phase != Phase.AfterBody
                && !(Current is { } open && IsHtml(open) && HeadOnly.Contains(open.LocalName)))
            {
                int ws = LeadingWhitespace(data);
                string lead = data.Substring(0, ws);
                switch (_phase)
                {
                    case Phase.Initial:
                    case Phase.BeforeHead:
                        break;
                    case Phase.InHead:
                    case Phase.AfterHead:
                        if (lead.Length > 0) InsertText(lead);
                        break;
                }
                data = data.Substring(ws);
                if (data.Length == 0) return;
                EnsureBody(null);
            }
            if (_phase == Phase.AfterBody) _phase = Phase.InBody;
            // A U+0000 character token is ignored in body, table text and select (the modes text reaches here).
            if (data.Contains('\0')) data = data.Replace("\0", "");
            InsertText(data);
        }

        private void EnsureHtml()
        {
            if (_html != null) return;
            _html = CreateHtml("html", null);
            _doc.InsertInternal(_html, null);
            _stack.Add(_html);
            _phase = Phase.BeforeHead;
        }

        private void EnsureHead(HtmlToken? headTag)
        {
            EnsureHtml();
            if (_phase == Phase.BeforeHead)
            {
                _head = CreateHtml("head", headTag);
                _html!.InsertInternal(_head, null);
                _stack.Add(_head);
                _phase = Phase.InHead;
            }
        }

        private void CloseHead()
        {
            if (_phase == Phase.InHead)
            {
                while (_stack.Count > 0 && !ReferenceEquals(Current, _head)) Pop();
                if (_stack.Count > 0) Pop();
                _phase = Phase.AfterHead;
            }
        }

        private void EnsureBody(HtmlToken? bodyTag)
        {
            if (!_htmlMode || _phase is Phase.InBody or Phase.AfterBody) return;
            EnsureHead(null);
            CloseHead();
            _body = CreateHtml("body", bodyTag);
            _html!.InsertInternal(_body, null);
            _stack.Add(_body);
            _phase = Phase.InBody;
        }

        private DomElement CreateHtml(string name, HtmlToken? t)
        {
            var e = _doc.CreateElementInternal(DomNamespaces.Xhtml, null, name);
            if (t != null) foreach (var (an, av) in t.Attributes) e.ParserAppendAttribute(null, null, an, av);
            return e;
        }

        private static void MergeAttributes(DomElement? e, HtmlToken t)
        {
            if (e is null) return;
            foreach (var (an, av) in t.Attributes)
                if (!e.HasAttributeNS(null, an)) e.ParserAppendAttribute(null, null, an, av);
        }

        private void StartTag(HtmlToken t)
        {
            string name = t.Name;
            if (name == "html")
            {
                if (_fragmentRoot is null)
                {
                    if (_html is null)
                    {
                        _html = CreateHtml("html", t);
                        _doc.InsertInternal(_html, null);
                        _stack.Add(_html);
                        _phase = Phase.BeforeHead;
                    }
                    else MergeAttributes(_html, t);
                }
                return;
            }
            if (_htmlMode && _phase is not (Phase.InBody or Phase.AfterBody))
            {
                if (_phase == Phase.Initial) EnsureHtml();
                if (name == "head")
                {
                    if (_phase == Phase.BeforeHead) EnsureHead(t);
                    return;
                }
                if (HeadOnly.Contains(name))
                {
                    if (_phase == Phase.BeforeHead) EnsureHead(null);
                    if (_phase == Phase.AfterHead)
                    {
                        _stack.Add(_head!);
                        InsertHtmlElement(t);
                        _stack.Remove(_head!);
                        return;
                    }
                    InsertHtmlElement(t);
                    return;
                }
                if (name == "body")
                {
                    EnsureBody(t);
                    return;
                }
                EnsureBody(null);
            }
            if (_phase == Phase.AfterBody) _phase = Phase.InBody;

            switch (name)
            {
                case "body":
                    MergeAttributes(_body ?? (_stack.Count > 1 && Is(_stack[1], "body") ? _stack[1] : null), t);
                    return;
                case "head":
                    return;
                case "svg":
                    InsertForeign(t, DomNamespaces.Svg);
                    return;
                case "math":
                    InsertForeign(t, DomNamespaces.MathML);
                    return;
                case "image":
                    t.Name = "img";
                    StartTag(t);
                    return;
            }

            if (ClosesP.Contains(name) && HasInScope("p", ScopeKind.Button)) CloseElement("p");

            if (name == "li") CloseListItem(new[] { "li" }, ScopeKind.ListItem);
            else if (name is "dd" or "dt") CloseListItem(new[] { "dd", "dt" }, ScopeKind.Default);
            else if (Headings.Contains(name) && Current is { } cur && IsHtml(cur) && Headings.Contains(cur.LocalName)) Pop();
            else if (name == "option" && Current is { } o && Is(o, "option")) Pop();
            else if (name == "optgroup")
            {
                if (Current is { } o1 && Is(o1, "option")) Pop();
                if (Current is { } o2 && Is(o2, "optgroup")) Pop();
            }
            else if (name == "a")
            {
                int idx = _stack.FindLastIndex(e => Is(e, "a"));
                if (idx > 0) while (_stack.Count > idx) Pop();
            }
            else if (name is "button" && HasInScope("button", ScopeKind.Default)) CloseElement("button");
            else if (name is "tbody" or "thead" or "tfoot")
            {
                if (!InTableContext()) return;
                ClearTo("table");
            }
            else if (name == "tr")
            {
                if (!InTableContext()) return;
                if (HasInScope("tr", ScopeKind.Table)) PopUntil("tr");
                if (CurrentIs("table")) InsertHtmlElement(new HtmlToken { Kind = HtmlTokenKind.StartTag, Name = "tbody" });
            }
            else if (name is "td" or "th")
            {
                if (!InTableContext()) return;
                if (HasInScope("td", ScopeKind.Table)) PopUntil("td");
                else if (HasInScope("th", ScopeKind.Table)) PopUntil("th");
                if (CurrentIs("table")) InsertHtmlElement(new HtmlToken { Kind = HtmlTokenKind.StartTag, Name = "tbody" });
                if (CurrentIs("tbody") || CurrentIs("thead") || CurrentIs("tfoot")) InsertHtmlElement(new HtmlToken { Kind = HtmlTokenKind.StartTag, Name = "tr" });
            }
            else if (name is "caption" or "colgroup")
            {
                if (InTableContext()) ClearTo("table");
            }

            InsertHtmlElement(t);
        }

        private bool CurrentIs(string name)
        {
            var e = Adjusted;
            return e != null && Is(e, name);
        }

        private bool InTableContext()
        {
            foreach (var e in _stack) if (Is(e, "table")) return true;
            return _context != null && IsHtml(_context) && _context.LocalName is "table" or "tbody" or "thead" or "tfoot" or "tr" or "td" or "th" or "caption";
        }

        /// <summary>Pops until a table-part container (named or a deeper table section) is current.</summary>
        private void ClearTo(string name)
        {
            int idx = _stack.FindLastIndex(e => Is(e, name));
            if (idx < 0) return;
            while (_stack.Count > idx + 1) Pop();
        }

        private void PopUntil(string name)
        {
            int idx = _stack.FindLastIndex(e => Is(e, name));
            if (idx < 0) return;
            while (_stack.Count > idx) Pop();
        }

        private void CloseListItem(string[] names, ScopeKind scope)
        {
            for (int i = _stack.Count - 1; i >= 0; i--)
            {
                var node = _stack[i];
                if (ReferenceEquals(node, _fragmentRoot)) break;
                if (IsHtml(node) && names.Contains(node.LocalName))
                {
                    while (_stack.Count > i) Pop();
                    break;
                }
                if (IsHtml(node) && Special.Contains(node.LocalName) && node.LocalName is not ("address" or "div" or "p")) break;
                if (!IsHtml(node)) break;
            }
            if (HasInScope("p", ScopeKind.Button)) CloseElement("p");
        }

        private void InsertHtmlElement(HtmlToken t)
        {
            var e = CreateHtml(t.Name, t);
            InsertNode(e);
            if (Void.Contains(t.Name)) return;
            _stack.Add(e);
            switch (t.Name)
            {
                case "title" or "textarea":
                    _tok.SetRawText(t.Name, rcdata: true);
                    if (t.Name == "textarea") _skipNewline = true;
                    break;
                case "plaintext":
                    _tok.SetPlaintext();
                    break;
                case "pre" or "listing":
                    _skipNewline = true;
                    break;
                default:
                    if (RawText.Contains(t.Name)) _tok.SetRawText(t.Name, rcdata: false);
                    break;
            }
        }

        private void EndTag(HtmlToken t)
        {
            string name = t.Name;
            if (_htmlMode && _phase is not (Phase.InBody or Phase.AfterBody))
            {
                if (name == "head" && _phase == Phase.InHead) { CloseHead(); return; }
                if (HeadOnly.Contains(name) && Current is { } c && Is(c, name)) { Pop(); return; }
                if (name is "body" or "html" or "br")
                {
                    EnsureBody(null);
                    if (name == "br") { StartTag(new HtmlToken { Kind = HtmlTokenKind.StartTag, Name = "br" }); }
                }
                return;
            }
            switch (name)
            {
                case "body" or "html":
                    if (_htmlMode) _phase = Phase.AfterBody;
                    return;
                case "br":
                    StartTag(new HtmlToken { Kind = HtmlTokenKind.StartTag, Name = "br" });
                    return;
                case "p":
                    if (!HasInScope("p", ScopeKind.Button)) InsertHtmlElement(new HtmlToken { Kind = HtmlTokenKind.StartTag, Name = "p" });
                    CloseElement("p");
                    return;
                case "li":
                    if (HasInScope("li", ScopeKind.ListItem)) CloseElement("li");
                    return;
            }
            if (Headings.Contains(name))
            {
                int idx = FindInScope(e => Headings.Contains(e.LocalName), ScopeKind.Default);
                if (idx >= 0) { GenerateImpliedEndTags(null); while (_stack.Count > idx) Pop(); }
                return;
            }
            if (name is "tbody" or "thead" or "tfoot" or "tr" or "td" or "th" or "table" or "caption" or "colgroup")
            {
                if (HasInScope(name, ScopeKind.Table)) PopUntil(name);
                return;
            }
            if (Special.Contains(name))
            {
                if (HasInScope(name, ScopeKind.Default)) CloseElement(name);
                return;
            }
            // "Any other end tag".
            for (int i = _stack.Count - 1; i >= 0; i--)
            {
                var node = _stack[i];
                if (ReferenceEquals(node, _fragmentRoot)) return;
                if (IsHtml(node) && node.LocalName == name)
                {
                    GenerateImpliedEndTags(name);
                    while (_stack.Count > i) Pop();
                    return;
                }
                if (IsHtml(node) ? Special.Contains(node.LocalName) : IsScopeBoundary(node)) return;
            }
        }

        private void CloseElement(string name)
        {
            GenerateImpliedEndTags(name);
            PopUntil(name);
        }

        private void GenerateImpliedEndTags(string? except)
        {
            while (Current is { } c && IsHtml(c) && ImpliedEnd.Contains(c.LocalName) && c.LocalName != except && !ReferenceEquals(c, _fragmentRoot)) Pop();
        }

        private enum ScopeKind { Default, ListItem, Button, Table }

        private static bool IsScopeBoundary(DomElement e)
        {
            if (e.NamespaceURI == DomNamespaces.Svg) return e.LocalName is "foreignObject" or "desc" or "title";
            if (e.NamespaceURI == DomNamespaces.MathML) return e.LocalName is "mi" or "mo" or "mn" or "ms" or "mtext" or "annotation-xml";
            return false;
        }

        private bool IsBoundary(DomElement e, ScopeKind kind)
        {
            if (ReferenceEquals(e, _fragmentRoot)) return true;
            if (!IsHtml(e)) return kind != ScopeKind.Table && IsScopeBoundary(e);
            string n = e.LocalName;
            return kind switch
            {
                ScopeKind.Table => n is "html" or "table" or "template",
                ScopeKind.ListItem => DefaultScope.Contains(n) || n is "ol" or "ul",
                ScopeKind.Button => DefaultScope.Contains(n) || n == "button",
                _ => DefaultScope.Contains(n),
            };
        }

        private int FindInScope(Func<DomElement, bool> match, ScopeKind kind)
        {
            for (int i = _stack.Count - 1; i >= 0; i--)
            {
                var e = _stack[i];
                if (IsHtml(e) && !ReferenceEquals(e, _fragmentRoot) && match(e)) return i;
                if (IsBoundary(e, kind)) return -1;
            }
            return -1;
        }

        private bool HasInScope(string name, ScopeKind kind) => FindInScope(e => e.LocalName == name, kind) >= 0;

        private void Pop() => _stack.RemoveAt(_stack.Count - 1);

        // -----------------------------------------------------------------------------------------------------------
        // Insertion
        // -----------------------------------------------------------------------------------------------------------

        private void InsertNode(DomNode node)
        {
            if (_htmlMode && _phase == Phase.AfterBody && _body != null && node is not DomComment && !_stack.Contains(_body)) _stack.Add(_body);
            CurrentTarget.InsertInternal(node, null);
        }

        private void InsertText(string data)
        {
            if (data.Length == 0) return;
            var target = CurrentTarget;
            if (target is DomDocument) return; // text is never a document child
            if (target.LastChild is DomText last) last.Data += data;
            else target.InsertInternal(_doc.CreateTextNode(data), null);
        }
    }
}
