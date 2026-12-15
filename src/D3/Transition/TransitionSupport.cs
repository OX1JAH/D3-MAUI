// d3-transition port support (no JS file): the C# shapes of the callbacks a transition accepts and their conversion to
// the JS-shaped functions schedule.js calls (tween factories, tween functions, interpolators, easings, listeners).
using System.Reflection;
using System.Runtime.CompilerServices;

namespace D3Net;

/// <summary>
/// A reusable component applied with <see cref="Transition.Call(ITransitionCallable)"/> — the C# form of a JS function
/// passed to <c>transition.call(f)</c> (e.g. an axis rendered with a transition).
/// </summary>
public interface ITransitionCallable
{
    /// <summary>Applies the component to <paramref name="transition"/> (JS <c>f(transition)</c>).</summary>
    void Invoke(Transition transition);
}

/// <summary>Conversions between the C# callback shapes and the JS-shaped functions (internal).</summary>
internal static class TransitionFns
{
    // JS `tween._value = value` (attrTween, styleTween, textTween): the wrapper → the value as passed.
    private static readonly ConditionalWeakTable<Delegate, Delegate> Values = new();

    // Listener identity: the delegate as passed ↔ the DispatchCallback registered with the dispatch.
    private static readonly ConditionalWeakTable<Delegate, DispatchCallback> Callbacks = new();
    private static readonly ConditionalWeakTable<DispatchCallback, Delegate> Originals = new();

    /// <summary>JS <c>tween._value = value</c>.</summary>
    public static void SetValue(Delegate tween, Delegate value) => Values.AddOrUpdate(tween, value);

    /// <summary>JS <c>tween &amp;&amp; tween._value</c>.</summary>
    public static Delegate? GetValue(Delegate? tween) => tween != null && Values.TryGetValue(tween, out var v) ? v : null;

    /// <summary>
    /// A tween/interpolator factory passed as a <see cref="Delegate"/> in its full shape: a
    /// <see cref="SelectionFn{TResult}"/> is used as is, an <see cref="Action"/> is a factory returning nothing, any
    /// other delegate is called like a JS function with (d, i, nodes) (see <see cref="SelectionFns.TryFunction"/>).
    /// </summary>
    public static SelectionFn<object?> Factory(Delegate d) => d switch
    {
        SelectionFn<object?> f => f,
        Action a => (_, _, _, _) => { a(); return null; },
        _ => SelectionFns.TryFunction(d, out var fn) ? fn : throw new ArgumentException(string.Empty),
    };

    /// <summary>JS <c>typeof value === "function"</c> for a value passed as <c>object?</c>.</summary>
    public static bool IsFunction(object? value) => value is Delegate;

    /// <summary>
    /// A tween function (JS <c>function(t) { this }</c>) returned by a tween factory: an <c>Action&lt;double&gt;</c>,
    /// an <c>Action&lt;DomEventTarget, double&gt;</c> (node = JS <c>this</c>) or any delegate taking t (or node and t).
    /// Anything else fails when called, like calling a non-function in JS.
    /// </summary>
    public static Action<DomEventTarget, double> TweenFunction(object tween) => tween switch
    {
        Action<DomEventTarget, double> f => f,
        Action<double> a => (_, t) => a(t),
        Delegate d => (node, t) => InvokeDynamic(d, node, t),
        _ => (_, _) => throw new InvalidOperationException("tween[i].call is not a function"),
    };

    /// <summary>
    /// An interpolator (JS <c>function(t) { this }</c>) returned by an attr/style/text tween factory:
    /// <c>Func&lt;double, T&gt;</c> for any T (strings, numbers…), <c>Func&lt;DomEventTarget, double, object?&gt;</c>
    /// (node = JS <c>this</c>), or any delegate taking t (or node and t).
    /// </summary>
    public static Func<DomEventTarget, double, object?> Interpolator(object i) => i switch
    {
        Func<DomEventTarget, double, object?> f => f,
        Func<double, object?> f => (_, t) => f(t),
        Func<double, double> f => (_, t) => f(t),
        Delegate d => (node, t) => InvokeDynamic(d, node, t),
        _ => (_, _) => throw new InvalidOperationException("i.call is not a function"),
    };

