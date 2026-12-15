// Port of d3-geo/src/projection/equirectangular.js
namespace D3Net;

internal static class GeoEquirectangular
{
    private static double[] EquirectangularRaw(double lambda, double phi) => [lambda, phi];

    internal static readonly GeoRawProjection Raw = new(EquirectangularRaw, EquirectangularRaw);
}

public static partial class D3
{
    /// <summary>The raw equirectangular (plate carrée) projection.</summary>
    public static GeoRawProjection GeoEquirectangularRaw => D3Net.GeoEquirectangular.Raw;

    /// <summary>The equirectangular (plate carrée) projection.</summary>
    public static D3Net.GeoProjection GeoEquirectangular() =>
        GeoProjection(GeoEquirectangularRaw)
            .Scale(152.63);
}
