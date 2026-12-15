// Port of d3-geo/test/projection/mercator-test.js
using static D3Net.Tests.GeoAsserts;

namespace D3Net.Tests;

public class GeoProjectionMercatorTest
{
    private static readonly GeoObject Sphere = new GeoSphere();

    // it("mercator.clipExtent(null) sets the default automatic clip extent")
    [Fact]
    public void MercatorClipExtentNullSetsTheDefaultAutomaticClipExtent()
    {
        var projection = D3.GeoMercator().Translate([0, 0]).Scale(1).ClipExtent(null).Precision(0);
        AssertPathEqual(D3.GeoPath(projection).Invoke(Sphere), "M3.141593,-3.141593L3.141593,0L3.141593,3.141593L3.141593,3.141593L-3.141593,3.141593L-3.141593,3.141593L-3.141593,0L-3.141593,-3.141593L-3.141593,-3.141593L3.141593,-3.141593Z");
        Assert.Null(projection.ClipExtent());
    }

    // it("mercator.center(center) sets the correct automatic clip extent")
    [Fact]
    public void MercatorCenterCenterSetsTheCorrectAutomaticClipExtent()
    {
        var projection = D3.GeoMercator().Translate([0, 0]).Scale(1).Center([10, 10]).Precision(0);
        AssertPathEqual(D3.GeoPath(projection).Invoke(Sphere), "M2.967060,-2.966167L2.967060,0.175426L2.967060,3.317018L2.967060,3.317018L-3.316126,3.317018L-3.316126,3.317019L-3.316126,0.175426L-3.316126,-2.966167L-3.316126,-2.966167L2.967060,-2.966167Z");
        Assert.Null(projection.ClipExtent());
    }

    // it("mercator.clipExtent(extent) intersects the specified clip extent with the automatic clip extent")
    [Fact]
    public void MercatorClipExtentExtentIntersectsTheSpecifiedClipExtentWithTheAutomaticClipExtent()
    {
        var projection = D3.GeoMercator().Translate([0, 0]).Scale(1).ClipExtent([[-10, -10], [10, 10]]).Precision(0);
        AssertPathEqual(D3.GeoPath(projection).Invoke(Sphere), "M3.141593,-10L3.141593,0L3.141593,10L3.141593,10L-3.141593,10L-3.141593,10L-3.141593,0L-3.141593,-10L-3.141593,-10L3.141593,-10Z");
        Assert.Equal([[-10, -10], [10, 10]], projection.ClipExtent());
    }

    // it("mercator.clipExtent(extent).scale(scale) updates the intersected clip extent")
    [Fact]
    public void MercatorClipExtentExtentScaleScaleUpdatesTheIntersectedClipExtent()
    {
        var projection = D3.GeoMercator().Translate([0, 0]).ClipExtent([[-10, -10], [10, 10]]).Scale(1).Precision(0);
        AssertPathEqual(D3.GeoPath(projection).Invoke(Sphere), "M3.141593,-10L3.141593,0L3.141593,10L3.141593,10L-3.141593,10L-3.141593,10L-3.141593,0L-3.141593,-10L-3.141593,-10L3.141593,-10Z");
        Assert.Equal([[-10, -10], [10, 10]], projection.ClipExtent());
    }

    // it("mercator.clipExtent(extent).translate(translate) updates the intersected clip extent")
    [Fact]
    public void MercatorClipExtentExtentTranslateTranslateUpdatesTheIntersectedClipExtent()
    {
        var projection = D3.GeoMercator().Scale(1).ClipExtent([[-10, -10], [10, 10]]).Translate([0, 0]).Precision(0);
        AssertPathEqual(D3.GeoPath(projection).Invoke(Sphere), "M3.141593,-10L3.141593,0L3.141593,10L3.141593,10L-3.141593,10L-3.141593,10L-3.141593,0L-3.141593,-10L-3.141593,-10L3.141593,-10Z");
        Assert.Equal([[-10, -10], [10, 10]], projection.ClipExtent());
    }

    // it("mercator.rotate(…) does not affect the automatic clip extent")
    [Fact]
    public void MercatorRotateDoesNotAffectTheAutomaticClipExtent()
    {
        var projection = D3.GeoMercator();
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
        Assert.Equal(20969742.365692537, projection.Scale());
        Assert.Equal([30139734.76760269, 11371473.949706702], projection.Translate());
        projection.Rotate([0, 95]).FitExtent([[0, 0], [960, 600]], @object);
        Assert.Equal(35781690.650920525, projection.Scale());
        Assert.Equal([75115911.95344563, 2586046.4116968135], projection.Translate());
    }
}
