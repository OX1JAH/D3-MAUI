// Port of d3-transition/src/transition/select.js
using System.Runtime.CompilerServices;

namespace D3Net;

public partial class Transition
{
    /// <summary>
    /// For each selected element, selects the first descendant matching <paramref name="selector"/> and returns a
    /// transition on the result with the same name and timing (transition.select(selector)); data propagate as in
    /// selection.select.
    /// </summary>
    [OverloadResolutionPriority(1)]
    public Transition Select(string? selector) => Select(D3.Selector(selector));

    /// <summary>
    /// For each selected element, selects the node returned by <paramref name="select"/>(node, d, i, nodes) and
    /// schedules this transition on it, inheriting the element's timing (transition.select(function)).
    /// </summary>
    public Transition Select(SelectionFn<DomEventTarget?> select)
    {
        var name = _name;
        var id = _id;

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
                    TransitionScheduler.Schedule(subnode, name, id, i, subgroup, TransitionTiming.Of(TransitionScheduler.Get(node, id)));
                }
            }
        }

        return new Transition(subgroups, _parents, name, id);
    }
}
