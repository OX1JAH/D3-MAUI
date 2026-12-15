// Port of d3-geo/test/projection/fit-test.js
using static D3Net.Tests.GeoAsserts;

namespace D3Net.Tests;

public class GeoProjectionFitTest
{
    private static readonly Lazy<GeoObject> UsLand = new(() => TopoJson.Feature(GeoTestData.Us10m, GeoTestData.Us10m.Objects["land"]));
    private static readonly Lazy<GeoObject> WorldLand = new(() => TopoJson.Feature(GeoTestData.World50m, GeoTestData.World50m.Objects["land"]));

    private static GeoObject Us => UsLand.Value;
    private static GeoObject World => WorldLand.Value;

    private static readonly double[][] Extent = [[50, 50], [950, 950]];

    // it("projection.fitExtent(…) sphere equirectangular")
    [Fact]
    public void ProjectionFitExtentSphereEquirectangular()
    {
        var projection = D3.GeoEquirectangular();
        projection.FitExtent([[50, 50], [950, 950]], new GeoSphere());
        AssertInDelta(projection.Scale(), 900 / (2 * Math.PI), 1e-6);
        AssertInDelta(projection.Translate(), new double[] { 500, 500 }, 1e-6);
    }

    // it("projection.fitExtent(…) world equirectangular")
    [WorldFact]
    public void ProjectionFitExtentWorldEquirectangular()
    {
        var projection = D3.GeoEquirectangular();
        projection.FitExtent(Extent, World);
        AssertInDelta(projection.Scale(), 143.239449, 1e-6);
        AssertInDelta(projection.Translate(), new double[] { 500, 492.000762 }, 1e-6);
    }

    // it("projection.fitExtent(…) world azimuthalEqualArea")
    [WorldFact]
    public void ProjectionFitExtentWorldAzimuthalEqualArea()
    {
        var projection = D3.GeoAzimuthalEqualArea();
        projection.FitExtent(Extent, World);
        AssertInDelta(projection.Scale(), 228.357229, 1e-6);
        AssertInDelta(projection.Translate(), new double[] { 496.353618, 479.684353 }, 1e-6);
    }

    // it("projection.fitExtent(…) world azimuthalEquidistant")
    [WorldFact]
    public void ProjectionFitExtentWorldAzimuthalEquidistant()
    {
        var projection = D3.GeoAzimuthalEquidistant();
        projection.FitExtent(Extent, World);
        AssertInDelta(projection.Scale(), 153.559317, 1e-6);
        AssertInDelta(projection.Translate(), new double[] { 485.272493, 452.093375 }, 1e-6);
    }

    // it("projection.fitExtent(…) world conicConformal")
    [WorldFact]
    public void ProjectionFitExtentWorldConicConformal()
    {
        var projection = D3.GeoConicConformal().ClipAngle(30).Parallels([30, 60]).Rotate([0, -45]);
        projection.FitExtent(Extent, World);
        AssertInDelta(projection.Scale(), 625.567161, 1e-6);
        AssertInDelta(projection.Translate(), new double[] { 444.206209, 409.910893 }, 1e-6);
    }

    // it("projection.fitExtent(…) world conicEqualArea")
    [WorldFact]
    public void ProjectionFitExtentWorldConicEqualArea()
    {
        var projection = D3.GeoConicEqualArea();
        projection.FitExtent(Extent, World);
        AssertInDelta(projection.Scale(), 145.862346, 1e-6);
        AssertInDelta(projection.Translate(), new double[] { 500, 498.0114265 }, 1e-6);
    }

    // it("projection.fitExtent(…) world conicEquidistant")
    [WorldFact]
    public void ProjectionFitExtentWorldConicEquidistant()
    {
        var projection = D3.GeoConicEquidistant();
        projection.FitExtent(Extent, World);
        AssertInDelta(projection.Scale(), 123.085587, 1e-6);
        AssertInDelta(projection.Translate(), new double[] { 500, 498.598401 }, 1e-6);
    }

    // it("projection.fitSize(…) world equirectangular")
    [WorldFact]
    public void ProjectionFitSizeWorldEquirectangular()
    {
        var projection = D3.GeoEquirectangular();
        projection.FitSize([900, 900], World);
        AssertInDelta(projection.Scale(), 143.239449, 1e-6);
        AssertInDelta(projection.Translate(), new double[] { 450, 442.000762 }, 1e-6);
    }

    // it("projection.fitExtent(…) world gnomonic")
    [WorldFact]
    public void ProjectionFitExtentWorldGnomonic()
    {
        var projection = D3.GeoGnomonic().ClipAngle(45);
        projection.FitExtent(Extent, World);
        AssertInDelta(projection.Scale(), 450.348233, 1e-6);
        AssertInDelta(projection.Translate(), new double[] { 500.115138, 556.551304 }, 1e-6);
    }

