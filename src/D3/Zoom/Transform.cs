// Port of d3-zoom/src/transform.js
namespace D3Net;

/// <summary>
/// A zoom transform (JS <c>ZoomTransform</c>, exported as <c>d3.ZoomTransform</c>): a uniform scale
/// <see cref="K"/> followed by a translation (<see cref="X"/>, <see cref="Y"/>). Applying it to a point [x0, y0]
/// gives [x0 × k + tx, y0 × k + ty]. Instances are immutable; the methods return new transforms.
/// </summary>
public sealed class ZoomTransform : IEquatable<ZoomTransform>
{
    /// <summary>Creates the transform with scale <paramref name="k"/> and translation (<paramref name="x"/>, <paramref name="y"/>) (JS <c>new ZoomTransform(k, x, y)</c>).</summary>
    public ZoomTransform(double k, double x, double y)
    {
        K = k;
        X = x;
        Y = y;
    }

    /// <summary>The scale factor k.</summary>
    public double K { get; }

    /// <summary>The translation amount tx along the x-axis.</summary>
    public double X { get; }

    /// <summary>The translation amount ty along the y-axis.</summary>
    public double Y { get; }

    /// <summary>Returns a transform whose scale k1 is this scale times <paramref name="k"/> (this transform when k is 1) (transform.scale(k)).</summary>
    public ZoomTransform Scale(double k)
    {
        return k == 1 ? this : new ZoomTransform(K * k, X, Y);
    }

    /// <summary>
    /// Returns a transform whose translation is tx + k × <paramref name="x"/> and ty + k × <paramref name="y"/>
    /// (this transform when both are 0) (transform.translate(x, y)).
    /// </summary>
    public ZoomTransform Translate(double x, double y)
    {
        return (x == 0) & (y == 0) ? this : new ZoomTransform(K, X + K * x, Y + K * y);
    }

    /// <summary>Returns the transformation of <paramref name="point"/> [x, y]: [x × k + tx, y × k + ty] (transform.apply(point)).</summary>
    public double[] Apply(IReadOnlyList<double> point)
    {
        return [point[0] * K + X, point[1] * K + Y];
    }

    /// <summary>Returns the transformation of the x-coordinate: x × k + tx (transform.applyX(x)).</summary>
    public double ApplyX(double x)
    {
        return x * K + X;
    }

    /// <summary>Returns the transformation of the y-coordinate: y × k + ty (transform.applyY(y)).</summary>
    public double ApplyY(double y)
    {
        return y * K + Y;
    }

    /// <summary>Returns the inverse transformation of <paramref name="location"/>: [(x − tx) / k, (y − ty) / k] (transform.invert(location)).</summary>
    public double[] Invert(IReadOnlyList<double> location)
    {
        return [(location[0] - X) / K, (location[1] - Y) / K];
    }

    /// <summary>Returns the inverse transformation of the x-coordinate: (x − tx) / k (transform.invertX(x)).</summary>
    public double InvertX(double x)
    {
        return (x - X) / K;
    }

    /// <summary>Returns the inverse transformation of the y-coordinate: (y − ty) / k (transform.invertY(y)).</summary>
    public double InvertY(double y)
    {
        return (y - Y) / K;
    }

    /// <summary>
    /// Returns a copy of the continuous scale <paramref name="x"/> whose domain is transformed: the range is inverted
    /// through <see cref="InvertX"/> and then through the scale (transform.rescaleX(x)). The scale is not modified.
    /// </summary>
    public TScale RescaleX<TScale>(TScale x) where TScale : IZoomScale<TScale>
    {
        return x.Copy().Domain(x.Range().Select(InvertX).Select(v => x.Invert(v)).ToList());
    }

    /// <summary>Like <see cref="RescaleX{TScale}"/> for the y-axis, through <see cref="InvertY"/> (transform.rescaleY(y)).</summary>
    public TScale RescaleY<TScale>(TScale y) where TScale : IZoomScale<TScale>
    {
        return y.Copy().Domain(y.Range().Select(InvertY).Select(v => y.Invert(v)).ToList());
    }

    /// <summary>The SVG transform string <c>"translate(tx,ty) scale(k)"</c>, numbers formatted as JS does (transform.toString()).</summary>
    public override string ToString()
    {
        return "translate(" + Js.NumberToString(X) + "," + Js.NumberToString(Y) + ") scale(" + Js.NumberToString(K) + ")";
    }

    /// <summary>
    /// Value equality like <c>assert.deepStrictEqual</c> on two transforms: k, x and y compared with JS
    /// <c>Object.is</c> (NaN equals NaN, 0 differs from −0).
    /// </summary>
    public bool Equals(ZoomTransform? other) =>
        other is not null && Js.ObjectIs(K, other.K) && Js.ObjectIs(X, other.X) && Js.ObjectIs(Y, other.Y);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => Equals(obj as ZoomTransform);

    /// <inheritdoc/>
    public override int GetHashCode() => HashCode.Combine(K, X, Y);
}

/// <summary>The identity transform instance (internal backing of <see cref="D3.ZoomIdentity"/>).</summary>
internal static class ZoomTransforms
{
    public static readonly ZoomTransform Identity = new(1, 0, 0);

    public const string ZoomProperty = "__zoom";

    // JS transform(node): `while (!node.__zoom) if (!(node = node.parentNode)) return identity; return node.__zoom;`
    public static ZoomTransform Transform(DomEventTarget node)
    {
        DomEventTarget? n = node;
        ZoomTransform? z;
        while ((z = n!.GetProperty(ZoomProperty) as ZoomTransform) == null)
        {
            if ((n = (n as DomNode)?.ParentNode) == null) return Identity;
        }
        return z;
    }
}

public static partial class D3
{
    /// <summary>The identity transform, where k = 1, tx = ty = 0 (d3.zoomIdentity).</summary>
    public static D3Net.ZoomTransform ZoomIdentity => ZoomTransforms.Identity;

    /// <summary>
    /// Returns the current transform of <paramref name="node"/> (d3.zoomTransform(node)): its <c>__zoom</c> property,
    /// or else the nearest ancestor's, or else <see cref="ZoomIdentity"/>. Read it from a zoomable element, not from
    /// the zoom event's target.
    /// </summary>
    public static D3Net.ZoomTransform ZoomTransform(DomEventTarget node) => ZoomTransforms.Transform(node);
}
