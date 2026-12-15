// Port of d3-geo/test/projection/reflect-test.js
using static D3Net.Tests.GeoAsserts;
using static D3Net.Tests.GeoProjectionAsserts;

namespace D3Net.Tests;

public class GeoProjectionReflectTest
{
    // it("projection.reflectX(…) defaults to false")
    [Fact]
    public void ProjectionReflectXDefaultsToFalse()
    {
        var projection = D3.GeoGnomonic().Scale(1).Translate([0, 0]);
        Assert.False(projection.ReflectX());
        Assert.False(projection.ReflectY());
        AssertProjectionEqual(projection, [0, 0], [0, 0]);
        AssertProjectionEqual(projection, [10, 0], [0.17632698070846498, 0]);
        AssertProjectionEqual(projection, [0, 10], [0, -0.17632698070846498]);
    }

    // it("projection.reflectX(…) mirrors x after projecting")
    [Fact]
    public void ProjectionReflectXMirrorsXAfterProjecting()
    {
        var projection = D3.GeoGnomonic().Scale(1).Translate([0, 0]).ReflectX(true);
        Assert.True(projection.ReflectX());
        AssertProjectionEqual(projection, [0, 0], [0, 0]);
        AssertProjectionEqual(projection, [10, 0], [-0.17632698070846498, 0]);
        AssertProjectionEqual(projection, [0, 10], [0, -0.17632698070846498]);
        projection.ReflectX(false).ReflectY(true);
        Assert.False(projection.ReflectX());
        Assert.True(projection.ReflectY());
        AssertProjectionEqual(projection, [0, 0], [0, 0]);
        AssertProjectionEqual(projection, [10, 0], [0.17632698070846498, 0]);
        AssertProjectionEqual(projection, [0, 10], [0, 0.17632698070846498]);
    }

    // it("projection.reflectX(…) works with projection.angle()")
    [Fact]
    public void ProjectionReflectXWorksWithProjectionAngle()
    {
        var projection = D3.GeoMercator().Scale(1).Translate([10, 20]).ReflectX(true).Angle(45);
        Assert.True(projection.ReflectX());
        AssertInDelta(projection.Angle(), 45);
        AssertProjectionEqual(projection, [0, 0], [10, 20]);
        AssertProjectionEqual(projection, [10, 0], [9.87658658, 20.12341341]);
        AssertProjectionEqual(projection, [0, 10], [9.87595521, 19.87595521]);
    }
}
