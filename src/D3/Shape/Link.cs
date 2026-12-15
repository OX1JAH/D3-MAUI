// Port of d3-shape/src/link.js
using System.Runtime.CompilerServices;

namespace D3Net;

/// <summary>A link datum with a source and a target node, read by the default <see cref="Link{TLink, TNode}"/> accessors (JS <c>d.source</c>, <c>d.target</c>).</summary>
/// <typeparam name="TNode">The node type.</typeparam>
public interface ILinkDatum<out TNode>
{
    /// <summary>The source node.</summary>
    TNode Source { get; }

    /// <summary>The target node.</summary>
    TNode Target { get; }
}

/// <summary>A simple <see cref="ILinkDatum{TNode}"/> (JS <c>{source, target}</c>).</summary>
/// <typeparam name="TNode">The node type.</typeparam>
public class LinkDatum<TNode> : ILinkDatum<TNode>
{
    /// <summary>Creates an empty link datum.</summary>
    public LinkDatum()
    {
    }

    /// <summary>Creates a link datum from source to target.</summary>
    public LinkDatum(TNode source, TNode target)
    {
        Source = source;
        Target = target;
    }

    /// <inheritdoc/>
    public TNode Source { get; set; } = default!;

    /// <inheritdoc/>
    public TNode Target { get; set; } = default!;
}

/// <summary>Shared default accessors of <see cref="Link{TLink, TNode}"/> (one instance per type pair).</summary>
internal static class ShapeLink<TLink, TNode>
{
    // function linkSource(d) { return d.source; }  (undefined → default)
    internal static readonly Func<TLink, int, TNode> Source = (d, _) => d is ILinkDatum<TNode> l ? l.Source : default!;

    // function linkTarget(d) { return d.target; }
    internal static readonly Func<TLink, int, TNode> Target = (d, _) => d is ILinkDatum<TNode> l ? l.Target : default!;
}

/// <summary>
/// A link generator (JS <c>d3.link(curve)</c>, <c>d3.linkHorizontal()</c>, <c>d3.linkVertical()</c>): produces a
/// smooth curve from a source point to a target point, e.g. for node-link diagrams. Create one with
/// <see cref="D3.LinkHorizontal()"/>, <see cref="D3.LinkVertical()"/> or <see cref="D3.Link(CurveFactory)"/>
/// (datum <see cref="ILinkDatum{TNode}"/> of <c>double[]</c> points) or their generic forms, then call
/// <see cref="Invoke(TLink, int)"/>.
/// </summary>
/// <typeparam name="TLink">The link datum type.</typeparam>
/// <typeparam name="TNode">The node type (source and target).</typeparam>
/// <remarks>
/// JS passes all the generator’s arguments through to the accessors (with the first replaced by the source or
/// target node for x and y); in C# the accessors receive the datum (or node) and the index given to
/// <see cref="Invoke(TLink, int)"/> (default 0).
/// </remarks>
public sealed class Link<TLink, TNode>
{
    private readonly CurveFactory _curve;
    private Func<TLink, int, TNode> _source = ShapeLink<TLink, TNode>.Source,
        _target = ShapeLink<TLink, TNode>.Target;
    private Func<TNode, int, double> _x = ShapePoint<TNode>.X2,
        _y = ShapePoint<TNode>.Y2;
    private IPathContext? _context;
    private ICurve? _output;
    private double? _digits = ShapePath.DefaultDigits;

    internal Link(CurveFactory curve) => _curve = curve;

    /// <summary>
    /// Generates a link for the given datum (and index). Returns the SVG path data string, or null if the generator
    /// has a context (the link is then rendered to the context).
    /// </summary>
    public string? Invoke(TLink d, int i = 0)
    {
        D3Net.Path? buffer = null;
        TNode s = _source(d, i);
        TNode t = _target(d, i);
        if (_context == null) _output = _curve.Invoke(buffer = ShapePath.NewPath(_digits));
        ICurve output = _output!;
        output.LineStart();
        output.Point(_x(s, i), _y(s, i));
        output.Point(_x(t, i), _y(t, i));
        output.LineEnd();
        if (buffer != null)
        {
            _output = null;
            return ShapePath.Result(buffer);
        }
        return null;
    }

    /// <summary>Returns the current source accessor, which defaults to reading <see cref="ILinkDatum{TNode}.Source"/>.</summary>
    public Func<TLink, int, TNode> Source() => _source;

    /// <summary>Sets the source accessor and returns this link generator.</summary>
    public Link<TLink, TNode> Source(Func<TLink, int, TNode> source) { _source = source; return this; }

    /// <summary>Sets the source accessor and returns this link generator.</summary>
    public Link<TLink, TNode> Source(Func<TLink, TNode> source) => Source((d, _) => source(d));

