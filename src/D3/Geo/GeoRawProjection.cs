// No JS source file: the C# form of d3-geo's "raw projection" functions — a function (λ, φ) ↦ [x, y] in radians
// with an optional invert method (README "Raw projections"). Also used for rotations and compositions (compose.js,
// rotation.js), which are the same kind of function in JS.
namespace D3Net;

/// <summary>
/// A raw projection: a point transformation (λ, φ) ↦ [x, y] taking spherical coordinates in radians and returning
/// planar coordinates, with an optional inverse. Pass it to <see cref="D3.GeoProjection(GeoRawProjection)"/> to obtain a
/// configurable projection. The built-in raw projections are <see cref="D3.GeoEquirectangularRaw"/>,
/// <see cref="D3.GeoMercatorRaw"/>, <see cref="D3.GeoConicConformalRaw"/>… .
/// </summary>
public sealed class GeoRawProjection
{
    private readonly Func<double, double, double[]> _forward;
    private readonly Func<double, double, double[]?>? _invert;

    /// <summary>Creates a raw projection from a forward function and an optional inverse.</summary>
    public GeoRawProjection(Func<double, double, double[]> forward, Func<double, double, double[]?>? invert = null)
    {
        _forward = forward ?? throw new ArgumentNullException(nameof(forward));
        _invert = invert;
    }

    /// <summary>Projects the point (λ, φ) in radians (JS <c>raw(lambda, phi)</c>).</summary>
    public double[] Invoke(double lambda, double phi) => _forward(lambda, phi);

    /// <summary>True if this raw projection has an inverse (JS <c>raw.invert</c> is defined).</summary>
    public bool HasInvert => _invert != null;

    /// <summary>
    /// Inverse-projects the point (x, y) to (λ, φ) in radians (JS <c>raw.invert(x, y)</c>).
    /// Throws if <see cref="HasInvert"/> is false (JS: <c>raw.invert is not a function</c>).
    /// </summary>
    public double[]? Invert(double x, double y) =>
        (_invert ?? throw new InvalidOperationException("raw.invert is not a function"))(x, y);

    /// <summary>The forward function.</summary>
    public Func<double, double, double[]> Forward => _forward;

    /// <summary>The inverse function, or null (JS <c>raw.invert</c>).</summary>
    public Func<double, double, double[]?>? InvertFunction => _invert;
}
