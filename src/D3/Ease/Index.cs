// Port of d3-ease/src/index.js
namespace D3Net;

/// <summary>
/// The d3-ease exports. Simple easings are <c>Func&lt;double, double&gt;</c> delegates (call them directly,
/// e.g. <c>D3.EaseCubic(t)</c>); configurable easings (poly, back, elastic) are callable objects with
/// <c>Invoke(t)</c> and an implicit conversion to <c>Func&lt;double, double&gt;</c>. Aliases return the same instance.
/// </summary>
public static partial class D3
{
    /// <summary>Linear easing; the identity function; linear(t) returns t.</summary>
    public static Func<double, double> EaseLinear => EaseExports.EaseLinear;

    /// <summary>Quadratic easing.</summary>
    public static Func<double, double> EaseQuadIn => EaseExports.EaseQuadIn;

    /// <summary>Reverse quadratic easing.</summary>
    public static Func<double, double> EaseQuadOut => EaseExports.EaseQuadOut;

    /// <summary>Symmetric quadratic easing.</summary>
    public static Func<double, double> EaseQuadInOut => EaseExports.EaseQuadInOut;

    /// <summary>Alias for <see cref="EaseQuadInOut"/> (the same instance).</summary>
    public static Func<double, double> EaseQuad => EaseExports.EaseQuad;

    /// <summary>Cubic easing.</summary>
    public static Func<double, double> EaseCubicIn => EaseExports.EaseCubicIn;

    /// <summary>Reverse cubic easing.</summary>
    public static Func<double, double> EaseCubicOut => EaseExports.EaseCubicOut;

    /// <summary>Symmetric cubic easing.</summary>
    public static Func<double, double> EaseCubicInOut => EaseExports.EaseCubicInOut;

    /// <summary>Alias for <see cref="EaseCubicInOut"/> (the same instance).</summary>
    public static Func<double, double> EaseCubic => EaseExports.EaseCubic;

    /// <summary>Polynomial easing with default parameters (see <see cref="PolyIn"/>).</summary>
    public static PolyIn EasePolyIn => EaseExports.EasePolyIn;

    /// <summary>Reverse polynomial easing with default parameters (see <see cref="PolyOut"/>).</summary>
    public static PolyOut EasePolyOut => EaseExports.EasePolyOut;

    /// <summary>Symmetric polynomial easing with default parameters (see <see cref="PolyInOut"/>).</summary>
    public static PolyInOut EasePolyInOut => EaseExports.EasePolyInOut;

    /// <summary>Alias for <see cref="EasePolyInOut"/> (the same instance).</summary>
    public static PolyInOut EasePoly => EaseExports.EasePoly;

    /// <summary>Sinusoidal easing.</summary>
    public static Func<double, double> EaseSinIn => EaseExports.EaseSinIn;

    /// <summary>Reverse sinusoidal easing.</summary>
    public static Func<double, double> EaseSinOut => EaseExports.EaseSinOut;

    /// <summary>Symmetric sinusoidal easing.</summary>
    public static Func<double, double> EaseSinInOut => EaseExports.EaseSinInOut;

    /// <summary>Alias for <see cref="EaseSinInOut"/> (the same instance).</summary>
    public static Func<double, double> EaseSin => EaseExports.EaseSin;

    /// <summary>Exponential easing.</summary>
    public static Func<double, double> EaseExpIn => EaseExports.EaseExpIn;

    /// <summary>Reverse exponential easing.</summary>
    public static Func<double, double> EaseExpOut => EaseExports.EaseExpOut;

    /// <summary>Symmetric exponential easing.</summary>
    public static Func<double, double> EaseExpInOut => EaseExports.EaseExpInOut;

    /// <summary>Alias for <see cref="EaseExpInOut"/> (the same instance).</summary>
    public static Func<double, double> EaseExp => EaseExports.EaseExp;

    /// <summary>Circular easing.</summary>
    public static Func<double, double> EaseCircleIn => EaseExports.EaseCircleIn;

    /// <summary>Reverse circular easing.</summary>
    public static Func<double, double> EaseCircleOut => EaseExports.EaseCircleOut;

    /// <summary>Symmetric circular easing.</summary>
    public static Func<double, double> EaseCircleInOut => EaseExports.EaseCircleInOut;

    /// <summary>Alias for <see cref="EaseCircleInOut"/> (the same instance).</summary>
    public static Func<double, double> EaseCircle => EaseExports.EaseCircle;

    /// <summary>Bounce easing.</summary>
    public static Func<double, double> EaseBounceIn => EaseExports.EaseBounceIn;

    /// <summary>Reverse bounce easing.</summary>
    public static Func<double, double> EaseBounceOut => EaseExports.EaseBounceOut;

    /// <summary>Symmetric bounce easing.</summary>
    public static Func<double, double> EaseBounceInOut => EaseExports.EaseBounceInOut;

    /// <summary>Alias for <see cref="EaseBounceOut"/> (the same instance).</summary>
    public static Func<double, double> EaseBounce => EaseExports.EaseBounce;

