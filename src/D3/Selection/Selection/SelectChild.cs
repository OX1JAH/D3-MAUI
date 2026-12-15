// Port of d3-selection/src/selection/selectChild.js
namespace D3Net;

public partial class Selection
{
    private static SelectionFn<DomEventTarget?> ChildFind(Func<DomElement, int, IReadOnlyList<DomElement>, object?> match) =>
        (that, _, _, _) =>
        {
            var children = ((DomParentNode)that).Children;
            for (int k = 0; k < children.Count; k++)
                if (Js.Truthy(match(children[k], k, children))) return children[k];
            return null;
        };

    private static DomEventTarget? ChildFirst(DomEventTarget that, object? d, int i, IReadOnlyList<DomEventTarget?> nodes) =>
        ((DomParentNode)that).FirstElementChild;

    /// <summary>
    /// For each selected node, selects the first element child (matching <paramref name="match"/> when given)
    /// (selection.selectChild).
    /// </summary>
    public Selection SelectChild(string? match = null) =>
        Select(match == null ? ChildFirst : ChildFind(SelectionMatcher.ChildMatcher(match)));

    /// <summary>For each selected node, selects the first element child for which <paramref name="match"/> is truthy.</summary>
    public Selection SelectChild(Func<DomElement, object?> match) => SelectChild((c, _, _) => match(c));

    /// <summary>For each selected node, selects the first child for which <paramref name="match"/>(child, index, children) is truthy.</summary>
    public Selection SelectChild(Func<DomElement, int, IReadOnlyList<DomElement>, object?> match) => Select(ChildFind(match));
}
