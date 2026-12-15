// Port of d3-geo/test/projection/albersUsa-test.js
using static D3Net.Tests.GeoProjectionAsserts;

namespace D3Net.Tests;

public class GeoProjectionAlbersUsaTest
{
    // it("albersUsa(point) and albersUsa.invert(point) returns the expected result")
    [Fact]
    public void AlbersUsaPointAndAlbersUsaInvertPointReturnsTheExpectedResult()
    {
        var albersUsa = D3.GeoAlbersUsa();
        AssertProjectionEqual(albersUsa, [-122.4194, 37.7749], [107.4, 214.1], 0.1); // San Francisco, CA
        AssertProjectionEqual(albersUsa, [-74.0059, 40.7128], [794.6, 176.5], 0.1); // New York, NY
        AssertProjectionEqual(albersUsa, [-95.9928, 36.1540], [488.8, 298.0], 0.1); // Tulsa, OK
        AssertProjectionEqual(albersUsa, [-149.9003, 61.2181], [171.2, 446.9], 0.1); // Anchorage, AK
        AssertProjectionEqual(albersUsa, [-157.8583, 21.3069], [298.5, 451.0], 0.1); // Honolulu, HI
        Assert.Null(albersUsa.Invoke([2.3522, 48.8566])); // Paris, France
    }
}
