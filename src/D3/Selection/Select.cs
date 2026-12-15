// Port of d3-selection/src/select.js
using System.Runtime.CompilerServices;

namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Selects the first element of the global <see cref="Document"/> matching <paramref name="selector"/>
    /// (d3.select(string)); the selection's parent is the document element.
    /// </summary>
    public static D3Net.Selection Select(string selector) =>
        new([[Document.QuerySelector(selector)]], [Document.DocumentElement]);

    /// <summary>Selects the given node — or window, document, or any event target; null selects nothing (d3.select(node)).</summary>
    [OverloadResolutionPriority(1)]
    public static D3Net.Selection Select(DomEventTarget? node) => new([[node]], D3Net.Selection.Root);

    /// <summary>JS <c>d3.select()</c> (undefined): a selection of one missing element.</summary>
    public static D3Net.Selection Select() => Select((DomEventTarget?)null);
}
