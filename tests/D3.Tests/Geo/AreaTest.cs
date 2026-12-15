// Port of d3-geo/test/area-test.js
using static D3Net.Tests.GeoAsserts;

namespace D3Net.Tests;

public class GeoAreaTest
{
    private static GeoObject J(string json) => GeoJson.Parse(json)!;

    private static GeoPolygon Stripes(double a, double b)
    {
        var rings = new[] { a, b }.Select((d, i) =>
        {
            var stripe = D3.Range(-180, 180, 0.1).Select(x => new[] { x, d }).ToList();
            stripe.Add(stripe[0]);
            if (i != 0) stripe.Reverse();
            return stripe;
        }).ToList();
        return new GeoPolygon(rings);
    }

    // it("area: Point")
    [Fact]
    public void AreaPoint() => GeoAsserts.StrictEqual(0, D3.GeoArea(J("""{"type": "Point", "coordinates": [0, 0]}""")));

    // it("area: MultiPoint")
    [Fact]
    public void AreaMultiPoint() => GeoAsserts.StrictEqual(0, D3.GeoArea(J("""{"type": "MultiPoint", "coordinates": [[0, 1], [2, 3]]}""")));

    // it("area: LineString")
    [Fact]
    public void AreaLineString() => GeoAsserts.StrictEqual(0, D3.GeoArea(J("""{"type": "LineString", "coordinates": [[0, 1], [2, 3]]}""")));

    // it("area: MultiLineString")
    [Fact]
    public void AreaMultiLineString() => GeoAsserts.StrictEqual(0, D3.GeoArea(J("""{"type": "MultiLineString", "coordinates": [[[0, 1], [2, 3]], [[4, 5], [6, 7]]]}""")));

    // it("area: Polygon - tiny")
    [Fact]
    public void AreaPolygonTiny()
    {
        AssertInDelta(D3.GeoArea(J("""
            {"type": "Polygon", "coordinates": [[
              [-64.66070178517852, 18.33986913231323],
              [-64.66079715091509, 18.33994007490749],
              [-64.66074946804680, 18.33994007490749],
              [-64.66070178517852, 18.33986913231323]
            ]]}
            """)), 4.890516e-13, 1e-13);
    }

    // it("area: Polygon - zero area")
    [Fact]
    public void AreaPolygonZeroArea()
    {
        GeoAsserts.StrictEqual(0, D3.GeoArea(J("""
            {
              "type": "Polygon",
              "coordinates": [[
                [96.79142432523281, 5.262704519048153],
                [96.81065389253769, 5.272455576551362],
                [96.82988345984256, 5.272455576551362],
                [96.81065389253769, 5.272455576551362],
                [96.79142432523281, 5.262704519048153]
              ]]
            }
            """)));
    }

    // it("area: Polygon - semilune")
    [Fact]
    public void AreaPolygonSemilune() =>
        AssertInDelta(D3.GeoArea(J("""{"type": "Polygon", "coordinates": [[[0, 0], [0, 90], [90, 0], [0, 0]]]}""")), Math.PI / 2, 1e-6);

    // it("area: Polygon - lune")
    [Fact]
    public void AreaPolygonLune() =>
        AssertInDelta(D3.GeoArea(J("""{"type": "Polygon", "coordinates": [[[0, 0], [0, 90], [90, 0], [0, -90], [0, 0]]]}""")), Math.PI, 1e-6);

    // it("area: Polygon - hemispheres North")
    [Fact]
    public void AreaPolygonHemispheresNorth() =>
        AssertInDelta(D3.GeoArea(J("""{"type": "Polygon", "coordinates": [[[0, 0], [-90, 0], [180, 0], [90, 0], [0, 0]]]}""")), 2 * Math.PI, 1e-6);

    // it("area: Polygon - hemispheres South")
    [Fact]
    public void AreaPolygonHemispheresSouth() =>
        AssertInDelta(D3.GeoArea(J("""{"type": "Polygon", "coordinates": [[[0, 0], [90, 0], [180, 0], [-90, 0], [0, 0]]]}""")), 2 * Math.PI, 1e-6);

    // it("area: Polygon - hemispheres East")
    [Fact]
    public void AreaPolygonHemispheresEast() =>
        AssertInDelta(D3.GeoArea(J("""{"type": "Polygon", "coordinates": [[[0, 0], [0, 90], [180, 0], [0, -90], [0, 0]]]}""")), 2 * Math.PI, 1e-6);

