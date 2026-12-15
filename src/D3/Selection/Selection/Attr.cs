// Port of d3-selection/src/selection/attr.js
using System.Runtime.CompilerServices;

namespace D3Net;

public partial class Selection
{
    private static IDomAttributes A(DomEventTarget node) =>
        node as IDomAttributes ?? throw new InvalidOperationException("this.setAttribute is not a function");

    private static SelectionAction AttrRemove(string name) => (that, _, _, _) => A(that).RemoveAttribute(name);

    private static SelectionAction AttrRemoveNS(NamespaceName fullname) => (that, _, _, _) => A(that).RemoveAttributeNS(fullname.Space, fullname.Local);

    private static SelectionAction AttrConstant(string name, string value) => (that, _, _, _) => A(that).SetAttribute(name, value);

    private static SelectionAction AttrConstantNS(NamespaceName fullname, string value) =>
        (that, _, _, _) => A(that).SetAttributeNS(fullname.Space, fullname.Local, value);

    private static SelectionAction AttrFunction(string name, SelectionFn<object?> value) => (that, d, i, nodes) =>
    {
        var v = value(that, d, i, nodes);
        if (v == null) A(that).RemoveAttribute(name);
        else A(that).SetAttribute(name, Js.ToJsString(v));
    };

    private static SelectionAction AttrFunctionNS(NamespaceName fullname, SelectionFn<object?> value) => (that, d, i, nodes) =>
    {
        var v = value(that, d, i, nodes);
        if (v == null) A(that).RemoveAttributeNS(fullname.Space, fullname.Local);
        else A(that).SetAttributeNS(fullname.Space, fullname.Local, Js.ToJsString(v));
    };

    /// <summary>
    /// The value of the attribute <paramref name="name"/> (optionally namespace-prefixed, e.g. <c>"xlink:href"</c>)
    /// on the first selected element, or null (selection.attr(name)).
    /// </summary>
    public string? Attr(string name)
    {
        var fullname = D3.Namespace(name);
        var node = Node()!;
        return fullname.Space != null
            ? A(node).GetAttributeNS(fullname.Space, fullname.Local)
            : A(node).GetAttribute(fullname.Local);
    }

    /// <summary>selection.attr(name) with a name coerced like JS <c>String(name)</c>.</summary>
    public string? Attr(object name) => Attr(Js.ToJsString(name));

    /// <summary>
    /// Sets the attribute <paramref name="name"/> on every selected element to <paramref name="value"/> converted
    /// like JS <c>String(value)</c> (selection.attr(name, value)); null removes it; a delegate is a value function.
    /// </summary>
    public Selection Attr(string name, object? value)
    {
        if (SelectionFns.TryFunction(value, out var fn)) return AttrCore(name, fn);
        var fullname = D3.Namespace(name);
        return Each(value == null
            ? (fullname.Space != null ? AttrRemoveNS(fullname) : AttrRemove(fullname.Local))
            : (fullname.Space != null ? AttrConstantNS(fullname, Js.ToJsString(value)) : AttrConstant(fullname.Local, Js.ToJsString(value))));
    }

    /// <summary>
    /// Sets the attribute on each element to the value returned by <paramref name="value"/> (a null result removes
    /// it); a null function removes the attribute everywhere (JS <c>attr(name, null)</c>).
    /// </summary>
    [OverloadResolutionPriority(1)]
    public Selection Attr(string name, SelectionFn<object?>? value) => value is null ? Attr(name, (object?)null) : AttrCore(name, value);

    /// <summary>selection.attr(name, d =&gt; …).</summary>
    public Selection Attr(string name, Func<object?, object?>? value) => value is null ? Attr(name, (object?)null) : AttrCore(name, SelectionFns.Of(value));

    /// <summary>selection.attr(name, (d, i) =&gt; …).</summary>
    public Selection Attr(string name, Func<object?, int, object?>? value) => value is null ? Attr(name, (object?)null) : AttrCore(name, SelectionFns.Of(value));

    /// <summary>selection.attr(name, (T d) =&gt; …) with a typed datum.</summary>
    public Selection Attr<T>(string name, Func<T, object?>? value) => value is null ? Attr(name, (object?)null) : AttrCore(name, SelectionFns.Of(value));

    /// <summary>selection.attr(name, (T d, int i) =&gt; …) with a typed datum.</summary>
    public Selection Attr<T>(string name, Func<T, int, object?>? value) => value is null ? Attr(name, (object?)null) : AttrCore(name, SelectionFns.Of(value));

    private Selection AttrCore(string name, SelectionFn<object?> value)
    {
        var fullname = D3.Namespace(name);
        return Each(fullname.Space != null ? AttrFunctionNS(fullname, value) : AttrFunction(fullname.Local, value));
    }
}