    /// <summary>Returns the current target accessor, which defaults to reading <see cref="ILinkDatum{TNode}.Target"/>.</summary>
    public Func<TLink, int, TNode> Target() => _target;

    /// <summary>Sets the target accessor and returns this link generator.</summary>
    public Link<TLink, TNode> Target(Func<TLink, int, TNode> target) { _target = target; return this; }

    /// <summary>Sets the target accessor and returns this link generator.</summary>
    public Link<TLink, TNode> Target(Func<TLink, TNode> target) => Target((d, _) => target(d));

    /// <summary>Returns the current x accessor, which defaults to <c>node =&gt; node[0]</c>.</summary>
    public Func<TNode, int, double> X() => _x;

    /// <summary>Sets the x accessor (applied to the source and target nodes) and returns this link generator.</summary>
    public Link<TLink, TNode> X(Func<TNode, int, double> x) { _x = x; return this; }

    /// <summary>Sets the x accessor and returns this link generator.</summary>
    public Link<TLink, TNode> X(Func<TNode, double> x) => X((d, _) => x(d));

    /// <summary>Sets the x to a constant and returns this link generator.</summary>
    public Link<TLink, TNode> X(double x) => X(ShapeConstant.Of2<TNode, double>(x));

    /// <summary>Returns the current y accessor, which defaults to <c>node =&gt; node[1]</c>.</summary>
    public Func<TNode, int, double> Y() => _y;

    /// <summary>Sets the y accessor (applied to the source and target nodes) and returns this link generator.</summary>
    public Link<TLink, TNode> Y(Func<TNode, int, double> y) { _y = y; return this; }

    /// <summary>Sets the y accessor and returns this link generator.</summary>
    public Link<TLink, TNode> Y(Func<TNode, double> y) => Y((d, _) => y(d));

    /// <summary>Sets the y to a constant and returns this link generator.</summary>
    public Link<TLink, TNode> Y(double y) => Y(ShapeConstant.Of2<TNode, double>(y));

    /// <summary>Returns the current rendering context, which defaults to null.</summary>
    public IPathContext? Context() => _context;

    /// <summary>Sets the rendering context (null: return path strings) and returns this link generator.</summary>
    [OverloadResolutionPriority(1)]
    public Link<TLink, TNode> Context(IPathContext? context)
    {
        if (context == null) { _context = null; _output = null; }
        else _output = _curve.Invoke(_context = context);
        return this;
    }

    /// <summary>Returns the current maximum number of fractional digits (default 3; null = no rounding).</summary>
    public double? Digits() => _digits;

    /// <summary>Sets the maximum number of fractional digits (null disables rounding) and returns this link generator.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><c>invalid digits: …</c> if digits is NaN or negative.</exception>
    public Link<TLink, TNode> Digits(double? digits) { _digits = ShapePath.Digits(digits); return this; }

    /// <summary>Converts the generator to a function of the datum and index (JS: the generator is itself a function).</summary>
    public static implicit operator Func<TLink, int, string?>(Link<TLink, TNode> link) => link.Invoke;
}

/// <summary>
/// A radial link generator (JS <c>d3.linkRadial()</c>): like <see cref="Link{TLink, TNode}"/>, with x and y
/// renamed to <see cref="Angle()"/> (radians, 0 at 12 o’clock) and <see cref="Radius()"/>.
/// </summary>
/// <typeparam name="TLink">The link datum type.</typeparam>
/// <typeparam name="TNode">The node type.</typeparam>
public sealed class LinkRadial<TLink, TNode>
{
    private readonly Link<TLink, TNode> _l;

    internal LinkRadial(Link<TLink, TNode> l) => _l = l;

    /// <summary>Generates a radial link for the given datum (and index).</summary>
    public string? Invoke(TLink d, int i = 0) => _l.Invoke(d, i);

    /// <summary>Returns the current source accessor.</summary>
    public Func<TLink, int, TNode> Source() => _l.Source();

    /// <summary>Sets the source accessor and returns this generator.</summary>
    public LinkRadial<TLink, TNode> Source(Func<TLink, int, TNode> source) { _l.Source(source); return this; }

    /// <summary>Sets the source accessor and returns this generator.</summary>
    public LinkRadial<TLink, TNode> Source(Func<TLink, TNode> source) { _l.Source(source); return this; }

    /// <summary>Returns the current target accessor.</summary>
    public Func<TLink, int, TNode> Target() => _l.Target();

    /// <summary>Sets the target accessor and returns this generator.</summary>
    public LinkRadial<TLink, TNode> Target(Func<TLink, int, TNode> target) { _l.Target(target); return this; }

    /// <summary>Sets the target accessor and returns this generator.</summary>
    public LinkRadial<TLink, TNode> Target(Func<TLink, TNode> target) { _l.Target(target); return this; }

