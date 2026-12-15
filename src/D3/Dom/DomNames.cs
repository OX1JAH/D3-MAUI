// Part of the C# element tree (src/D3/Dom) — mirrors DOM §1.4 "validate" and "validate and extract" (XML Name/QName rules).
namespace D3Net;

/// <summary>Name validation shared by element/attribute creation (internal).</summary>
internal static class DomNames
{
    private static bool IsNameStart(char c) =>
        c is ':' or '_' || (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || (c >= 0xC0 && c != 0xD7 && c != 0xF7);

    private static bool IsNameChar(char c) =>
        IsNameStart(c) || c is '-' or '.' || (c >= '0' && c <= '9') || c == 0xB7;

    /// <summary>Whether <paramref name="name"/> matches the XML <c>Name</c> production (approximately: all non-ASCII allowed).</summary>
    public static bool IsValidName(string name)
    {
        if (string.IsNullOrEmpty(name) || !IsNameStart(name[0])) return false;
        for (int i = 1; i < name.Length; i++) if (!IsNameChar(name[i])) return false;
        return true;
    }

    public static void ValidateName(string name, string method, string iface)
    {
        if (!IsValidName(name))
            throw DomException.InvalidCharacter($"Failed to execute '{method}' on '{iface}': '{name}' is not a valid {(method.Contains("Attribute") ? "attribute" : "tag")} name.");
    }

    /// <summary>DOM "validate and extract": returns (namespace, prefix, localName) or throws.</summary>
    public static (string? Namespace, string? Prefix, string LocalName) ValidateAndExtract(string? namespaceURI, string qualifiedName, string method, string iface)
    {
        string? ns = string.IsNullOrEmpty(namespaceURI) ? null : namespaceURI;
        ValidateName(qualifiedName, method, iface);
        int colon = qualifiedName.IndexOf(':');
        if (colon == 0 || colon == qualifiedName.Length - 1 || (colon > 0 && qualifiedName.IndexOf(':', colon + 1) >= 0))
            throw DomException.InvalidCharacter($"Failed to execute '{method}' on '{iface}': The qualified name provided ('{qualifiedName}') contains the invalid name-start character ':'.");
        string? prefix = colon > 0 ? qualifiedName.Substring(0, colon) : null;
        string local = colon > 0 ? qualifiedName.Substring(colon + 1) : qualifiedName;
        if (prefix != null && ns is null)
            throw DomException.Namespace($"Failed to execute '{method}' on '{iface}': The namespace URI provided ('') is not valid for the qualified name provided ('{qualifiedName}').");
        if (prefix == "xml" && ns != DomNamespaces.Xml)
            throw DomException.Namespace($"Failed to execute '{method}' on '{iface}': The namespace URI provided ('{ns}') is not valid for the qualified name provided ('{qualifiedName}').");
        if ((qualifiedName == "xmlns" || prefix == "xmlns") && ns != DomNamespaces.Xmlns)
            throw DomException.Namespace($"Failed to execute '{method}' on '{iface}': The namespace URI provided ('{ns}') is not valid for the qualified name provided ('{qualifiedName}').");
        if (ns == DomNamespaces.Xmlns && qualifiedName != "xmlns" && prefix != "xmlns")
            throw DomException.Namespace($"Failed to execute '{method}' on '{iface}': The namespace URI provided ('{ns}') is not valid for the qualified name provided ('{qualifiedName}').");
        return (ns, prefix, local);
    }
}
