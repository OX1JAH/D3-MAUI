// Port of d3-geo/test/path/index-test.js
namespace D3Net.Tests;

public class GeoPathIndexTest
{
    private static readonly GeoProjection Equirectangular = D3.GeoEquirectangular()
        .Scale(900 / Math.PI)
        .Precision(0);

    private static List<GeoContextCall> TestPath(IGeoStreamTransform? projection, string json) =>
        TestPath(projection, GeoJson.Parse(json));

    private static List<GeoContextCall> TestPath(IGeoStreamTransform? projection, GeoObject? @object)
    {
        var context = new GeoTestContext();

        D3.GeoPath()
            .Projection(projection)
            .Context(context).Invoke(@object);

        return context.Result();
    }

    private static GeoContextCall MoveTo(double x, double y) => new("moveTo", x, y);
    private static GeoContextCall LineTo(double x, double y) => new("lineTo", x, y);
    private static GeoContextCall Arc(double x, double y, double r) => new("arc", x, y, r);
    private static readonly GeoContextCall ClosePath = new("closePath");

    private const string Polygon = """{"type": "Polygon", "coordinates": [[[-63, 18], [-62, 18], [-62, 17], [-63, 18]]]}""";

    // it("geoPath.projection() defaults to null")
    [Fact]
    public void GeoPathProjectionDefaultsToNull()
    {
        var path = D3.GeoPath();
        Assert.Null(path.Projection());
    }

    // it("geoPath.context() defaults to null")
    [Fact]
    public void GeoPathContextDefaultsToNull()
    {
        var path = D3.GeoPath();
        Assert.Null(path.Context());
    }

    // it("geoPath(projection) sets the initial projection")
    [Fact]
    public void GeoPathProjectionSetsTheInitialProjection()
    {
        var projection = D3.GeoAlbers();
        var path = D3.GeoPath(projection);
        Assert.Same(projection, path.Projection());
    }

    // it("geoPath(projection, context) sets the initial projection and context")
    [Fact]
    public void GeoPathProjectionContextSetsTheInitialProjectionAndContext()
    {
        var context = new GeoTestContext();
        var projection = D3.GeoAlbers();
        var path = D3.GeoPath(projection, context);
        Assert.Same(projection, path.Projection());
        Assert.Same(context, path.Context());
    }

    // it("geoPath(Point) renders a point")
    [Fact]
    public void GeoPathPointRendersAPoint()
    {
        Assert.Equal([
            MoveTo(170, 160),
            Arc(165, 160, 4.5)
        ], TestPath(Equirectangular, """{"type": "Point", "coordinates": [-63, 18]}"""));
    }

    // it("geoPath(MultiPoint) renders a point")
    [Fact]
    public void GeoPathMultiPointRendersAPoint()
    {
        Assert.Equal([
            MoveTo(170, 160), Arc(165, 160, 4.5),
            MoveTo(175, 160), Arc(170, 160, 4.5),
            MoveTo(175, 165), Arc(170, 165, 4.5)
        ], TestPath(Equirectangular, """{"type": "MultiPoint", "coordinates": [[-63, 18], [-62, 18], [-62, 17]]}"""));
    }

    // it("geoPath(LineString) renders a line string")
    [Fact]
    public void GeoPathLineStringRendersALineString()
    {
        Assert.Equal([
            MoveTo(165, 160),
            LineTo(170, 160),
            LineTo(170, 165)
        ], TestPath(Equirectangular, """{"type": "LineString", "coordinates": [[-63, 18], [-62, 18], [-62, 17]]}"""));
    }

    // it("geoPath(Polygon) renders a polygon")
    [Fact]
    public void GeoPathPolygonRendersAPolygon()
    {
        Assert.Equal([
            MoveTo(165, 160),
            LineTo(170, 160),
            LineTo(170, 165),
            ClosePath
        ], TestPath(Equirectangular, Polygon));
    }

    // it("geoPath(GeometryCollection) renders a geometry collection")
    [Fact]
    public void GeoPathGeometryCollectionRendersAGeometryCollection()
    {
        Assert.Equal([
            MoveTo(165, 160),
            LineTo(170, 160),
            LineTo(170, 165),
            ClosePath
        ], TestPath(Equirectangular, $$"""{"type": "GeometryCollection", "geometries": [{{Polygon}}]}"""));
    }

    // it("geoPath(Feature) renders a feature")
    [Fact]
    public void GeoPathFeatureRendersAFeature()
    {
        Assert.Equal([
            MoveTo(165, 160),
            LineTo(170, 160),
            LineTo(170, 165),
            ClosePath
        ], TestPath(Equirectangular, $$"""{"type": "Feature", "geometry": {{Polygon}}}"""));
    }

