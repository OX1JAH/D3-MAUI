// Port of d3-selection/src/selection/order.js
namespace D3Net;

public partial class Selection
{
    /// <summary>
    /// Re-inserts the selected elements into the document so that their order matches the selection order within each
    /// group (selection.order).
    /// </summary>
    public Selection Order()
    {
        for (int j = -1, m = _groups.Length; ++j < m;)
        {
            var group = _groups[j];
            int i = group.Length - 1;
            DomEventTarget? next = i >= 0 ? group[i] : null, node;
            while (--i >= 0)
            {
                if ((node = group[i]) != null)
                {
                    if (next != null && (((DomNode)node).CompareDocumentPosition((DomNode)next) ^ 4) != 0)
                        ((DomNode)next).ParentNode!.InsertBefore((DomNode)node, (DomNode)next);
                    next = node;
                }
            }
        }
        return this;
    }
}
