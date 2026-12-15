// Port of d3-geo/test/distance-test.js
using static D3Net.Tests.GeoAsserts;

namespace D3Net.Tests;

public class GeoDistanceTest
{
    // it("geoDistance(a, b) computes the great-arc distance in radians between the two points a and b")
    [Fact]
    public void GeoDistanceABComputesTheGreatArcDistanceInRadiansBetweenTheTwoPointsAAndB()
    {
        GeoAsserts.StrictEqual(0, D3.GeoDistance([0, 0], [0, 0]));
        AssertInDelta(D3.GeoDistance([118 + 24.0 / 60, 33 + 57.0 / 60], [73 + 47.0 / 60, 40 + 38.0 / 60]), 3973.0 / 6371, 0.5);
    }

    // it("geoDistance(a, b) correctly computes small distances")
    [Fact]
    public void GeoDistanceABCorrectlyComputesSmallDistances() =>
        Assert.True(D3.GeoDistance([0, 0], [0, 1e-12]) > 0);
}
