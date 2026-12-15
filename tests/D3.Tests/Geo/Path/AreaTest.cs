// Port of d3-geo/test/path/area-test.js
namespace D3Net.Tests;

public class GeoPathAreaTest
{
    private static readonly GeoProjection Equirectangular = D3.GeoEquirectangular()
        .Scale(900 / Math.PI)
        .Precision(0);

    private static double TestArea(IGeoStreamTransform? projection, string json) =>
        D3.GeoPath()
            .Projection(projection)
            .Area(GeoJson.Parse(json));

    // it("geoPath.area(…) of a polygon with no holes")
    [Fact]
    public void GeoPathAreaOfAPolygonWithNoHoles()
    {
        Assert.Equal(25, TestArea(Equirectangular, """{"type": "Polygon", "coordinates": [[[100, 0], [100, 1], [101, 1], [101, 0], [100, 0]]]}"""));
    }

    // it("geoPath.area(…) of a polygon with holes")
    [Fact]
    public void GeoPathAreaOfAPolygonWithHoles()
    {
        Assert.Equal(16, TestArea(Equirectangular, """{"type": "Polygon", "coordinates": [[[100, 0], [100, 1], [101, 1], [101, 0], [100, 0]], [[100.2, 0.2], [100.8, 0.2], [100.8, 0.8], [100.2, 0.8], [100.2, 0.2]]]}"""));
    }

    // it("geoPath.area(…) of a sphere")
    [Fact]
    public void GeoPathAreaOfASphere()
    {
        Assert.Equal(1620000, TestArea(Equirectangular, """{"type": "Sphere"}"""));
    }
}
