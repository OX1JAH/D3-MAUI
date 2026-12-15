// Port of d3-geo/test/path/measure-test.js
namespace D3Net.Tests;

public class GeoPathMeasureTest
{
    private static double Measure(string json) => D3.GeoPath().Measure(GeoJson.Parse(json));

    // it("geoPath.measure(…) of a Point")
    [Fact]
    public void GeoPathMeasureOfAPoint()
    {
        GeoAsserts.StrictEqual(0, Measure("""{"type": "Point", "coordinates": [0, 0]}"""));
    }

    // it("geoPath.measure(…) of a MultiPoint")
    [Fact]
    public void GeoPathMeasureOfAMultiPoint()
    {
        GeoAsserts.StrictEqual(0, Measure("""{"type": "MultiPoint", "coordinates": [[0, 0], [0, 1], [1, 1], [1, 0]]}"""));
    }

    // it("geoPath.measure(…) of a LineString")
    [Fact]
    public void GeoPathMeasureOfALineString()
    {
        Assert.Equal(3, Measure("""{"type": "LineString", "coordinates": [[0, 0], [0, 1], [1, 1], [1, 0]]}"""));
    }

    // it("geoPath.measure(…) of a MultiLineString")
    [Fact]
    public void GeoPathMeasureOfAMultiLineString()
    {
        Assert.Equal(3, Measure("""{"type": "MultiLineString", "coordinates": [[[0, 0], [0, 1], [1, 1], [1, 0]]]}"""));
    }

    // it("geoPath.measure(…) of a Polygon")
    [Fact]
    public void GeoPathMeasureOfAPolygon()
    {
        Assert.Equal(4, Measure("""{"type": "Polygon", "coordinates": [[[0, 0], [0, 1], [1, 1], [1, 0], [0, 0]]]}"""));
    }

    // it("geoPath.measure(…) of a Polygon with a hole")
    [Fact]
    public void GeoPathMeasureOfAPolygonWithAHole()
    {
        Assert.Equal(16, Measure("""{"type": "Polygon", "coordinates": [[[-1, -1], [-1, 2], [2, 2], [2, -1], [-1, -1]], [[0, 0], [1, 0], [1, 1], [0, 1], [0, 0]]]}"""));
    }

    // it("geoPath.measure(…) of a MultiPolygon")
    [Fact]
    public void GeoPathMeasureOfAMultiPolygon()
    {
        Assert.Equal(16, Measure("""{"type": "MultiPolygon", "coordinates": [[[[-1, -1], [-1, 2], [2, 2], [2, -1], [-1, -1]]], [[[0, 0], [0, 1], [1, 1], [1, 0], [0, 0]]]]}"""));
    }
}
