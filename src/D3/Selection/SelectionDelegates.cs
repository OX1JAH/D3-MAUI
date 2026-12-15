// d3-selection port support (no JS file): the C# shapes of d3-selection's callbacks, the interfaces other modules
// implement (ISelectionSource for transitions, ISelectionCallable for axis/drag/zoom/brush) and the conversions from
// the ergonomic overloads to the full JS-shaped callback.
using System.Collections;
using System.Reflection;

namespace D3Net;

/// <summary>
/// The full shape of a d3-selection value/selector function, JS <c>function(d, i, nodes) { this }</c>:
/// <paramref name="node"/> is JS <c>this</c> (the current element), <paramref name="d"/> its datum
/// (<c>node.__data__</c>), <paramref name="i"/> the index in its group and <paramref name="nodes"/> the group.
/// Selections may contain documents, windows and enter placeholders as well as elements, hence the
/// <see cref="DomEventTarget"/> type; cast to <see cref="DomElement"/> when needed.
/// </summary>
public delegate TResult SelectionFn<out TResult>(DomEventTarget node, object? d, int i, IReadOnlyList<DomEventTarget?> nodes);

/// <summary>The full shape of a <c>selection.each</c> callback (see <see cref="SelectionFn{TResult}"/>).</summary>
public delegate void SelectionAction(DomEventTarget node, object? d, int i, IReadOnlyList<DomEventTarget?> nodes);

/// <summary>
/// The full shape of a <c>selection.data(function)</c> values function: called once per group with JS <c>this</c> =
/// the group's parent (<c>null</c> at the root), <paramref name="d"/> = the parent's datum, <paramref name="j"/> =
/// the group index and <paramref name="parents"/> = all parents. Returns the group's data (any enumerable).
/// </summary>
public delegate IEnumerable? SelectionDataFn(DomEventTarget? parent, object? d, int j, IReadOnlyList<DomEventTarget?> parents);

/// <summary>
/// The full shape of a <c>selection.data(values, key)</c> key function. It is called first for every existing node
/// (<paramref name="node"/> = the node, <paramref name="nodesOrData"/> = the group) and then for every new datum
/// (<paramref name="node"/> = the group's parent, <paramref name="nodesOrData"/> = the data). The result is turned
/// into a string like JS <c>key + ""</c>.
/// </summary>
public delegate object? SelectionKeyFn(DomEventTarget? node, object? d, int i, IReadOnlyList<object?> nodesOrData);

/// <summary>
/// The full shape of a <c>selection.on</c> listener, JS <c>function(event, d) { this }</c>: <paramref name="node"/> is
/// the element the listener is registered on, <paramref name="evt"/> the event, <paramref name="d"/> the node's
/// current datum.
/// </summary>
public delegate void SelectionListener(DomEventTarget node, DomEvent evt, object? d);

/// <summary>
/// Anything that can stand for a selection (JS duck type "has a <c>.selection()</c> method"): a
/// <see cref="Selection"/> itself (explicit implementation) or, from d3-transition, a transition. Accepted by
/// <see cref="Selection.Merge"/> and returned by <see cref="Selection.Join(string, Func{Selection, ISelectionSource?}?, Action{Selection}?)"/> callbacks.
/// </summary>
public interface ISelectionSource
{
    /// <summary>The underlying selection (JS <c>selection()</c>).</summary>
    Selection Selection();
}

/// <summary>
/// A reusable component applied with <see cref="Selection.Call(ISelectionCallable)"/> — the C# form of a JS function
/// passed to <c>selection.call(f)</c> (d3-axis axes, d3-drag/d3-zoom/d3-brush behaviours implement it).
/// </summary>
public interface ISelectionCallable
{
    /// <summary>Applies the component to <paramref name="selection"/> (JS <c>f(selection)</c>).</summary>
    void Invoke(Selection selection);
}

