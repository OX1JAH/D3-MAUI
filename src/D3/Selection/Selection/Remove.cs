// Port of d3-selection/src/selection/remove.js
namespace D3Net;

public partial class Selection
{
    private static void RemoveOne(DomEventTarget that, object? d, int i, IReadOnlyList<DomEventTarget?> nodes)
    {
        var node = (DomNode)that;
        var parent = node.ParentNode;
        if (parent != null) parent.RemoveChild(node);
    }

    /// <summary>Removes the selected elements from the document (selection.remove); returns this selection.</summary>
    public Selection Remove() => Each(RemoveOne);
}
