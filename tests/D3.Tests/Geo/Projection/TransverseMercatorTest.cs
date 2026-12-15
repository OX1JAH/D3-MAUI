// Port of d3-geo/test/projection/transverseMercator-test.js
using static D3Net.Tests.GeoAsserts;

namespace D3Net.Tests;

public class GeoProjectionTransverseMercatorTest
{
    private static readonly GeoObject Sphere = new GeoSphere();

    // it("transverseMercator.clipExtent(null) sets the default automatic clip extent")
    [Fact]
    public void TransverseMercatorClipExtentNullSetsTheDefaultAutomaticClipExtent()
    {
        var projection = D3.GeoTransverseMercator().Translate([0, 0]).Scale(1).ClipExtent(null).Precision(0);
        AssertPathEqual(D3.GeoPath(projection).Invoke(Sphere), "M3.141593,3.141593L0,3.141593L-3.141593,3.141593L-3.141593,-3.141593L-3.141593,-3.141593L0,-3.141593L3.141593,-3.141593L3.141593,3.141593Z");
        Assert.Null(projection.ClipExtent());
    }

    // it("transverseMercator.center(center) sets the correct automatic clip extent")
    [Fact]
    public void TransverseMercatorCenterCenterSetsTheCorrectAutomaticClipExtent()
    {
        var projection = D3.GeoTransverseMercator().Translate([0, 0]).Scale(1).Center([10, 10]).Precision(0);
        AssertPathEqual(D3.GeoPath(projection).Invoke(Sphere), "M2.966167,3.316126L-0.175426,3.316126L-3.317018,3.316126L-3.317019,-2.967060L-3.317019,-2.967060L-0.175426,-2.967060L2.966167,-2.967060L2.966167,3.316126Z");
        Assert.Null(projection.ClipExtent());
    }

    // it("transverseMercator.clipExtent(extent) intersects the specified clip extent with the automatic clip extent")
    [Fact]
    public void TransverseMercatorClipExtentExtentIntersectsTheSpecifiedClipExtentWithTheAutomaticClipExtent()
    {
        var projection = D3.GeoTransverseMercator().Translate([0, 0]).Scale(1).ClipExtent([[-10, -10], [10, 10]]).Precision(0);
        AssertPathEqual(D3.GeoPath(projection).Invoke(Sphere), "M10,3.141593L0,3.141593L-10,3.141593L-10,-3.141593L-10,-3.141593L0,-3.141593L10,-3.141593L10,3.141593Z");
        Assert.Equal([[-10, -10], [10, 10]], projection.ClipExtent());
    }

    // it("transverseMercator.clipExtent(extent).scale(scale) updates the intersected clip extent")
    [Fact]
    public void TransverseMercatorClipExtentExtentScaleScaleUpdatesTheIntersectedClipExtent()
    {
        var projection = D3.GeoTransverseMercator().Translate([0, 0]).ClipExtent([[-10, -10], [10, 10]]).Scale(1).Precision(0);
        AssertPathEqual(D3.GeoPath(projection).Invoke(Sphere), "M10,3.141593L0,3.141593L-10,3.141593L-10,-3.141593L-10,-3.141593L0,-3.141593L10,-3.141593L10,3.141593Z");
        Assert.Equal([[-10, -10], [10, 10]], projection.ClipExtent());
    }

    // it("transverseMercator.clipExtent(extent).translate(translate) updates the intersected clip extent")
    [Fact]
    public void TransverseMercatorClipExtentExtentTranslateTranslateUpdatesTheIntersectedClipExtent()
    {
        var projection = D3.GeoTransverseMercator().Scale(1).ClipExtent([[-10, -10], [10, 10]]).Translate([0, 0]).Precision(0);
        AssertPathEqual(D3.GeoPath(projection).Invoke(Sphere), "M10,3.141593L0,3.141593L-10,3.141593L-10,-3.141593L-10,-3.141593L0,-3.141593L10,-3.141593L10,3.141593Z");
        Assert.Equal([[-10, -10], [10, 10]], projection.ClipExtent());
    }

    // it("transverseMercator.rotate(…) does not affect the automatic clip extent")
    [Fact]
    public void TransverseMercatorRotateDoesNotAffectTheAutomaticClipExtent()
    {
        var projection = D3.GeoTransverseMercator();
        var @object = GeoJson.Parse("""
            {
              "type": "MultiPoint",
              "coordinates": [
                [-82.35024908550241, 29.649391549778745],
                [-82.35014449996858, 29.65075946917633],
                [-82.34916073446641, 29.65070265688781],
                [-82.3492653331286, 29.64933474064504]
              ]
            }
            """);
        projection.FitExtent([[0, 0], [960, 600]], @object);
        Assert.Equal(15724992.330511674, projection.Scale());
        Assert.Equal([20418843.897824813, 21088401.790971387], projection.Translate());
        projection.Rotate([0, 95]).FitExtent([[0, 0], [960, 600]], @object);
        Assert.Equal(15724992.330511674, projection.Scale());
        Assert.Equal([20418843.897824813, 47161426.43770847], projection.Translate());
    }
}
