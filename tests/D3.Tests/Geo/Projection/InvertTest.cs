// Port of d3-geo/test/projection/invert-test.js
using static D3Net.Tests.GeoProjectionAsserts;

namespace D3Net.Tests;

public class GeoProjectionInvertTest
{
    // The 25 factories of the JS forEach, in the same order (name = factory.name in JS).
    private static readonly (string Name, Func<IGeoProjection> Factory)[] Factories =
    [
        ("geoAlbers", () => D3.GeoAlbers()),
        ("geoAzimuthalEqualArea", () => D3.GeoAzimuthalEqualArea()),
        ("geoAzimuthalEquidistant", () => D3.GeoAzimuthalEquidistant()),
        ("geoConicConformal", () => D3.GeoConicConformal()),
        ("conicConformal", () => D3.GeoConicConformal().Parallels([20, 30])),
        ("conicConformal", () => D3.GeoConicConformal().Parallels([30, 30])),
        ("conicConformal", () => D3.GeoConicConformal().Parallels([-35, -50])),
        ("conicConformal", () => D3.GeoConicConformal().Parallels([40, 60]).Rotate([-120, 0])),
        ("geoConicEqualArea", () => D3.GeoConicEqualArea()),
        ("conicEqualArea", () => D3.GeoConicEqualArea().Parallels([20, 30])),
        ("conicEqualArea", () => D3.GeoConicEqualArea().Parallels([-30, 30])),
        ("conicEqualArea", () => D3.GeoConicEqualArea().Parallels([-35, -50])),
        ("conicEqualArea", () => D3.GeoConicEqualArea().Parallels([40, 60]).Rotate([-120, 0])),
        ("geoConicEquidistant", () => D3.GeoConicEquidistant()),
        ("conicEquidistant", () => D3.GeoConicEquidistant().Parallels([20, 30])),
        ("conicEquidistant", () => D3.GeoConicEquidistant().Parallels([30, 30])),
        ("conicEquidistant", () => D3.GeoConicEquidistant().Parallels([-35, -50])),
        ("conicEquidistant", () => D3.GeoConicEquidistant().Parallels([40, 60]).Rotate([-120, 0])),
        ("geoEquirectangular", () => D3.GeoEquirectangular()),
        ("geoEqualEarth", () => D3.GeoEqualEarth()),
        ("geoGnomonic", () => D3.GeoGnomonic()),
        ("geoMercator", () => D3.GeoMercator()),
        ("geoOrthographic", () => D3.GeoOrthographic()),
        ("geoStereographic", () => D3.GeoStereographic()),
        ("geoTransverseMercator", () => D3.GeoTransverseMercator())
    ];

    public static TheoryData<int, string> FactoryCases()
    {
        var data = new TheoryData<int, string>();
        for (var i = 0; i < Factories.Length; i++) data.Add(i, Factories[i].Name);
        return data;
    }

    // it(name + "(point) and " + name + ".invert(point) are symmetric")
    [Theory]
    [MemberData(nameof(FactoryCases))]
    public void PointAndInvertPointAreSymmetric(int index, string name)
    {
        _ = name;
        var projection = Factories[index].Factory();
        foreach (var point in new double[][] { [0, 0], [30.3, 24.1], [-10, 42], [-2, -5] })
        {
            AssertProjectionEqual(projection, point, projection.Invoke(point)!);
        }
    }

    // it("albersUsa(point) and albersUsa.invert(point) are symmetric")
    [Fact]
    public void AlbersUsaPointAndAlbersUsaInvertPointAreSymmetric()
    {
        var projection = D3.GeoAlbersUsa();
        foreach (var point in new double[][] { [-122.4194, 37.7749], [-74.0059, 40.7128], [-149.9003, 61.2181], [-157.8583, 21.3069] })
        {
            AssertProjectionEqual(projection, point, projection.Invoke(point)!);
        }
    }
}
