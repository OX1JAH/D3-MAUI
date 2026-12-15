// Port of d3-geo/test/path/bounds-test.js
namespace D3Net.Tests;

public class GeoPathBoundsTest
{
    private static readonly GeoProjection Equirectangular = D3.GeoEquirectangular()
        .Scale(900 / Math.PI)
        .Precision(0);

    private static double[][] TestBounds(IGeoStreamTransform? projection, string json) =>
        D3.GeoPath()
            .Projection(projection)
            .Bounds(GeoJson.Parse(json));

    // it("geoPath.bounds(…) of a polygon with no holes")
    [Fact]
    public void GeoPathBoundsOfAPolygonWithNoHoles()
    {
        Assert.Equal([[980, 245], [985, 250]], TestBounds(Equirectangular, """{"type": "Polygon", "coordinates": [[[100, 0], [100, 1], [101, 1], [101, 0], [100, 0]]]}"""));
    }

    // it("geoPath.bounds(…) of a polygon with holes")
    [Fact]
    public void GeoPathBoundsOfAPolygonWithHoles()
    {
        Assert.Equal([[980, 245], [985, 250]], TestBounds(Equirectangular, """{"type": "Polygon", "coordinates": [[[100, 0], [100, 1], [101, 1], [101, 0], [100, 0]], [[100.2, 0.2], [100.8, 0.2], [100.8, 0.8], [100.2, 0.8], [100.2, 0.2]]]}"""));
    }

    // it("geoPath.bounds(…) of a sphere")
    [Fact]
    public void GeoPathBoundsOfASphere()
    {
        Assert.Equal([[-420, -200], [1380, 700]], TestBounds(Equirectangular, """{"type": "Sphere"}"""));
    }
}
