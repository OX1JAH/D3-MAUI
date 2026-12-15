// Port of d3-ease/src/back.js
namespace D3Net;

/// <summary>Back easing defaults (d3-ease/src/back.js).</summary>
internal static class BackEase
{
    /// <summary>The default overshoot, 1.70158.</summary>
    public const double overshoot = 1.70158;
}

/// <summary>
/// Anticipatory easing like a dancer bending their knees before jumping off the floor (JS <c>d3.easeBackIn</c>).
/// Callable: use <see cref="Invoke"/> or convert implicitly to <c>Func&lt;double, double&gt;</c>.
/// </summary>
public sealed class BackIn
{
    private readonly double s;

    internal BackIn(double s)
    {
        this.s = +s;
    }

    /// <summary>Evaluates the easing at normalized time t (typically in [0, 1]).</summary>
    public double Invoke(double t)
    {
        return (t = +t) * t * (s * (t - 1) + t);
    }

    /// <summary>Returns a new back easing with the specified overshoot s (default 1.70158).</summary>
    public BackIn Overshoot(double s) => new BackIn(s);

    /// <summary>Converts this easing to a plain function.</summary>
    public static implicit operator Func<double, double>(BackIn ease) => ease.Invoke;
}

/// <summary>
/// Reverse anticipatory easing; equivalent to 1 - backIn(1 - t) (JS <c>d3.easeBackOut</c>).
/// Callable: use <see cref="Invoke"/> or convert implicitly to <c>Func&lt;double, double&gt;</c>.
/// </summary>
public sealed class BackOut
{
    private readonly double s;

    internal BackOut(double s)
    {
        this.s = +s;
    }

    /// <summary>Evaluates the easing at normalized time t (typically in [0, 1]).</summary>
    public double Invoke(double t)
    {
        return --t * t * ((t + 1) * s + t) + 1;
    }

    /// <summary>Returns a new back easing with the specified overshoot s (default 1.70158).</summary>
    public BackOut Overshoot(double s) => new BackOut(s);

    /// <summary>Converts this easing to a plain function.</summary>
    public static implicit operator Func<double, double>(BackOut ease) => ease.Invoke;
}

/// <summary>
/// Symmetric anticipatory easing (JS <c>d3.easeBackInOut</c> / <c>d3.easeBack</c>).
/// Callable: use <see cref="Invoke"/> or convert implicitly to <c>Func&lt;double, double&gt;</c>.
/// </summary>
public sealed class BackInOut
{
    private readonly double s;

    internal BackInOut(double s)
    {
        this.s = +s;
    }

    /// <summary>Evaluates the easing at normalized time t (typically in [0, 1]).</summary>
    public double Invoke(double t)
    {
        return ((t *= 2) < 1 ? t * t * ((s + 1) * t - s) : (t -= 2) * t * ((s + 1) * t + s) + 2) / 2;
    }

    /// <summary>Returns a new back easing with the specified overshoot s (default 1.70158).</summary>
    public BackInOut Overshoot(double s) => new BackInOut(s);

    /// <summary>Converts this easing to a plain function.</summary>
    public static implicit operator Func<double, double>(BackInOut ease) => ease.Invoke;
}
