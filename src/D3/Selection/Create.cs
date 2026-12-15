// Port of d3-selection/src/create.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Creates a detached element with the given (possibly namespace-prefixed) name and returns a selection of it
    /// (d3.create). The element is created by the global <see cref="Document"/>'s root, so <c>"svg"</c> is an SVG
    /// element and <c>"div"</c> an HTML element.
    /// </summary>
    public static D3Net.Selection Create(string name) =>
        Select(Creator(name)(Document.DocumentElement!, null, 0, System.Array.Empty<DomEventTarget?>()));
}
