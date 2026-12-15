// Port of d3-shape/src/line.js
using System.Runtime.CompilerServices;

namespace D3Net;

/// <summary>
/// A line generator (JS <c>d3.line()</c>): produces a spline or polyline, as in a line chart. Create one with
/// <see cref="D3.Line()"/> (datum <c>double[]</c> [x, y]) or <see cref="D3.Line{T}()"/> for any datum type, configure
/// it with the getter/setter methods and call <see cref="Invoke"/> with the data.
/// </summary>
/// <typeparam name="T">The datum type.</typeparam>
/// <remarks>
/// Accessors receive <c>(d, i, data)</c> like JS; overloads accept <c>(d)</c>, <c>(d, i)</c> or a constant. Getters
/// return the stored <c>(d, i, data)</c> accessor: the very delegate that was set with the 3-argument overload, or a
/// wrapper around a 1-/2-argument delegate or constant.
/// </remarks>
public sealed class Line<T>
{
    private Func<T, int, IReadOnlyList<T>, double> _x;
    private Func<T, int, IReadOnlyList<T>, double> _y;
    private Func<T, int, IReadOnlyList<T>, bool> _defined = ShapeConstant.Of<T, bool>(true);
    private IPathContext? _context;
    private CurveFactory _curve = ShapeCurveLinear.Instance;
    private ICurve? _output;
    private double? _digits = ShapePath.DefaultDigits;

    internal Line(Func<T, int, IReadOnlyList<T>, double>? x, Func<T, int, IReadOnlyList<T>, double>? y)
    {
        // x = typeof x === "function" ? x : (x === undefined) ? pointX : constant(x);
        _x = x ?? ShapePoint<T>.X;
        _y = y ?? ShapePoint<T>.Y;
    }

    /// <summary>
    /// Generates a line for the given array of data. Returns the SVG path data string, or null if the line
    /// generator has a context (the line is then rendered to the context as a sequence of path method calls) or if
    /// the generated path is empty.
    /// </summary>
    public string? Invoke(IEnumerable<T> data)
    {
        IReadOnlyList<T> d = ShapeArray.From(data);
        int i,
            n = d.Count;
        T di = default!;
        bool defined0 = false;
        D3Net.Path? buffer = null;

        if (_context == null) _output = _curve.Invoke(buffer = ShapePath.NewPath(_digits));
        ICurve output = _output!;

        for (i = 0; i <= n; ++i)
        {
            if (!(i < n && _defined(di = d[i], i, d)) == defined0)
            {
                if (defined0 = !defined0) output.LineStart();
                else output.LineEnd();
            }
            if (defined0) output.Point(_x(di, i, d), _y(di, i, d));
        }

        if (buffer != null)
        {
            _output = null;
            return ShapePath.Result(buffer);
        }
        return null;
    }

    /// <summary>Returns the current x accessor, which defaults to <c>d =&gt; d[0]</c>.</summary>
    public Func<T, int, IReadOnlyList<T>, double> X() => _x;

    /// <summary>Sets the x accessor to the specified function and returns this line generator.</summary>
    public Line<T> X(Func<T, int, IReadOnlyList<T>, double> x) { _x = x; return this; }

    /// <summary>Sets the x accessor to the specified function and returns this line generator.</summary>
    public Line<T> X(Func<T, int, double> x) => X((d, i, _) => x(d, i));

    /// <summary>Sets the x accessor to the specified function and returns this line generator.</summary>
    public Line<T> X(Func<T, double> x) => X((d, _, _) => x(d));

    /// <summary>Sets the x accessor to the specified constant and returns this line generator.</summary>
    public Line<T> X(double x) => X(ShapeConstant.Of<T, double>(x));

    /// <summary>Returns the current y accessor, which defaults to <c>d =&gt; d[1]</c>.</summary>
    public Func<T, int, IReadOnlyList<T>, double> Y() => _y;

    /// <summary>Sets the y accessor to the specified function and returns this line generator.</summary>
    public Line<T> Y(Func<T, int, IReadOnlyList<T>, double> y) { _y = y; return this; }

    /// <summary>Sets the y accessor to the specified function and returns this line generator.</summary>
    public Line<T> Y(Func<T, int, double> y) => Y((d, i, _) => y(d, i));

    /// <summary>Sets the y accessor to the specified function and returns this line generator.</summary>
    public Line<T> Y(Func<T, double> y) => Y((d, _, _) => y(d));

