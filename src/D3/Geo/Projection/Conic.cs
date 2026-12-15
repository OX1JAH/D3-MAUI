// Port of d3-geo/src/projection/conic.js
using static D3Net.GeoMath;

namespace D3Net;

/// <summary>
/// A conic projection (JS <c>conicProjection(projectAt)</c>): a projection with two standard
/// <see cref="Parallels()"/>. Returned by <see cref="D3.GeoConicConformal"/>, <see cref="D3.GeoConicEqualArea"/>,
/// <see cref="D3.GeoConicEquidistant"/> and <see cref="D3.GeoAlbers"/>.
/// </summary>
public sealed class GeoConicProjection : GeoProjection<GeoConicProjection>
{
    private double _phi0 = 0, _phi1 = Pi / 3;
    private readonly Func<double, double, GeoRawProjection> _projectAt;

    internal GeoConicProjection(Func<double, double, GeoRawProjection> projectAt)
    {
        _projectAt = projectAt;
        Mutate(_projectAt(_phi0, _phi1));
    }

    /// <summary>Returns the projection’s two standard parallels [φ0, φ1] in degrees.</summary>
    public double[] Parallels() => [_phi0 * Degrees, _phi1 * Degrees];

    /// <summary>Sets the projection’s two standard parallels [φ0, φ1] in degrees.</summary>
    public GeoConicProjection Parallels(double[] _) => Mutate(_projectAt(_phi0 = _[0] * Radians, _phi1 = _[1] * Radians));
}
