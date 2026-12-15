// Port of d3-transition/src/transition/text.js
using System.Runtime.CompilerServices;

namespace D3Net;

public partial class Transition
{
    private static SelectionFn<object?> TextConstant(string value) => (that, _, _, _) =>
    {
        that.SetProperty("textContent", value);
        return null;
    };

    private static SelectionFn<object?> TextFunction(Func<DomEventTarget, object?> value) => (that, _, _, _) =>
    {
        var value1 = value(that);
        that.SetProperty("textContent", value1 == null ? "" : Js.ToJsString(value1));
        return null;
    };

    /// <summary>
    /// For each selected element, sets the text content to <paramref name="value"/> (converted like JS
    /// <c>String(value)</c>; null → "") when the transition starts (transition.text(value)); a delegate is a value
    /// function, evaluated immediately for each element. Registered as the tween named <c>"text"</c>.
    /// </summary>
    public Transition Text(object? value)
    {
        if (SelectionFns.TryFunction(value, out var fn)) return TextCore(fn);
        var factory = TextConstant(value == null ? "" : Js.ToJsString(value));
        return TweenCore("text", factory, factory);
    }

    /// <summary>transition.text(function): each element's text is <paramref name="value"/>(node, d, i, nodes), evaluated immediately.</summary>
    [OverloadResolutionPriority(1)]
    public Transition Text(SelectionFn<object?>? value) => value is null ? Text((object?)null) : TextCore(value);

    /// <summary>transition.text(d =&gt; …).</summary>
    public Transition Text(Func<object?, object?>? value) => value is null ? Text((object?)null) : TextCore(SelectionFns.Of(value));

    /// <summary>transition.text((d, i) =&gt; …).</summary>
    public Transition Text(Func<object?, int, object?>? value) => value is null ? Text((object?)null) : TextCore(SelectionFns.Of(value));

    /// <summary>transition.text((T d) =&gt; …) with a typed datum.</summary>
    public Transition Text<T>(Func<T, object?>? value) => value is null ? Text((object?)null) : TextCore(SelectionFns.Of(value));

    /// <summary>transition.text((T d, int i) =&gt; …) with a typed datum.</summary>
    public Transition Text<T>(Func<T, int, object?>? value) => value is null ? Text((object?)null) : TextCore(SelectionFns.Of(value));

    private Transition TextCore(SelectionFn<object?> value)
    {
        var factory = TextFunction(TweenValue(this, "text", value));
        return TweenCore("text", factory, factory);
    }
}
