// Part of the C# element tree (src/D3/Dom) — mirrors Selectors Level 4 / DOM §4.2.6 scope-match a selectors string.
namespace D3Net;

/// <summary>
/// Matches compiled selectors against elements, right to left with backtracking over combinators. Case rules follow
/// HTML documents: type selectors and attribute names are ASCII-case-insensitive for HTML elements in an HTML
/// document and case-sensitive otherwise (e.g. SVG <c>foreignObject</c>); ids, classes and attribute values are
/// case-sensitive (values unless the <c>i</c> flag). Attribute selectors match attributes without a namespace.
/// </summary>
internal static class DomSelectorMatcher
{
    /// <summary>
    /// The scoping root: the element <c>:scope</c> matches, or null when the scope is a document/fragment (then
    /// <c>:scope</c> matches like <c>:root</c>).
    /// </summary>
    public static bool Matches(DomElement element, DomSelectorList list, DomElement? scope)
    {
        foreach (var complex in list.Selectors)
            if (MatchComplex(element, complex, complex.Compounds.Length - 1, scope)) return true;
        return false;
    }

    private static bool MatchComplex(DomElement element, DomComplexSelector complex, int index, DomElement? scope)
    {
        if (!MatchCompound(element, complex.Compounds[index], scope)) return false;
        if (index == 0) return true;
        switch (complex.Combinators[index - 1])
        {
            case DomCombinator.Child:
                return element.ParentNode is DomElement parent && MatchComplex(parent, complex, index - 1, scope);
            case DomCombinator.Descendant:
                for (var p = element.ParentNode as DomElement; p != null; p = p.ParentNode as DomElement)
                    if (MatchComplex(p, complex, index - 1, scope)) return true;
                return false;
            case DomCombinator.NextSibling:
                return element.PreviousElementSibling is { } prev && MatchComplex(prev, complex, index - 1, scope);
            default:
                for (var s = element.PreviousElementSibling; s != null; s = s.PreviousElementSibling)
                    if (MatchComplex(s, complex, index - 1, scope)) return true;
                return false;
        }
    }

    private static bool MatchCompound(DomElement e, DomCompoundSelector compound, DomElement? scope)
    {
        if (compound.TypeName != null)
        {
            if (e.IsHtmlInHtmlDocument ? e.LocalName != compound.TypeLower : e.LocalName != compound.TypeName) return false;
        }
        var simples = compound.Simples;
        for (int k = 0; k < simples.Length; k++)
            if (!MatchSimple(e, simples[k], scope)) return false;
        return true;
    }

    private static string? NoNsAttribute(DomElement e, string name)
    {
        var attrs = e.Attributes;
        for (int k = 0; k < attrs.Count; k++)
        {
            var a = attrs[k];
            if (a.NamespaceURI is null && a.LocalName == name) return a.Value;
        }
        return null;
    }

