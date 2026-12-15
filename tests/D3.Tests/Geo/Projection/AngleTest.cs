// Port of d3-geo/test/projection/angle-test.js
using static D3Net.Tests.GeoAsserts;
using static D3Net.Tests.GeoProjectionAsserts;

namespace D3Net.Tests;

public class GeoProjectionAngleTest
{
    // it("projection.angle(…) defaults to zero")
    [Fact]
    public void ProjectionAngleDefaultsToZero()
    {
        var projection = D3.GeoGnomonic().Scale(1).Translate([0, 0]);
        GeoAsserts.StrictEqual(0, projection.Angle());
        AssertProjectionEqual(projection, [0, 0], [0, 0]);
        AssertProjectionEqual(projection, [10, 0], [0.17632698070846498, 0]);
        AssertProjectionEqual(projection, [-10, 0], [-0.17632698070846498, 0]);
        AssertProjectionEqual(projection, [0, 10], [0, -0.17632698070846498]);
        AssertProjectionEqual(projection, [0, -10], [0, 0.17632698070846498]);
        AssertProjectionEqual(projection, [10, 10], [0.17632698070846495, -0.17904710860483972]);
        AssertProjectionEqual(projection, [10, -10], [0.17632698070846495, 0.17904710860483972]);
        AssertProjectionEqual(projection, [-10, 10], [-0.17632698070846495, -0.17904710860483972]);
        AssertProjectionEqual(projection, [-10, -10], [-0.17632698070846495, 0.17904710860483972]);
    }

    // it("projection.angle(…) rotates by the specified degrees after projecting")
    [Fact]
    public void ProjectionAngleRotatesByTheSpecifiedDegreesAfterProjecting()
    {
        var projection = D3.GeoGnomonic().Scale(1).Translate([0, 0]).Angle(30);
        AssertInDelta(projection.Angle(), 30);
        AssertProjectionEqual(projection, [0, 0], [0, 0]);
        AssertProjectionEqual(projection, [10, 0], [0.1527036446661393, -0.08816349035423247]);
        AssertProjectionEqual(projection, [-10, 0], [-0.1527036446661393, 0.08816349035423247]);
        AssertProjectionEqual(projection, [0, 10], [-0.08816349035423247, -0.1527036446661393]);
        AssertProjectionEqual(projection, [0, -10], [0.08816349035423247, 0.1527036446661393]);
        AssertProjectionEqual(projection, [10, 10], [0.06318009036371944, -0.24322283488017502]);
        AssertProjectionEqual(projection, [10, -10], [0.24222719896855913, 0.0668958541717101]);
        AssertProjectionEqual(projection, [-10, 10], [-0.24222719896855913, -0.0668958541717101]);
        AssertProjectionEqual(projection, [-10, -10], [-0.06318009036371944, 0.24322283488017502]);
    }

    // it("projection.angle(…) rotates by the specified degrees after projecting") (second case: -30°)
    [Fact]
    public void ProjectionAngleRotatesByTheSpecifiedDegreesAfterProjectingNegative()
    {
        var projection = D3.GeoGnomonic().Scale(1).Translate([0, 0]).Angle(-30);
        AssertInDelta(projection.Angle(), -30);
        AssertProjectionEqual(projection, [0, 0], [0, 0]);
        AssertProjectionEqual(projection, [10, 0], [0.1527036446661393, 0.08816349035423247]);
        AssertProjectionEqual(projection, [-10, 0], [-0.1527036446661393, -0.08816349035423247]);
        AssertProjectionEqual(projection, [0, 10], [0.08816349035423247, -0.1527036446661393]);
        AssertProjectionEqual(projection, [0, -10], [-0.08816349035423247, 0.1527036446661393]);
        AssertProjectionEqual(projection, [10, 10], [0.24222719896855913, -0.0668958541717101]);
        AssertProjectionEqual(projection, [10, -10], [0.06318009036371944, 0.24322283488017502]);
        AssertProjectionEqual(projection, [-10, 10], [-0.06318009036371944, -0.24322283488017502]);
        AssertProjectionEqual(projection, [-10, -10], [-0.24222719896855913, 0.0668958541717101]);
    }

    // it("projection.angle(…) wraps around 360°")
    [Fact]
    public void ProjectionAngleWrapsAround360()
    {
        var projection = D3.GeoGnomonic().Scale(1).Translate([0, 0]).Angle(360);
        GeoAsserts.StrictEqual(0, projection.Angle());
    }

    // it("identity.angle(…) rotates geoIdentity")
    [Fact]
    public void IdentityAngleRotatesGeoIdentity()
    {
        var projection = D3.GeoIdentity().Angle(-45);
        var SQRT2_2 = Math.Sqrt(2) / 2;
        AssertInDelta(projection.Angle(), -45);
        AssertProjectionEqual(projection, [0, 0], [0, 0]);
        AssertProjectionEqual(projection, [1, 0], [SQRT2_2, SQRT2_2]);
        AssertProjectionEqual(projection, [-1, 0], [-SQRT2_2, -SQRT2_2]);
        AssertProjectionEqual(projection, [0, 1], [-SQRT2_2, SQRT2_2]);
    }
}