    // it("geoPath(FeatureCollection) renders a feature collection")
    [Fact]
    public void GeoPathFeatureCollectionRendersAFeatureCollection()
    {
        Assert.Equal([
            MoveTo(165, 160),
            LineTo(170, 160),
            LineTo(170, 165),
            ClosePath
        ], TestPath(Equirectangular, $$"""{"type": "FeatureCollection", "features": [{"type": "Feature", "geometry": {{Polygon}}}]}"""));
    }

    // it("geoPath(…) wraps longitudes outside of ±180°")
    [Fact]
    public void GeoPathWrapsLongitudesOutsideOf180()
    {
        Assert.Equal([
            MoveTo(-415, 250),
            Arc(-420, 250, 4.5)
        ], TestPath(Equirectangular, new GeoPoint([180 + 1e-6, 0])));
    }

    // it("geoPath(…) observes the correct winding order of a tiny polygon")
    [Fact]
    public void GeoPathObservesTheCorrectWindingOrderOfATinyPolygon()
    {
        Assert.Equal([
            MoveTo(480, 248),
            LineTo(480, 248),
            LineTo(480, 250),
            LineTo(479, 251),
            ClosePath
        ], TestPath(Equirectangular, """
            {"type": "Polygon", "coordinates": [[
              [-0.06904102953339501, 0.346043661846373],
              [-6.725674252975136e-15, 0.3981303360336475],
              [-6.742247658534323e-15, -0.08812465346531581],
              [-0.17301258217724075, -0.12278150669440671],
              [-0.06904102953339501, 0.346043661846373]
            ]]}
            """));
    }

    // it("geoPath.projection(null)(…) does not transform coordinates")
    [Fact]
    public void GeoPathProjectionNullDoesNotTransformCoordinates()
    {
        Assert.Equal([
            MoveTo(-63, 18),
            LineTo(-62, 18),
            LineTo(-62, 17),
            ClosePath
        ], TestPath(null, Polygon));
    }

    // it("geoPath.context(null)(null) returns null")
    [Fact]
    public void GeoPathContextNullNullReturnsNull()
    {
        var path = D3.GeoPath();
        Assert.Null(path.Invoke());
        Assert.Null(path.Invoke((GeoObject?)null));
        Assert.Null(path.Invoke((GeoObject?)null)); // JS path(undefined)
    }

    // it("geoPath.context(null)(Unknown) returns null")
    [Fact]
    public void GeoPathContextNullUnknownReturnsNull()
    {
        var path = D3.GeoPath();
        Assert.Null(path.Invoke(GeoJson.Parse("""{"type": "Unknown"}""")));
        Assert.Null(path.Invoke(GeoJson.Parse("""{"type": "__proto__"}""")));
    }

    // it("geoPath(LineString) then geoPath(Point) does not treat the point as part of a line")
    [Fact]
    public void GeoPathLineStringThenGeoPathPointDoesNotTreatThePointAsPartOfALine()
    {
        var context = new GeoTestContext();
        var path = D3.GeoPath().Projection(Equirectangular).Context(context);
        path.Invoke(GeoJson.Parse("""{"type": "LineString", "coordinates": [[-63, 18], [-62, 18], [-62, 17]]}"""));
        Assert.Equal([
            MoveTo(165, 160),
            LineTo(170, 160),
            LineTo(170, 165)
        ], context.Result());
        path.Invoke(GeoJson.Parse("""{"type": "Point", "coordinates": [-63, 18]}"""));
        Assert.Equal([
            MoveTo(170, 160),
            Arc(165, 160, 4.5)
        ], context.Result());
    }

    // it("geoPath.digits() defaults to three")
    [Fact]
    public void GeoPathDigitsDefaultsToThree()
    {
        var path = D3.GeoPath();
        Assert.Equal(3, path.Digits());
    }

    // it("geoPath.digits(digits) returns the current path after setting the digits option")
    [Fact]
    public void GeoPathDigitsDigitsReturnsTheCurrentPathAfterSettingTheDigitsOption()
    {
        var path = D3.GeoPath();
        Assert.Same(path, path.Digits(4));
        Assert.Equal(4, path.Digits());
        GeoAsserts.StrictEqual(0, path.Digits(0).Digits()!.Value);
        Assert.Equal(3, D3.GeoPath().Digits()); // doesn’t affect default
    }

    // it("geoPath.digits(nullish) sets digits to null")
    [Fact]
    public void GeoPathDigitsNullishSetsDigitsToNull()
    {
        var path = D3.GeoPath();
        Assert.Null(path.Digits((double?)null).Digits());
        Assert.Null(path.Digits((string?)null).Digits()); // JS path.digits(undefined)
    }

