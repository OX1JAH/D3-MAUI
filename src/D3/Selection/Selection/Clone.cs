// Port of d3-selection/src/selection/clone.js
namespace D3Net;

public partial class Selection
{
    private static DomEventTarget? CloneShallow(DomEventTarget that, object? d, int i, IReadOnlyList<DomEventTarget?> nodes)
    {
        var node = (DomNode)that;
        DomNode clone = node.CloneNode(false), parent = node.ParentNode!;
        return node.ParentNode != null ? parent.InsertBefore(clone, node.NextSibling) : clone;
    }

    private static DomEventTarget? CloneDeep(DomEventTarget that, object? d, int i, IReadOnlyList<DomEventTarget?> nodes)
    {
        var node = (DomNode)that;
        DomNode clone = node.CloneNode(true), parent = node.ParentNode!;
        return node.ParentNode != null ? parent.InsertBefore(clone, node.NextSibling) : clone;
    }

    /// <summary>
    /// Inserts a clone of each selected element immediately after it and returns a selection of the clones
    /// (selection.clone); <paramref name="deep"/> also clones the descendants. Data propagates to the clones.
    /// </summary>
    public Selection Clone(bool deep = false) => Select(deep ? CloneDeep : CloneShallow);
}
