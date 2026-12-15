// Port of d3-selection/src/selection/index.js
using System.Collections;

namespace D3Net;

/// <summary>
/// A selection (d3-selection's <c>Selection</c>): groups of nodes (with <c>null</c> for missing nodes) and, for each
/// group, its parent node. All D3 selection methods are here, one C# file per JS file (<c>Selection/*.cs</c>), and
/// later modules add more through <c>partial class Selection</c> (d3-transition adds <c>Transition()</c> and
/// <c>Interrupt()</c>), the C# form of extending <c>selection.prototype</c>.
/// <para>
/// <b>Callbacks.</b> Every JS value function <c>function(d, i, nodes) { this }</c> can be passed as the full
/// <see cref="SelectionFn{TResult}"/> <c>(node, d, i, nodes) =&gt; …</c> (node = JS <c>this</c>), or more briefly as
/// <c>d =&gt; …</c>, <c>(d, i) =&gt; …</c>, or with a typed datum <c>(Item d) =&gt; …</c> / <c>(Item d, int i) =&gt; …</c>.
/// Constant values are passed as <c>object?</c>; a <c>null</c> constant removes (JS <c>null</c>/<c>undefined</c>); a
/// delegate passed as <c>object?</c> is treated as a function (JS <c>typeof value === "function"</c>). Values written
/// to attributes, styles and text are converted to strings exactly like JS <c>String(value)</c>.
/// </para>
/// </summary>
public partial class Selection : IEnumerable<DomEventTarget>, ISelectionSource
{
    /// <summary>JS <c>root = [null]</c>: the parents of a top-level selection.</summary>
    internal static readonly DomEventTarget?[] Root = [null];

    internal DomEventTarget?[][] _groups;
    internal DomEventTarget?[] _parents;
    internal DomEventTarget?[][]? _enter;
    internal DomEventTarget?[][]? _exit;

    /// <summary>Creates a selection from groups and their parents (JS <c>new Selection(groups, parents)</c>).</summary>
    public Selection(DomEventTarget?[][] groups, DomEventTarget?[] parents)
    {
        _groups = groups;
        _parents = parents;
    }

    /// <summary>The groups (JS <c>_groups</c>): one array per parent; <c>null</c> marks a missing node.</summary>
    public IReadOnlyList<IReadOnlyList<DomEventTarget?>> Groups => _groups;

    /// <summary>The parent of each group (JS <c>_parents</c>; <c>null</c> for top-level selections).</summary>
    public IReadOnlyList<DomEventTarget?> Parents => _parents;

    /// <summary>JS <c>selection.selection()</c>: returns this selection.</summary>
    Selection ISelectionSource.Selection() => this;

    /// <summary>Iterates over the non-null nodes in order (JS <c>selection[Symbol.iterator]</c>).</summary>
    public IEnumerator<DomEventTarget> GetEnumerator() => Iterator().GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

public static partial class D3
{
    /// <summary>Selects the root element of the global document (d3.selection()); the extension point for selections.</summary>
    public static D3Net.Selection Selection() => new([[Document.DocumentElement]], D3Net.Selection.Root);
}
