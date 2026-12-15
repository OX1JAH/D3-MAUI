// Part of the C# element tree (src/D3/Dom) — mirrors Geometry Interfaces §3 DOMRect, §2 DOMPoint, §6 DOMMatrix (2D
// subset; also standing in for SVGRect, SVGPoint and SVGMatrix, which are aliases of these in SVG 2).
namespace D3Net;

/// <summary>A rectangle (DOM <c>DOMRect</c>; also SVG <c>SVGRect</c>, e.g. <c>svg.viewBox.baseVal</c>).</summary>
public sealed class DomRect
{
    /// <summary>Creates a rectangle.</summary>
    public DomRect(double x = 0, double y = 0, double width = 0, double height = 0)
    {
        X = x; Y = y; Width = width; Height = height;
    }

    /// <summary>The x coordinate of the origin.</summary>
    public double X { get; set; }
    /// <summary>The y coordinate of the origin.</summary>
    public double Y { get; set; }
    /// <summary>The width (may be negative).</summary>
    public double Width { get; set; }
    /// <summary>The height (may be negative).</summary>
    public double Height { get; set; }
    /// <summary>min(x, x + width).</summary>
    public double Left => Math.Min(X, X + Width);
    /// <summary>min(y, y + height).</summary>
    public double Top => Math.Min(Y, Y + Height);
    /// <summary>max(x, x + width).</summary>
    public double Right => Math.Max(X, X + Width);
    /// <summary>max(y, y + height).</summary>
    public double Bottom => Math.Max(Y, Y + Height);

    /// <inheritdoc/>
    public override string ToString() => $"DomRect({Js.NumberToString(X)}, {Js.NumberToString(Y)}, {Js.NumberToString(Width)}, {Js.NumberToString(Height)})";
}

/// <summary>A point (DOM <c>DOMPoint</c>; also SVG <c>SVGPoint</c> as returned by <c>svg.createSVGPoint()</c>).</summary>
public sealed class DomPoint
{
    /// <summary>Creates a point.</summary>
    public DomPoint(double x = 0, double y = 0, double z = 0, double w = 1)
    {
        X = x; Y = y; Z = z; W = w;
    }

    /// <summary>The x coordinate.</summary>
    public double X { get; set; }
    /// <summary>The y coordinate.</summary>
    public double Y { get; set; }
    /// <summary>The z coordinate.</summary>
    public double Z { get; set; }
    /// <summary>The w (perspective) coordinate.</summary>
    public double W { get; set; }

    /// <summary>Returns this point transformed by <paramref name="matrix"/> (2D: x' = a x + c y + e, y' = b x + d y + f).</summary>
    public DomPoint MatrixTransform(DomMatrix matrix) =>
        new(matrix.A * X + matrix.C * Y + matrix.E * W, matrix.B * X + matrix.D * Y + matrix.F * W, Z, W);

    /// <inheritdoc/>
    public override string ToString() => $"DomPoint({Js.NumberToString(X)}, {Js.NumberToString(Y)})";
}

/// <summary>
/// A 2D affine matrix [a c e; b d f; 0 0 1] (DOM <c>DOMMatrix</c> 2D subset; also SVG <c>SVGMatrix</c>, as returned
/// by <c>getScreenCTM()</c>). Methods return new matrices; the fields are mutable like in the DOM.
/// </summary>
public sealed class DomMatrix
{
    /// <summary>Creates a matrix; the default is the identity.</summary>
    public DomMatrix(double a = 1, double b = 0, double c = 0, double d = 1, double e = 0, double f = 0)
    {
        A = a; B = b; C = c; D = d; E = e; F = f;
    }

    /// <summary>The identity matrix.</summary>
    public static DomMatrix Identity => new();

    /// <summary>Scale x / skew component.</summary>
    public double A { get; set; }
    /// <summary>Skew y component.</summary>
    public double B { get; set; }
    /// <summary>Skew x component.</summary>
    public double C { get; set; }
    /// <summary>Scale y component.</summary>
    public double D { get; set; }
    /// <summary>Translate x.</summary>
    public double E { get; set; }
    /// <summary>Translate y.</summary>
    public double F { get; set; }

    /// <summary>Whether this is the identity matrix.</summary>
    public bool IsIdentity => A == 1 && B == 0 && C == 0 && D == 1 && E == 0 && F == 0;

    /// <summary>this × <paramref name="other"/> (apply <paramref name="other"/> first, then this).</summary>
    public DomMatrix Multiply(DomMatrix other) => new(
        A * other.A + C * other.B,
        B * other.A + D * other.B,
        A * other.C + C * other.D,
        B * other.C + D * other.D,
        A * other.E + C * other.F + E,
        B * other.E + D * other.F + F);

    /// <summary>The inverse matrix (all NaN when not invertible, as DOMMatrix does).</summary>
    public DomMatrix Inverse()
    {
        double det = A * D - B * C;
        if (det == 0 || double.IsNaN(det)) return new DomMatrix(double.NaN, double.NaN, double.NaN, double.NaN, double.NaN, double.NaN);
        return new DomMatrix(
            D / det, -B / det, -C / det, A / det,
            (C * F - D * E) / det, (B * E - A * F) / det);
    }

    /// <summary>This matrix followed by a translation.</summary>
    public DomMatrix Translate(double tx, double ty = 0) => Multiply(new DomMatrix(1, 0, 0, 1, tx, ty));

    /// <summary>This matrix followed by a scale.</summary>
    public DomMatrix Scale(double sx, double? sy = null) => Multiply(new DomMatrix(sx, 0, 0, sy ?? sx, 0, 0));

    /// <summary>This matrix followed by a rotation of <paramref name="degrees"/>.</summary>
    public DomMatrix Rotate(double degrees)
    {
        double r = degrees * Math.PI / 180, cos = Js.Cos(r), sin = Js.Sin(r);
        return Multiply(new DomMatrix(cos, sin, -sin, cos, 0, 0));
    }

    /// <summary>Transforms a point.</summary>
    public DomPoint TransformPoint(DomPoint point) => point.MatrixTransform(this);

    /// <inheritdoc/>
    public override string ToString() =>
        $"matrix({Js.NumberToString(A)}, {Js.NumberToString(B)}, {Js.NumberToString(C)}, {Js.NumberToString(D)}, {Js.NumberToString(E)}, {Js.NumberToString(F)})";
}
