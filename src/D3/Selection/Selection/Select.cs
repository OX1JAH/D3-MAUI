// Port of d3-selection/src/selection/select.js
using System.Runtime.CompilerServices;

namespace D3Net;

public partial class Selection
{
    /// <summary>
    /// For each selected node, selects the first descendant matching <paramref name="selector"/> (selection.select).
    /// The new selection keeps the grouping and parents; data propagates from each node to its selected descendant.
    /// A null selector selects nothing.
    /// </summary>
    [OverloadResolutionPriority(1)]
    public Selection Select(string? selector) => Select(D3.Selector(selector));

    /// <summary>
    /// For each selected node, selects the node returned by <paramref name="select"/> (selection.select(function)),
    /// propagating the datum to it if the originating node has one.
    /// </summary>
    public Selection Select(SelectionFn<DomEventTarget?> select)
    {
        int m = _groups.Length;
        var subgroups = new DomEventTarget?[m][];
        for (int j = 0; j < m; ++j)
        {
            var group = _groups[j];
            int n = group.Length;
            var subgroup = subgroups[j] = new DomEventTarget?[n];
            for (int i = 0; i < n; ++i)
            {
                DomEventTarget? node, subnode;
                if ((node = group[i]) != null && (subnode = select(node, node.Datum, i, group)) != null)
                {
                    if (node.HasDatum) subnode.Datum = node.Datum;
                    subgroup[i] = subnode;
                }
            }
        }
        return new Selection(subgroups, _parents);
    }
}