    /// <summary>
    /// An easing function given as <c>object?</c>: a <c>Func&lt;double, double&gt;</c>, a callable easing object
    /// (a public <c>double Invoke(double)</c> method, as <c>D3.EasePolyIn</c>) or any delegate taking t.
    /// </summary>
    public static bool TryEase(object? value, out Func<double, double> ease)
    {
        switch (value)
        {
            case Func<double, double> f: ease = f; return true;
            case Delegate d: ease = t => Js.ToNumber(InvokeDynamic(d, null, t)); return true;
            case null: ease = null!; return false;
        }
        var invoke = value.GetType().GetMethod("Invoke", BindingFlags.Public | BindingFlags.Instance, [typeof(double)]);
        if (invoke != null && invoke.ReturnType == typeof(double))
        {
            ease = (Func<double, double>)Delegate.CreateDelegate(typeof(Func<double, double>), value, invoke);
            return true;
        }
        ease = null!;
        return false;
    }

    // Calls a delegate like JS calls `f.call(node, t)`: a parameter assignable from DomEventTarget receives the node,
    // the others receive t (converted to the parameter type).
    private static object? InvokeDynamic(Delegate d, DomEventTarget? node, double t)
    {
        var ps = d.Method.GetParameters();
        var args = new object?[ps.Length];
        for (int k = 0; k < ps.Length; k++)
        {
            var pt = ps[k].ParameterType;
            if (ps.Length > 1 && k == 0 && pt.IsAssignableFrom(typeof(DomEventTarget))) args[k] = node;
            else if (ps.Length > 1 && k == 0 && node != null && pt.IsInstanceOfType(node)) args[k] = node;
            else if (pt == typeof(double) || pt == typeof(object)) args[k] = t;
            else args[k] = Convert.ChangeType(t, Nullable.GetUnderlyingType(pt) ?? pt, System.Globalization.CultureInfo.InvariantCulture);
        }
        try
        {
            return d.DynamicInvoke(args);
        }
        catch (TargetInvocationException e) when (e.InnerException != null)
        {
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerException).Throw();
            throw;
        }
    }

    /// <summary>
    /// The <see cref="DispatchCallback"/> registered for a listener delegate (the same one every time for the same
    /// delegate). <see cref="DispatchCallback"/>s are used as is; a <see cref="SelectionAction"/> receives
    /// (node = JS <c>this</c>, d, i, group); <see cref="Action"/>, <c>Action&lt;object?&gt;</c> (d) and
    /// <c>Action&lt;object?, int&gt;</c> (d, i) receive the leading arguments; other delegates are called like JS
    /// functions with (d, i, group) (<see cref="Dispatch.Wrap"/>).
    /// </summary>
    public static DispatchCallback Listener(Delegate listener) => listener switch
    {
        DispatchCallback cb => cb,
        SelectionAction a => Listener(a, _ => (that, args) => a((DomEventTarget)that!, Arg(args, 0), Index(args), Group(args))),
        Action a => Listener(a, _ => (_, _) => a()),
        Action<object?> a => Listener(a, _ => (_, args) => a(Arg(args, 0))),
        Action<object?, int> a => Listener(a, _ => (_, args) => a(Arg(args, 0), Index(args))),
        _ => Listener(listener, Dispatch.Wrap),
    };

    /// <summary>The registered callback for <paramref name="key"/>, created once by <paramref name="create"/>.</summary>
    public static DispatchCallback Listener(Delegate key, Func<Delegate, DispatchCallback> create) =>
        Callbacks.GetValue(key, k =>
        {
            var cb = create(k);
            Originals.AddOrUpdate(cb, k);
            return cb;
        });

    /// <summary>The listener as originally passed for a registered callback.</summary>
    public static Delegate? Original(DispatchCallback? callback) =>
        callback == null ? null : Originals.TryGetValue(callback, out var d) ? d : callback;

    private static object? Arg(object?[] args, int i) => i < args.Length ? args[i] : null;

    private static int Index(object?[] args) => args.Length > 1 && args[1] is int i ? i : 0;

    private static IReadOnlyList<DomEventTarget?> Group(object?[] args) =>
        args.Length > 2 && args[2] is IReadOnlyList<DomEventTarget?> g ? g : [];

    /// <summary>JS <c>get(this.node(), id)</c> on an empty transition fails reading a property of null.</summary>
    public static DomEventTarget NodeOrThrow(Transition transition) =>
        transition.Node() ?? throw new InvalidOperationException("Cannot read properties of null (reading '__transition')");
}
