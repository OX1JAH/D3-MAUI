// Port of d3-shape/src/curve/bundle.js
namespace D3Net;

// function Bundle(context, beta) — note: like JS, it has no areaStart/areaEnd (it is meant for lines only).
internal sealed class BundleCurve(IPathContext context, double beta) : ICurve
{
    private readonly BasisCurve _basis = new(context);
    private readonly double _beta = beta;
    private List<double>? _x, _y;

    public void AreaStart() => throw new InvalidOperationException("output.areaStart is not a function");

    public void AreaEnd() => throw new InvalidOperationException("output.areaEnd is not a function");

    public void LineStart()
    {
        _x = [];
        _y = [];
        _basis.LineStart();
    }

    public void LineEnd()
    {
        List<double> x = _x!,
            y = _y!;
        int j = x.Count - 1;

        if (j > 0)
        {
            double x0 = x[0],
                y0 = y[0],
                dx = x[j] - x0,
                dy = y[j] - y0,
                t;
            int i = -1;

            while (++i <= j)
            {
                t = (double)i / j;
                _basis.Point(
                    _beta * x[i] + (1 - _beta) * (x0 + t * dx),
                    _beta * y[i] + (1 - _beta) * (y0 + t * dy)
                );
            }
        }

        _x = _y = null;
        _basis.LineEnd();
    }

    public void Point(double x, double y)
    {
        _x!.Add(x);
        _y!.Add(y);
    }
}

/// <summary>
/// The <c>curveBundle</c> factory: a straightened cubic basis spline, with <see cref="Beta"/> (default 0.85).
/// </summary>
public sealed class CurveBundleFactory : CurveFactory
{
    private readonly double _beta;

    internal CurveBundleFactory(double beta) => _beta = beta;

    /// <inheritdoc/>
    public override ICurve Invoke(IPathContext context) =>
        _beta == 1 ? new BasisCurve(context) : new BundleCurve(context, _beta);

    /// <summary>Returns a bundle curve with the specified straightening parameter beta in the range [0, 1]. If beta is zero, a straight line between the first and last point is rendered; if beta is one, a standard basis spline is rendered.</summary>
    public CurveBundleFactory Beta(double beta) => new(beta);
}

/// <summary>Holder of the <c>curveBundle</c> factory instance.</summary>
internal static class ShapeCurveBundle
{
    internal static readonly CurveBundleFactory Instance = new(0.85);
}

public static partial class D3
{
    /// <summary>Produces a straightened cubic basis spline using the specified control points, with the spline straightened according to the curve’s beta, which defaults to 0.85. This curve is typically used in hierarchical edge bundling to disambiguate connections. It is intended to work with line, not area.</summary>
    public static CurveBundleFactory CurveBundle => ShapeCurveBundle.Instance;
}
