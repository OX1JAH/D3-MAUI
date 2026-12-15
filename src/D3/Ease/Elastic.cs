// Port of d3-ease/src/elastic.js
namespace D3Net;

/// <summary>Elastic easing defaults (d3-ease/src/elastic.js).</summary>
internal static class ElasticEase
{
    public const double tau = 2 * Math.PI,
        amplitude = 1,
        period = 0.3;
}

/// <summary>
/// Elastic easing, like a rubber band (JS <c>d3.easeElasticIn</c>). Callable: use <see cref="Invoke"/> or
/// convert implicitly to <c>Func&lt;double, double&gt;</c>.
/// </summary>
public sealed class ElasticIn
{
    private readonly double a, p, s;

    internal ElasticIn(double a, double p)
    {
        s = Js.Asin(1 / (a = Js.Max(1, a))) * (p /= ElasticEase.tau);
        this.a = a;
        this.p = p;
    }

    /// <summary>Evaluates the easing at normalized time t (typically in [0, 1]).</summary>
    public double Invoke(double t)
    {
        return a * EaseMath.Tpmt(-(--t)) * Js.Sin((s - t) / p);
    }

    /// <summary>Returns a new elastic easing with the specified amplitude a (clamped to at least 1).</summary>
    public ElasticIn Amplitude(double a) => new ElasticIn(a, p * ElasticEase.tau);

    /// <summary>Returns a new elastic easing with the specified period p.</summary>
    public ElasticIn Period(double p) => new ElasticIn(a, p);

    /// <summary>Converts this easing to a plain function.</summary>
    public static implicit operator Func<double, double>(ElasticIn ease) => ease.Invoke;
}

/// <summary>
/// Reverse elastic easing; equivalent to 1 - elasticIn(1 - t) (JS <c>d3.easeElasticOut</c> /
/// <c>d3.easeElastic</c>). Callable: use <see cref="Invoke"/> or convert implicitly to
/// <c>Func&lt;double, double&gt;</c>.
/// </summary>
public sealed class ElasticOut
{
    private readonly double a, p, s;

    internal ElasticOut(double a, double p)
    {
        s = Js.Asin(1 / (a = Js.Max(1, a))) * (p /= ElasticEase.tau);
        this.a = a;
        this.p = p;
    }

    /// <summary>Evaluates the easing at normalized time t (typically in [0, 1]).</summary>
    public double Invoke(double t)
    {
        return 1 - a * EaseMath.Tpmt(t = +t) * Js.Sin((t + s) / p);
    }

    /// <summary>Returns a new elastic easing with the specified amplitude a (clamped to at least 1).</summary>
    public ElasticOut Amplitude(double a) => new ElasticOut(a, p * ElasticEase.tau);

    /// <summary>Returns a new elastic easing with the specified period p.</summary>
    public ElasticOut Period(double p) => new ElasticOut(a, p);

    /// <summary>Converts this easing to a plain function.</summary>
    public static implicit operator Func<double, double>(ElasticOut ease) => ease.Invoke;
}

/// <summary>
/// Symmetric elastic easing (JS <c>d3.easeElasticInOut</c>). Callable: use <see cref="Invoke"/> or convert
/// implicitly to <c>Func&lt;double, double&gt;</c>.
/// </summary>
public sealed class ElasticInOut
{
    private readonly double a, p, s;

    internal ElasticInOut(double a, double p)
    {
        s = Js.Asin(1 / (a = Js.Max(1, a))) * (p /= ElasticEase.tau);
        this.a = a;
        this.p = p;
    }

    /// <summary>Evaluates the easing at normalized time t (typically in [0, 1]).</summary>
    public double Invoke(double t)
    {
        return ((t = t * 2 - 1) < 0
            ? a * EaseMath.Tpmt(-t) * Js.Sin((s - t) / p)
            : 2 - a * EaseMath.Tpmt(t) * Js.Sin((s + t) / p)) / 2;
    }

    /// <summary>Returns a new elastic easing with the specified amplitude a (clamped to at least 1).</summary>
    public ElasticInOut Amplitude(double a) => new ElasticInOut(a, p * ElasticEase.tau);

    /// <summary>Returns a new elastic easing with the specified period p.</summary>
    public ElasticInOut Period(double p) => new ElasticInOut(a, p);

    /// <summary>Converts this easing to a plain function.</summary>
    public static implicit operator Func<double, double>(ElasticInOut ease) => ease.Invoke;
}
