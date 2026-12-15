// Port of d3-transition/src/transition/style.js
using System.Runtime.CompilerServices;

namespace D3Net;

public partial class Transition
{
    private static DomStyleDeclaration S(DomEventTarget node) =>
        (node as DomElement)?.Style ?? throw new InvalidOperationException("Cannot read properties of undefined (reading 'removeProperty')");

    private static SelectionFn<object?> StyleNull(string name, TransitionInterpolatorFactory interpolate)
    {
        string? string00 = null, string10 = null;
        bool has00 = false;
        Func<double, object?>? interpolate0 = null;
        return (that, _, _, _) =>
        {
            var string0 = D3.Style(that, name);
            S(that).RemoveProperty(name);
            var string1 = D3.Style(that, name);
            if (string0 == string1) return null;
            if (has00 && string0 == string00 && string1 == string10) return interpolate0;
            return interpolate0 = interpolate(Remember(ref string00, ref has00, string0), string10 = string1);
        };
    }

    private static SelectionAction StyleRemove(string name) => (that, _, _, _) => S(that).RemoveProperty(name);

    private static SelectionFn<object?> StyleConstant(string name, TransitionInterpolatorFactory interpolate, object value1)
    {
        string? string00 = null;
        bool has00 = false;
        string string1 = Js.ToJsString(value1);
        Func<double, object?>? interpolate0 = null;
        return (that, _, _, _) =>
        {
            var string0 = D3.Style(that, name);
            return string0 == string1 ? null
                : has00 && string0 == string00 ? interpolate0
                : interpolate0 = interpolate(Remember(ref string00, ref has00, string0), value1);
        };
    }

    private static SelectionFn<object?> StyleFunction(string name, TransitionInterpolatorFactory interpolate, Func<DomEventTarget, object?> value)
    {
        string? string00 = null, string10 = null;
        bool has00 = false;
        Func<double, object?>? interpolate0 = null;
        return (that, _, _, _) =>
        {
            string string0 = D3.Style(that, name);
            object? value1 = value(that);
            string string1 = Js.ToJsString(value1);
            if (value1 == null)
            {
                S(that).RemoveProperty(name);
                value1 = string1 = D3.Style(that, name);
            }
            if (string0 == string1) return null;
            if (has00 && string0 == string00 && string1 == string10) return interpolate0;
            string10 = string1;
            return interpolate0 = interpolate(Remember(ref string00, ref has00, string0), value1);
        };
    }

    private static SelectionAction StyleMaybeRemove(int id, string name)
    {
        Dispatch? on0 = null, on1 = null;
        SelectionAction? listener0 = null, remove = null;
        string key = "style." + name, @event = "end." + key;
        return (that, _, _, _) =>
        {
            var schedule = TransitionScheduler.Set(that, id);
            var on = schedule.On;
            var listener = schedule.Value is not { } values || !values.TryGetValue(key, out var v) || v == null
                ? remove ??= StyleRemove(name)
                : null;

            // If this node shared a dispatch with the previous node,
            // just assign the updated shared dispatch and we’re done!
            // Otherwise, copy-on-write.
            if (!ReferenceEquals(on, on0) || !ReferenceEquals(listener0, listener))
            {
                listener0 = listener;
                (on1 = (on0 = on).Copy()).On(@event, listener == null ? null : TransitionFns.Listener(listener));
            }

            schedule.On = on1!;
        };
    }

    /// <summary>
    /// For each selected element, creates a style tween for the style property <paramref name="name"/> to
    /// <paramref name="value"/> with the given <paramref name="priority"/> (transition.style(name, value[, priority])).
    /// The interpolator is chosen as for <see cref="Attr(string, object?)"/> (<c>"transform"</c> uses
    /// interpolateTransformCss); the start value is the element's inline or computed style when the transition starts,
    /// and no tween runs if it already equals the target. A null value interpolates to the computed value without the
    /// inline style, and removes the inline style at the end; a delegate is a value function, evaluated immediately for
    /// each element (a null result behaves like a null value; the priority is ignored for value functions, as in d3).
    /// </summary>
    public Transition Style(string name, object? value, string? priority = null)
    {
        if (SelectionFns.TryFunction(value, out var fn)) return StyleCore(name, fn);
        TransitionInterpolatorFactory i = name == "transform" ? TransitionInterpolate.TransformCss : TransitionInterpolate.Interpolate;
        return value == null
            ? StyleTweenCore(name, StyleNull(name, i), null)
                .On("end.style." + name, StyleRemove(name))
            : StyleTweenCore(name, StyleConstant(name, i, value), priority)
                .On("end.style." + name, (SelectionAction?)null);
    }

    /// <summary>
    /// transition.style(name, function): the target value of each element is <paramref name="value"/>(node, d, i,
    /// nodes), evaluated immediately. A null function behaves like a null value.
    /// </summary>
    [OverloadResolutionPriority(1)]
    public Transition Style(string name, SelectionFn<object?>? value, string? priority = null) =>
        value is null ? Style(name, (object?)null, priority) : StyleCore(name, value);

    /// <summary>transition.style(name, d =&gt; …).</summary>
    public Transition Style(string name, Func<object?, object?>? value, string? priority = null) =>
        value is null ? Style(name, (object?)null, priority) : StyleCore(name, SelectionFns.Of(value));

    /// <summary>transition.style(name, (d, i) =&gt; …).</summary>
    public Transition Style(string name, Func<object?, int, object?>? value, string? priority = null) =>
        value is null ? Style(name, (object?)null, priority) : StyleCore(name, SelectionFns.Of(value));

    /// <summary>transition.style(name, (T d) =&gt; …) with a typed datum.</summary>
    public Transition Style<T>(string name, Func<T, object?>? value, string? priority = null) =>
        value is null ? Style(name, (object?)null, priority) : StyleCore(name, SelectionFns.Of(value));

    /// <summary>transition.style(name, (T d, int i) =&gt; …) with a typed datum.</summary>
    public Transition Style<T>(string name, Func<T, int, object?>? value, string? priority = null) =>
        value is null ? Style(name, (object?)null, priority) : StyleCore(name, SelectionFns.Of(value));

    private Transition StyleCore(string name, SelectionFn<object?> value)
    {
        TransitionInterpolatorFactory i = name == "transform" ? TransitionInterpolate.TransformCss : TransitionInterpolate.Interpolate;
        return StyleTweenCore(name, StyleFunction(name, i, TweenValue(this, "style." + name, value)), null)
            .Each(StyleMaybeRemove(_id, name));
    }
}
