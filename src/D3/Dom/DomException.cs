// Part of the C# element tree (src/D3/Dom) — mirrors WebIDL DOMException.
namespace D3Net;

/// <summary>
/// The C# form of a WebIDL <c>DOMException</c>. <see cref="Name"/> carries the DOM error name
/// (<c>"SyntaxError"</c>, <c>"HierarchyRequestError"</c>, <c>"NotFoundError"</c>, <c>"InvalidCharacterError"</c>,
/// <c>"NamespaceError"</c>, <c>"InvalidStateError"</c>, <c>"NoModificationAllowedError"</c>…); the message is a
/// human-readable description similar to what browsers print.
/// </summary>
public class DomException : Exception
{
    /// <summary>Creates an exception with the given message and DOM error name.</summary>
    public DomException(string message, string name) : base(message) => Name = name;

    /// <summary>The DOM error name, e.g. <c>"SyntaxError"</c>.</summary>
    public string Name { get; }

    internal static DomException Syntax(string message) => new(message, "SyntaxError");
    internal static DomException Hierarchy(string message) => new(message, "HierarchyRequestError");
    internal static DomException NotFound(string message) => new(message, "NotFoundError");
    internal static DomException InvalidCharacter(string message) => new(message, "InvalidCharacterError");
    internal static DomException Namespace(string message) => new(message, "NamespaceError");
    internal static DomException InvalidState(string message) => new(message, "InvalidStateError");
    internal static DomException NoModification(string message) => new(message, "NoModificationAllowedError");
}
