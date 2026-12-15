// Port of d3-transition/src/transition/index.js
using System.Collections;

namespace D3Net;

/// <summary>
/// A transition (d3-transition's <c>Transition</c>): a selection-like set of grouped nodes plus a transition name and
/// id. The per-node timing, tweens and listeners live in each node's schedule (<see cref="TransitionSchedules"/>),
/// driven by the d3-timer queue of <see cref="TimerScheduler.Default"/>.
/// <para>
/// The API mirrors <see cref="Selection"/>: the same callback shapes (<see cref="SelectionFn{TResult}"/>
/// <c>(node, d, i, nodes)</c>, or <c>d =&gt; …</c>, <c>(d, i) =&gt; …</c>, typed <c>(T d) =&gt; …</c>), constants as
/// <c>object?</c> (null removes) and a delegate passed as <c>object?</c> treated as a function. <c>select</c>,
/// <c>selectAll</c>, <c>filter</c>, <c>merge</c>, <c>selection</c> and <c>transition</c> are transition-specific;
/// <c>selectChild</c>, <c>selectChildren</c>, <c>call</c>, <c>nodes</c>, <c>node</c>, <c>size</c>, <c>empty</c>,
/// <c>each</c> and iteration behave as in d3-selection. <c>transition.transition()</c> is the extension method
/// <see cref="TransitionExtensions.Transition(D3Net.Transition)"/> (C# forbids a method named like its class).
/// </para>
/// </summary>
public partial class Transition : IEnumerable<DomEventTarget>, ISelectionSource
{
    private static int id;

    internal readonly DomEventTarget?[][] _groups;
    internal readonly DomEventTarget?[] _parents;
    internal readonly string? _name;
    internal readonly int _id;

    /// <summary>Creates a transition (JS <c>new Transition(groups, parents, name, id)</c>).</summary>
    public Transition(DomEventTarget?[][] groups, DomEventTarget?[] parents, string? name, int id)
    {
        _groups = groups;
        _parents = parents;
        _name = name;
        _id = id;
    }

    /// <summary>The groups (JS <c>_groups</c>).</summary>
    public IReadOnlyList<IReadOnlyList<DomEventTarget?>> Groups => _groups;

    /// <summary>The parents of the groups (JS <c>_parents</c>).</summary>
    public IReadOnlyList<DomEventTarget?> Parents => _parents;

    /// <summary>The transition name (JS <c>_name</c>; null for the default name).</summary>
    public string? Name => _name;

    /// <summary>The transition id (JS <c>_id</c>), unique and increasing.</summary>
    public int Id => _id;

    /// <summary>JS <c>newId()</c>: the next transition id.</summary>
    internal static int NewId() => Interlocked.Increment(ref id);

    // The d3-selection methods transition.prototype borrows run with `this` = the transition; in C# they run on a
    // selection over the same groups and parents.
    private D3Net.Selection AsSelection() => new(_groups, _parents);

    /// <summary>
    /// For each selected element, selects the first child element (matching <paramref name="match"/> when given) and
    /// returns a transition on the result (transition.selectChild, i.e. selection.selectChild with this transition's
    /// <see cref="Select(SelectionFn{DomEventTarget?})"/>).
    /// </summary>
    public Transition SelectChild(string? match = null) => Select(D3Net.Selection.SelectChildFn(match));

    /// <summary>transition.selectChild(function): the first child for which <paramref name="match"/> is truthy.</summary>
    public Transition SelectChild(Func<DomElement, object?> match) => SelectChild((c, _, _) => match(c));

    /// <summary>transition.selectChild(function) with (child, index, children).</summary>
    public Transition SelectChild(Func<DomElement, int, IReadOnlyList<DomElement>, object?> match) =>
        Select(D3Net.Selection.SelectChildFn(match));

    /// <summary>
    /// For each selected element, selects its child elements (matching <paramref name="match"/> when given) and returns
    /// a transition on the result (transition.selectChildren).
    /// </summary>
    public Transition SelectChildren(string? match = null) => SelectAll(D3Net.Selection.SelectChildrenFn(match));

    /// <summary>transition.selectChildren(function): the children for which <paramref name="match"/> is truthy.</summary>
    public Transition SelectChildren(Func<DomElement, object?> match) => SelectChildren((c, _, _) => match(c));

