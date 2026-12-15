// Port of d3-geo/test/rotation-test.js
using static D3Net.Tests.GeoAsserts;

namespace D3Net.Tests;

public class GeoRotationTest
{
    // it("a rotation of [+90°, 0°] only rotates longitude")
    [Fact]
    public void ARotationOfPlus900OnlyRotatesLongitude()
    {
        var rotation = D3.GeoRotation([90, 0]).Invoke([0, 0]);
        AssertInDelta(rotation[0], 90, 1e-6);
        AssertInDelta(rotation[1], 0, 1e-6);
    }

    // it("a rotation of [+90°, 0°] wraps around when crossing the antimeridian")
    [Fact]
    public void ARotationOfPlus900WrapsAroundWhenCrossingTheAntimeridian()
    {
        var rotation = D3.GeoRotation([90, 0]).Invoke([150, 0]);
        AssertInDelta(rotation[0], -120, 1e-6);
        AssertInDelta(rotation[1], 0, 1e-6);
    }

    // it("a rotation of [-45°, 45°] rotates longitude and latitude")
    [Fact]
    public void ARotationOfMinus4545RotatesLongitudeAndLatitude()
    {
        var rotation = D3.GeoRotation([-45, 45]).Invoke([0, 0]);
        AssertInDelta(rotation[0], -54.73561, 1e-6);
        AssertInDelta(rotation[1], 30, 1e-6);
    }

    // it("a rotation of [-45°, 45°] inverse rotation of longitude and latitude")
    [Fact]
    public void ARotationOfMinus4545InverseRotationOfLongitudeAndLatitude()
    {
        var rotation = D3.GeoRotation([-45, 45]).Invert([-54.73561, 30]);
        AssertInDelta(rotation[0], 0, 1e-6);
        AssertInDelta(rotation[1], 0, 1e-6);
    }

    // it("the identity rotation constrains longitudes to [-180°, 180°]")
    [Fact]
    public void TheIdentityRotationConstrainsLongitudesToMinus180180()
    {
        var rotate = D3.GeoRotation([0, 0]);
        Assert.Equal(180, rotate.Invoke([180, 0])[0]);
        Assert.Equal(-180, rotate.Invoke([-180, 0])[0]);
        GeoAsserts.StrictEqual(0, rotate.Invoke([360, 0])[0]);
        AssertInDelta(rotate.Invoke([2562, 0])[0], 42, 1e-10);
        AssertInDelta(rotate.Invoke([-2562, 0])[0], -42, 1e-10);
    }
}