    /// <summary>Sets the y accessor to the specified constant and returns this line generator.</summary>
    public Line<T> Y(double y) => Y(ShapeConstant.Of<T, double>(y));

    /// <summary>Returns the current defined accessor, which defaults to a function returning true.</summary>
    public Func<T, int, IReadOnlyList<T>, bool> Defined() => _defined;

    /// <summary>
    /// Sets the defined accessor and returns this line generator. Undefined elements (for which it returns false)
    /// split the line into separate segments, which is useful for data with missing values.
    /// </summary>
    public Line<T> Defined(Func<T, int, IReadOnlyList<T>, bool> defined) { _defined = defined; return this; }

    /// <summary>Sets the defined accessor and returns this line generator.</summary>
    public Line<T> Defined(Func<T, int, bool> defined) => Defined((d, i, _) => defined(d, i));

    /// <summary>Sets the defined accessor and returns this line generator.</summary>
    public Line<T> Defined(Func<T, bool> defined) => Defined((d, _, _) => defined(d));

    /// <summary>Sets the defined accessor to the specified constant and returns this line generator.</summary>
    public Line<T> Defined(bool defined) => Defined(ShapeConstant.Of<T, bool>(defined));

    /// <summary>Returns the current curve factory, which defaults to <see cref="D3.CurveLinear"/>.</summary>
    public CurveFactory Curve() => _curve;

    /// <summary>Sets the curve factory and returns this line generator.</summary>
    public Line<T> Curve(CurveFactory curve)
    {
        _curve = curve;
        if (_context != null) _output = curve.Invoke(_context);
        return this;
    }

    /// <summary>Returns the current rendering context, which defaults to null.</summary>
    public IPathContext? Context() => _context;

    /// <summary>
    /// Sets the rendering context and returns this line generator. If the context is not null, the generated line
    /// is rendered to it as a sequence of path method calls; otherwise <see cref="Invoke"/> returns a path string.
    /// </summary>
    [OverloadResolutionPriority(1)]
    public Line<T> Context(IPathContext? context)
    {
        if (context == null) { _context = null; _output = null; }
        else _output = _curve.Invoke(_context = context);
        return this;
    }

    /// <summary>Returns the current maximum number of fractional digits (default 3; null = no rounding).</summary>
    public double? Digits() => _digits;

    /// <summary>
    /// Sets the maximum number of fractional digits of the generated path string (null disables rounding) and
    /// returns this line generator. Only applies when the context is null.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"><c>invalid digits: …</c> if digits is NaN or negative.</exception>
    public Line<T> Digits(double? digits) { _digits = ShapePath.Digits(digits); return this; }

    /// <summary>Converts the generator to a function of the data (JS: the generator is itself a function).</summary>
    public static implicit operator Func<IEnumerable<T>, string?>(Line<T> line) => line.Invoke;
}

public static partial class D3
{
    /// <summary>Constructs a new line generator with the default settings, for data points <c>double[]</c> [x, y].</summary>
    public static Line<double[]> Line() => new(null, null);

    /// <summary>Constructs a new line generator with the default settings (x = <c>d[0]</c>, y = <c>d[1]</c>) for datum type <typeparamref name="T"/>.</summary>
    public static Line<T> Line<T>() => new(null, null);

    /// <summary>Constructs a new line generator with the given x and y accessors (null = default).</summary>
    public static Line<T> Line<T>(Func<T, int, IReadOnlyList<T>, double>? x, Func<T, int, IReadOnlyList<T>, double>? y = null) => new(x, y);

    /// <summary>Constructs a new line generator with the given x and y accessors (null = default).</summary>
    public static Line<T> Line<T>(Func<T, int, double> x, Func<T, int, double>? y = null) =>
        new((d, i, _) => x(d, i), y is null ? null : (d, i, _) => y(d, i));

    /// <summary>Constructs a new line generator with the given x and y accessors (null = default).</summary>
    public static Line<T> Line<T>(Func<T, double> x, Func<T, double>? y = null) =>
        new((d, _, _) => x(d), y is null ? null : (d, _, _) => y(d));

    /// <summary>Constructs a new line generator with a constant x (and y, if given).</summary>
    public static Line<T> Line<T>(double x, double? y = null) =>
        new(ShapeConstant.Of<T, double>(x), y is double yy ? ShapeConstant.Of<T, double>(yy) : null);
}
