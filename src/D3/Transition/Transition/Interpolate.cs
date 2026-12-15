// Port of d3-transition/src/transition/interpolate.js
namespace D3Net;

/// <summary>An interpolator factory for attribute/style tweens: start value (string or null) and target value.</summary>
internal delegate Func<double, object?> TransitionInterpolatorFactory(string? a, object? b);

/// <summary>The interpolator choice of interpolate.js (and the transform interpolators of attr.js/style.js).</summary>
internal static class TransitionInterpolate
{
    /// <summary>
    /// JS <c>interpolate(a, b)</c>: a number <paramref name="b"/> → interpolateNumber; a <see cref="Color"/> →
    /// interpolateRgb; a value whose string form parses as a color → interpolateRgb to that color; else
    /// interpolateString. <paramref name="a"/> is the current attribute/style value (null for a missing attribute,
    /// which JS coerces as <c>+null</c> = 0 and <c>null + ""</c> = "null").
    /// </summary>
    public static Func<double, object?> Interpolate(string? a, object? b)
    {
        Color? c;
        if (InterpolateValue.IsNumber(b))
        {
            var number = D3.InterpolateNumber(a == null ? 0 : Js.ToNumber(a), Js.ToNumber(b));
            return t => number(t);
        }
        if (b is Color) return D3.InterpolateRgb(a, b);
        if ((c = D3.Color(InterpolateValue.ToStr(b))) != null) return D3.InterpolateRgb(a, c);
        return D3.InterpolateString(a ?? "null", InterpolateValue.ToStr(b));
    }

    /// <summary>JS <c>interpolateTransformSvg</c> (attr "transform"); the target is coerced to a string.</summary>
    public static Func<double, object?> TransformSvg(string? a, object? b) =>
        D3.InterpolateTransformSvg(a, b == null ? null : InterpolateValue.ToStr(b));

    /// <summary>JS <c>interpolateTransformCss</c> (style "transform"); the target is coerced to a string.</summary>
    public static Func<double, object?> TransformCss(string? a, object? b) =>
        D3.InterpolateTransformCss(a, InterpolateValue.ToStr(b));
}
