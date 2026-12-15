// Port of d3-selection/src/selection/selectAll.js
using System.Runtime.CompilerServices;

namespace D3Net;

public partial class Selection
{
    private static SelectionFn<DomEventTarget?[]> ArrayAll(SelectionFn<IEnumerable<DomEventTarget?>?> select) =>
        (node, d, i, group) => SelectionArray.Array(select(node, d, i, group));

    /// <summary>
    /// For each selected node, selects all descendants matching <paramref name="selector"/> (selection.selectAll).
    /// The result is grouped by the originating nodes, which become the parents; data does not propagate.
    /// </summary>
    [OverloadResolutionPriority(1)]
    public Selection SelectAll(string? selector) => SelectAllCore(SelectorAllArray(selector));

    /// <summary>JS <c>selection.selectAll()</c> (undefined selector): empty groups.</summary>
    public Selection SelectAll() => SelectAll((string?)null);

    /// <summary>For each selected node, selects the nodes returned by <paramref name="select"/> (selection.selectAll(function)).</summary>
    public Selection SelectAll(SelectionFn<IEnumerable<DomEventTarget?>?> select) => SelectAllCore(ArrayAll(select));

    private static SelectionFn<DomEventTarget?[]> SelectorAllArray(string? selector)
    {
        var f = D3.SelectorAll(selector);
        return (node, d, i, group) => SelectionArray.Array(f(node, d, i, group));
    }

    private Selection SelectAllCore(SelectionFn<DomEventTarget?[]> select)
    {
        var subgroups = new List<DomEventTarget?[]>();
        var parents = new List<DomEventTarget?>();
        for (int j = 0, m = _groups.Length; j < m; ++j)
        {
            var group = _groups[j];
            for (int i = 0, n = group.Length; i < n; ++i)
            {
                var node = group[i];
                if (node != null)
                {
                    subgroups.Add(select(node, node.Datum, i, group));
                    parents.Add(node);
                }
            }
        }
        return new Selection(subgroups.ToArray(), parents.ToArray());
    }
}