    // it("projection.fitExtent(…) world mercator")
    [WorldFact]
    public void ProjectionFitExtentWorldMercator()
    {
        var projection = D3.GeoMercator();
        projection.FitExtent(Extent, World);
        AssertInDelta(projection.Scale(), 143.239449, 1e-6);
        AssertInDelta(projection.Translate(), new double[] { 500, 481.549457 }, 1e-6);
    }

    // it("projection.fitExtent(…) world orthographic")
    [WorldFact]
    public void ProjectionFitExtentWorldOrthographic()
    {
        var projection = D3.GeoOrthographic();
        projection.FitExtent(Extent, World);
        AssertInDelta(projection.Scale(), 451.406773, 1e-6);
        AssertInDelta(projection.Translate(), new double[] { 503.769179, 498.593227 }, 1e-6);
    }

    // it("projection.fitSize(…) world orthographic")
    [WorldFact]
    public void ProjectionFitSizeWorldOrthographic()
    {
        var projection = D3.GeoOrthographic();
        projection.FitSize([900, 900], World);
        AssertInDelta(projection.Scale(), 451.406773, 1e-6);
        AssertInDelta(projection.Translate(), new double[] { 453.769179, 448.593227 }, 1e-6);
    }

    // it("projection.fitExtent(…) world stereographic")
    [WorldFact]
    public void ProjectionFitExtentWorldStereographic()
    {
        var projection = D3.GeoStereographic();
        projection.FitExtent(Extent, World);
        AssertInDelta(projection.Scale(), 162.934379, 1e-6);
        AssertInDelta(projection.Translate(), new double[] { 478.546293, 432.922534 }, 1e-6);
    }

    // it("projection.fitExtent(…) world transverseMercator")
    [WorldFact]
    public void ProjectionFitExtentWorldTransverseMercator()
    {
        var projection = D3.GeoTransverseMercator();
        projection.FitExtent(Extent, World);
        AssertInDelta(projection.Scale(), 143.239449, 1e-6);
        AssertInDelta(projection.Translate(), new double[] { 473.829551, 500 }, 1e-6);
    }

    // it("projection.fitExtent(…) USA albersUsa")
    [Fact]
    public void ProjectionFitExtentUSAAlbersUsa()
    {
        var projection = D3.GeoAlbersUsa();
        projection.FitExtent(Extent, Us);
        AssertInDelta(projection.Scale(), 1152.889035, 1e-6);
        AssertInDelta(projection.Translate(), new double[] { 533.52541, 496.232028 }, 1e-6);
    }

    private static void AssertNullFit(string json)
    {
        var projection = D3.GeoEquirectangular();
        projection.FitExtent(Extent, GeoJson.Parse(json));
        double s = projection.Scale();
        double[] t = projection.Translate();
        Assert.False(Js.Truthy(s));
        Assert.True(double.IsNaN(t[0]));
        Assert.True(double.IsNaN(t[1]));
    }

    // it("projection.fitExtent(…) null geometries - Feature")
    [Fact]
    public void ProjectionFitExtentNullGeometriesFeature() => AssertNullFit("""{"type": "Feature", "geometry": null}""");

    // it("projection.fitExtent(…) null geometries - MultiPoint")
    [Fact]
    public void ProjectionFitExtentNullGeometriesMultiPoint() => AssertNullFit("""{"type": "MultiPoint", "coordinates": []}""");

    // it("projection.fitExtent(…) null geometries - MultiLineString")
    [Fact]
    public void ProjectionFitExtentNullGeometriesMultiLineString() => AssertNullFit("""{"type": "MultiLineString", "coordinates": []}""");

    // it("projection.fitExtent(…) null geometries - MultiPolygon")
    [Fact]
    public void ProjectionFitExtentNullGeometriesMultiPolygon() => AssertNullFit("""{"type": "MultiPolygon", "coordinates": []}""");

    // it("projection.fitExtent(…) custom projection")
    [WorldFact]
    public void ProjectionFitExtentCustomProjection()
    {
        var projection = D3.GeoProjection(new GeoRawProjection((x, y) => [x, Js.Pow(y, 3)]));
        projection.FitExtent(Extent, World);
        AssertInDelta(projection.Scale(), 128.903525, 1e-6);
        AssertInDelta(projection.Translate(), new double[] { 500, 450.414357 }, 1e-6);
    }