    /// <summary>transition.selectChildren(function) with (child, index, children).</summary>
    public Transition SelectChildren(Func<DomElement, int, IReadOnlyList<DomElement>, object?> match) =>
        SelectAll(D3Net.Selection.SelectChildrenFn(match));

    /// <summary>Calls <paramref name="callback"/> with this transition and returns this transition (transition.call).</summary>
    public Transition Call(Action<Transition> callback)
    {
        callback(this);
        return this;
    }

    /// <summary>transition.call(f, a).</summary>
    public Transition Call<T1>(Action<Transition, T1> callback, T1 a)
    {
        callback(this, a);
        return this;
    }

    /// <summary>transition.call(f, a, b).</summary>
    public Transition Call<T1, T2>(Action<Transition, T1, T2> callback, T1 a, T2 b)
    {
        callback(this, a, b);
        return this;
    }

    /// <summary>transition.call(f, a, b, c).</summary>
    public Transition Call<T1, T2, T3>(Action<Transition, T1, T2, T3> callback, T1 a, T2 b, T3 c)
    {
        callback(this, a, b, c);
        return this;
    }

    /// <summary>transition.call(f, ...args) with untyped extra arguments.</summary>
    public Transition Call(Action<Transition, object?[]> callback, params object?[] args)
    {
        callback(this, args);
        return this;
    }

    /// <summary>transition.call(component): applies a reusable component (e.g. an axis) to this transition.</summary>
    public Transition Call(ITransitionCallable component)
    {
        component.Invoke(this);
        return this;
    }

    /// <summary>All non-null nodes in order (transition.nodes, the same as selection.nodes).</summary>
    public List<DomEventTarget> Nodes() => AsSelection().Nodes();

    /// <summary>The first non-null node, or null (transition.node, the same as selection.node).</summary>
    public DomEventTarget? Node() => AsSelection().Node();

    /// <summary>The first non-null node as <typeparamref name="T"/>, or null.</summary>
    public T? Node<T>() where T : DomEventTarget => Node() as T;

    /// <summary>The number of non-null nodes (transition.size, the same as selection.size).</summary>
    public int Size() => AsSelection().Size();

    /// <summary>Whether the transition contains no (non-null) nodes (transition.empty, the same as selection.empty).</summary>
    public bool Empty() => AsSelection().Empty();

    /// <summary>Calls <paramref name="callback"/> for each selected node, in order (transition.each, the same as selection.each).</summary>
    public Transition Each(SelectionAction callback)
    {
        AsSelection().Each(callback);
        return this;
    }

    /// <summary>transition.each with a <c>d =&gt; …</c> callback.</summary>
    public Transition Each(Action<object?> callback) => Each(SelectionFns.OfAction(callback));

    /// <summary>transition.each with a <c>(d, i) =&gt; …</c> callback.</summary>
    public Transition Each(Action<object?, int> callback) => Each(SelectionFns.OfAction(callback));

    /// <summary>transition.each with a typed datum.</summary>
    public Transition Each<T>(Action<T> callback) => Each((n, d, i, g) => callback(SelectionFns.As<T>(d)));

    /// <summary>transition.each with a typed datum and index.</summary>
    public Transition Each<T>(Action<T, int> callback) => Each((n, d, i, g) => callback(SelectionFns.As<T>(d), i));

    /// <summary>transition.each with a callback that ignores its arguments.</summary>
    public Transition Each(Action callback) => Each((n, d, i, g) => callback());

    /// <summary>Iterates over the non-null nodes in order (transition[Symbol.iterator]).</summary>
    public IEnumerator<DomEventTarget> GetEnumerator() => AsSelection().GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

public static partial class D3
{
    /// <summary>
    /// Returns a new transition on the root element, <c>document.documentElement</c>, with the specified
    /// <paramref name="name"/> (d3.transition([name]), equivalent to <c>D3.Selection().Transition(name)</c>).
    /// </summary>
    [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
    public static D3Net.Transition Transition(string? name = null) => Selection().Transition(name);

    /// <summary>
    /// d3.transition(transition): a transition on the root element inheriting the id, name and timing of
    /// <paramref name="transition"/>.
    /// </summary>
    public static D3Net.Transition Transition(D3Net.Transition transition) => Selection().Transition(transition);

    /// <summary>d3.transition(name) with a name coerced like JS <c>name + ""</c> (or a transition to inherit from).</summary>
    public static D3Net.Transition Transition(object? name) => Selection().Transition(name);
}
