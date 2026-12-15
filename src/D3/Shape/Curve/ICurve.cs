// No JS source file: the C# form of d3-shape's implicit curve protocol (see d3-shape README, "Custom Curves").
// A JS curve is a function curve(context) returning an object with areaStart/areaEnd/lineStart/lineEnd/point.
namespace D3Net;

/// <summary>
/// A curve: the object returned by a curve factory for a given drawing context. Generators (line, area, link)
/// call it to turn a sequence of discrete points into a continuous path drawn on an <see cref="IPathContext"/>.
/// Implement this interface (and wrap it in a <see cref="CurveFactory"/>) to write a custom curve.
/// </summary>
/// <remarks>
/// Protocol: for every line segment the generator calls <see cref="LineStart"/>, then <see cref="Point"/> for each
/// defined point, then <see cref="LineEnd"/>. An area calls <see cref="AreaStart"/> before its topline and
/// <see cref="AreaEnd"/> after its baseline (the baseline is drawn as a second line, in reverse order).
/// </remarks>
public interface ICurve
{
    /// <summary>Indicates the start of a new area segment. Each area segment consists of exactly two line segments: the topline, followed by the baseline, with the baseline points in reverse order.</summary>
    void AreaStart();

    /// <summary>Indicates the end of the current area segment.</summary>
    void AreaEnd();

    /// <summary>Indicates the start of a new line segment. Zero or more points will follow.</summary>
    void LineStart();

    /// <summary>Indicates the end of the current line segment.</summary>
    void LineEnd();

    /// <summary>Indicates a new point in the current line segment with the given x- and y-values.</summary>
    void Point(double x, double y);
}

/// <summary>
/// A curve factory: the C# form of a JS curve function <c>curve(context)</c>. <see cref="Invoke"/> returns a new
/// <see cref="ICurve"/> that draws on the given context. All the built-in curves (<c>D3.CurveLinear</c>,
/// <c>D3.CurveBasis</c>, <c>D3.CurveCardinal</c>…) are instances of this class (parameterised ones are subclasses
/// with <c>Tension</c>, <c>Alpha</c> or <c>Beta</c> methods returning new factories, as in JS).
/// </summary>
/// <example>A custom curve: <c>var myCurve = new CurveFactory(context =&gt; new MyCurve(context));</c></example>
public class CurveFactory
{
    private readonly Func<IPathContext, ICurve>? _factory;

    /// <summary>Creates a curve factory from a function that creates a curve for a context.</summary>
    public CurveFactory(Func<IPathContext, ICurve> factory)
    {
        ArgumentNullException.ThrowIfNull(factory);
        _factory = factory;
    }

    /// <summary>For subclasses that override <see cref="Invoke"/>.</summary>
    protected CurveFactory()
    {
    }

    /// <summary>Returns a new curve that draws on <paramref name="context"/> (JS <c>curve(context)</c>).</summary>
    public virtual ICurve Invoke(IPathContext context) =>
        _factory is not null ? _factory(context) : throw new InvalidOperationException("CurveFactory.Invoke must be overridden.");

    /// <summary>Wraps a curve-creating function as a curve factory.</summary>
    public static implicit operator CurveFactory(Func<IPathContext, ICurve> factory) => new(factory);
}

/// <summary>Internal helper: JS truthiness of the numeric <c>_line</c> state shared by the curves.</summary>
internal static class CurveState
{
    /// <summary>JS <c>if (this._line)</c>: false for 0 and NaN (NaN also stands for the initial <c>undefined</c>).</summary>
    internal static bool T(double v) => v != 0 && !double.IsNaN(v);
}
