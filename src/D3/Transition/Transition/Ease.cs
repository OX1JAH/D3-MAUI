// Port of d3-transition/src/transition/ease.js
namespace D3Net;

public partial class Transition
{
    private static SelectionAction EaseConstant(int id, Func<double, double>? value)
    {
        if (value == null) throw new ArgumentException(string.Empty);
        return (that, _, _, _) => TransitionScheduler.Set(that, id).Ease = value;
    }

    /// <summary>Returns the easing function of the first (non-null) element (transition.ease()).</summary>
    public Func<double, double> Ease() => TransitionScheduler.Get(TransitionFns.NodeOrThrow(this), _id).Ease;

    /// <summary>
    /// Sets the easing function of every selected element (transition.ease(value)): it maps the normalized time t in
    /// [0, 1] to the eased time passed to tweens; it is not called on the last frame (t = 1). Callable easing objects
    /// such as <c>D3.EasePolyIn.Exponent(3)</c> convert implicitly. Throws if <paramref name="value"/> is null.
    /// </summary>
    public Transition Ease(Func<double, double>? value) => Each(EaseConstant(_id, value));

    /// <summary>
    /// transition.ease(value) with a dynamically typed value: a delegate or a callable easing object (with a
    /// <c>double Invoke(double)</c> method); anything else throws (JS: not a function).
    /// </summary>
    public Transition Ease(object? value) =>
        TransitionFns.TryEase(value, out var ease) ? Ease(ease) : throw new ArgumentException(string.Empty);
}
