// Port of d3-geo/test/path/string-test.js
using static D3Net.Tests.GeoAsserts;

namespace D3Net.Tests;

public class GeoPathStringTest
{
    private static readonly GeoProjection Equirectangular = D3.GeoEquirectangular()
        .Scale(900 / Math.PI)
        .Precision(0);

    private static string? TestPath(IGeoStreamTransform? projection, string json) =>
        D3.GeoPath()
            .Projection(projection).Invoke(GeoJson.Parse(json));

    private const string Polygon = """{"type": "Polygon", "coordinates": [[[-63, 18], [-62, 18], [-62, 17], [-63, 18]]]}""";

    // it("geoPath(Point) renders a point")
    [Fact]
    public void GeoPathPointRendersAPoint()
    {
        AssertPathEqual(TestPath(Equirectangular, """{"type": "Point", "coordinates": [-63, 18]}"""),
            "M165,160m0,4.500000a4.500000,4.500000 0 1,1 0,-9a4.500000,4.500000 0 1,1 0,9z");
    }

    // it("geoPath.pointRadius(radius)(Point) renders a point of the given radius")
    [Fact]
    public void GeoPathPointRadiusRadiusPointRendersAPointOfTheGivenRadius()
    {
        AssertPathEqual(D3.GeoPath()
            .Projection(Equirectangular)
            .PointRadius(10).Invoke(GeoJson.Parse("""{"type": "Point", "coordinates": [-63, 18]}""")),
            "M165,160m0,10a10,10 0 1,1 0,-20a10,10 0 1,1 0,20z");
    }

    // it("geoPath(MultiPoint) renders a point")
    [Fact]
    public void GeoPathMultiPointRendersAPoint()
    {
        AssertPathEqual(TestPath(Equirectangular, """{"type": "MultiPoint", "coordinates": [[-63, 18], [-62, 18], [-62, 17]]}"""),
            "M165,160m0,4.500000a4.500000,4.500000 0 1,1 0,-9a4.500000,4.500000 0 1,1 0,9zM170,160m0,4.500000a4.500000,4.500000 0 1,1 0,-9a4.500000,4.500000 0 1,1 0,9zM170,165m0,4.500000a4.500000,4.500000 0 1,1 0,-9a4.500000,4.500000 0 1,1 0,9z");
    }

    // it("geoPath(LineString) renders a line string")
    [Fact]
    public void GeoPathLineStringRendersALineString()
    {
        AssertPathEqual(TestPath(Equirectangular, """{"type": "LineString", "coordinates": [[-63, 18], [-62, 18], [-62, 17]]}"""),
            "M165,160L170,160L170,165");
    }

    // it("geoPath(Polygon) renders a polygon")
    [Fact]
    public void GeoPathPolygonRendersAPolygon()
    {
        AssertPathEqual(TestPath(Equirectangular, Polygon), "M165,160L170,160L170,165Z");
    }

    // it("geoPath(GeometryCollection) renders a geometry collection")
    [Fact]
    public void GeoPathGeometryCollectionRendersAGeometryCollection()
    {
        AssertPathEqual(TestPath(Equirectangular, $$"""{"type": "GeometryCollection", "geometries": [{{Polygon}}]}"""),
            "M165,160L170,160L170,165Z");
    }

    // it("geoPath(Feature) renders a feature")
    [Fact]
    public void GeoPathFeatureRendersAFeature()
    {
        AssertPathEqual(TestPath(Equirectangular, $$"""{"type": "Feature", "geometry": {{Polygon}}}"""),
            "M165,160L170,160L170,165Z");
    }

    // it("geoPath(FeatureCollection) renders a feature collection")
    [Fact]
    public void GeoPathFeatureCollectionRendersAFeatureCollection()
    {
        AssertPathEqual(TestPath(Equirectangular, $$"""{"type": "FeatureCollection", "features": [{"type": "Feature", "geometry": {{Polygon}}}]}"""),
            "M165,160L170,160L170,165Z");
    }

    // it("geoPath(LineString) then geoPath(Point) does not treat the point as part of a line")
    [Fact]
    public void GeoPathLineStringThenGeoPathPointDoesNotTreatThePointAsPartOfALine()
    {
        var path = D3.GeoPath().Projection(Equirectangular);
        AssertPathEqual(path.Invoke(GeoJson.Parse("""{"type": "LineString", "coordinates": [[-63, 18], [-62, 18], [-62, 17]]}""")),
            "M165,160L170,160L170,165");
        AssertPathEqual(path.Invoke(GeoJson.Parse("""{"type": "Point", "coordinates": [-63, 18]}""")),
            "M165,160m0,4.500000a4.500000,4.500000 0 1,1 0,-9a4.500000,4.500000 0 1,1 0,9z");
    }
}
