// Port of d3-transition/src/transition/styleTween.js
using System.Runtime.CompilerServices;

namespace D3Net;

public partial class Transition
{
    private static Action<DomEventTarget, double> StyleInterpolate(string name, object i, string priority)
    {
        var f = TransitionFns.Interpolator(i);
        return (that, t) =>
        {
            var v = f(that, t);
            S(that).SetProperty(name, v == null ? null : Js.ToJsString(v), priority);
        };
    }

    private static SelectionFn<object?> StyleTweenFn(string name, SelectionFn<object?> value, string priority, Delegate original)
    {
        object? t = null, i0 = null;
        SelectionFn<object?> tween = (that, d, i, nodes) =>
        {
            var i1 = value(that, d, i, nodes);
            if (!ReferenceEquals(i1, i0)) t = Js.Truthy(i0 = i1) ? StyleInterpolate(name, i1!, priority) : i1;
            return t;
        };
        TransitionFns.SetValue(tween, original);
        return tween;
    }

    /// <summary>
    /// Returns the interpolator factory of the style tween for <paramref name="name"/>, as it was registered, or null
    /// (transition.styleTween(name)).
    /// </summary>
    public Delegate? StyleTween(string name) => TransitionFns.GetValue(Tween("style." + name));

    /// <summary>transition.styleTween(name) with a name coerced like JS <c>name + ""</c>.</summary>
    public Delegate? StyleTween(object name) => StyleTween(Js.ToJsString(name));

    /// <summary>
    /// Registers a style tween for the style property <paramref name="name"/> (transition.styleTween(name, factory[,
    /// priority])); null removes it. When the transition starts, <paramref name="value"/> is called for each element
    /// (JS <c>this</c>, d, i, nodes) and returns an interpolator (a <c>Func&lt;double, T&gt;</c> of the eased time, or
    /// <c>Func&lt;DomEventTarget, double, object?&gt;</c>) or null; on every tick the property is set to the
    /// interpolated value with the given <paramref name="priority"/> (null or "important"). Throws if
    /// <paramref name="value"/> is neither null nor a delegate.
    /// </summary>
    public Transition StyleTween(string name, object? value, string? priority = null)
    {
        if (value == null) return Tween("style." + name, (object?)null);
        if (value is not Delegate d) throw new ArgumentException(string.Empty);
        return StyleTweenCore(name, d, TransitionFns.Factory(d), priority);
    }

    /// <summary>transition.styleTween(name, (node, d, i, nodes) =&gt; interpolator[, priority]); null removes.</summary>
    [OverloadResolutionPriority(1)]
    public Transition StyleTween(string name, SelectionFn<object?>? value, string? priority = null) =>
        value == null ? StyleTween(name, (object?)null) : StyleTweenCore(name, value, value, priority);

    /// <summary>transition.styleTween(name, () =&gt; interpolator[, priority]).</summary>
    public Transition StyleTween(string name, Func<Func<double, object?>?>? value, string? priority = null) =>
        value == null ? StyleTween(name, (object?)null) : StyleTweenCore(name, value, (_, _, _, _) => value(), priority);

    /// <summary>transition.styleTween(name, () =&gt; interpolator[, priority]) for any interpolator type.</summary>
    public Transition StyleTween(string name, Func<object?>? value, string? priority = null) =>
        value == null ? StyleTween(name, (object?)null) : StyleTweenCore(name, value, (_, _, _, _) => value(), priority);

    /// <summary>transition.styleTween(name, d =&gt; interpolator[, priority]).</summary>
    public Transition StyleTween(string name, Func<object?, object?>? value, string? priority = null) =>
        value == null ? StyleTween(name, (object?)null) : StyleTweenCore(name, value, (_, d, _, _) => value(d), priority);

    /// <summary>transition.styleTween(name, (d, i) =&gt; interpolator[, priority]).</summary>
    public Transition StyleTween(string name, Func<object?, int, object?>? value, string? priority = null) =>
        value == null ? StyleTween(name, (object?)null) : StyleTweenCore(name, value, (_, d, i, _) => value(d, i), priority);

    /// <summary>transition.styleTween(name, () =&gt; { … }): a factory with side effects only, returning no interpolator.</summary>
    public Transition StyleTween(string name, Action? value, string? priority = null) =>
        value == null ? StyleTween(name, (object?)null) : StyleTweenCore(name, value, TransitionFns.Factory(value), priority);

    /// <summary>transition.styleTween(name, value[, priority]) with a name coerced like JS <c>name + ""</c>.</summary>
    public Transition StyleTween(object name, object? value, string? priority = null) => StyleTween(Js.ToJsString(name), value, priority);

    private Transition StyleTweenCore(string name, Delegate original, SelectionFn<object?> value, string? priority)
    {
        var key = "style." + name;
        var tween = StyleTweenFn(name, value, priority ?? "", original);
        return TweenCore(key, tween, tween);
    }

    // this.styleTween(name, factory[, priority]) for the factories of style.js (registered as their own value).
    private Transition StyleTweenCore(string name, SelectionFn<object?> factory, string? priority) =>
        StyleTweenCore(name, factory, factory, priority);
}
