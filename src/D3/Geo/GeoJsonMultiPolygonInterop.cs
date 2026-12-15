// No JS source file (added by Cleanup 4): d3-geo duck-types GeoJSON, so JS d3.geoPath()(contour) accepts d3-contour's
// output ({type: "MultiPolygon", value, coordinates}) directly. These overloads give the C# API the same reach for any
// IGeoJsonMultiPolygon (src/D3/Core), without d3-geo referencing d3-contour. The coordinates are not copied.
// [OverloadResolutionPriority(-1)] keeps a bare `null` argument binding to the existing GeoObject overloads.
using System.Runtime.CompilerServices;

namespace D3Net;

/// <summary>Converts an <see cref="IGeoJsonMultiPolygon"/> to the d3-geo object model.</summary>
internal static class GeoJsonMultiPolygonInterop
{
    /// <summary>
    /// The GeoJSON object d3-geo sees: a <see cref="GeoMultiPolygon"/> sharing <paramref name="o"/>'s coordinates when
    /// its type is "MultiPolygon", otherwise a <see cref="GeoUnknown"/> of that type (ignored by d3-geo, as in JS).
    /// </summary>
    public static GeoObject? ToGeoObject(IGeoJsonMultiPolygon? o) =>
        o is null ? null
        : o.Type == "MultiPolygon" ? new GeoMultiPolygon(o.Coordinates)
        : new GeoUnknown(o.Type);

    /// <summary>The argument of a typed <c>Func&lt;GeoObject?, double&gt;</c> point radius accessor.</summary>
    public static GeoObject? AsGeoObject(object? o) =>
        o is IGeoJsonMultiPolygon m and not GeoObject ? ToGeoObject(m) : (GeoObject?)o;
}

public static partial class D3
{
    /// <summary>Like <see cref="GeoArea(GeoObject)"/> for a GeoJSON MultiPolygon such as a d3-contour result (JS <c>d3.geoArea(contour)</c>).</summary>
    [OverloadResolutionPriority(-1)]
    public static double GeoArea(IGeoJsonMultiPolygon? @object) => GeoArea(GeoJsonMultiPolygonInterop.ToGeoObject(@object));

    /// <summary>Like <see cref="GeoBounds(GeoObject)"/> for a GeoJSON MultiPolygon such as a d3-contour result (JS <c>d3.geoBounds(contour)</c>).</summary>
    [OverloadResolutionPriority(-1)]
    public static double[][] GeoBounds(IGeoJsonMultiPolygon? feature) => GeoBounds(GeoJsonMultiPolygonInterop.ToGeoObject(feature));

    /// <summary>Like <see cref="GeoCentroid(GeoObject)"/> for a GeoJSON MultiPolygon such as a d3-contour result (JS <c>d3.geoCentroid(contour)</c>).</summary>
    [OverloadResolutionPriority(-1)]
    public static double[] GeoCentroid(IGeoJsonMultiPolygon? @object) => GeoCentroid(GeoJsonMultiPolygonInterop.ToGeoObject(@object));

    /// <summary>Like <see cref="GeoContains(GeoObject, double[])"/> for a GeoJSON MultiPolygon such as a d3-contour result (JS <c>d3.geoContains(contour, point)</c>).</summary>
    [OverloadResolutionPriority(-1)]
    public static bool GeoContains(IGeoJsonMultiPolygon? @object, double[] point) => GeoContains(GeoJsonMultiPolygonInterop.ToGeoObject(@object), point);

    /// <summary>Like <see cref="GeoLength(GeoObject)"/> for a GeoJSON MultiPolygon such as a d3-contour result (JS <c>d3.geoLength(contour)</c>).</summary>
    [OverloadResolutionPriority(-1)]
    public static double GeoLength(IGeoJsonMultiPolygon? @object) => GeoLength(GeoJsonMultiPolygonInterop.ToGeoObject(@object));

    /// <summary>Like <see cref="GeoStream(GeoObject, IGeoStream)"/> for a GeoJSON MultiPolygon such as a d3-contour result (JS <c>d3.geoStream(contour, stream)</c>).</summary>
    [OverloadResolutionPriority(-1)]
    public static void GeoStream(IGeoJsonMultiPolygon? @object, IGeoStream stream) => GeoStream(GeoJsonMultiPolygonInterop.ToGeoObject(@object), stream);
}
