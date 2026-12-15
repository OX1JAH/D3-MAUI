// Part of the C# element tree (src/D3/Dom) — mirrors Selectors Level 4 / DOM §4.2.6 scope-match a selectors string.
using System.Collections.Concurrent;

namespace D3Net;

/// <summary>
/// The entry points behind <see cref="DomParentNode.QuerySelector"/>, <see cref="DomParentNode.QuerySelectorAll"/>,
/// <see cref="DomElement.Matches"/> and <see cref="DomElement.Closest"/>. Selector strings are compiled once by
/// <see cref="DomSelectorParser"/> (see there for the supported syntax) and cached; invalid selectors throw a
/// <see cref="DomException"/> named <c>"SyntaxError"</c>. Query results are in document order without duplicates.
/// Descendant combinators may match ancestors above the query root (only the subject must be inside it), as in the DOM.
/// </summary>
internal static class DomSelectorEngine
{
    private const int CacheLimit = 512;
    private static readonly ConcurrentDictionary<string, DomSelectorList> Cache = new(StringComparer.Ordinal);

    private static DomSelectorList Compile(string selectors, string method, string iface)
    {
        ArgumentNullException.ThrowIfNull(selectors);
        if (Cache.TryGetValue(selectors, out var cached)) return cached;
        DomSelectorList list;
        try
        {
            list = DomSelectorParser.Parse(selectors);
        }
        catch (DomSelectorSyntaxError)
        {
            throw DomException.Syntax($"Failed to execute '{method}' on '{iface}': '{selectors}' is not a valid selector.");
        }
        if (Cache.Count >= CacheLimit) Cache.Clear();
        Cache[selectors] = list;
        return list;
    }

    private static string Iface(DomNode node) => node switch
    {
        DomDocument => "Document",
        DomDocumentFragment => "DocumentFragment",
        _ => "Element",
    };

    public static DomElement? QueryFirst(DomParentNode root, string selectors)
    {
        var list = Compile(selectors, "querySelector", Iface(root));
        var scope = root as DomElement;
        foreach (var e in root.DescendantElements())
            if (DomSelectorMatcher.Matches(e, list, scope)) return e;
        return null;
    }

    public static IReadOnlyList<DomElement> QueryAll(DomParentNode root, string selectors)
    {
        var list = Compile(selectors, "querySelectorAll", Iface(root));
        var scope = root as DomElement;
        var result = new List<DomElement>();
        foreach (var e in root.DescendantElements())
            if (DomSelectorMatcher.Matches(e, list, scope)) result.Add(e);
        return result;
    }

    public static bool Matches(DomElement element, string selectors) =>
        DomSelectorMatcher.Matches(element, Compile(selectors, "matches", "Element"), element);

    public static DomElement? Closest(DomElement element, string selectors)
    {
        var list = Compile(selectors, "closest", "Element");
        for (DomElement? e = element; e != null; e = e.ParentNode as DomElement)
            if (DomSelectorMatcher.Matches(e, list, element)) return e;
        return null;
    }
}
