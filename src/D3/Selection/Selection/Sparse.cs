// Port of d3-selection/src/selection/sparse.js
namespace D3Net;

/// <summary>d3-selection's <c>sparse(update)</c> (internal).</summary>
internal static class SelectionSparse
{
    public static DomEventTarget?[] Sparse(DomEventTarget?[] update) => new DomEventTarget?[update.Length];
}
