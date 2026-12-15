// Port of d3-geo/test/projection/stereographic-test.js
using static D3Net.Tests.GeoProjectionAsserts;

namespace D3Net.Tests;

public class GeoProjectionStereographicTest
{
    // it("stereographic(point) returns the expected result")
    [Fact]
    public void StereographicPointReturnsTheExpectedResult()
    {
        var stereographic = D3.GeoStereographic().Translate([0, 0]).Scale(1);
        AssertProjectionEqual(stereographic, [0, 0], [0, 0]);
        AssertProjectionEqual(stereographic, [-90, 0], [-1, 0]);
        AssertProjectionEqual(stereographic, [90, 0], [1, 0]);
        AssertProjectionEqual(stereographic, [0, -90], [0, 1]);
        AssertProjectionEqual(stereographic, [0, 90], [0, -1]);
    }
}
