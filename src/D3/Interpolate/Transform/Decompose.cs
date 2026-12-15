// Port of d3-interpolate/src/transform/decompose.js
namespace D3Net;

/// <summary>The decomposed 2D transform of decompose.js (translate, rotate and skewX in degrees, scale).</summary>
internal sealed record TransformDecomposition(double TranslateX, double TranslateY, double Rotate, double SkewX, double ScaleX, double ScaleY);

internal static class TransformDecompose
{
    private const double degrees = 180 / Math.PI;

    public static readonly TransformDecomposition Identity = new(
        TranslateX: 0,
        TranslateY: 0,
        Rotate: 0,
        SkewX: 0,
        ScaleX: 1,
        ScaleY: 1);

    public static TransformDecomposition Decompose(double a, double b, double c, double d, double e, double f)
    {
        double scaleX, scaleY, skewX;
        if (InterpolateValue.Truthy(scaleX = Math.Sqrt(a * a + b * b))) { a /= scaleX; b /= scaleX; }
        if (InterpolateValue.Truthy(skewX = a * c + b * d)) { c -= a * skewX; d -= b * skewX; }
        if (InterpolateValue.Truthy(scaleY = Math.Sqrt(c * c + d * d))) { c /= scaleY; d /= scaleY; skewX /= scaleY; }
        if (a * d < b * c) { a = -a; b = -b; skewX = -skewX; scaleX = -scaleX; }
        return new TransformDecomposition(
            TranslateX: e,
            TranslateY: f,
            Rotate: Js.Atan2(b, a) * degrees,
            SkewX: Js.Atan(skewX) * degrees,
            ScaleX: scaleX,
            ScaleY: scaleY);
    }
}
