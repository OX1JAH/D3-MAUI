// Port of d3-chord/src/math.js
namespace D3Net;

/// <summary>d3-chord's math constants. <c>abs</c>, <c>cos</c>, <c>sin</c> and <c>max</c> are
/// <c>Math.Abs</c>, <see cref="Js.Cos"/>, <see cref="Js.Sin"/> and <see cref="Js.Max(double, double)"/> at the call sites.</summary>
internal static class ChordMath
{
    public const double Pi = Math.PI;
    public const double HalfPi = Pi / 2;
    public const double Tau = Pi * 2;
    public const double Epsilon = 1e-12;
}
