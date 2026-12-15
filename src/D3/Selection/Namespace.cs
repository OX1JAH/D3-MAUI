// Port of d3-selection/src/namespace.js
namespace D3Net;

/// <summary>
/// The result of <see cref="D3.Namespace(string)"/>. JS returns either an object <c>{space, local}</c> (when the
/// prefix is a known namespace) or the plain (possibly prefix-stripped) name string; here the second case is a
/// <see cref="NamespaceName"/> with <see cref="Space"/> = null and <see cref="Local"/> = that string.
/// <see cref="ToString"/> returns <see cref="Local"/>.
/// </summary>
/// <param name="Space">The namespace URI, or null for an unqualified name.</param>
/// <param name="Local">The local name.</param>
public sealed record NamespaceName(string? Space, string Local)
{
    /// <summary>The local name (what JS returns as a plain string when there is no namespace).</summary>
    public override string ToString() => Local;
}

public static partial class D3
{
    /// <summary>
    /// Qualifies <paramref name="name"/> (d3.namespace): <c>"svg:text"</c> → (svg URI, "text"); <c>"svg"</c> →
    /// (svg URI, "svg"); <c>"xlink:href"</c> → (xlink URI, "href"); <c>"xmlns:xlink"</c> keeps the whole name as local
    /// name; an unknown prefix is dropped (<c>"foo:bar"</c> → (null, "bar")). Consults <see cref="Namespaces"/>.
    /// </summary>
    public static NamespaceName Namespace(string name)
    {
        string prefix = name;
        int i = prefix.IndexOf(':');
        if (i >= 0 && (prefix = name.Substring(0, i)) != "xmlns") name = name.Substring(i + 1);
        return Namespaces.TryGetValue(prefix, out var space) ? new NamespaceName(space, name) : new NamespaceName(null, name);
    }

    /// <summary>JS <c>d3.namespace(name)</c> with a non-string name: coerced with JS <c>String(name)</c>.</summary>
    public static NamespaceName Namespace(object name) => Namespace(Js.ToJsString(name));
}
