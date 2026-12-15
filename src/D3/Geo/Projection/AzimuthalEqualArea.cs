// Port of d3-geo/src/projection/azimuthalEqualArea.js
using static D3Net.GeoMath;

namespace D3Net;

internal static class GeoAzimuthalEqualArea
{
    internal static readonly GeoRawProjection Raw = new(
        GeoAzimuthal.AzimuthalRaw(cxcy => Sqrt(2 / (1 + cxcy))),
        GeoAzimuthal.AzimuthalInvert(z => 2 * Asin(z / 2)));
}

public static partial class D3
{
    /// <summary>The raw azimuthal equal-area projection.</summary>
    public static GeoRawProjection GeoAzimuthalEqualAreaRaw => D3Net.GeoAzimuthalEqualArea.Raw;

    /// <summary>The azimuthal equal-area projection.</summary>
    public static D3Net.GeoProjection GeoAzimuthalEqualArea() =>
        GeoProjection(GeoAzimuthalEqualAreaRaw)
            .Scale(124.75)
            .ClipAngle(180 - 1e-3);
}
