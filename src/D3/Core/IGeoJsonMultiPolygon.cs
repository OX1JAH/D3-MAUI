// Lives in Core (added by Cleanup 4) so that d3-contour's output can be passed straight to d3-geo, as in JS
// (d3.geoPath()(contour)), without d3-geo and d3-contour referencing each other (neither depends on the other upstream).
// No JS source file: this interface is the C# form of the GeoJSON MultiPolygon geometry object shape
// {type: "MultiPolygon", coordinates} that d3-contour produces and d3-geo duck-types.
namespace D3Net;

/// <summary>
/// A GeoJSON MultiPolygon geometry object: <c>{type: "MultiPolygon", coordinates}</c>. d3-contour's
/// <c>ContourMultiPolygon</c> implements it, and d3-geo accepts it wherever it accepts a GeoJSON object
/// (<c>D3.GeoPath().Invoke(contour)</c>, <c>GeoPath.Area/Bounds/Centroid/Measure</c>, <c>D3.GeoArea</c>,
/// <c>D3.GeoBounds</c>, <c>D3.GeoCentroid</c>, <c>D3.GeoContains</c>, <c>D3.GeoLength</c>, <c>D3.GeoStream</c>,
/// <c>projection.FitExtent/FitSize/FitWidth/FitHeight</c>). d3-geo reads the coordinates without copying them.
/// </summary>
public interface IGeoJsonMultiPolygon
{
    /// <summary>The GeoJSON geometry type, <c>"MultiPolygon"</c> (d3-geo ignores any other type, as it ignores unknown types).</summary>
    string Type { get; }

    /// <summary>The polygons → rings → <c>[x, y]</c> positions (the first ring of each polygon is its exterior ring).</summary>
    List<List<List<double[]>>> Coordinates { get; }
}
