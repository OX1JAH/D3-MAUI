// Port of d3-transition/src/selection/index.js
namespace D3Net;

// JS: selection.prototype.interrupt = selection_interrupt; selection.prototype.transition = selection_transition;
// In C# the two methods are added to Selection through this partial class (Selection/Interrupt.cs and
// Selection/Transition.cs). This file also exposes the child selectors of selection.selectChild/selectChildren,
// which transition.prototype borrows (they call the transition's select/selectAll).
public partial class Selection
{
    /// <summary>The selector function of selection.selectChild(match) (JS <c>childFirst</c>/<c>childFind</c>).</summary>
    internal static SelectionFn<DomEventTarget?> SelectChildFn(string? match) =>
        match == null ? ChildFirst : ChildFind(SelectionMatcher.ChildMatcher(match));

    /// <summary>The selector function of selection.selectChild(function).</summary>
    internal static SelectionFn<DomEventTarget?> SelectChildFn(Func<DomElement, int, IReadOnlyList<DomElement>, object?> match) =>
        ChildFind(match);

    /// <summary>The selector function of selection.selectChildren(match) (JS <c>children</c>/<c>childrenFilter</c>).</summary>
    internal static SelectionFn<IEnumerable<DomEventTarget?>?> SelectChildrenFn(string? match) =>
        match == null ? Children : ChildrenFilter(SelectionMatcher.ChildMatcher(match));

    /// <summary>The selector function of selection.selectChildren(function).</summary>
    internal static SelectionFn<IEnumerable<DomEventTarget?>?> SelectChildrenFn(Func<DomElement, int, IReadOnlyList<DomElement>, object?> match) =>
        ChildrenFilter(match);
}
