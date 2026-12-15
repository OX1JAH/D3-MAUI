// Port of d3-geo/src/projection/azimuthalEquidistant.js
using static D3Net.GeoMath;

namespace D3Net;

internal static class GeoAzimuthalEquidistant
{
    internal static readonly GeoRawProjection Raw = new(
        GeoAzimuthal.AzimuthalRaw(c => Js.Truthy(c = Acos(c)) ? c / Sin(c) : c),
        GeoAzimuthal.AzimuthalInvert(z => z));
}

public static partial class D3
{
    /// <summary>The raw azimuthal equidistant projection.</summary>
    public static GeoRawProjection GeoAzimuthalEquidistantRaw => D3Net.GeoAzimuthalEquidistant.Raw;

    /// <summary>The azimuthal equidistant projection.</summary>
    public static D3Net.GeoProjection GeoAzimuthalEquidistant() =>
        GeoProjection(GeoAzimuthalEquidistantRaw)
            .Scale(79.4188)
            .ClipAngle(180 - 1e-3);
}
