// Port of d3-selection/src/selection/html.js
using System.Runtime.CompilerServices;

namespace D3Net;

public partial class Selection
{
    private static void HtmlRemove(DomEventTarget that, object? d, int i, IReadOnlyList<DomEventTarget?> nodes) =>
        that.SetProperty("innerHTML", "");

    private static SelectionAction HtmlConstant(object value) => (that, _, _, _) => that.SetProperty("innerHTML", Js.ToJsString(value));

    private static SelectionAction HtmlFunction(SelectionFn<object?> value) => (that, d, i, nodes) =>
    {
        var v = value(that, d, i, nodes);
        that.SetProperty("innerHTML", v == null ? "" : Js.ToJsString(v));
    };

    /// <summary>The inner HTML of the first selected node (selection.html()).</summary>
    public string? Html()
    {
        var v = Node()!.GetProperty("innerHTML");
        return v is null ? null : v as string ?? Js.ToJsString(v);
    }

    /// <summary>
    /// Sets the inner HTML of every selected node (parsed as an HTML fragment) (selection.html(value)); null clears it; a delegate is a value function.
    /// </summary>
    public Selection Html(object? value)
    {
        if (SelectionFns.TryFunction(value, out var fn)) return HtmlCore(fn);
        return Each(value == null ? HtmlRemove : HtmlConstant(value));
    }

    /// <summary>Sets each node's value to the result of <paramref name="value"/> (a null result clears it); a null function clears all.</summary>
    [OverloadResolutionPriority(1)]
    public Selection Html(SelectionFn<object?>? value) => value is null ? Each(HtmlRemove) : HtmlCore(value);

    /// <summary>selection.html(d =&gt; …).</summary>
    public Selection Html(Func<object?, object?>? value) => value is null ? Each(HtmlRemove) : HtmlCore(SelectionFns.Of(value));

    /// <summary>selection.html((d, i) =&gt; …).</summary>
    public Selection Html(Func<object?, int, object?>? value) => value is null ? Each(HtmlRemove) : HtmlCore(SelectionFns.Of(value));

    /// <summary>selection.html((T d) =&gt; …) with a typed datum.</summary>
    public Selection Html<T>(Func<T, object?>? value) => value is null ? Each(HtmlRemove) : HtmlCore(SelectionFns.Of(value));

    /// <summary>selection.html((T d, int i) =&gt; …) with a typed datum.</summary>
    public Selection Html<T>(Func<T, int, object?>? value) => value is null ? Each(HtmlRemove) : HtmlCore(SelectionFns.Of(value));

    private Selection HtmlCore(SelectionFn<object?> value) => Each(HtmlFunction(value));
}
