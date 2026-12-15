// Port of d3-shape/src/area.js
using System.Runtime.CompilerServices;

namespace D3Net;

/// <summary>
/// An area generator (JS <c>d3.area()</c>): produces an area, as in an area chart. An area is defined by two
/// bounding lines: the topline (x1, y1) and the baseline (x0, y0). Typically x0 and x1 are shared (vertical area)
/// or y0 and y1 are shared (horizontal area). Create one with <see cref="D3.Area()"/> (datum <c>double[]</c>
/// [x, y]) or <see cref="D3.Area{T}()"/>, then call <see cref="Invoke"/> with the data.
/// </summary>
/// <typeparam name="T">The datum type.</typeparam>
/// <remarks>Accessors follow the same conventions as <see cref="Line{T}"/>.</remarks>
public sealed class Area<T>
{
    private Func<T, int, IReadOnlyList<T>, double>? _x1;
    private Func<T, int, IReadOnlyList<T>, double> _x0;
    private Func<T, int, IReadOnlyList<T>, double> _y0;
    private Func<T, int, IReadOnlyList<T>, double>? _y1;
    private Func<T, int, IReadOnlyList<T>, bool> _defined = ShapeConstant.Of<T, bool>(true);
    private IPathContext? _context;
    private CurveFactory _curve = ShapeCurveLinear.Instance;
    private ICurve? _output;
    private double? _digits = ShapePath.DefaultDigits;

    internal Area(Func<T, int, IReadOnlyList<T>, double>? x0, Func<T, int, IReadOnlyList<T>, double>? y0, Func<T, int, IReadOnlyList<T>, double>? y1)
    {
        _x0 = x0 ?? ShapePoint<T>.X;
        _y0 = y0 ?? ShapeConstant.Of<T, double>(0);
        _y1 = y1 ?? ShapePoint<T>.Y;
    }

    /// <summary>
    /// Generates an area for the given array of data. Returns the SVG path data string, or null if the area
    /// generator has a context (the area is then rendered to the context) or if the generated path is empty.
    /// </summary>
    public string? Invoke(IEnumerable<T> data)
    {
        IReadOnlyList<T> d = ShapeArray.From(data);
        int i,
            j = 0,
            k,
            n = d.Count;
        T di = default!;
        bool defined0 = false;
        D3Net.Path? buffer = null;
        double[] x0z = new double[n],
            y0z = new double[n];

        if (_context == null) _output = _curve.Invoke(buffer = ShapePath.NewPath(_digits));
        ICurve output = _output!;

        for (i = 0; i <= n; ++i)
        {
            if (!(i < n && _defined(di = d[i], i, d)) == defined0)
            {
                if (defined0 = !defined0)
                {
                    j = i;
                    output.AreaStart();
                    output.LineStart();
                }
                else
                {
                    output.LineEnd();
                    output.LineStart();
                    for (k = i - 1; k >= j; --k)
                    {
                        output.Point(x0z[k], y0z[k]);
                    }
                    output.LineEnd();
                    output.AreaEnd();
                }
            }
            if (defined0)
            {
                x0z[i] = _x0(di, i, d); y0z[i] = _y0(di, i, d);
                output.Point(_x1 != null ? _x1(di, i, d) : x0z[i], _y1 != null ? _y1(di, i, d) : y0z[i]);
            }
        }

        if (buffer != null)
        {
            _output = null;
            return ShapePath.Result(buffer);
        }
        return null;
    }

    // function arealine() { return line().defined(defined).curve(curve).context(context); }
    private Line<T> AreaLine() => new Line<T>(null, null).Defined(_defined).Curve(_curve).Context(_context);

    // line.x(_)/line.y(_) with _ == null: JS coerces +null to the constant 0.
    private static Func<T, int, IReadOnlyList<T>, double> OrZero(Func<T, int, IReadOnlyList<T>, double>? f) =>
        f ?? ShapeConstant.Of<T, double>(0);

    // ---- x ----

    /// <summary>Returns the current x0 accessor (JS <c>area.x()</c> is the x0 getter).</summary>
    public Func<T, int, IReadOnlyList<T>, double> X() => _x0;

    /// <summary>Sets x0 to the specified function, sets x1 to null and returns this area generator.</summary>
    public Area<T> X(Func<T, int, IReadOnlyList<T>, double> x) { _x0 = x; _x1 = null; return this; }

    /// <summary>Sets x0 to the specified function, sets x1 to null and returns this area generator.</summary>
    public Area<T> X(Func<T, int, double> x) => X((d, i, _) => x(d, i));

    /// <summary>Sets x0 to the specified function, sets x1 to null and returns this area generator.</summary>
    public Area<T> X(Func<T, double> x) => X((d, _, _) => x(d));

    /// <summary>Sets x0 to the specified constant, sets x1 to null and returns this area generator.</summary>
    public Area<T> X(double x) => X(ShapeConstant.Of<T, double>(x));

    /// <summary>Returns the current x0 accessor, which defaults to <c>d =&gt; d[0]</c>.</summary>
    public Func<T, int, IReadOnlyList<T>, double> X0() => _x0;

