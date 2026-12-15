// Port of d3-geo/src/math.js
namespace D3Net;

/// <summary>Constants and math functions of d3-geo/src/math.js (JS <c>Math</c> semantics via <see cref="Js"/>).</summary>
internal static class GeoMath
{
    internal const double Epsilon = 1e-6;
    internal const double Epsilon2 = 1e-12;
    internal const double Pi = Math.PI;
    internal const double HalfPi = Pi / 2;
    internal const double QuarterPi = Pi / 4;
    internal const double Tau = Pi * 2;

    internal const double Degrees = 180 / Pi;
    internal const double Radians = Pi / 180;

    internal static double Abs(double x) => Math.Abs(x);
    internal static double Atan(double x) => Js.Atan(x);
    internal static double Atan2(double y, double x) => Js.Atan2(y, x);
    internal static double Cos(double x) => Js.Cos(x);
    internal static double Ceil(double x) => Math.Ceiling(x);
    internal static double Exp(double x) => Js.Exp(x);
    internal static double Floor(double x) => Math.Floor(x);
    internal static double Hypot(double x, double y, double z) => Js.Hypot(x, y, z);
    internal static double Log(double x) => Js.Log(x);
    internal static double Pow(double x, double y) => Js.Pow(x, y);
    internal static double Sin(double x) => Js.Sin(x);
    internal static double Sign(double x) => Js.Sign(x);
    internal static double Sqrt(double x) => Math.Sqrt(x);
    internal static double Tan(double x) => Js.Tan(x);

    internal static double Acos(double x) => x > 1 ? 0 : x < -1 ? Pi : Js.Acos(x);

    internal static double Asin(double x) => x > 1 ? HalfPi : x < -1 ? -HalfPi : Js.Asin(x);

    internal static double Haversin(double x)
    {
        x = Sin(x / 2);
        return x * x;
    }
}
