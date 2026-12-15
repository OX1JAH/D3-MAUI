// Port of d3-hierarchy/src/accessors.js
namespace D3Net;

/// <summary>d3-hierarchy's <c>optional</c> / <c>required</c> accessor checks.</summary>
internal static class HierarchyAccessors
{
    // export function optional(f) { return f == null ? null : required(f); }
    public static TDelegate? Optional<TDelegate>(TDelegate? f) where TDelegate : Delegate => f == null ? null : Required(f);

    // export function required(f) { if (typeof f !== "function") throw new Error; return f; }
    // C# delegates are always functions; only null (JS undefined/null) fails, with JS's empty message.
    public static TDelegate Required<TDelegate>(TDelegate? f) where TDelegate : Delegate =>
        f ?? throw new ArgumentException("");
}
