// Port of d3-selection/src/selection/selectChildren.js
namespace D3Net;

public partial class Selection
{
    private static IEnumerable<DomEventTarget?>? Children(DomEventTarget that, object? d, int i, IReadOnlyList<DomEventTarget?> nodes) =>
        ((DomParentNode)that).Children.ToArray();

    private static SelectionFn<IEnumerable<DomEventTarget?>?> ChildrenFilter(Func<DomElement, int, IReadOnlyList<DomElement>, object?> match) =>
        (that, _, _, _) =>
        {
            var children = ((DomParentNode)that).Children;
            var result = new List<DomEventTarget?>();
            for (int k = 0; k < children.Count; k++)
                if (Js.Truthy(match(children[k], k, children))) result.Add(children[k]);
            return result;
        };

    /// <summary>
    /// For each selected node, selects its element children (matching <paramref name="match"/> when given)
    /// (selection.selectChildren).
    /// </summary>
    public Selection SelectChildren(string? match = null) =>
        SelectAll(match == null ? Children : ChildrenFilter(SelectionMatcher.ChildMatcher(match)));

    /// <summary>For each selected node, selects the element children for which <paramref name="match"/> is truthy.</summary>
    public Selection SelectChildren(Func<DomElement, object?> match) => SelectChildren((c, _, _) => match(c));

    /// <summary>For each selected node, selects the children for which <paramref name="match"/>(child, index, children) is truthy.</summary>
    public Selection SelectChildren(Func<DomElement, int, IReadOnlyList<DomElement>, object?> match) => SelectAll(ChildrenFilter(match));
}
