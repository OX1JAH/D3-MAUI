// Port of d3-transition/src/transition/tween.js
using System.Runtime.CompilerServices;

namespace D3Net;

public partial class Transition
{
    private static SelectionAction TweenRemove(int id, string name)
    {
        TransitionTween[]? tween0 = null, tween1 = null;
        return (that, _, _, _) =>
        {
            var schedule = TransitionScheduler.Set(that, id);
            var tween = schedule.Tween;

            // If this node shared tween with the previous node,
            // just assign the updated shared tween and we’re done!
            // Otherwise, copy-on-write.
            if (!ReferenceEquals(tween, tween0))
            {
                tween1 = tween0 = tween;
                for (int i = 0, n = tween1.Length; i < n; ++i)
                {
                    if (tween1[i].Name == name)
                    {
                        var copy = new List<TransitionTween>(tween1);
                        copy.RemoveAt(i);
                        tween1 = [.. copy];
                        break;
                    }
                }
            }

            schedule.Tween = tween1!;
        };
    }

    private static SelectionAction TweenFunction(int id, string name, Delegate original, SelectionFn<object?> value)
    {
        TransitionTween[]? tween0 = null, tween1 = null;
        return (that, _, _, _) =>
        {
            var schedule = TransitionScheduler.Set(that, id);
            var tween = schedule.Tween;

            // If this node shared tween with the previous node,
            // just assign the updated shared tween and we’re done!
            // Otherwise, copy-on-write.
            if (!ReferenceEquals(tween, tween0))
            {
                tween1 = (TransitionTween[])(tween0 = tween).Clone();
                var t = new TransitionTween(name, original, value);
                int i, n;
                for (i = 0, n = tween1.Length; i < n; ++i)
                {
                    if (tween1[i].Name == name)
                    {
                        tween1[i] = t;
                        break;
                    }
                }
                if (i == n) tween1 = [.. tween1, t];
            }

            schedule.Tween = tween1!;
        };
    }

    /// <summary>
    /// Returns the tween factory with the specified <paramref name="name"/> on the first (non-null) element, as it was
    /// registered, or null (transition.tween(name)).
    /// </summary>
    public Delegate? Tween(string name)
    {
        var tween = TransitionScheduler.Get(TransitionFns.NodeOrThrow(this), _id).Tween;
        for (int i = 0, n = tween.Length; i < n; ++i)
        {
            var t = tween[i];
            if (t.Name == name) return t.Value;
        }
        return null;
    }

    /// <summary>transition.tween(name) with a name coerced like JS <c>name + ""</c>.</summary>
    public Delegate? Tween(object name) => Tween(Js.ToJsString(name));

    /// <summary>
    /// Registers the tween factory <paramref name="value"/> under <paramref name="name"/> on every selected element,
    /// replacing any tween with the same name (transition.tween(name, value)); null removes the tween. When the
    /// transition starts, the factory is called for each element with JS <c>this</c> = the element, d, i and the group
    /// (here as a <see cref="SelectionFn{TResult}"/>, or a shorter delegate); it returns the tween function, called on
    /// every tick with the eased time t (an <c>Action&lt;double&gt;</c> or <c>Action&lt;DomEventTarget, double&gt;</c>),
    /// or null for no tween. Throws if <paramref name="value"/> is neither null nor a delegate.
    /// </summary>
    public Transition Tween(string name, object? value)
    {
        if (value == null) return Each(TweenRemove(_id, name));
        if (value is not Delegate d) throw new ArgumentException(string.Empty);
        return TweenCore(name, d, TransitionFns.Factory(d));
    }

    /// <summary>transition.tween(name, value) with the full factory shape <c>(node, d, i, nodes) =&gt; tween</c>; null removes.</summary>
    [OverloadResolutionPriority(1)]
    public Transition Tween(string name, SelectionFn<object?>? value) =>
        value == null ? Each(TweenRemove(_id, name)) : TweenCore(name, value, value);

    /// <summary>transition.tween(name, () =&gt; t =&gt; …).</summary>
    public Transition Tween(string name, Func<Action<double>?>? value) =>
        value == null ? Each(TweenRemove(_id, name)) : TweenCore(name, value, (_, _, _, _) => value());

    /// <summary>transition.tween(name, d =&gt; t =&gt; …).</summary>
    public Transition Tween(string name, Func<object?, Action<double>?>? value) =>
        value == null ? Each(TweenRemove(_id, name)) : TweenCore(name, value, (_, d, _, _) => value(d));

    /// <summary>transition.tween(name, (d, i) =&gt; t =&gt; …).</summary>
    public Transition Tween(string name, Func<object?, int, Action<double>?>? value) =>
        value == null ? Each(TweenRemove(_id, name)) : TweenCore(name, value, (_, d, i, _) => value(d, i));

    /// <summary>transition.tween(name, () =&gt; { … }): a factory with side effects only, returning no tween.</summary>
    public Transition Tween(string name, Action? value) =>
        value == null ? Each(TweenRemove(_id, name)) : TweenCore(name, value, TransitionFns.Factory(value));

    /// <summary>transition.tween(name, value) with a name coerced like JS <c>name + ""</c>.</summary>
    public Transition Tween(object name, object? value) => Tween(Js.ToJsString(name), value);

    internal Transition TweenCore(string name, Delegate original, SelectionFn<object?> value) =>
        Each(TweenFunction(_id, name, original, value));

    /// <summary>
    /// JS <c>tweenValue(transition, name, value)</c>: evaluates <paramref name="value"/> now for every selected node,
    /// stores the result in the node's schedule under <paramref name="name"/>, and returns the lookup function.
    /// </summary>
    internal static Func<DomEventTarget, object?> TweenValue(Transition transition, string name, SelectionFn<object?> value)
    {
        var id = transition._id;

        transition.Each((that, d, i, nodes) =>
        {
            var schedule = TransitionScheduler.Set(that, id);
            (schedule.Value ??= [])[name] = value(that, d, i, nodes);
        });

        return node => TransitionScheduler.Get(node, id).Value is { } values && values.TryGetValue(name, out var v) ? v : null;
    }
}