    /// <summary>Sets the x0 accessor and returns this area generator.</summary>
    public Area<T> X0(Func<T, int, IReadOnlyList<T>, double> x) { _x0 = x; return this; }

    /// <summary>Sets the x0 accessor and returns this area generator.</summary>
    public Area<T> X0(Func<T, int, double> x) => X0((d, i, _) => x(d, i));

    /// <summary>Sets the x0 accessor and returns this area generator.</summary>
    public Area<T> X0(Func<T, double> x) => X0((d, _, _) => x(d));

    /// <summary>Sets the x0 accessor to a constant and returns this area generator.</summary>
    public Area<T> X0(double x) => X0(ShapeConstant.Of<T, double>(x));

    /// <summary>Returns the current x1 accessor, which defaults to null (x1 shares x0).</summary>
    public Func<T, int, IReadOnlyList<T>, double>? X1() => _x1;

    /// <summary>Sets the x1 accessor (null: reuse the x0 value) and returns this area generator.</summary>
    [OverloadResolutionPriority(1)]
    public Area<T> X1(Func<T, int, IReadOnlyList<T>, double>? x) { _x1 = x; return this; }

    /// <summary>Sets the x1 accessor and returns this area generator.</summary>
    public Area<T> X1(Func<T, int, double> x) => X1((d, i, _) => x(d, i));

    /// <summary>Sets the x1 accessor and returns this area generator.</summary>
    public Area<T> X1(Func<T, double> x) => X1((d, _, _) => x(d));

    /// <summary>Sets the x1 accessor to a constant and returns this area generator.</summary>
    public Area<T> X1(double x) => X1(ShapeConstant.Of<T, double>(x));

    // ---- y ----

    /// <summary>Returns the current y0 accessor (JS <c>area.y()</c> is the y0 getter).</summary>
    public Func<T, int, IReadOnlyList<T>, double> Y() => _y0;

    /// <summary>Sets y0 to the specified function, sets y1 to null and returns this area generator.</summary>
    public Area<T> Y(Func<T, int, IReadOnlyList<T>, double> y) { _y0 = y; _y1 = null; return this; }

    /// <summary>Sets y0 to the specified function, sets y1 to null and returns this area generator.</summary>
    public Area<T> Y(Func<T, int, double> y) => Y((d, i, _) => y(d, i));

    /// <summary>Sets y0 to the specified function, sets y1 to null and returns this area generator.</summary>
    public Area<T> Y(Func<T, double> y) => Y((d, _, _) => y(d));

    /// <summary>Sets y0 to the specified constant, sets y1 to null and returns this area generator.</summary>
    public Area<T> Y(double y) => Y(ShapeConstant.Of<T, double>(y));

    /// <summary>Returns the current y0 accessor, which defaults to the constant 0.</summary>
    public Func<T, int, IReadOnlyList<T>, double> Y0() => _y0;

    /// <summary>Sets the y0 accessor and returns this area generator.</summary>
    public Area<T> Y0(Func<T, int, IReadOnlyList<T>, double> y) { _y0 = y; return this; }

    /// <summary>Sets the y0 accessor and returns this area generator.</summary>
    public Area<T> Y0(Func<T, int, double> y) => Y0((d, i, _) => y(d, i));

    /// <summary>Sets the y0 accessor and returns this area generator.</summary>
    public Area<T> Y0(Func<T, double> y) => Y0((d, _, _) => y(d));

    /// <summary>Sets the y0 accessor to a constant and returns this area generator.</summary>
    public Area<T> Y0(double y) => Y0(ShapeConstant.Of<T, double>(y));

    /// <summary>Returns the current y1 accessor, which defaults to <c>d =&gt; d[1]</c> (null: y1 shares y0).</summary>
    public Func<T, int, IReadOnlyList<T>, double>? Y1() => _y1;

    /// <summary>Sets the y1 accessor (null: reuse the y0 value) and returns this area generator.</summary>
    [OverloadResolutionPriority(1)]
    public Area<T> Y1(Func<T, int, IReadOnlyList<T>, double>? y) { _y1 = y; return this; }

    /// <summary>Sets the y1 accessor and returns this area generator.</summary>
    public Area<T> Y1(Func<T, int, double> y) => Y1((d, i, _) => y(d, i));

    /// <summary>Sets the y1 accessor and returns this area generator.</summary>
    public Area<T> Y1(Func<T, double> y) => Y1((d, _, _) => y(d));

    /// <summary>Sets the y1 accessor to a constant and returns this area generator.</summary>
    public Area<T> Y1(double y) => Y1(ShapeConstant.Of<T, double>(y));

    // ---- derived lines ----

    /// <summary>Returns a new line generator that has this area generator’s current defined accessor, curve and context. The line’s x-accessor is this area’s x0-accessor, and the line’s y-accessor is this area’s y0-accessor.</summary>
    public Line<T> LineX0() => AreaLine().X(_x0).Y(_y0);

    /// <summary>Alias for <see cref="LineX0"/>.</summary>
    public Line<T> LineY0() => AreaLine().X(_x0).Y(_y0);

