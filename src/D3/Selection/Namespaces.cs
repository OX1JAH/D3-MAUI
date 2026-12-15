// Port of d3-selection/src/namespaces.js
using System.Collections.Concurrent;

namespace D3Net;

/// <summary>d3-selection's namespace table (internal storage).</summary>
internal static class SelectionNamespaces
{
    public const string Xhtml = DomNamespaces.Xhtml;

    public static readonly ConcurrentDictionary<string, string> Map = new(new Dictionary<string, string>
    {
        ["svg"] = DomNamespaces.Svg,
        ["xhtml"] = Xhtml,
        ["xlink"] = DomNamespaces.Xlink,
        ["xml"] = DomNamespaces.Xml,
        ["xmlns"] = DomNamespaces.Xmlns,
    });
}

public static partial class D3
{
    /// <summary>
    /// The map of namespace prefixes to URIs (d3.namespaces): svg, xhtml, xlink, xml and xmlns. Mutable (and safe to
    /// mutate from several threads): add a prefix to make <see cref="Namespace(string)"/> recognize it.
    /// </summary>
    public static IDictionary<string, string> Namespaces => SelectionNamespaces.Map;
}
