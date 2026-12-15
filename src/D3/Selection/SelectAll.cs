// Port of d3-selection/src/selectAll.js
using System.Runtime.CompilerServices;

namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Selects all elements of the global <see cref="Document"/> matching <paramref name="selector"/>, in document
    /// order (d3.selectAll(string)); the selection's parent is the document element.
    /// </summary>
    public static D3Net.Selection SelectAll(string selector) =>
        new([[.. Document.QuerySelectorAll(selector)]], [Document.DocumentElement]);

    /// <summary>Selects the given nodes (null entries are kept as missing elements; null selects nothing) (d3.selectAll(nodes)).</summary>
    [OverloadResolutionPriority(1)]
    public static D3Net.Selection SelectAll(IEnumerable<DomEventTarget?>? nodes) => new([SelectionArray.Array(nodes)], D3Net.Selection.Root);

    /// <summary>JS <c>d3.selectAll()</c> (undefined): an empty selection.</summary>
    public static D3Net.Selection SelectAll() => SelectAll((IEnumerable<DomEventTarget?>?)null);
}
