// Port of d3-selection/src/selection/merge.js
namespace D3Net;

public partial class Selection
{
    /// <summary>
    /// Merges this selection with <paramref name="context"/> (a selection or a transition): each missing node of this
    /// selection is filled from the other at the same position (selection.merge). The result has this selection's
    /// groups count and parents.
    /// </summary>
    public Selection Merge(ISelectionSource context)
    {
        var selection = context.Selection();
        DomEventTarget?[][] groups0 = _groups, groups1 = selection._groups;
        int m0 = groups0.Length, m1 = groups1.Length, m = Math.Min(m0, m1), j = 0;
        var merges = new DomEventTarget?[m0][];
        for (; j < m; ++j)
        {
            DomEventTarget?[] group0 = groups0[j], group1 = groups1[j];
            int n = group0.Length;
            var merge = merges[j] = new DomEventTarget?[n];
            for (int i = 0; i < n; ++i)
            {
                var node = group0[i] ?? (i < group1.Length ? group1[i] : null);
                if (node != null) merge[i] = node;
            }
        }
        for (; j < m0; ++j) merges[j] = groups0[j];
        return new Selection(merges, _parents);
    }
}