    // it("area: Polygon - hemispheres West")
    [Fact]
    public void AreaPolygonHemispheresWest() =>
        AssertInDelta(D3.GeoArea(J("""{"type": "Polygon", "coordinates": [[[0, 0], [0, -90], [180, 0], [0, 90], [0, 0]]]}""")), 2 * Math.PI, 1e-6);

    // it("area: Polygon - graticule outline sphere")
    [Fact]
    public void AreaPolygonGraticuleOutlineSphere() =>
        AssertInDelta(D3.GeoArea(D3.GeoGraticule().Extent([[-180, -90], [180, 90]]).Outline()), 4 * Math.PI, 1e-5);

    // it("area: Polygon - graticule outline hemisphere")
    [Fact]
    public void AreaPolygonGraticuleOutlineHemisphere() =>
        AssertInDelta(D3.GeoArea(D3.GeoGraticule().Extent([[-180, 0], [180, 90]]).Outline()), 2 * Math.PI, 1e-5);

    // it("area: Polygon - graticule outline semilune")
    [Fact]
    public void AreaPolygonGraticuleOutlineSemilune() =>
        AssertInDelta(D3.GeoArea(D3.GeoGraticule().Extent([[0, 0], [90, 90]]).Outline()), Math.PI / 2, 1e-5);

    // it("area: Polygon - circles hemisphere")
    [Fact]
    public void AreaPolygonCirclesHemisphere() =>
        AssertInDelta(D3.GeoArea(D3.GeoCircle().Radius(90).Invoke()), 2 * Math.PI, 1e-5);

    // it("area: Polygon - circles 60°")
    [Fact]
    public void AreaPolygonCircles60() =>
        AssertInDelta(D3.GeoArea(D3.GeoCircle().Radius(60).Precision(0.1).Invoke()), Math.PI, 1e-5);

    // it("area: Polygon - circles 60° North")
    [Fact]
    public void AreaPolygonCircles60North() =>
        AssertInDelta(D3.GeoArea(D3.GeoCircle().Radius(60).Precision(0.1).Center([0, 90]).Invoke()), Math.PI, 1e-5);

    // it("area: Polygon - circles 45°")
    [Fact]
    public void AreaPolygonCircles45() =>
        AssertInDelta(D3.GeoArea(D3.GeoCircle().Radius(45).Precision(0.1).Invoke()), Math.PI * (2 - Math.Sqrt(2)), 1e-5);

    // it("area: Polygon - circles 45° North")
    [Fact]
    public void AreaPolygonCircles45North() =>
        AssertInDelta(D3.GeoArea(D3.GeoCircle().Radius(45).Precision(0.1).Center([0, 90]).Invoke()), Math.PI * (2 - Math.Sqrt(2)), 1e-5);

    // it("area: Polygon - circles 45° South")
    [Fact]
    public void AreaPolygonCircles45South() =>
        AssertInDelta(D3.GeoArea(D3.GeoCircle().Radius(45).Precision(0.1).Center([0, -90]).Invoke()), Math.PI * (2 - Math.Sqrt(2)), 1e-5);

    // it("area: Polygon - circles 135°")
    [Fact]
    public void AreaPolygonCircles135() =>
        AssertInDelta(D3.GeoArea(D3.GeoCircle().Radius(135).Precision(0.1).Invoke()), Math.PI * (2 + Math.Sqrt(2)), 1e-5);

    // it("area: Polygon - circles 135° North")
    [Fact]
    public void AreaPolygonCircles135North() =>
        AssertInDelta(D3.GeoArea(D3.GeoCircle().Radius(135).Precision(0.1).Center([0, 90]).Invoke()), Math.PI * (2 + Math.Sqrt(2)), 1e-5);

    // it("area: Polygon - circles 135° South")
    [Fact]
    public void AreaPolygonCircles135South() =>
        AssertInDelta(D3.GeoArea(D3.GeoCircle().Radius(135).Precision(0.1).Center([0, -90]).Invoke()), Math.PI * (2 + Math.Sqrt(2)), 1e-5);

    // it("area: Polygon - circles tiny")
    [Fact]
    public void AreaPolygonCirclesTiny() =>
        AssertInDelta(D3.GeoArea(D3.GeoCircle().Radius(1e-6).Precision(0.1).Invoke()), 0, 1e-6);

