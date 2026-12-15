// Port of d3-transition/src/transition/delay.js
using System.Runtime.CompilerServices;

namespace D3Net;

public partial class Transition
{
    private static SelectionAction DelayFunction(int id, SelectionFn<object?> value) =>
        (that, d, i, nodes) => TransitionScheduler.Init(that, id).Delay = InterpolateValue.ToNumber(value(that, d, i, nodes));

    private static SelectionAction DelayConstant(int id, double value) =>
        (that, _, _, _) => TransitionScheduler.Init(that, id).Delay = value;

    /// <summary>Returns the delay of the first (non-null) element, in milliseconds (transition.delay()).</summary>
    public double Delay() => TransitionScheduler.Get(TransitionFns.NodeOrThrow(this), _id).Delay;

    /// <summary>
    /// Sets the transition delay of every selected element to <paramref name="value"/> milliseconds
    /// (transition.delay(value)). Must be called before the transition is scheduled (in the frame it is created), otherwise it throws
    /// "too late; already scheduled".
    /// </summary>
    public Transition Delay(double value) => Each(DelayConstant(_id, value));

    /// <summary>
    /// transition.delay(value) with a dynamically typed value: a delegate is a value function; anything else is coerced
    /// to a number like JS <c>+value</c> (C# null, i.e. JS undefined, gives NaN).
    /// </summary>
    public Transition Delay(object? value) =>
        SelectionFns.TryFunction(value, out var fn) ? Each(DelayFunction(_id, fn)) : Each(DelayConstant(_id, InterpolateValue.ToNumber(value)));

    /// <summary>
    /// transition.delay(function): each element's delay is <paramref name="value"/>(node, d, i, nodes), coerced to a
    /// number like JS <c>+value</c>, evaluated immediately.
    /// </summary>
    [OverloadResolutionPriority(1)]
    public Transition Delay(SelectionFn<object?>? value) => value is null ? Delay((object?)null) : Each(DelayFunction(_id, value));

    /// <summary>transition.delay(d =&gt; …).</summary>
    public Transition Delay(Func<object?, object?> value) => Each(DelayFunction(_id, SelectionFns.Of(value)));

    /// <summary>transition.delay((d, i) =&gt; …).</summary>
    public Transition Delay(Func<object?, int, object?> value) => Each(DelayFunction(_id, SelectionFns.Of(value)));

    /// <summary>transition.delay((T d) =&gt; …) with a typed datum.</summary>
    public Transition Delay<T>(Func<T, object?> value) => Each(DelayFunction(_id, SelectionFns.Of(value)));

    /// <summary>transition.delay((T d, int i) =&gt; …) with a typed datum.</summary>
    public Transition Delay<T>(Func<T, int, object?> value) => Each(DelayFunction(_id, SelectionFns.Of(value)));
}
