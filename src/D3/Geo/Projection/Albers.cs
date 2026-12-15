// Port of d3-geo/src/projection/albers.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// The Albers’ equal area-conic projection. This is a U.S.-centric configuration of
    /// <see cref="GeoConicEqualArea"/>.
    /// </summary>
    public static GeoConicProjection GeoAlbers() =>
        GeoConicEqualArea()
            .Parallels([29.5, 45.5])
            .Scale(1070)
            .Translate([480, 250])
            .Rotate([96, 0])
            .Center([-0.6, 38.7]);
}
