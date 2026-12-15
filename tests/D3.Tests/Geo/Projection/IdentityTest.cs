// Port of d3-geo/test/projection/identity-test.js
using static D3Net.Tests.GeoProjectionAsserts;

namespace D3Net.Tests;

public class GeoProjectionIdentityTest
{
    private static readonly GeoObject Line = GeoJson.Parse("""{"type":"LineString", "coordinates": [[0,0], [10,10]]}""")!;

    // it("identity(point) returns the point")
    [Fact]
    public void IdentityPointReturnsThePoint()
    {
        var identity = D3.GeoIdentity().Translate([0, 0]).Scale(1);
        AssertProjectionEqual(identity, [0, 0], [0, 0]);
        AssertProjectionEqual(identity, [-180, 0], [-180, 0]);
        AssertProjectionEqual(identity, [180, 0], [180, 0]);
        AssertProjectionEqual(identity, [30, 30], [30, 30]);
    }

    // it("identity(point).scale(…).translate(…) returns the transformed point")
    [Fact]
    public void IdentityPointScaleTranslateReturnsTheTransformedPoint()
    {
        var identity = D3.GeoIdentity().Translate([100, 10]).Scale(2);
        AssertProjectionEqual(identity, [0, 0], [100, 10]);
        AssertProjectionEqual(identity, [-180, 0], [-260, 10]);
        AssertProjectionEqual(identity, [180, 0], [460, 10]);
        AssertProjectionEqual(identity, [30, 30], [160, 70]);
    }

    // it("identity(point).reflectX(…) and reflectY() return the transformed point")
    [Fact]
    public void IdentityPointReflectXAndReflectYReturnTheTransformedPoint()
    {
        var identity = D3.GeoIdentity().Translate([100, 10]).Scale(2)
            .ReflectX(false).ReflectY(false);
        AssertProjectionEqual(identity, [3, 7], [106, 24]);
        AssertProjectionEqual(identity.ReflectX(true), [3, 7], [94, 24]);
        AssertProjectionEqual(identity.ReflectY(true), [3, 7], [94, -4]);
        AssertProjectionEqual(identity.ReflectX(false), [3, 7], [106, -4]);
        AssertProjectionEqual(identity.ReflectY(false), [3, 7], [106, 24]);
    }

    // it("geoPath(identity) returns the path")
    [Fact]
    public void GeoPathIdentityReturnsThePath()
    {
        var identity = D3.GeoIdentity().Translate([0, 0]).Scale(1);
        var path = D3.GeoPath().Projection(identity);
        Assert.Equal("M0,0L10,10", path.Invoke(Line));
        identity.Translate([30, 90]).Scale(2).ReflectY(true);
        Assert.Equal("M30,90L50,70", path.Invoke(Line));
    }

    // it("geoPath(identity) respects clipExtent")
    [Fact]
    public void GeoPathIdentityRespectsClipExtent()
    {
        var identity = D3.GeoIdentity().Translate([0, 0]).Scale(1);
        var path = D3.GeoPath().Projection(identity);
        identity.ClipExtent([[5, 5], [40, 80]]);
        Assert.Equal("M5,5L10,10", path.Invoke(Line));
        identity.Translate([30, 90]).Scale(2).ReflectY(true).ClipExtent([[35, 76], [45, 86]]);
        Assert.Equal("M35,85L44,76", path.Invoke(Line));
    }
}