    /// <summary>Anticipatory (back) easing with default parameters (see <see cref="BackIn"/>).</summary>
    public static BackIn EaseBackIn => EaseExports.EaseBackIn;

    /// <summary>Reverse anticipatory (back) easing with default parameters (see <see cref="BackOut"/>).</summary>
    public static BackOut EaseBackOut => EaseExports.EaseBackOut;

    /// <summary>Symmetric anticipatory (back) easing with default parameters (see <see cref="BackInOut"/>).</summary>
    public static BackInOut EaseBackInOut => EaseExports.EaseBackInOut;

    /// <summary>Alias for <see cref="EaseBackInOut"/> (the same instance).</summary>
    public static BackInOut EaseBack => EaseExports.EaseBack;

    /// <summary>Elastic easing with default parameters (see <see cref="ElasticIn"/>).</summary>
    public static ElasticIn EaseElasticIn => EaseExports.EaseElasticIn;

    /// <summary>Reverse elastic easing with default parameters (see <see cref="ElasticOut"/>).</summary>
    public static ElasticOut EaseElasticOut => EaseExports.EaseElasticOut;

    /// <summary>Symmetric elastic easing with default parameters (see <see cref="ElasticInOut"/>).</summary>
    public static ElasticInOut EaseElasticInOut => EaseExports.EaseElasticInOut;

    /// <summary>Alias for <see cref="EaseElasticOut"/> (the same instance).</summary>
    public static ElasticOut EaseElastic => EaseExports.EaseElastic;
}

/// <summary>Storage for the d3-ease exports (kept out of <see cref="D3"/> so static initialization order is safe).</summary>
internal static class EaseExports
{
    internal static readonly Func<double, double> EaseLinear = LinearEase.Linear;
    internal static readonly Func<double, double> EaseQuadIn = QuadEase.QuadIn;
    internal static readonly Func<double, double> EaseQuadOut = QuadEase.QuadOut;
    internal static readonly Func<double, double> EaseQuadInOut = QuadEase.QuadInOut;
    internal static readonly Func<double, double> EaseQuad = EaseQuadInOut;
    internal static readonly Func<double, double> EaseCubicIn = CubicEase.CubicIn;
    internal static readonly Func<double, double> EaseCubicOut = CubicEase.CubicOut;
    internal static readonly Func<double, double> EaseCubicInOut = CubicEase.CubicInOut;
    internal static readonly Func<double, double> EaseCubic = EaseCubicInOut;
    internal static readonly PolyIn EasePolyIn = new PolyIn(PolyEase.exponent);
    internal static readonly PolyOut EasePolyOut = new PolyOut(PolyEase.exponent);
    internal static readonly PolyInOut EasePolyInOut = new PolyInOut(PolyEase.exponent);
    internal static readonly PolyInOut EasePoly = EasePolyInOut;
    internal static readonly Func<double, double> EaseSinIn = SinEase.SinIn;
    internal static readonly Func<double, double> EaseSinOut = SinEase.SinOut;
    internal static readonly Func<double, double> EaseSinInOut = SinEase.SinInOut;
    internal static readonly Func<double, double> EaseSin = EaseSinInOut;
    internal static readonly Func<double, double> EaseExpIn = ExpEase.ExpIn;
    internal static readonly Func<double, double> EaseExpOut = ExpEase.ExpOut;
    internal static readonly Func<double, double> EaseExpInOut = ExpEase.ExpInOut;
    internal static readonly Func<double, double> EaseExp = EaseExpInOut;
    internal static readonly Func<double, double> EaseCircleIn = CircleEase.CircleIn;
    internal static readonly Func<double, double> EaseCircleOut = CircleEase.CircleOut;
    internal static readonly Func<double, double> EaseCircleInOut = CircleEase.CircleInOut;
    internal static readonly Func<double, double> EaseCircle = EaseCircleInOut;
    internal static readonly Func<double, double> EaseBounceIn = BounceEase.BounceIn;
    internal static readonly Func<double, double> EaseBounceOut = BounceEase.BounceOut;
    internal static readonly Func<double, double> EaseBounceInOut = BounceEase.BounceInOut;
    internal static readonly Func<double, double> EaseBounce = EaseBounceOut;
    internal static readonly BackIn EaseBackIn = new BackIn(BackEase.overshoot);
    internal static readonly BackOut EaseBackOut = new BackOut(BackEase.overshoot);
    internal static readonly BackInOut EaseBackInOut = new BackInOut(BackEase.overshoot);
    internal static readonly BackInOut EaseBack = EaseBackInOut;
    internal static readonly ElasticIn EaseElasticIn = new ElasticIn(ElasticEase.amplitude, ElasticEase.period);
    internal static readonly ElasticOut EaseElasticOut = new ElasticOut(ElasticEase.amplitude, ElasticEase.period);
    internal static readonly ElasticInOut EaseElasticInOut = new ElasticInOut(ElasticEase.amplitude, ElasticEase.period);
    internal static readonly ElasticOut EaseElastic = EaseElasticOut;
}
