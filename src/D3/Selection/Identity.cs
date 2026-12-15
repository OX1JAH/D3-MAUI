// Port of d3-selection/src/identity.js
namespace D3Net;

/// <summary>d3-selection's <c>identity(x)</c> (internal; unused by d3-selection itself, kept for completeness).</summary>
internal static class SelectionIdentity
{
    public static object? Identity(object? x) => x;
}
