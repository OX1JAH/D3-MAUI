// Port of d3-geo/src/projection/transverseMercator.js
using static D3Net.GeoMath;

namespace D3Net;

internal static class GeoTransverseMercator
{
    private static double[] TransverseMercatorRaw(double lambda, double phi) => [Log(Tan((HalfPi + phi) / 2)), -lambda];

    private static double[] TransverseMercatorInvert(double x, double y) => [-y, 2 * Atan(Exp(x)) - HalfPi];

    internal static readonly GeoRawProjection Raw = new(TransverseMercatorRaw, TransverseMercatorInvert);
}

/// <summary>
/// The transverse spherical Mercator projection returned by <see cref="D3.GeoTransverseMercator"/>. Its center and
/// rotation are expressed in the transverse frame (gamma is offset by 90°).
/// </summary>
public sealed class GeoTransverseMercatorProjection : GeoMercatorProjection<GeoTransverseMercatorProjection>
{
    internal GeoTransverseMercatorProjection() : base(D3Net.GeoTransverseMercator.Raw)
    {
        // JS: return rotate([0, 0, 90]).scale(159.155) — with the base rotate.
        base.Rotate([0, 0, 90]);
    }

    /// <inheritdoc/>
    public override double[] Center()
    {
        var _ = base.Center();
        return [_[1], -_[0]];
    }

    /// <inheritdoc/>
    public override GeoTransverseMercatorProjection Center(double[] _) => base.Center([-_[1], _[0]]);

    /// <inheritdoc/>
    public override double[] Rotate()
    {
        var _ = base.Rotate();
        return [_[0], _[1], _[2] - 90];
    }

    /// <inheritdoc/>
    public override GeoTransverseMercatorProjection Rotate(double[] _) =>
        base.Rotate([_[0], _[1], _.Length > 2 ? _[2] + 90 : 90]);
}

public static partial class D3
{
    /// <summary>The raw transverse spherical Mercator projection.</summary>
    public static GeoRawProjection GeoTransverseMercatorRaw => D3Net.GeoTransverseMercator.Raw;

    /// <summary>The transverse spherical Mercator projection.</summary>
    public static GeoTransverseMercatorProjection GeoTransverseMercator() =>
        new GeoTransverseMercatorProjection()
            .Scale(159.155);
}
