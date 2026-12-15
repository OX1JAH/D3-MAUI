// Port of d3-shape/src/math.js
namespace D3Net;

/// <summary>Internal constants and helpers of d3-shape/src/math.js. abs/atan2/cos/max/min/sin/sqrt map to
/// <c>Math.Abs</c>, <c>Js.Atan2</c>, <c>Js.Cos</c>, <c>Js.Max</c>, <c>Js.Min</c>, <c>Js.Sin</c>, <c>Math.Sqrt</c>.</summary>
internal static class ShapeMath
{
    internal const double Epsilon = 1e-12;
    internal const double Pi = Math.PI;
    internal const double HalfPi = Pi / 2;
    internal const double Tau = 2 * Pi;

    internal static double Acos(double x) => x > 1 ? 0 : x < -1 ? Pi : Js.Acos(x);

    internal static double Asin(double x) => x >= 1 ? HalfPi : x <= -1 ? -HalfPi : Js.Asin(x);
}
