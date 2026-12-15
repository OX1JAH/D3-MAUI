// Port of d3-selection/src/selection/text.js
using System.Runtime.CompilerServices;

namespace D3Net;

public partial class Selection
{
    private static void TextRemove(DomEventTarget that, object? d, int i, IReadOnlyList<DomEventTarget?> nodes) =>
        that.SetProperty("textContent", "");

    private static SelectionAction TextConstant(object value) => (that, _, _, _) => that.SetProperty("textContent", Js.ToJsString(value));

    private static SelectionAction TextFunction(SelectionFn<object?> value) => (that, d, i, nodes) =>
    {
        var v = value(that, d, i, nodes);
        that.SetProperty("textContent", v == null ? "" : Js.ToJsString(v));
    };

    /// <summary>The text content of the first selected node (selection.text()).</summary>
    public string? Text()
    {
        var v = Node()!.GetProperty("textContent");
        return v is null ? null : v as string ?? Js.ToJsString(v);
    }

    /// <summary>
    /// Sets the text content of every selected node to <paramref name="value"/> converted like JS
    /// <c>String(value)</c> (replacing all children) (selection.text(value)); null clears it; a delegate is a value function.
    /// </summary>
    public Selection Text(object? value)
    {
        if (SelectionFns.TryFunction(value, out var fn)) return TextCore(fn);
        return Each(value == null ? TextRemove : TextConstant(value));
    }

    /// <summary>Sets each node's value to the result of <paramref name="value"/> (a null result clears it); a null function clears all.</summary>
    [OverloadResolutionPriority(1)]
    public Selection Text(SelectionFn<object?>? value) => value is null ? Each(TextRemove) : TextCore(value);

    /// <summary>selection.text(d =&gt; …).</summary>
    public Selection Text(Func<object?, object?>? value) => value is null ? Each(TextRemove) : TextCore(SelectionFns.Of(value));

    /// <summary>selection.text((d, i) =&gt; …).</summary>
    public Selection Text(Func<object?, int, object?>? value) => value is null ? Each(TextRemove) : TextCore(SelectionFns.Of(value));

    /// <summary>selection.text((T d) =&gt; …) with a typed datum.</summary>
    public Selection Text<T>(Func<T, object?>? value) => value is null ? Each(TextRemove) : TextCore(SelectionFns.Of(value));

    /// <summary>selection.text((T d, int i) =&gt; …) with a typed datum.</summary>
    public Selection Text<T>(Func<T, int, object?>? value) => value is null ? Each(TextRemove) : TextCore(SelectionFns.Of(value));

    private Selection TextCore(SelectionFn<object?> value) => Each(TextFunction(value));
}
