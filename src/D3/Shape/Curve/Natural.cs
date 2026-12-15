// Port of d3-shape/src/curve/natural.js
namespace D3Net;

// function Natural(context)
internal sealed class NaturalCurve(IPathContext context) : ICurve
{
    private readonly IPathContext _context = context;
    private double _line = double.NaN; // JS: initially undefined
    private List<double>? _x, _y;

    public void AreaStart() => _line = 0;

    public void AreaEnd() => _line = double.NaN;

    public void LineStart()
    {
        _x = [];
        _y = [];
    }

    public void LineEnd()
    {
        List<double> x = _x!,
            y = _y!;
        int n = x.Count;

        if (n != 0)
        {
            if (CurveState.T(_line)) _context.LineTo(x[0], y[0]); else _context.MoveTo(x[0], y[0]);
            if (n == 2)
            {
                _context.LineTo(x[1], y[1]);
            }
            else if (n > 2) // n === 1: JS still calls controlPoints on 1 value (growing its arrays, all NaN) but never uses the result
            {
                double[][] px = ControlPoints(x),
                    py = ControlPoints(y);
                for (int i0 = 0, i1 = 1; i1 < n; ++i0, ++i1)
                {
                    _context.BezierCurveTo(px[0][i0], py[0][i0], px[1][i0], py[1][i0], x[i1], y[i1]);
                }
            }
        }

        if (CurveState.T(_line) || (_line != 0 && n == 1)) _context.ClosePath();
        _line = 1 - _line;
        _x = _y = null;
    }

    public void Point(double x, double y)
    {
        _x!.Add(x);
        _y!.Add(y);
    }

    // See https://www.particleincell.com/2012/bezier-splines/ for derivation.
    private static double[][] ControlPoints(List<double> x)
    {
        int i,
            n = x.Count - 1;
        double m;
        double[] a = new double[n],
            b = new double[n],
            r = new double[n];
        a[0] = 0; b[0] = 2; r[0] = x[0] + 2 * x[1];
        for (i = 1; i < n - 1; ++i) { a[i] = 1; b[i] = 4; r[i] = 4 * x[i] + 2 * x[i + 1]; }
        a[n - 1] = 2; b[n - 1] = 7; r[n - 1] = 8 * x[n - 1] + x[n];
        for (i = 1; i < n; ++i) { m = a[i] / b[i - 1]; b[i] -= m; r[i] -= m * r[i - 1]; }
        a[n - 1] = r[n - 1] / b[n - 1];
        for (i = n - 2; i >= 0; --i) a[i] = (r[i] - a[i + 1]) / b[i];
        b[n - 1] = (x[n] + a[n - 1]) / 2;
        for (i = 0; i < n - 1; ++i) b[i] = 2 * x[i + 1] - a[i + 1];
        return [a, b];
    }
}

/// <summary>Holder of the <c>curveNatural</c> factory instance.</summary>
internal static class ShapeCurveNatural
{
    internal static readonly CurveFactory Instance = new(context => new NaturalCurve(context));
}

public static partial class D3
{
    /// <summary>Produces a natural cubic spline with the second derivative of the spline set to zero at the endpoints.</summary>
    public static CurveFactory CurveNatural => ShapeCurveNatural.Instance;
}
