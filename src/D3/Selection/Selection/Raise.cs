// Port of d3-selection/src/selection/raise.js
namespace D3Net;

public partial class Selection
{
    private static void RaiseOne(DomEventTarget that, object? d, int i, IReadOnlyList<DomEventTarget?> nodes)
    {
        var node = (DomNode)that;
        if (node.NextSibling != null) node.ParentNode!.AppendChild(node);
    }

    /// <summary>Moves each selected element to be the last child of its parent (selection.raise).</summary>
    public Selection Raise() => Each(RaiseOne);
}