    // it("area: Polygon - circles huge")
    [Fact]
    public void AreaPolygonCirclesHuge() =>
        AssertInDelta(D3.GeoArea(D3.GeoCircle().Radius(180 - 1e-6).Precision(0.1).Invoke()), 4 * Math.PI, 1e-6);

    // it("area: Polygon - circles 60° with 45° hole")
    [Fact]
    public void AreaPolygonCircles60With45Hole()
    {
        var circle = D3.GeoCircle().Precision(0.1);
        var outer = circle.Radius(60).Invoke().Coordinates[0];
        var hole = circle.Radius(45).Invoke().Coordinates[0];
        hole.Reverse();
        AssertInDelta(D3.GeoArea(new GeoPolygon(new List<List<double[]>> { outer, hole })), Math.PI * (Math.Sqrt(2) - 1), 1e-5);
    }

    // it("area: Polygon - circles 45° holes at [0°, 0°] and [0°, 90°]")
    [Fact]
    public void AreaPolygonCircles45HolesAt00And090()
    {
        var circle = D3.GeoCircle().Precision(0.1).Radius(45);
        var a = circle.Center([0, 0]).Invoke().Coordinates[0];
        a.Reverse();
        var b = circle.Center([0, 90]).Invoke().Coordinates[0];
        b.Reverse();
        AssertInDelta(D3.GeoArea(new GeoPolygon(new List<List<double[]>> { a, b })), Math.PI * 2 * Math.Sqrt(2), 1e-5);
    }

    // it("area: Polygon - circles 45° holes at [0°, 90°] and [0°, 0°]")
    [Fact]
    public void AreaPolygonCircles45HolesAt090And00()
    {
        var circle = D3.GeoCircle().Precision(0.1).Radius(45);
        var a = circle.Center([0, 90]).Invoke().Coordinates[0];
        a.Reverse();
        var b = circle.Center([0, 0]).Invoke().Coordinates[0];
        b.Reverse();
        AssertInDelta(D3.GeoArea(new GeoPolygon(new List<List<double[]>> { a, b })), Math.PI * 2 * Math.Sqrt(2), 1e-5);
    }

    // it("area: Polygon - stripes 45°, -45°")
    [Fact]
    public void AreaPolygonStripes45Minus45() =>
        AssertInDelta(D3.GeoArea(Stripes(45, -45)), Math.PI * 2 * Math.Sqrt(2), 1e-5);

    // it("area: Polygon - stripes -45°, 45°")
    [Fact]
    public void AreaPolygonStripesMinus45And45() =>
        AssertInDelta(D3.GeoArea(Stripes(-45, 45)), Math.PI * 2 * (2 - Math.Sqrt(2)), 1e-5);

    // it("area: Polygon - stripes 45°, 30°")
    [Fact]
    public void AreaPolygonStripes45And30() =>
        AssertInDelta(D3.GeoArea(Stripes(45, 30)), Math.PI * (Math.Sqrt(2) - 1), 1e-5);

    // it("area: MultiPolygon two hemispheres")
    [Fact]
    public void AreaMultiPolygonTwoHemispheres()
    {
        Assert.Equal(4 * Math.PI, D3.GeoArea(J("""
            {"type": "MultiPolygon", "coordinates": [
              [[[0, 0], [-90, 0], [180, 0], [90, 0], [0, 0]]],
              [[[0, 0], [90, 0], [180, 0], [-90, 0], [0, 0]]]
            ]}
            """)));
    }

    // it("area: Sphere")
    [Fact]
    public void AreaSphere() => Assert.Equal(4 * Math.PI, D3.GeoArea(J("""{"type": "Sphere"}""")));

    // it("area: GeometryCollection")
    [Fact]
    public void AreaGeometryCollection() =>
        Assert.Equal(4 * Math.PI, D3.GeoArea(J("""{"type": "GeometryCollection", "geometries": [{"type": "Sphere"}]}""")));

    // it("area: FeatureCollection")
    [Fact]
    public void AreaFeatureCollection() =>
        Assert.Equal(4 * Math.PI, D3.GeoArea(J("""{"type": "FeatureCollection", "features": [{"type": "Feature", "geometry": {"type": "Sphere"}}]}""")));

    // it("area: Feature")
    [Fact]
    public void AreaFeature() =>
        Assert.Equal(4 * Math.PI, D3.GeoArea(J("""{"type": "Feature", "geometry": {"type": "Sphere"}}""")));
}