    // it("geoPath.digits(digits) floors and coerces digits if not nullish")
    [Fact]
    public void GeoPathDigitsDigitsFloorsAndCoercesDigitsIfNotNullish()
    {
        var path = D3.GeoPath();
        Assert.Equal(3, path.Digits(3.5).Digits());
        Assert.Equal(3, path.Digits(3.9).Digits());
        Assert.Equal(3, path.Digits("3").Digits());
        Assert.Equal(3, path.Digits(" 3").Digits());
        GeoAsserts.StrictEqual(0, path.Digits("").Digits()!.Value);
    }

    // it("geoPath.digits(digits) throws if digits is not valid")
    [Fact]
    public void GeoPathDigitsDigitsThrowsIfDigitsIsNotValid()
    {
        var path = D3.GeoPath();
        Assert.Throws<ArgumentOutOfRangeException>(() => path.Digits(double.NaN).Digits());
        Assert.Throws<ArgumentOutOfRangeException>(() => path.Digits(-1).Digits());
        Assert.Throws<ArgumentOutOfRangeException>(() => path.Digits(-0.1).Digits());
    }

    // it("path(object) respects the specified digits")
    [Fact]
    public void PathObjectRespectsTheSpecifiedDigits()
    {
        var line = new GeoLineString(new List<double[]> { new[] { Math.PI, Math.E }, new[] { Math.E, Math.PI } });
        Assert.Equal("M3,3L3,3", D3.GeoPath().Digits(0).Invoke(line));
        Assert.Equal("M3.1,2.7L2.7,3.1", D3.GeoPath().Digits(1).Invoke(line));
        Assert.Equal("M3.14,2.72L2.72,3.14", D3.GeoPath().Digits(2).Invoke(line));
        Assert.Equal("M3.142,2.718L2.718,3.142", D3.GeoPath().Digits(3).Invoke(line));
        Assert.Equal("M3.1416,2.7183L2.7183,3.1416", D3.GeoPath().Digits(4).Invoke(line));
        Assert.Equal("M3.14159,2.71828L2.71828,3.14159", D3.GeoPath().Digits(5).Invoke(line));
        Assert.Equal("M3.141593,2.718282L2.718282,3.141593", D3.GeoPath().Digits(6).Invoke(line));
        Assert.Equal("M3.141592653589793,2.718281828459045L2.718281828459045,3.141592653589793", D3.GeoPath().Digits(40).Invoke(line));
        Assert.Equal("M3.141592653589793,2.718281828459045L2.718281828459045,3.141592653589793", D3.GeoPath().Digits((double?)null).Invoke(line));
    }

    // it("path(object) handles variable-radius points with different digits")
    [Fact]
    public void PathObjectHandlesVariableRadiusPointsWithDifferentDigits()
    {
        var p1 = D3.GeoPath().Digits(1);
        var p2 = D3.GeoPath().Digits(2);
        var point = new GeoPoint([Math.PI, Math.E]);
        Assert.Equal("M3.1,2.7m0,1a1,1 0 1,1 0,-2a1,1 0 1,1 0,2z", p1.PointRadius(1).Invoke(point));
        Assert.Equal("M3.1,2.7m0,1a1,1 0 1,1 0,-2a1,1 0 1,1 0,2z", p1.Invoke(point));
        Assert.Equal("M3.1,2.7m0,2a2,2 0 1,1 0,-4a2,2 0 1,1 0,4z", p1.PointRadius(2).Invoke(point));
        Assert.Equal("M3.1,2.7m0,2a2,2 0 1,1 0,-4a2,2 0 1,1 0,4z", p1.Invoke(point));
        Assert.Equal("M3.14,2.72m0,1a1,1 0 1,1 0,-2a1,1 0 1,1 0,2z", p2.PointRadius(1).Invoke(point));
        Assert.Equal("M3.14,2.72m0,1a1,1 0 1,1 0,-2a1,1 0 1,1 0,2z", p2.Invoke(point));
        Assert.Equal("M3.1,2.7m0,2a2,2 0 1,1 0,-4a2,2 0 1,1 0,4z", p1.Invoke(point));
        Assert.Equal("M3.14,2.72m0,2a2,2 0 1,1 0,-4a2,2 0 1,1 0,4z", p2.PointRadius(2).Invoke(point));
        Assert.Equal("M3.14,2.72m0,2a2,2 0 1,1 0,-4a2,2 0 1,1 0,4z", p2.Invoke(point));
        Assert.Equal("M3.1,2.7m0,2a2,2 0 1,1 0,-4a2,2 0 1,1 0,4z", p1.Invoke(point));
    }
}
