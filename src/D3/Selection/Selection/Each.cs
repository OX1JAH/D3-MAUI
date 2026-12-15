// Port of d3-selection/src/selection/each.js
namespace D3Net;

public partial class Selection
{
    /// <summary>Calls <paramref name="callback"/> for each selected node, in order (selection.each).</summary>
    public Selection Each(SelectionAction callback)
    {
        for (int j = 0, m = _groups.Length; j < m; ++j)
        {
            var group = _groups[j];
            for (int i = 0, n = group.Length; i < n; ++i)
            {
                var node = group[i];
                if (node != null) callback(node, node.Datum, i, group);
            }
        }
        return this;
    }

    /// <summary>selection.each with a <c>d =&gt; …</c> callback.</summary>
    public Selection Each(Action<object?> callback) => Each(SelectionFns.OfAction(callback));

    /// <summary>selection.each with a <c>(d, i) =&gt; …</c> callback.</summary>
    public Selection Each(Action<object?, int> callback) => Each(SelectionFns.OfAction(callback));

    /// <summary>selection.each with a typed datum.</summary>
    public Selection Each<T>(Action<T> callback) => Each((n, d, i, g) => callback(SelectionFns.As<T>(d)));

    /// <summary>selection.each with a typed datum and index.</summary>
    public Selection Each<T>(Action<T, int> callback) => Each((n, d, i, g) => callback(SelectionFns.As<T>(d), i));
}