    /// <summary>Returns the current angle accessor, which defaults to <c>node =&gt; node[0]</c>.</summary>
    public Func<TNode, int, double> Angle() => _l.X();

    /// <summary>Sets the angle accessor (radians) and returns this generator.</summary>
    public LinkRadial<TLink, TNode> Angle(Func<TNode, int, double> angle) { _l.X(angle); return this; }

    /// <summary>Sets the angle accessor (radians) and returns this generator.</summary>
    public LinkRadial<TLink, TNode> Angle(Func<TNode, double> angle) { _l.X(angle); return this; }

    /// <summary>Sets the angle to a constant and returns this generator.</summary>
    public LinkRadial<TLink, TNode> Angle(double angle) { _l.X(angle); return this; }

    /// <summary>Returns the current radius accessor, which defaults to <c>node =&gt; node[1]</c>.</summary>
    public Func<TNode, int, double> Radius() => _l.Y();

    /// <summary>Sets the radius accessor and returns this generator.</summary>
    public LinkRadial<TLink, TNode> Radius(Func<TNode, int, double> radius) { _l.Y(radius); return this; }

    /// <summary>Sets the radius accessor and returns this generator.</summary>
    public LinkRadial<TLink, TNode> Radius(Func<TNode, double> radius) { _l.Y(radius); return this; }

    /// <summary>Sets the radius to a constant and returns this generator.</summary>
    public LinkRadial<TLink, TNode> Radius(double radius) { _l.Y(radius); return this; }

    /// <summary>Returns the current rendering context, which defaults to null.</summary>
    public IPathContext? Context() => _l.Context();

    /// <summary>Sets the rendering context (null: return path strings) and returns this generator.</summary>
    [OverloadResolutionPriority(1)]
    public LinkRadial<TLink, TNode> Context(IPathContext? context) { _l.Context(context); return this; }

    /// <summary>Returns the current maximum number of fractional digits (default 3; null = no rounding).</summary>
    public double? Digits() => _l.Digits();

    /// <summary>Sets the maximum number of fractional digits (null disables rounding) and returns this generator.</summary>
    public LinkRadial<TLink, TNode> Digits(double? digits) { _l.Digits(digits); return this; }

    /// <summary>Converts the generator to a function of the datum and index (JS: the generator is itself a function).</summary>
    public static implicit operator Func<TLink, int, string?>(LinkRadial<TLink, TNode> link) => link.Invoke;
}

public static partial class D3
{
    /// <summary>Returns a new link generator using the specified curve (e.g. <see cref="CurveBumpX"/>), for <see cref="ILinkDatum{TNode}"/> data with <c>double[]</c> [x, y] nodes.</summary>
    public static Link<ILinkDatum<double[]>, double[]> Link(CurveFactory curve) => new(curve);

    /// <summary>Returns a new link generator using the specified curve, for link type <typeparamref name="TLink"/> and node type <typeparamref name="TNode"/>.</summary>
    public static Link<TLink, TNode> Link<TLink, TNode>(CurveFactory curve) => new(curve);

    /// <summary>Shorthand for <c>Link(CurveBumpX)</c>: horizontal tangents (for trees rooted on the left).</summary>
    public static Link<ILinkDatum<double[]>, double[]> LinkHorizontal() => new(ShapeCurveBump.X);

    /// <summary>Shorthand for <c>Link&lt;TLink, TNode&gt;(CurveBumpX)</c>.</summary>
    public static Link<TLink, TNode> LinkHorizontal<TLink, TNode>() => new(ShapeCurveBump.X);

    /// <summary>Shorthand for <c>Link(CurveBumpY)</c>: vertical tangents (for trees rooted on the top).</summary>
    public static Link<ILinkDatum<double[]>, double[]> LinkVertical() => new(ShapeCurveBump.Y);

    /// <summary>Shorthand for <c>Link&lt;TLink, TNode&gt;(CurveBumpY)</c>.</summary>
    public static Link<TLink, TNode> LinkVertical<TLink, TNode>() => new(ShapeCurveBump.Y);

    /// <summary>Returns a new radial link generator (tangents radial; for radial trees), for <see cref="ILinkDatum{TNode}"/> data with <c>double[]</c> [angle, radius] nodes.</summary>
    public static LinkRadial<ILinkDatum<double[]>, double[]> LinkRadial() => new(new Link<ILinkDatum<double[]>, double[]>(ShapeCurveBump.Radial));

    /// <summary>Returns a new radial link generator for link type <typeparamref name="TLink"/> and node type <typeparamref name="TNode"/>.</summary>
    public static LinkRadial<TLink, TNode> LinkRadial<TLink, TNode>() => new(new Link<TLink, TNode>(ShapeCurveBump.Radial));
}
