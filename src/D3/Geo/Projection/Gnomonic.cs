// Port of d3-geo/src/projection/gnomonic.js
using static D3Net.GeoMath;

namespace D3Net;

internal static class GeoGnomonic
{
    private static double[] GnomonicRaw(double x, double y)
    {
        double cy = Cos(y), k = Cos(x) * cy;
        return [cy * Sin(x) / k, Sin(y) / k];
    }

    internal static readonly GeoRawProjection Raw = new(GnomonicRaw, GeoAzimuthal.AzimuthalInvert(Atan));
}

public static partial class D3
{
    /// <summary>The raw gnomonic projection.</summary>
    public static GeoRawProjection GeoGnomonicRaw => D3Net.GeoGnomonic.Raw;

    /// <summary>The gnomonic projection.</summary>
    public static D3Net.GeoProjection GeoGnomonic() =>
        GeoProjection(GeoGnomonicRaw)
            .Scale(144.049)
            .ClipAngle(60);
}
