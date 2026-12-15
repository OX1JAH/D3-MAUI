// Port of d3-geo/test/interpolate-test.js
using static D3Net.Tests.GeoAsserts;

namespace D3Net.Tests;

public class GeoInterpolateTest
{
    // it("geoInterpolate(a, a) returns a")
    [Fact]
    public void GeoInterpolateAAReturnsA() =>
        Assert.Equal([140.63289, -29.95101], D3.GeoInterpolate([140.63289, -29.95101], [140.63289, -29.95101]).Invoke(0.5));

    // it("geoInterpolate(a, b) returns the expected values when a and b lie on the equator")
    [Fact]
    public void GeoInterpolateABReturnsTheExpectedValuesWhenAAndBLieOnTheEquator() =>
        AssertInDelta(D3.GeoInterpolate([10, 0], [20, 0]).Invoke(0.5), new double[] { 15, 0 }, 1e-6);

    // it("geoInterpolate(a, b) returns the expected values when a and b lie on a meridian")
    [Fact]
    public void GeoInterpolateABReturnsTheExpectedValuesWhenAAndBLieOnAMeridian() =>
        AssertInDelta(D3.GeoInterpolate([10, -20], [10, 40]).Invoke(0.5), new double[] { 10, 10 }, 1e-6);
}
