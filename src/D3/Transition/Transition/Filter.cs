// Port of d3-transition/src/transition/filter.js
using System.Runtime.CompilerServices;

namespace D3Net;

public partial class Transition
{
    /// <summary>
    /// Keeps the selected elements matching the CSS <paramref name="selector"/> and returns a transition with the same
    /// name and id on them (transition.filter(selector)). JS <c>filter(null)</c> matches the selector "null".
    /// </summary>
    [OverloadResolutionPriority(1)]
    public Transition Filter(string? selector)
    {
        var matcher = D3.Matcher(selector ?? "null");
        return Filter((node, d, i, nodes) => matcher(node, d, i, nodes));
    }

    /// <summary>Keeps the selected nodes for which <paramref name="match"/> is truthy (transition.filter(function)).</summary>
    public Transition Filter(SelectionFn<object?> match)
    {
        int m = _groups.Length;
        var subgroups = new DomEventTarget?[m][];
        for (int j = 0; j < m; ++j)
        {
            var group = _groups[j];
            var subgroup = new List<DomEventTarget?>();
            for (int i = 0, n = group.Length; i < n; ++i)
            {
                var node = group[i];
                if (node != null && Js.Truthy(match(node, node.Datum, i, group)))
                {
                    subgroup.Add(node);
                }
            }
            subgroups[j] = [.. subgroup];
        }

        return new Transition(subgroups, _parents, _name, _id);
    }

    /// <summary>transition.filter with a <c>d =&gt; …</c> predicate.</summary>
    public Transition Filter(Func<object?, object?> match) => Filter(SelectionFns.Of(match));

    /// <summary>transition.filter with a <c>(d, i) =&gt; …</c> predicate.</summary>
    public Transition Filter(Func<object?, int, object?> match) => Filter(SelectionFns.Of(match));

    /// <summary>transition.filter with a typed datum.</summary>
    public Transition Filter<T>(Func<T, object?> match) => Filter(SelectionFns.Of(match));

    /// <summary>transition.filter with a typed datum and index.</summary>
    public Transition Filter<T>(Func<T, int, object?> match) => Filter(SelectionFns.Of(match));
}
