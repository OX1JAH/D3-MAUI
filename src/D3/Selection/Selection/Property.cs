// Port of d3-selection/src/selection/property.js
using System.Runtime.CompilerServices;

namespace D3Net;

public partial class Selection
{
    private static SelectionAction PropertyRemove(string name) => (that, _, _, _) => that.DeleteProperty(name);

    private static SelectionAction PropertyConstant(string name, object? value) => (that, _, _, _) => that.SetProperty(name, value);

    private static SelectionAction PropertyFunction(string name, SelectionFn<object?> value) => (that, d, i, nodes) =>
    {
        var v = value(that, d, i, nodes);
        if (v == null) that.DeleteProperty(name);
        else that.SetProperty(name, v);
    };

    /// <summary>
    /// The JS property <paramref name="name"/> of the first selected node (selection.property(name)): a DOM property
    /// such as <c>"value"</c>, <c>"checked"</c>, <c>"textContent"</c>, or an expando property (see
    /// <see cref="DomEventTarget.GetProperty"/>).
    /// </summary>
    public object? Property(string name) => Node()!.GetProperty(name);

    /// <summary>
    /// Sets the JS property <paramref name="name"/> on every selected node (selection.property(name, value)); null
    /// deletes it; a delegate is a value function.
    /// </summary>
    public Selection Property(string name, object? value)
    {
        if (SelectionFns.TryFunction(value, out var fn)) return PropertyCore(name, fn);
        return Each(value == null ? PropertyRemove(name) : PropertyConstant(name, value));
    }

    /// <summary>Sets the property on each node to the result of <paramref name="value"/> (a null result deletes it); a null function deletes it everywhere.</summary>
    [OverloadResolutionPriority(1)]
    public Selection Property(string name, SelectionFn<object?>? value) => value is null ? Each(PropertyRemove(name)) : PropertyCore(name, value);

    /// <summary>selection.property(name, d =&gt; …).</summary>
    public Selection Property(string name, Func<object?, object?>? value) => value is null ? Each(PropertyRemove(name)) : PropertyCore(name, SelectionFns.Of(value));

    /// <summary>selection.property(name, (d, i) =&gt; …).</summary>
    public Selection Property(string name, Func<object?, int, object?>? value) => value is null ? Each(PropertyRemove(name)) : PropertyCore(name, SelectionFns.Of(value));

    /// <summary>selection.property(name, (T d) =&gt; …) with a typed datum.</summary>
    public Selection Property<T>(string name, Func<T, object?>? value) => value is null ? Each(PropertyRemove(name)) : PropertyCore(name, SelectionFns.Of(value));

    /// <summary>selection.property(name, (T d, int i) =&gt; …) with a typed datum.</summary>
    public Selection Property<T>(string name, Func<T, int, object?>? value) => value is null ? Each(PropertyRemove(name)) : PropertyCore(name, SelectionFns.Of(value));

    internal Selection PropertyCore(string name, SelectionFn<object?> value) => Each(PropertyFunction(name, value));
}