/// <summary>Converts the ergonomic callback overloads to the full <see cref="SelectionFn{TResult}"/> shape (internal).</summary>
internal static class SelectionFns
{
    public static SelectionFn<object?> Of(Func<object?, object?> f) => (n, d, i, g) => f(d);

    public static SelectionFn<object?> Of(Func<object?, int, object?> f) => (n, d, i, g) => f(d, i);

    public static SelectionFn<object?> Of<T>(Func<T, object?> f) => (n, d, i, g) => f(As<T>(d));

    public static SelectionFn<object?> Of<T>(Func<T, int, object?> f) => (n, d, i, g) => f(As<T>(d), i);

    public static SelectionAction OfAction(Action<object?> f) => (n, d, i, g) => f(d);

    public static SelectionAction OfAction(Action<object?, int> f) => (n, d, i, g) => f(d, i);

    /// <summary>
    /// The datum as <typeparamref name="T"/>: the value itself when it is a <typeparamref name="T"/>, a numeric
    /// conversion between numeric types (data bound as <c>int</c> read as <c>double</c>), <c>default</c> for a missing
    /// datum; otherwise an <see cref="InvalidCastException"/> naming both types.
    /// </summary>
    public static T As<T>(object? d)
    {
        if (d is T t) return t;
        if (d is null) return default!;
        var target = Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T);
        if (IsNumeric(target) && IsNumeric(d.GetType()))
            return (T)Convert.ChangeType(d, target, System.Globalization.CultureInfo.InvariantCulture);
        throw new InvalidCastException($"The bound datum is a {d.GetType().Name}, not a {typeof(T).Name}.");
    }

    private static bool IsNumeric(Type t) => t == typeof(double) || t == typeof(int) || t == typeof(float)
        || t == typeof(long) || t == typeof(decimal) || t == typeof(short) || t == typeof(byte) || t == typeof(uint)
        || t == typeof(ulong) || t == typeof(ushort) || t == typeof(sbyte);

    /// <summary>
    /// JS <c>typeof value === "function"</c> for a value passed through an <c>object?</c> overload: known delegate
    /// shapes are adapted directly; any other delegate is called like a JS function — parameter <i>k</i> receives the
    /// <i>k</i>-th of (d, i, nodes), converted to the parameter type; JS <c>this</c> is not available to it.
    /// </summary>
    public static bool TryFunction(object? value, out SelectionFn<object?> fn)
    {
        switch (value)
        {
            case SelectionFn<object?> f: fn = f; return true;
            case Func<object?, object?> f: fn = Of(f); return true;
            case Func<object?, int, object?> f: fn = Of(f); return true;
            case Delegate del: fn = (n, d, i, g) => InvokeDynamic(del, n, d, i, g); return true;
            default: fn = null!; return false;
        }
    }

    private static object? InvokeDynamic(Delegate del, DomEventTarget node, object? d, int i, IReadOnlyList<DomEventTarget?> nodes)
    {
        var ps = del.GetType().GetMethod("Invoke")!.GetParameters();
        object?[] source = [d, i, nodes];
        // A delegate whose first parameter is a node type receives JS `this` first (the SelectionFn shape).
        if (ps.Length == 4) source = [node, d, i, nodes];
        var args = new object?[ps.Length];
        for (int k = 0; k < ps.Length; k++)
        {
            object? v = k < source.Length ? source[k] : null;
            var pt = ps[k].ParameterType;
            if (v is null) args[k] = pt.IsValueType && Nullable.GetUnderlyingType(pt) is null ? Activator.CreateInstance(pt) : null;
            else if (pt.IsInstanceOfType(v)) args[k] = v;
            else args[k] = typeof(SelectionFns).GetMethod(nameof(As))!.MakeGenericMethod(pt).Invoke(null, [v]);
        }
        try
        {
            return del.DynamicInvoke(args);
        }
        catch (TargetInvocationException ex) when (ex.InnerException is not null)
        {
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(ex.InnerException).Throw();
            throw;
        }
    }
}
