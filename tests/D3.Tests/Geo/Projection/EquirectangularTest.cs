// Port of d3-geo/test/projection/equirectangular-test.js
using static D3Net.Tests.GeoProjectionAsserts;

namespace D3Net.Tests;

public class GeoProjectionEquirectangularTest
{
    // it("equirectangular(point) returns the expected result")
    [Fact]
    public void EquirectangularPointReturnsTheExpectedResult()
    {
        var equirectangular = D3.GeoEquirectangular().Translate([0, 0]).Scale(1);
        AssertProjectionEqual(equirectangular, [0, 0], [0, 0]);
        AssertProjectionEqual(equirectangular, [-180, 0], [-Math.PI, 0]);
        AssertProjectionEqual(equirectangular, [180, 0], [Math.PI, 0]);
        AssertProjectionEqual(equirectangular, [0, 30], [0, -Math.PI / 6]);
        AssertProjectionEqual(equirectangular, [0, -30], [0, Math.PI / 6]);
        AssertProjectionEqual(equirectangular, [30, 30], [Math.PI / 6, -Math.PI / 6]);
        AssertProjectionEqual(equirectangular, [30, -30], [Math.PI / 6, Math.PI / 6]);
        AssertProjectionEqual(equirectangular, [-30, 30], [-Math.PI / 6, -Math.PI / 6]);
        AssertProjectionEqual(equirectangular, [-30, -30], [-Math.PI / 6, Math.PI / 6]);
    }

    // it("equirectangular.rotate([30, 0])(point) returns the expected result")
    [Fact]
    public void EquirectangularRotate300PointReturnsTheExpectedResult()
    {
        var equirectangular = D3.GeoEquirectangular().Rotate([30, 0]).Translate([0, 0]).Scale(1);
        AssertProjectionEqual(equirectangular, [0, 0], [Math.PI / 6, 0]);
        AssertProjectionEqual(equirectangular, [-180, 0], [-5.0 / 6 * Math.PI, 0]);
        AssertProjectionEqual(equirectangular, [180, 0], [-5.0 / 6 * Math.PI, 0]);
        AssertProjectionEqual(equirectangular, [0, 30], [Math.PI / 6, -Math.PI / 6]);
        AssertProjectionEqual(equirectangular, [0, -30], [Math.PI / 6, Math.PI / 6]);
        AssertProjectionEqual(equirectangular, [30, 30], [Math.PI / 3, -Math.PI / 6]);
        AssertProjectionEqual(equirectangular, [30, -30], [Math.PI / 3, Math.PI / 6]);
        AssertProjectionEqual(equirectangular, [-30, 30], [0, -Math.PI / 6]);
        AssertProjectionEqual(equirectangular, [-30, -30], [0, Math.PI / 6]);
    }

    // it("equirectangular.rotate([30, 30])(point) returns the expected result")
    [Fact]
    public void EquirectangularRotate3030PointReturnsTheExpectedResult()
    {
        var equirectangular = D3.GeoEquirectangular().Rotate([30, 30]).Translate([0, 0]).Scale(1);
        AssertProjectionEqual(equirectangular, [0, 0], [0.5880026035475674, -0.44783239692893245]);
        AssertProjectionEqual(equirectangular, [-180, 0], [-2.5535900500422257, 0.44783239692893245]);
        AssertProjectionEqual(equirectangular, [180, 0], [-2.5535900500422257, 0.44783239692893245]);
        AssertProjectionEqual(equirectangular, [0, 30], [0.8256075561643480, -0.9407711951705208]);
        AssertProjectionEqual(equirectangular, [0, -30], [0.4486429615608479, 0.05804529130778048]);
        AssertProjectionEqual(equirectangular, [30, 30], [1.4056476493802694, -0.7069517278872177]);
        AssertProjectionEqual(equirectangular, [30, -30], [0.8760580505981933, 0.21823451436745955]);
        AssertProjectionEqual(equirectangular, [-30, 30], [0.0000000000000000, -1.0471975511965976]);
        AssertProjectionEqual(equirectangular, [-30, -30], [0.0000000000000000, 0.00000000000000000]);
    }

    // it("equirectangular.rotate([0, 0, 30])(point) returns the expected result")
    [Fact]
    public void EquirectangularRotate0030PointReturnsTheExpectedResult()
    {
        var equirectangular = D3.GeoEquirectangular().Rotate([0, 0, 30]).Translate([0, 0]).Scale(1);
        AssertProjectionEqual(equirectangular, [0, 0], [0, 0]);
        AssertProjectionEqual(equirectangular, [-180, 0], [-Math.PI, 0]);
        AssertProjectionEqual(equirectangular, [180, 0], [Math.PI, 0]);
        AssertProjectionEqual(equirectangular, [0, 30], [-0.2810349015028135, -0.44783239692893245]);
        AssertProjectionEqual(equirectangular, [0, -30], [0.2810349015028135, 0.44783239692893245]);
        AssertProjectionEqual(equirectangular, [30, 30], [0.1651486774146268, -0.7069517278872176]);
        AssertProjectionEqual(equirectangular, [30, -30], [0.6947382761967031, 0.21823451436745964]);
        AssertProjectionEqual(equirectangular, [-30, 30], [-0.6947382761967031, -0.21823451436745964]);
        AssertProjectionEqual(equirectangular, [-30, -30], [-0.1651486774146268, 0.7069517278872176]);
    }

    // it("equirectangular.rotate([30, 30, 30])(point) returns the expected result")
    [Fact]
    public void EquirectangularRotate303030PointReturnsTheExpectedResult()
    {
        var equirectangular = D3.GeoEquirectangular().Rotate([30, 30, 30]).Translate([0, 0]).Scale(1);
        AssertProjectionEqual(equirectangular, [0, 0], [0.2810349015028135, -0.6751315329370317]);
        AssertProjectionEqual(equirectangular, [-180, 0], [-2.860557752086980, 0.6751315329370317]);
        AssertProjectionEqual(equirectangular, [180, 0], [-2.860557752086980, 0.6751315329370317]);
        AssertProjectionEqual(equirectangular, [0, 30], [-0.0724760059270816, -1.1586567708659772]);
        AssertProjectionEqual(equirectangular, [0, -30], [0.4221351552567053, -0.16704161863132252]);
        AssertProjectionEqual(equirectangular, [30, 30], [1.2033744221750944, -1.2153751251046732]);
        AssertProjectionEqual(equirectangular, [30, -30], [0.8811235701944905, -0.18861638617540410]);
        AssertProjectionEqual(equirectangular, [-30, 30], [-0.7137243789447654, -0.84806207898148100]);
        AssertProjectionEqual(equirectangular, [-30, -30], [0, 0]);
    }
}
