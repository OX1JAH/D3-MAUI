// Port of d3-transition/src/transition/selectAll.js
using System.Runtime.CompilerServices;

namespace D3Net;

public partial class Transition
{
    /// <summary>
    /// For each selected element, selects all descendants matching <paramref name="selector"/> and returns a transition
    /// on the result (grouped by the originating elements) with the same name and timing (transition.selectAll(selector)).
    /// </summary>
    [OverloadResolutionPriority(1)]
    public Transition SelectAll(string? selector) => SelectAll(D3.SelectorAll(selector));

    /// <summary>
    /// For each selected element, selects the nodes returned by <paramref name="select"/>(node, d, i, nodes) and
    /// schedules this transition on them, inheriting the element's timing (transition.selectAll(function)).
    /// </summary>
    public Transition SelectAll(SelectionFn<IEnumerable<DomEventTarget?>?> select)
    {
        var name = _name;
        var id = _id;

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
                    var result = select(node, node.Datum, i, group)
                        ?? throw new InvalidOperationException("Cannot read properties of null (reading 'length')");
                    var children = result as DomEventTarget?[] ?? [.. result];
                    var inherit = TransitionTiming.Of(TransitionScheduler.Get(node, id));
                    for (int k = 0, l = children.Length; k < l; ++k)
                    {
                        var child = children[k];
                        if (child != null)
                        {
                            TransitionScheduler.Schedule(child, name, id, k, children, inherit);
                        }
                    }
                    subgroups.Add(children);
                    parents.Add(node);
                }
            }
        }

        return new Transition([.. subgroups], [.. parents], name, id);
    }
}
