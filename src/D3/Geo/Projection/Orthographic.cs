// Port of d3-geo/src/projection/orthographic.js
using static D3Net.GeoMath;

namespace D3Net;

internal static class GeoOrthographic
{
    private static double[] OrthographicRaw(double x, double y) => [Cos(y) * Sin(x), Sin(y)];

    internal static readonly GeoRawProjection Raw = new(OrthographicRaw, GeoAzimuthal.AzimuthalInvert(Asin));
}

public static partial class D3
{
    /// <summary>The raw orthographic projection.</summary>
    public static GeoRawProjection GeoOrthographicRaw => D3Net.GeoOrthographic.Raw;

    /// <summary>The orthographic projection.</summary>
    public static D3Net.GeoProjection GeoOrthographic() =>
        GeoProjection(GeoOrthographicRaw)
            .Scale(249.5)
            .ClipAngle(90 + GeoMath.Epsilon);
}
