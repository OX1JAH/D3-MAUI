// Port of d3-selection/src/selection/node.js
namespace D3Net;

public partial class Selection
{
    /// <summary>The first non-null node, or null (selection.node).</summary>
    public DomEventTarget? Node()
    {
        for (int j = 0, m = _groups.Length; j < m; ++j)
        {
            var group = _groups[j];
            for (int i = 0, n = group.Length; i < n; ++i)
            {
                var node = group[i];
                if (node != null) return node;
            }
        }
        return null;
    }

    /// <summary>The first non-null node as <typeparamref name="T"/> (e.g. <c>Node&lt;DomSvgSvgElement&gt;()</c>), or null.</summary>
    public T? Node<T>() where T : DomEventTarget => Node() as T;
}
