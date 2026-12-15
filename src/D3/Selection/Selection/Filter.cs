// Port of d3-selection/src/selection/filter.js
using System.Runtime.CompilerServices;

namespace D3Net;

public partial class Selection
{
    /// <summary>
    /// Keeps the selected elements matching the CSS <paramref name="selector"/> (selection.filter). Groups are
    /// compacted (indexes are not preserved). JS <c>filter(null)</c> matches the selector "null".
    /// </summary>
    [OverloadResolutionPriority(1)]
    public Selection Filter(string? selector)
    {
        var matcher = D3.Matcher(selector ?? "null");
        return Filter((node, d, i, nodes) => matcher(node, d, i, nodes));
    }

    /// <summary>Keeps the selected nodes for which <paramref name="match"/> returns a truthy value (selection.filter(function)).</summary>
    public Selection Filter(SelectionFn<object?> match)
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
                if (node != null && Js.Truthy(match(node, node.Datum, i, group))) subgroup.Add(node);
            }
            subgroups[j] = subgroup.ToArray();
        }
        return new Selection(subgroups, _parents);
    }

    /// <summary>selection.filter with a <c>d =&gt; …</c> predicate.</summary>
    public Selection Filter(Func<object?, object?> match) => Filter(SelectionFns.Of(match));

    /// <summary>selection.filter with a <c>(d, i) =&gt; …</c> predicate.</summary>
    public Selection Filter(Func<object?, int, object?> match) => Filter(SelectionFns.Of(match));

    /// <summary>selection.filter with a typed datum.</summary>
    public Selection Filter<T>(Func<T, object?> match) => Filter(SelectionFns.Of(match));

    /// <summary>selection.filter with a typed datum and index.</summary>
    public Selection Filter<T>(Func<T, int, object?> match) => Filter(SelectionFns.Of(match));
}