    private static bool MatchSimple(DomElement e, DomSimpleSelector s, DomElement? scope)
    {
        switch (s.Kind)
        {
            case DomSimpleKind.Id:
                return NoNsAttribute(e, "id") == s.Name;
            case DomSimpleKind.Class:
                return NoNsAttribute(e, "class") is { } cls && HasToken(cls, s.Name, false);
            case DomSimpleKind.Attribute:
                return MatchAttribute(e, s);
            case DomSimpleKind.FirstChild:
                return e.PreviousElementSibling is null;
            case DomSimpleKind.LastChild:
                return e.NextElementSibling is null;
            case DomSimpleKind.OnlyChild:
                return e.PreviousElementSibling is null && e.NextElementSibling is null;
            case DomSimpleKind.NthChild:
                return Nth(s.A, s.B, CountSiblings(e, before: true, ofType: false) + 1);
            case DomSimpleKind.NthLastChild:
                return Nth(s.A, s.B, CountSiblings(e, before: false, ofType: false) + 1);
            case DomSimpleKind.FirstOfType:
                return CountSiblings(e, before: true, ofType: true) == 0;
            case DomSimpleKind.LastOfType:
                return CountSiblings(e, before: false, ofType: true) == 0;
            case DomSimpleKind.OnlyOfType:
                return CountSiblings(e, before: true, ofType: true) == 0 && CountSiblings(e, before: false, ofType: true) == 0;
            case DomSimpleKind.NthOfType:
                return Nth(s.A, s.B, CountSiblings(e, before: true, ofType: true) + 1);
            case DomSimpleKind.NthLastOfType:
                return Nth(s.A, s.B, CountSiblings(e, before: false, ofType: true) + 1);
            case DomSimpleKind.Not:
                return !Matches(e, s.List!, scope);
            case DomSimpleKind.Is:
                return Matches(e, s.List!, scope);
            case DomSimpleKind.Empty:
                for (var c = e.FirstChild; c != null; c = c.NextSibling)
                {
                    if (c is DomElement) return false;
                    if (c is DomText t && t.Data.Length > 0) return false;
                }
                return true;
            case DomSimpleKind.Root:
                return e.ParentNode is DomDocument;
            case DomSimpleKind.Scope:
                return scope != null ? ReferenceEquals(e, scope) : e.ParentNode is DomDocument;
            case DomSimpleKind.Checked:
                if (e.NamespaceURI != DomNamespaces.Xhtml) return false;
                if (e.LocalName == "input")
                {
                    string type = DomSelectorParser.AsciiLower(e.GetAttribute("type") ?? "");
                    return type is "checkbox" or "radio" && Js.Truthy(e.GetProperty("checked"));
                }
                return e.LocalName == "option" && Js.Truthy(e.GetProperty("selected"));
            case DomSimpleKind.Disabled:
                return IsFormElement(e) && e.HasAttribute("disabled");
            case DomSimpleKind.Enabled:
                return IsFormElement(e) && !e.HasAttribute("disabled");
            case DomSimpleKind.AnyLink:
                return e.NamespaceURI == DomNamespaces.Xhtml && e.LocalName is "a" or "area" && e.HasAttribute("href");
            default:
                return false;
        }
    }

    private static bool IsFormElement(DomElement e) =>
        e.NamespaceURI == DomNamespaces.Xhtml
        && e.LocalName is "button" or "input" or "select" or "textarea" or "optgroup" or "option" or "fieldset";

    private static bool MatchAttribute(DomElement e, DomSimpleSelector s)
    {
        string name = e.IsHtmlInHtmlDocument ? s.NameLower : s.Name;
        string? value = NoNsAttribute(e, name);
        if (value is null) return false;
        var cmp = s.IgnoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        string v = s.Value;
        switch (s.Op)
        {
            case DomAttrOp.Exists: return true;
            case DomAttrOp.Equals: return string.Equals(value, v, cmp);
            case DomAttrOp.Includes:
                if (v.Length == 0) return false;
                foreach (char c in v) if (DomTokenList.IsAsciiWhitespace(c)) return false;
                return HasToken(value, v, s.IgnoreCase);
            case DomAttrOp.DashMatch:
                return string.Equals(value, v, cmp)
                    || (value.Length > v.Length && value[v.Length] == '-' && value.StartsWith(v, cmp));
            case DomAttrOp.Prefix: return v.Length > 0 && value.StartsWith(v, cmp);
            case DomAttrOp.Suffix: return v.Length > 0 && value.EndsWith(v, cmp);
            default: return v.Length > 0 && value.Contains(v, cmp);
        }
    }

    /// <summary>Whether the whitespace-separated <paramref name="list"/> contains <paramref name="token"/> (no allocation).</summary>
    private static bool HasToken(string list, string token, bool ignoreCase)
    {
        if (token.Length == 0) return false;
        int i = 0, n = list.Length;
        var cmp = ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        while (i < n)
        {
            while (i < n && DomTokenList.IsAsciiWhitespace(list[i])) i++;
            int start = i;
            while (i < n && !DomTokenList.IsAsciiWhitespace(list[i])) i++;
            if (i - start == token.Length && string.Compare(list, start, token, 0, token.Length, cmp) == 0) return true;
        }
        return false;
    }

    private static int CountSiblings(DomElement e, bool before, bool ofType)
    {
        int count = 0;
        for (var s = before ? e.PreviousElementSibling : e.NextElementSibling; s != null;
             s = before ? s.PreviousElementSibling : s.NextElementSibling)
        {
            if (!ofType || (s.LocalName == e.LocalName && s.NamespaceURI == e.NamespaceURI)) count++;
        }
        return count;
    }

    /// <summary>Whether <paramref name="index"/> (1-based) equals a·n + b for some integer n ≥ 0.</summary>
    private static bool Nth(int a, int b, int index)
    {
        if (a == 0) return index == b;
        int diff = index - b;
        return diff % a == 0 && diff / a >= 0;
    }
}
