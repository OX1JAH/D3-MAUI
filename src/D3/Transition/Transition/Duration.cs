// Port of d3-transition/src/transition/duration.js
using System.Runtime.CompilerServices;

namespace D3Net;

public partial class Transition
{
    private static SelectionAction DurationFunction(int id, SelectionFn<object?> value) =>
        (that, d, i, nodes) => TransitionScheduler.Set(that, id).Duration = InterpolateValue.ToNumber(value(that, d, i, nodes));

    private static SelectionAction DurationConstant(int id, double value) =>
        (that, _, _, _) => TransitionScheduler.Set(that, id).Duration = value;

    /// <summary>Returns the duration of the first (non-null) element, in milliseconds (transition.duration()).</summary>
    public double Duration() => TransitionScheduler.Get(TransitionFns.NodeOrThrow(this), _id).Duration;

    /// <summary>
    /// Sets the transition duration of every selected element to <paramref name="value"/> milliseconds
    /// (transition.duration(value)). Must be called before the transition starts running, otherwise it throws
    /// "too late; already running".
    /// </summary>
    public Transition Duration(double value) => Each(DurationConstant(_id, value));

    /// <summary>
    /// transition.duration(value) with a dynamically typed value: a delegate is a value function; anything else is coerced
    /// to a number like JS <c>+value</c> (C# null, i.e. JS undefined, gives NaN).
    /// </summary>
    public Transition Duration(object? value) =>
        SelectionFns.TryFunction(value, out var fn) ? Each(DurationFunction(_id, fn)) : Each(DurationConstant(_id, InterpolateValue.ToNumber(value)));

    /// <summary>
    /// transition.duration(function): each element's duration is <paramref name="value"/>(node, d, i, nodes), coerced to a
    /// number like JS <c>+value</c>, evaluated immediately.
    /// </summary>
    [OverloadResolutionPriority(1)]
    public Transition Duration(SelectionFn<object?>? value) => value is null ? Duration((object?)null) : Each(DurationFunction(_id, value));

    /// <summary>transition.duration(d =&gt; …).</summary>
    public Transition Duration(Func<object?, object?> value) => Each(DurationFunction(_id, SelectionFns.Of(value)));

    /// <summary>transition.duration((d, i) =&gt; …).</summary>
    public Transition Duration(Func<object?, int, object?> value) => Each(DurationFunction(_id, SelectionFns.Of(value)));

    /// <summary>transition.duration((T d) =&gt; …) with a typed datum.</summary>
    public Transition Duration<T>(Func<T, object?> value) => Each(DurationFunction(_id, SelectionFns.Of(value)));

    /// <summary>transition.duration((T d, int i) =&gt; …) with a typed datum.</summary>
    public Transition Duration<T>(Func<T, int, object?> value) => Each(DurationFunction(_id, SelectionFns.Of(value)));
}
