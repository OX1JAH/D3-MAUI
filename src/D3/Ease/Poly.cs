// Port of d3-ease/src/poly.js
namespace D3Net;

/// <summary>Polynomial easing defaults (d3-ease/src/poly.js).</summary>
internal static class PolyEase
{
    /// <summary>The default exponent, 3.</summary>
    public const double exponent = 3;
}

/// <summary>
/// Polynomial easing; raises t to the specified exponent (JS <c>d3.easePolyIn</c>). Callable: use
/// <see cref="Invoke"/> or convert implicitly to <c>Func&lt;double, double&gt;</c>.
/// </summary>
public sealed class PolyIn
{
    private readonly double e;

    internal PolyIn(double e)
    {
        this.e = +e;
    }

    /// <summary>Evaluates the easing at normalized time t (typically in [0, 1]).</summary>
    public double Invoke(double t)
    {
        return Js.Pow(t, e);
    }

    /// <summary>Returns a new polynomial easing with the specified exponent e.</summary>
    public PolyIn Exponent(double e) => new PolyIn(e);

    /// <summary>Converts this easing to a plain function.</summary>
    public static implicit operator Func<double, double>(PolyIn ease) => ease.Invoke;
}

/// <summary>
/// Reverse polynomial easing; equivalent to 1 - polyIn(1 - t) (JS <c>d3.easePolyOut</c>). Callable: use
/// <see cref="Invoke"/> or convert implicitly to <c>Func&lt;double, double&gt;</c>.
/// </summary>
public sealed class PolyOut
{
    private readonly double e;

    internal PolyOut(double e)
    {
        this.e = +e;
    }

    /// <summary>Evaluates the easing at normalized time t (typically in [0, 1]).</summary>
    public double Invoke(double t)
    {
        return 1 - Js.Pow(1 - t, e);
    }

    /// <summary>Returns a new polynomial easing with the specified exponent e.</summary>
    public PolyOut Exponent(double e) => new PolyOut(e);

    /// <summary>Converts this easing to a plain function.</summary>
    public static implicit operator Func<double, double>(PolyOut ease) => ease.Invoke;
}

/// <summary>
/// Symmetric polynomial easing (JS <c>d3.easePolyInOut</c> / <c>d3.easePoly</c>). Callable: use
/// <see cref="Invoke"/> or convert implicitly to <c>Func&lt;double, double&gt;</c>.
/// </summary>
public sealed class PolyInOut
{
    private readonly double e;

    internal PolyInOut(double e)
    {
        this.e = +e;
    }

    /// <summary>Evaluates the easing at normalized time t (typically in [0, 1]).</summary>
    public double Invoke(double t)
    {
        return ((t *= 2) <= 1 ? Js.Pow(t, e) : 2 - Js.Pow(2 - t, e)) / 2;
    }

    /// <summary>Returns a new polynomial easing with the specified exponent e.</summary>
    public PolyInOut Exponent(double e) => new PolyInOut(e);

    /// <summary>Converts this easing to a plain function.</summary>
    public static implicit operator Func<double, double>(PolyInOut ease) => ease.Invoke;
}
