// Port of d3-selection/src/selection/lower.js
namespace D3Net;

public partial class Selection
{
    private static void LowerOne(DomEventTarget that, object? d, int i, IReadOnlyList<DomEventTarget?> nodes)
    {
        var node = (DomNode)that;
        if (node.PreviousSibling != null) node.ParentNode!.InsertBefore(node, node.ParentNode.FirstChild);
    }

    /// <summary>Moves each selected element to be the first child of its parent (selection.lower).</summary>
    public Selection Lower() => Each(LowerOne);
}
