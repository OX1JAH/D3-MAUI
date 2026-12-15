// Port of d3-shape/src/curve/radial.js
namespace D3Net;

// function Radial(curve)
internal sealed class RadialCurve(ICurve curve) : ICurve
{
    private readonly ICurve _curve = curve;

    public void AreaStart() => _curve.AreaStart();

    public void AreaEnd() => _curve.AreaEnd();

    public void LineStart() => _curve.LineStart();

    public void LineEnd() => _curve.LineEnd();

    public void Point(double a, double r) => _curve.Point(r * Js.Sin(a), r * -Js.Cos(a));
}

/// <summary>
/// JS <c>curveRadial(curve)</c>: a factory that wraps <paramref name="curve"/> so that points are interpreted as
/// (angle, radius). <see cref="Curve"/> is JS <c>radial._curve</c>.
/// </summary>
internal sealed class CurveRadialFactory(CurveFactory curve) : CurveFactory
{
    /// <summary>The wrapped curve (JS <c>radial._curve</c>).</summary>
    internal CurveFactory Curve { get; } = curve;

    public override ICurve Invoke(IPathContext context) => new RadialCurve(Curve.Invoke(context));
}

/// <summary>Internal helpers of d3-shape/src/curve/radial.js.</summary>
internal static class ShapeCurveRadial
{
    // export default function curveRadial(curve)
    internal static CurveRadialFactory CurveRadial(CurveFactory curve) => new(curve);

    // export var curveRadialLinear = curveRadial(curveLinear);
    internal static readonly CurveRadialFactory Linear = CurveRadial(ShapeCurveLinear.Instance);
}
