// Port of d3-transition/src/transition/attr.js
using System.Runtime.CompilerServices;

namespace D3Net;

public partial class Transition
{
    private static IDomAttributes A(DomEventTarget node) =>
        node as IDomAttributes ?? throw new InvalidOperationException("this.setAttribute is not a function");

    private static SelectionFn<object?> AttrRemove(string name) => (that, _, _, _) =>
    {
        A(that).RemoveAttribute(name);
        return null;
    };

    private static SelectionFn<object?> AttrRemoveNS(NamespaceName fullname) => (that, _, _, _) =>
    {
        A(that).RemoveAttributeNS(fullname.Space, fullname.Local);
        return null;
    };

    // string00 starts as JS undefined, which no attribute value (string or null) equals: has00 tracks that.
    private static SelectionFn<object?> AttrConstant(string name, TransitionInterpolatorFactory interpolate, object value1)
    {
        string? string00 = null;
        bool has00 = false;
        string string1 = Js.ToJsString(value1);
        Func<double, object?>? interpolate0 = null;
        return (that, _, _, _) =>
        {
            var string0 = A(that).GetAttribute(name);
            return string0 == string1 ? null
                : has00 && string0 == string00 ? interpolate0
                : interpolate0 = interpolate(Remember(ref string00, ref has00, string0), value1);
        };
    }

    private static SelectionFn<object?> AttrConstantNS(NamespaceName fullname, TransitionInterpolatorFactory interpolate, object value1)
    {
        string? string00 = null;
        bool has00 = false;
        string string1 = Js.ToJsString(value1);
        Func<double, object?>? interpolate0 = null;
        return (that, _, _, _) =>
        {
            var string0 = A(that).GetAttributeNS(fullname.Space, fullname.Local);
            return string0 == string1 ? null
                : has00 && string0 == string00 ? interpolate0
                : interpolate0 = interpolate(Remember(ref string00, ref has00, string0), value1);
        };
    }

    private static SelectionFn<object?> AttrFunction(string name, TransitionInterpolatorFactory interpolate, Func<DomEventTarget, object?> value)
    {
        string? string00 = null, string10 = null;
        bool has00 = false;
        Func<double, object?>? interpolate0 = null;
        return (that, _, _, _) =>
        {
            string? string0, string1;
            var value1 = value(that);
            if (value1 == null) { A(that).RemoveAttribute(name); return null; }
            string0 = A(that).GetAttribute(name);
            string1 = Js.ToJsString(value1);
            if (string0 == string1) return null;
            if (has00 && string0 == string00 && string1 == string10) return interpolate0;
            string10 = string1;
            return interpolate0 = interpolate(Remember(ref string00, ref has00, string0), value1);
        };
    }

    private static SelectionFn<object?> AttrFunctionNS(NamespaceName fullname, TransitionInterpolatorFactory interpolate, Func<DomEventTarget, object?> value)
    {
        string? string00 = null, string10 = null;
        bool has00 = false;
        Func<double, object?>? interpolate0 = null;
        return (that, _, _, _) =>
        {
            string? string0, string1;
            var value1 = value(that);
            if (value1 == null) { A(that).RemoveAttributeNS(fullname.Space, fullname.Local); return null; }
            string0 = A(that).GetAttributeNS(fullname.Space, fullname.Local);
            string1 = Js.ToJsString(value1);
            if (string0 == string1) return null;
            if (has00 && string0 == string00 && string1 == string10) return interpolate0;
            string10 = string1;
            return interpolate0 = interpolate(Remember(ref string00, ref has00, string0), value1);
        };
    }

    // JS `string00 = string0` used as an expression (the cache key is now defined).
    private static string? Remember(ref string? string00, ref bool has00, string? string0)
    {
        has00 = true;
        return string00 = string0;
    }

    /// <summary>
    /// For each selected element, creates an attribute tween for the attribute <paramref name="name"/> (optionally
    /// namespace-prefixed) to <paramref name="value"/> (transition.attr(name, value)). The interpolator is chosen
    /// from the target value when the transition starts: a number → interpolateNumber, a color or a string parseable
    /// as a color → interpolateRgb, any other value → interpolateString (its string form); the attribute
    /// <c>"transform"</c> uses interpolateTransformSvg. The start value is the attribute's value when the transition
    /// starts; if it already equals the target (as strings), no tween runs. A null value removes the attribute when the
    /// transition starts; a delegate is a value function, evaluated immediately for each element.
    /// </summary>
    public Transition Attr(string name, object? value)
    {
        if (SelectionFns.TryFunction(value, out var fn)) return AttrCore(name, fn);
        var fullname = D3.Namespace(name);
        TransitionInterpolatorFactory i = IsTransform(fullname) ? TransitionInterpolate.TransformSvg : TransitionInterpolate.Interpolate;
        return AttrTweenCore(name, value == null
            ? (fullname.Space != null ? AttrRemoveNS(fullname) : AttrRemove(fullname.Local))
            : (fullname.Space != null ? AttrConstantNS(fullname, i, value) : AttrConstant(fullname.Local, i, value)));
    }

    /// <summary>
    /// transition.attr(name, function): the target value of each element is <paramref name="value"/>(node, d, i, nodes),
    /// evaluated immediately; a null result removes the attribute when the transition starts. A null function removes
    /// the attribute everywhere (JS <c>attr(name, null)</c>).
    /// </summary>
    [OverloadResolutionPriority(1)]
    public Transition Attr(string name, SelectionFn<object?>? value) => value is null ? Attr(name, (object?)null) : AttrCore(name, value);

    /// <summary>transition.attr(name, d =&gt; …).</summary>
    public Transition Attr(string name, Func<object?, object?>? value) => value is null ? Attr(name, (object?)null) : AttrCore(name, SelectionFns.Of(value));

    /// <summary>transition.attr(name, (d, i) =&gt; …).</summary>
    public Transition Attr(string name, Func<object?, int, object?>? value) => value is null ? Attr(name, (object?)null) : AttrCore(name, SelectionFns.Of(value));

    /// <summary>transition.attr(name, (T d) =&gt; …) with a typed datum.</summary>
    public Transition Attr<T>(string name, Func<T, object?>? value) => value is null ? Attr(name, (object?)null) : AttrCore(name, SelectionFns.Of(value));

    /// <summary>transition.attr(name, (T d, int i) =&gt; …) with a typed datum.</summary>
    public Transition Attr<T>(string name, Func<T, int, object?>? value) => value is null ? Attr(name, (object?)null) : AttrCore(name, SelectionFns.Of(value));

    private Transition AttrCore(string name, SelectionFn<object?> value)
    {
        var fullname = D3.Namespace(name);
        TransitionInterpolatorFactory i = IsTransform(fullname) ? TransitionInterpolate.TransformSvg : TransitionInterpolate.Interpolate;
        return AttrTweenCore(name, fullname.Space != null
            ? AttrFunctionNS(fullname, i, TweenValue(this, "attr." + name, value))
            : AttrFunction(fullname.Local, i, TweenValue(this, "attr." + name, value)));
    }

    // JS `fullname === "transform"`: namespace() returns the plain string "transform" (not an object).
    private static bool IsTransform(NamespaceName fullname) => fullname.Space == null && fullname.Local == "transform";

    private Transition AttrTweenCore(string name, SelectionFn<object?> factory) => AttrTweenCore(name, factory, factory);
}
