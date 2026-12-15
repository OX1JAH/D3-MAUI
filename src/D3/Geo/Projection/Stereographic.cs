// Port of d3-geo/src/projection/stereographic.js
using static D3Net.GeoMath;

namespace D3Net;

internal static class GeoStereographic
{
    private static double[] StereographicRaw(double x, double y)
    {
        double cy = Cos(y), k = 1 + Cos(x) * cy;
        return [cy * Sin(x) / k, Sin(y) / k];
    }

    internal static readonly GeoRawProjection Raw = new(StereographicRaw, GeoAzimuthal.AzimuthalInvert(z => 2 * Atan(z)));
}

public static partial class D3
{
    /// <summary>The raw stereographic projection.</summary>
    public static GeoRawProjection GeoStereographicRaw => D3Net.GeoStereographic.Raw;

    /// <summary>The stereographic projection.</summary>
    public static D3Net.GeoProjection GeoStereographic() =>
        GeoProjection(GeoStereographicRaw)
            .Scale(250)
            .ClipAngle(142);
}
