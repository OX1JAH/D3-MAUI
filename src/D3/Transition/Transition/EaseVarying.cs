// Port of d3-transition/src/transition/easeVarying.js
using System.Runtime.CompilerServices;

namespace D3Net;

public partial class Transition
{
    private static SelectionAction EaseVaryingFn(int id, SelectionFn<object?> value) => (that, d, i, nodes) =>
    {
        var v = value(that, d, i, nodes);
        if (!TransitionFns.TryEase(v, out var ease)) throw new ArgumentException(string.Empty);
        TransitionScheduler.Set(that, id).Ease = ease;
    };

    /// <summary>
    /// Sets the easing function of each selected element to the one returned by <paramref name="factory"/>(node, d,
    /// i, nodes), evaluated immediately (transition.easeVarying(factory)), e.g.
    /// <c>t.EaseVarying((Item d) =&gt; D3.EasePolyIn.Exponent(d.Exponent))</c>. Throws if the factory is null or
    /// returns something that is not an easing function.
    /// </summary>
    [OverloadResolutionPriority(1)]
    public Transition EaseVarying(SelectionFn<Func<double, double>?>? factory)
    {
        if (factory == null) throw new ArgumentException(string.Empty);
        return Each(EaseVaryingFn(_id, (n, d, i, g) => factory(n, d, i, g)));
    }

    /// <summary>transition.easeVarying(d =&gt; ease).</summary>
    public Transition EaseVarying(Func<object?, Func<double, double>?> factory) => EaseVarying((n, d, i, g) => factory(d));

    /// <summary>transition.easeVarying((d, i) =&gt; ease).</summary>
    public Transition EaseVarying(Func<object?, int, Func<double, double>?> factory) => EaseVarying((n, d, i, g) => factory(d, i));

    /// <summary>transition.easeVarying((T d) =&gt; ease) with a typed datum.</summary>
    public Transition EaseVarying<T>(Func<T, Func<double, double>?> factory) => EaseVarying((n, d, i, g) => factory(SelectionFns.As<T>(d)));

    /// <summary>transition.easeVarying((T d, int i) =&gt; ease) with a typed datum.</summary>
    public Transition EaseVarying<T>(Func<T, int, Func<double, double>?> factory) => EaseVarying((n, d, i, g) => factory(SelectionFns.As<T>(d), i));

    /// <summary>
    /// transition.easeVarying(factory) with a dynamically typed factory: any delegate is called like a JS function
    /// (d, i, nodes); anything else (including null, JS <c>easeVarying()</c>) throws.
    /// </summary>
    public Transition EaseVarying(object? factory)
    {
        if (!SelectionFns.TryFunction(factory, out var fn)) throw new ArgumentException(string.Empty);
        return Each(EaseVaryingFn(_id, fn));
    }
}