    // it("projection.fitSize(…) ignore clipExtent - world equirectangular")
    [WorldFact]
    public void ProjectionFitSizeIgnoreClipExtentWorldEquirectangular()
    {
        var p1 = D3.GeoEquirectangular().FitSize([1000, 1000], World);
        var s1 = p1.Scale();
        var t1 = p1.Translate();
        var c1 = p1.ClipExtent();
        var p2 = D3.GeoEquirectangular().ClipExtent([[100, 200], [700, 600]]).FitSize([1000, 1000], World);
        var s2 = p2.Scale();
        var t2 = p2.Translate();
        var c2 = p2.ClipExtent();
        AssertInDelta(s1, s2, 1e-6);
        AssertInDelta(t1, t2, 1e-6);
        Assert.Null(c1);
        Assert.Equal([[100, 200], [700, 600]], c2);
    }

    // it("projection.fitExtent(…) chaining - world transverseMercator")
    [WorldFact]
    public void ProjectionFitExtentChainingWorldTransverseMercator()
    {
        var projection = D3.GeoTransverseMercator().FitExtent(Extent, World).Scale(500);
        Assert.Equal(500, projection.Scale());
        AssertInDelta(projection.Translate(), new double[] { 473.829551, 500 }, 1e-6);
    }

    // it("projection.fitSize(…) resampling - world mercator")
    [Fact]
    public void ProjectionFitSizeResamplingWorldMercator()
    {
        var box = GeoJson.Parse("""{"type": "Polygon", "coordinates": [[[-135, 45], [-45, 45], [-45, -45], [-135, -45], [-135, 45]]]}""");
        var p1 = D3.GeoMercator().Precision(0.1).FitSize([1000, 1000], box);
        var p2 = D3.GeoMercator().Precision(0).FitSize([1000, 1000], box);
        var t1 = p1.Translate();
        var t2 = p2.Translate();
        Assert.Equal(0.1, p1.Precision());
        GeoAsserts.StrictEqual(0, p2.Precision());
        AssertInDelta(p1.Scale(), 436.218018, 1e-6);
        AssertInDelta(p2.Scale(), 567.296328, 1e-6);
        AssertInDelta(t1[0], 1185.209661, 1e-6);
        AssertInDelta(t2[0], 1391.106989, 1e-6);
        AssertInDelta(t1[1], 500, 1e-6);
        AssertInDelta(t1[1], t2[1], 1e-6);
    }

    // it("projection.fitWidth(…) world equirectangular")
    [WorldFact]
    public void ProjectionFitWidthWorldEquirectangular()
    {
        var projection = D3.GeoEquirectangular();
        projection.FitWidth(900, World);
        AssertInDelta(projection.Scale(), 143.239449, 1e-6);
        AssertInDelta(projection.Translate(), new double[] { 450, 208.999023 }, 1e-6);
    }

    // it("projection.fitWidth(…) world transverseMercator")
    [WorldFact]
    public void ProjectionFitWidthWorldTransverseMercator()
    {
        var projection = D3.GeoTransverseMercator();
        projection.FitWidth(900, World);
        AssertInDelta(projection.Scale(), 166.239257, 1e-6);
        AssertInDelta(projection.Translate(), new double[] { 419.627390, 522.256029 }, 1e-6);
    }

    // it("projection.fitWidth(…) USA albersUsa")
    [Fact]
    public void ProjectionFitWidthUSAAlbersUsa()
    {
        var projection = D3.GeoAlbersUsa();
        projection.FitWidth(900, Us);
        AssertInDelta(projection.Scale(), 1152.889035, 1e-6);
        AssertInDelta(projection.Translate(), new double[] { 483.52541, 257.736905 }, 1e-6);
    }

    // it("projection.fitHeight(…) world equirectangular")
    [WorldFact]
    public void ProjectionFitHeightWorldEquirectangular()
    {
        var projection = D3.GeoEquirectangular();
        projection.FitHeight(900, World);
        AssertInDelta(projection.Scale(), 297.042711, 1e-6);
        AssertInDelta(projection.Translate(), new double[] { 933.187199, 433.411585 }, 1e-6);
    }

    // it("projection.fitHeight(…) world transverseMercator")
    [WorldFact]
    public void ProjectionFitHeightWorldTransverseMercator()
    {
        var projection = D3.GeoTransverseMercator();
        projection.FitHeight(900, World);
        AssertInDelta(projection.Scale(), 143.239449, 1e-6);
        AssertInDelta(projection.Translate(), new double[] { 361.570408, 450 }, 1e-6);
    }

    // it("projection.fitHeight(…) USA albersUsa")
    [Fact]
    public void ProjectionFitHeightUSAAlbersUsa()
    {
        var projection = D3.GeoAlbersUsa();
        projection.FitHeight(900, Us);
        AssertInDelta(projection.Scale(), 1983.902059, 1e-6);
        AssertInDelta(projection.Translate(), new double[] { 832.054974, 443.516038 }, 1e-6);
    }
}
