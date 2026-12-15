// Port of d3-transition/src/transition/textTween.js
using System.Runtime.CompilerServices;

namespace D3Net;

public partial class Transition
{
    private static Action<DomEventTarget, double> TextInterpolate(object i)
    {
        var f = TransitionFns.Interpolator(i);
        return (that, t) =>
        {
            var v = f(that, t);
            that.SetProperty("textContent", v == null ? "" : Js.ToJsString(v));
        };
    }

    private static SelectionFn<object?> TextTweenFn(SelectionFn<object?> value, Delegate original)
    {
        object? t0 = null, i0 = null;
        SelectionFn<object?> tween = (that, d, i, nodes) =>
        {
            var i1 = value(that, d, i, nodes);
            if (!ReferenceEquals(i1, i0)) t0 = Js.Truthy(i0 = i1) ? TextInterpolate(i1!) : i1;
            return t0;
        };
        TransitionFns.SetValue(tween, original);
        return tween;
    }

    /// <summary>Returns the interpolator factory of the text tween, as it was registered, or null (transition.textTween()).</summary>
    public Delegate? TextTween() => TransitionFns.GetValue(Tween("text"));

    /// <summary>
    /// Registers a text tween (transition.textTween(factory)); null removes it. When the transition starts,
    /// <paramref name="value"/> is called for each element (JS <c>this</c>, d, i, nodes) and returns an interpolator or
    /// null; on every tick the text content is set to the interpolated value. Throws if <paramref name="value"/> is
    /// neither null nor a delegate.
    /// </summary>
    public Transition TextTween(object? value)
    {
        if (value == null) return Tween("text", (object?)null);
        if (value is not Delegate d) throw new ArgumentException(string.Empty);
        return TextTweenCore(d, TransitionFns.Factory(d));
    }

    /// <summary>transition.textTween((node, d, i, nodes) =&gt; interpolator); null removes.</summary>
    [OverloadResolutionPriority(1)]
    public Transition TextTween(SelectionFn<object?>? value) =>
        value == null ? TextTween((object?)null) : TextTweenCore(value, value);

    /// <summary>transition.textTween(() =&gt; interpolator).</summary>
    public Transition TextTween(Func<Func<double, object?>?>? value) =>
        value == null ? TextTween((object?)null) : TextTweenCore(value, (_, _, _, _) => value());

    /// <summary>transition.textTween(() =&gt; interpolator) for any interpolator type.</summary>
    public Transition TextTween(Func<object?>? value) =>
        value == null ? TextTween((object?)null) : TextTweenCore(value, (_, _, _, _) => value());

    /// <summary>transition.textTween(d =&gt; interpolator).</summary>
    public Transition TextTween(Func<object?, object?>? value) =>
        value == null ? TextTween((object?)null) : TextTweenCore(value, (_, d, _, _) => value(d));

    /// <summary>transition.textTween((d, i) =&gt; interpolator).</summary>
    public Transition TextTween(Func<object?, int, object?>? value) =>
        value == null ? TextTween((object?)null) : TextTweenCore(value, (_, d, i, _) => value(d, i));

    /// <summary>transition.textTween(() =&gt; { … }): a factory with side effects only, returning no interpolator.</summary>
    public Transition TextTween(Action? value) =>
        value == null ? TextTween((object?)null) : TextTweenCore(value, TransitionFns.Factory(value));

    private Transition TextTweenCore(Delegate original, SelectionFn<object?> value)
    {
        var tween = TextTweenFn(value, original);
        return TweenCore("text", tween, tween);
    }
}
