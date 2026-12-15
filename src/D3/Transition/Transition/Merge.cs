// Port of d3-transition/src/transition/merge.js
namespace D3Net;

public partial class Transition
{
    /// <summary>
    /// Merges this transition with <paramref name="transition"/>, which must have the same id (else throws): each
    /// missing node of this transition is filled from the other at the same position (transition.merge). The result
    /// has this transition's groups count, parents, name and id.
    /// </summary>
    public Transition Merge(Transition transition)
    {
        if (transition._id != _id) throw new ArgumentException(string.Empty);

        DomEventTarget?[][] groups0 = _groups, groups1 = transition._groups;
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

        for (; j < m0; ++j)
        {
            merges[j] = groups0[j];
        }

        return new Transition(merges, _parents, _name, _id);
    }
}
