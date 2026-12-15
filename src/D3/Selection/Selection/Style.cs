// Port of d3-selection/src/selection/style.js
using System.Runtime.CompilerServices;

namespace D3Net;

public partial class Selection
{
    private static DomStyleDeclaration S(DomEventTarget node) =>
        (node as DomElement)?.Style ?? throw new InvalidOperationException("Cannot read properties of undefined (reading 'setProperty')");

    private static SelectionAction StyleRemove(string name) => (that, _, _, _) => S(that).RemoveProperty(name);

    private static SelectionAction StyleConstant(string name, string value, string priority) =>
        (that, _, _, _) => S(that).SetProperty(name, value, priority);

    private static SelectionAction StyleFunction(string name, SelectionFn<object?> value, string priority) => (that, d, i, nodes) =>
    {
        var v = value(that, d, i, nodes);
        if (v == null) S(that).RemoveProperty(name);
        else S(that).SetProperty(name, Js.ToJsString(v), priority);
    };

    /// <summary>
    /// The value of the style property <paramref name="name"/> of the first selected element: the inline value, or
    /// else the computed value (selection.style(name)).
    /// </summary>
    public string Style(string name) => D3.Style(Node()!, name);

    /// <summary>
    /// Sets the style property <paramref name="name"/> on every selected element (selection.style(name, value,
    /// priority)); <paramref name="value"/> is converted like JS <c>String(value)</c>; null removes the property; a
    /// delegate is a value function. <paramref name="priority"/> is null/"" or "important".
    /// </summary>
    public Selection Style(string name, object? value, string? priority = null)
    {
        if (SelectionFns.TryFunction(value, out var fn)) return StyleCore(name, fn, priority);
        return Each(value == null ? StyleRemove(name) : StyleConstant(name, Js.ToJsString(value), priority ?? ""));
    }

    /// <summary>Sets the style property on each element to the result of <paramref name="value"/> (a null result removes it); a null function removes it everywhere.</summary>
    [OverloadResolutionPriority(1)]
    public Selection Style(string name, SelectionFn<object?>? value, string? priority = null) =>
        value is null ? Each(StyleRemove(name)) : StyleCore(name, value, priority);

    /// <summary>selection.style(name, d =&gt; …[, priority]).</summary>
    public Selection Style(string name, Func<object?, object?>? value, string? priority = null) =>
        value is null ? Each(StyleRemove(name)) : StyleCore(name, SelectionFns.Of(value), priority);

    /// <summary>selection.style(name, (d, i) =&gt; …[, priority]).</summary>
    public Selection Style(string name, Func<object?, int, object?>? value, string? priority = null) =>
        value is null ? Each(StyleRemove(name)) : StyleCore(name, SelectionFns.Of(value), priority);

    /// <summary>selection.style(name, (T d) =&gt; …[, priority]) with a typed datum.</summary>
    public Selection Style<T>(string name, Func<T, object?>? value, string? priority = null) =>
        value is null ? Each(StyleRemove(name)) : StyleCore(name, SelectionFns.Of(value), priority);

    /// <summary>selection.style(name, (T d, int i) =&gt; …[, priority]) with a typed datum.</summary>
    public Selection Style<T>(string name, Func<T, int, object?>? value, string? priority = null) =>
        value is null ? Each(StyleRemove(name)) : StyleCore(name, SelectionFns.Of(value), priority);

    private Selection StyleCore(string name, SelectionFn<object?> value, string? priority) =>
        Each(StyleFunction(name, value, priority ?? ""));
}

public static partial class D3
{
    /// <summary>
    /// The value of the style property <paramref name="name"/> of <paramref name="node"/> (d3.style): the inline value
    /// if set, else the computed value from the node's window.
    /// </summary>
    public static string Style(DomEventTarget node, string name)
    {
        var element = (DomElement)node;
        var inline = element.Style.GetPropertyValue(name);
        if (!string.IsNullOrEmpty(inline)) return inline;
        var window = Window(node) ?? throw new InvalidOperationException("Cannot read properties of null (reading 'getComputedStyle')");
        return window.GetComputedStyle(element, null).GetPropertyValue(name);
    }
}
