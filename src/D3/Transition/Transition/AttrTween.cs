// Port of d3-transition/src/transition/attrTween.js
using System.Runtime.CompilerServices;

namespace D3Net;

public partial class Transition
{
    private static Action<DomEventTarget, double> AttrInterpolate(string name, object i)
    {
        var f = TransitionFns.Interpolator(i);
        return (that, t) => A(that).SetAttribute(name, Js.ToJsString(f(that, t)));
    }

    private static Action<DomEventTarget, double> AttrInterpolateNS(NamespaceName fullname, object i)
    {
        var f = TransitionFns.Interpolator(i);
        return (that, t) => A(that).SetAttributeNS(fullname.Space, fullname.Local, Js.ToJsString(f(that, t)));
    }

    private static SelectionFn<object?> AttrTweenNS(NamespaceName fullname, SelectionFn<object?> value, Delegate original)
    {
        object? t0 = null, i0 = null;
        SelectionFn<object?> tween = (that, d, i, nodes) =>
        {
            var i1 = value(that, d, i, nodes);
            if (!ReferenceEquals(i1, i0)) t0 = Js.Truthy(i0 = i1) ? AttrInterpolateNS(fullname, i1!) : i1;
            return t0;
        };
        TransitionFns.SetValue(tween, original);
        return tween;
    }

    private static SelectionFn<object?> AttrTweenFn(string name, SelectionFn<object?> value, Delegate original)
    {
        object? t0 = null, i0 = null;
        SelectionFn<object?> tween = (that, d, i, nodes) =>
        {
            var i1 = value(that, d, i, nodes);
            if (!ReferenceEquals(i1, i0)) t0 = Js.Truthy(i0 = i1) ? AttrInterpolate(name, i1!) : i1;
            return t0;
        };
        TransitionFns.SetValue(tween, original);
        return tween;
    }

    /// <summary>
    /// Returns the interpolator factory of the attribute tween for <paramref name="name"/>, as it was registered, or
    /// null (transition.attrTween(name)).
    /// </summary>
    public Delegate? AttrTween(string name) => TransitionFns.GetValue(Tween("attr." + name));

    /// <summary>transition.attrTween(name) with a name coerced like JS <c>name + ""</c>.</summary>
    public Delegate? AttrTween(object name) => AttrTween(Js.ToJsString(name));

    /// <summary>
    /// Registers an attribute tween for the attribute <paramref name="name"/> (optionally namespace-prefixed)
    /// (transition.attrTween(name, factory)); null removes it. When the transition starts, <paramref name="value"/> is
    /// called for each element (JS <c>this</c>, d, i, nodes) and returns an interpolator (a <c>Func&lt;double, T&gt;</c>
    /// of the eased time, or <c>Func&lt;DomEventTarget, double, object?&gt;</c>) or null; on every tick the attribute is
    /// set to the interpolated value converted like JS <c>String(value)</c>. Throws if <paramref name="value"/> is
    /// neither null nor a delegate.
    /// </summary>
    public Transition AttrTween(string name, object? value)
    {
        if (value == null) return Tween("attr." + name, (object?)null);
        if (value is not Delegate d) throw new ArgumentException(string.Empty);
        return AttrTweenCore(name, d, TransitionFns.Factory(d));
    }

    /// <summary>transition.attrTween(name, (node, d, i, nodes) =&gt; interpolator); null removes.</summary>
    [OverloadResolutionPriority(1)]
    public Transition AttrTween(string name, SelectionFn<object?>? value) =>
        value == null ? AttrTween(name, (object?)null) : AttrTweenCore(name, value, value);

    /// <summary>transition.attrTween(name, () =&gt; interpolator).</summary>
    public Transition AttrTween(string name, Func<Func<double, object?>?>? value) =>
        value == null ? AttrTween(name, (object?)null) : AttrTweenCore(name, value, (_, _, _, _) => value());

    /// <summary>transition.attrTween(name, () =&gt; interpolator) for any interpolator type (e.g. <c>Func&lt;double, double&gt;</c>).</summary>
    public Transition AttrTween(string name, Func<object?>? value) =>
        value == null ? AttrTween(name, (object?)null) : AttrTweenCore(name, value, (_, _, _, _) => value());

    /// <summary>transition.attrTween(name, d =&gt; interpolator).</summary>
    public Transition AttrTween(string name, Func<object?, object?>? value) =>
        value == null ? AttrTween(name, (object?)null) : AttrTweenCore(name, value, (_, d, _, _) => value(d));

    /// <summary>transition.attrTween(name, (d, i) =&gt; interpolator).</summary>
    public Transition AttrTween(string name, Func<object?, int, object?>? value) =>
        value == null ? AttrTween(name, (object?)null) : AttrTweenCore(name, value, (_, d, i, _) => value(d, i));

    /// <summary>transition.attrTween(name, () =&gt; { … }): a factory with side effects only, returning no interpolator.</summary>
    public Transition AttrTween(string name, Action? value) =>
        value == null ? AttrTween(name, (object?)null) : AttrTweenCore(name, value, TransitionFns.Factory(value));

    /// <summary>transition.attrTween(name, value) with a name coerced like JS <c>name + ""</c>.</summary>
    public Transition AttrTween(object name, object? value) => AttrTween(Js.ToJsString(name), value);

    private Transition AttrTweenCore(string name, Delegate original, SelectionFn<object?> value)
    {
        var key = "attr." + name;
        var fullname = D3.Namespace(name);
        var tween = fullname.Space != null ? AttrTweenNS(fullname, value, original) : AttrTweenFn(fullname.Local, value, original);
        return TweenCore(key, tween, tween);
    }
}