    /// <summary>Returns a new line generator that has this area generator’s current defined accessor, curve and context. The line’s x-accessor is this area’s x0-accessor, and the line’s y-accessor is this area’s y1-accessor.</summary>
    public Line<T> LineY1() => AreaLine().X(_x0).Y(OrZero(_y1));

    /// <summary>Returns a new line generator that has this area generator’s current defined accessor, curve and context. The line’s x-accessor is this area’s x1-accessor, and the line’s y-accessor is this area’s y0-accessor.</summary>
    public Line<T> LineX1() => AreaLine().X(OrZero(_x1)).Y(_y0);

    // ---- defined / curve / context / digits ----

    /// <summary>Returns the current defined accessor, which defaults to a function returning true.</summary>
    public Func<T, int, IReadOnlyList<T>, bool> Defined() => _defined;

    /// <summary>Sets the defined accessor and returns this area generator.</summary>
    public Area<T> Defined(Func<T, int, IReadOnlyList<T>, bool> defined) { _defined = defined; return this; }

    /// <summary>Sets the defined accessor and returns this area generator.</summary>
    public Area<T> Defined(Func<T, int, bool> defined) => Defined((d, i, _) => defined(d, i));

    /// <summary>Sets the defined accessor and returns this area generator.</summary>
    public Area<T> Defined(Func<T, bool> defined) => Defined((d, _, _) => defined(d));

    /// <summary>Sets the defined accessor to a constant and returns this area generator.</summary>
    public Area<T> Defined(bool defined) => Defined(ShapeConstant.Of<T, bool>(defined));

    /// <summary>Returns the current curve factory, which defaults to <see cref="D3.CurveLinear"/>.</summary>
    public CurveFactory Curve() => _curve;

    /// <summary>Sets the curve factory and returns this area generator.</summary>
    public Area<T> Curve(CurveFactory curve)
    {
        _curve = curve;
        if (_context != null) _output = curve.Invoke(_context);
        return this;
    }

    /// <summary>Returns the current rendering context, which defaults to null.</summary>
    public IPathContext? Context() => _context;

    /// <summary>Sets the rendering context (null: return path strings) and returns this area generator.</summary>
    [OverloadResolutionPriority(1)]
    public Area<T> Context(IPathContext? context)
    {
        if (context == null) { _context = null; _output = null; }
        else _output = _curve.Invoke(_context = context);
        return this;
    }

    /// <summary>Returns the current maximum number of fractional digits (default 3; null = no rounding).</summary>
    public double? Digits() => _digits;

    /// <summary>Sets the maximum number of fractional digits (null disables rounding) and returns this area generator.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><c>invalid digits: …</c> if digits is NaN or negative.</exception>
    public Area<T> Digits(double? digits) { _digits = ShapePath.Digits(digits); return this; }

    /// <summary>Converts the generator to a function of the data (JS: the generator is itself a function).</summary>
    public static implicit operator Func<IEnumerable<T>, string?>(Area<T> area) => area.Invoke;
}

public static partial class D3
{
    /// <summary>Constructs a new area generator with the default settings, for data points <c>double[]</c> [x, y] (x0 = <c>d[0]</c>, y0 = 0, y1 = <c>d[1]</c>).</summary>
    public static Area<double[]> Area() => new(null, null, null);

    /// <summary>Constructs a new area generator with the default settings for datum type <typeparamref name="T"/>.</summary>
    public static Area<T> Area<T>() => new(null, null, null);

    /// <summary>Constructs a new area generator with the given x0, y0 and y1 accessors (null = default).</summary>
    public static Area<T> Area<T>(Func<T, int, IReadOnlyList<T>, double>? x0, Func<T, int, IReadOnlyList<T>, double>? y0 = null, Func<T, int, IReadOnlyList<T>, double>? y1 = null) =>
        new(x0, y0, y1);

    /// <summary>Constructs a new area generator with the given x0, y0 and y1 accessors (null = default).</summary>
    public static Area<T> Area<T>(Func<T, int, double> x0, Func<T, int, double>? y0 = null, Func<T, int, double>? y1 = null) =>
        new((d, i, _) => x0(d, i), y0 is null ? null : (d, i, _) => y0(d, i), y1 is null ? null : (d, i, _) => y1(d, i));

    /// <summary>Constructs a new area generator with the given x0, y0 and y1 accessors (null = default).</summary>
    public static Area<T> Area<T>(Func<T, double> x0, Func<T, double>? y0 = null, Func<T, double>? y1 = null) =>
        new((d, _, _) => x0(d), y0 is null ? null : (d, _, _) => y0(d), y1 is null ? null : (d, _, _) => y1(d));

    /// <summary>Constructs a new area generator with a constant x0 (and y0, y1 if given).</summary>
    public static Area<T> Area<T>(double x0, double? y0 = null, double? y1 = null) =>
        new(ShapeConstant.Of<T, double>(x0),
            y0 is double a ? ShapeConstant.Of<T, double>(a) : null,
            y1 is double b ? ShapeConstant.Of<T, double>(b) : null);
}
