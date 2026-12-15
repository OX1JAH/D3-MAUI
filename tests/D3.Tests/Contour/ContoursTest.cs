// Port of d3-contour/test/contours-test.js
namespace D3Net.Tests;

public class ContourContoursTest
{
    // it("contours(values) returns the expected result for an empty polygon")
    [Fact]
    public void ContoursValuesReturnsTheExpectedResultForAnEmptyPolygon()
    {
        var c = D3.Contours().Size([10, 10]).Thresholds([0.5]);
        double[] values =
        [
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0
        ];
        ContourAssert.Equal("""
            [{"type": "MultiPolygon", "value": 0.5, "coordinates": []}]
            """, c.Invoke(values));
    }

    // it("contours(values) returns the expected result for a simple polygon")
    [Fact]
    public void ContoursValuesReturnsTheExpectedResultForASimplePolygon()
    {
        var c = D3.Contours().Size([10, 10]).Thresholds([0.5]);
        double[] values =
        [
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 1, 1, 1, 0, 0, 0, 0,
            0, 0, 0, 1, 1, 1, 0, 0, 0, 0,
            0, 0, 0, 1, 1, 1, 0, 0, 0, 0,
            0, 0, 0, 1, 1, 1, 0, 0, 0, 0,
            0, 0, 0, 1, 1, 1, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0
        ];
        ContourAssert.Equal("""
            [{"type": "MultiPolygon", "value": 0.5, "coordinates": [[[[6, 7.5], [6, 6.5], [6, 5.5], [6, 4.5], [6, 3.5], [5.5, 3], [4.5, 3], [3.5, 3], [3, 3.5], [3, 4.5], [3, 5.5], [3, 6.5], [3, 7.5], [3.5, 8], [4.5, 8], [5.5, 8], [6, 7.5]]]]}]
            """, c.Invoke(values));
    }

    // it("contours(values).contour(value) returns the expected result for a simple polygon")
    [Fact]
    public void ContoursValuesContourValueReturnsTheExpectedResultForASimplePolygon()
    {
        var c = D3.Contours().Size([10, 10]);
        double[] values =
        [
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 1, 1, 1, 0, 0, 0, 0,
            0, 0, 0, 1, 1, 1, 0, 0, 0, 0,
            0, 0, 0, 1, 1, 1, 0, 0, 0, 0,
            0, 0, 0, 1, 1, 1, 0, 0, 0, 0,
            0, 0, 0, 1, 1, 1, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0
        ];
        ContourAssert.Equal("""
            {"type": "MultiPolygon", "value": 0.5, "coordinates": [[[[6, 7.5], [6, 6.5], [6, 5.5], [6, 4.5], [6, 3.5], [5.5, 3], [4.5, 3], [3.5, 3], [3, 3.5], [3, 4.5], [3, 5.5], [3, 6.5], [3, 7.5], [3.5, 8], [4.5, 8], [5.5, 8], [6, 7.5]]]]}
            """, c.Contour(values, 0.5));
    }

    // it("contours.smooth(false)(values) returns the expected result for a simple polygon")
    [Fact]
    public void ContoursSmoothFalseValuesReturnsTheExpectedResultForASimplePolygon()
    {
        var c = D3.Contours().Smooth(false).Size([10, 10]).Thresholds([0.5]);
        double[] values =
        [
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 2, 1, 2, 0, 0, 0, 0,
            0, 0, 0, 2, 2, 2, 0, 0, 0, 0,
            0, 0, 0, 1, 2, 1, 0, 0, 0, 0,
            0, 0, 0, 2, 2, 2, 0, 0, 0, 0,
            0, 0, 0, 2, 1, 2, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0
        ];
        ContourAssert.Equal("""
            [{"type": "MultiPolygon", "value": 0.5, "coordinates": [[[[6, 7.5], [6, 6.5], [6, 5.5], [6, 4.5], [6, 3.5], [5.5, 3], [4.5, 3], [3.5, 3], [3, 3.5], [3, 4.5], [3, 5.5], [3, 6.5], [3, 7.5], [3.5, 8], [4.5, 8], [5.5, 8], [6, 7.5]]]]}]
            """, c.Invoke(values));
    }

    // it("contours(values) returns the expected result for a polygon with a hole")
    [Fact]
    public void ContoursValuesReturnsTheExpectedResultForAPolygonWithAHole()
    {
        var c = D3.Contours().Size([10, 10]).Thresholds([0.5]);
        double[] values =
        [
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 1, 1, 1, 0, 0, 0, 0,
            0, 0, 0, 1, 0, 1, 0, 0, 0, 0,
            0, 0, 0, 1, 0, 1, 0, 0, 0, 0,
            0, 0, 0, 1, 0, 1, 0, 0, 0, 0,
            0, 0, 0, 1, 1, 1, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0
        ];
        ContourAssert.Equal("""
            [{"type": "MultiPolygon", "value": 0.5, "coordinates": [[[[6, 7.5], [6, 6.5], [6, 5.5], [6, 4.5], [6, 3.5], [5.5, 3], [4.5, 3], [3.5, 3], [3, 3.5], [3, 4.5], [3, 5.5], [3, 6.5], [3, 7.5], [3.5, 8], [4.5, 8], [5.5, 8], [6, 7.5]], [[4.5, 7], [4, 6.5], [4, 5.5], [4, 4.5], [4.5, 4], [5, 4.5], [5, 5.5], [5, 6.5], [4.5, 7]]]]}]
            """, c.Invoke(values));
    }

    // it("contours(values) returns the expected result for a multipolygon")
    [Fact]
    public void ContoursValuesReturnsTheExpectedResultForAMultipolygon()
    {
        var c = D3.Contours().Size([10, 10]).Thresholds([0.5]);
        double[] values =
        [
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 1, 1, 0, 1, 0, 0, 0,
            0, 0, 0, 1, 1, 0, 1, 0, 0, 0,
            0, 0, 0, 1, 1, 0, 1, 0, 0, 0,
            0, 0, 0, 1, 1, 0, 1, 0, 0, 0,
            0, 0, 0, 1, 1, 0, 1, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0
        ];
        ContourAssert.Equal("""
            [{"type": "MultiPolygon", "value": 0.5, "coordinates": [[[[5, 7.5], [5, 6.5], [5, 5.5], [5, 4.5], [5, 3.5], [4.5, 3], [3.5, 3], [3, 3.5], [3, 4.5], [3, 5.5], [3, 6.5], [3, 7.5], [3.5, 8], [4.5, 8], [5, 7.5]]], [[[7, 7.5], [7, 6.5], [7, 5.5], [7, 4.5], [7, 3.5], [6.5, 3], [6, 3.5], [6, 4.5], [6, 5.5], [6, 6.5], [6, 7.5], [6.5, 8], [7, 7.5]]]]}]
            """, c.Invoke(values));
    }

    // it("contours(values) returns the expected result for a multipolygon with holes")
    [Fact]
    public void ContoursValuesReturnsTheExpectedResultForAMultipolygonWithHoles()
    {
        var c = D3.Contours().Size([10, 10]).Thresholds([0.5]);
        double[] values =
        [
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 1, 1, 1, 0, 1, 1, 1, 0, 0,
            0, 1, 0, 1, 0, 1, 0, 1, 0, 0,
            0, 1, 1, 1, 0, 1, 1, 1, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0
        ];
        ContourAssert.Equal("""
            [{"type": "MultiPolygon", "value": 0.5, "coordinates": [[[[4, 5.5], [4, 4.5], [4, 3.5], [3.5, 3], [2.5, 3], [1.5, 3], [1, 3.5], [1, 4.5], [1, 5.5], [1.5, 6], [2.5, 6], [3.5, 6], [4, 5.5]], [[2.5, 5], [2, 4.5], [2.5, 4], [3, 4.5], [2.5, 5]]], [[[8, 5.5], [8, 4.5], [8, 3.5], [7.5, 3], [6.5, 3], [5.5, 3], [5, 3.5], [5, 4.5], [5, 5.5], [5.5, 6], [6.5, 6], [7.5, 6], [8, 5.5]], [[6.5, 5], [6, 4.5], [6.5, 4], [7, 4.5], [6.5, 5]]]]}]
            """, c.Invoke(values));
    }

    // it("contours.size(…) validates the specified size")
    [Fact]
    public void ContoursSizeValidatesTheSpecifiedSize()
    {
        Assert.Equal([1.0, 2.0], D3.Contours().Size([1, 2]).Size());
        Assert.Equal([0.0, 0.0], D3.Contours().Size([0, 0]).Size());
        Assert.Equal([1.0, 2.0], D3.Contours().Size([1.5, 2.5]).Size());
        var e = Assert.ThrowsAny<Exception>(() => D3.Contours().Size([0, -1]));
        Assert.Matches("invalid size", e.Message);
    }

    // it("contours(values) returns the expected thresholds")
    [Fact]
    public void ContoursValuesReturnsTheExpectedThresholds()
    {
        var c = D3.Contours().Size([10, 10]).Thresholds(20);
        double[] values =
        [
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 1, 1, 1, 0, 1, 1, 1, 0, 0,
            0, 1, 0, 1, 0, 1, 0, 1, 0, 0,
            0, 1, 1, 1, 0, 1, 1, 1, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0
        ];
        Assert.Equal([0, 0.05, 0.1, 0.15, 0.2, 0.25, 0.3, 0.35, 0.4, 0.45, 0.5, 0.55, 0.6, 0.65, 0.7, 0.75, 0.8, 0.85, 0.9, 0.95],
            c.Invoke(values).Select(d => d.Value));
    }

    // it("contours(values) ignores infinite values when computing the thresholds")
    [Fact]
    public void ContoursValuesIgnoresInfiniteValuesWhenComputingTheThresholds()
    {
        var c = D3.Contours().Size([10, 10]).Thresholds(20);
        double[] values =
        [
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, double.NegativeInfinity, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 1, 1, 1, 0, 1, 1, 1, 0, 0,
            0, 1, 0, 1, 0, 1, 0, 1, 0, 0,
            0, 1, 1, 1, 0, 1, 1, 1, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, double.PositiveInfinity, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0
        ];
        Assert.Equal([0, 0.05, 0.1, 0.15, 0.2, 0.25, 0.3, 0.35, 0.4, 0.45, 0.5, 0.55, 0.6, 0.65, 0.7, 0.75, 0.8, 0.85, 0.9, 0.95],
            c.Invoke(values).Select(d => d.Value));
    }

    // it("contours(values) treats null, undefined, NaN and -Infinity as holes")
    // (C# null stands for both JS null and undefined.)
    [Fact]
    public void ContoursValuesTreatsNullUndefinedNaNAndInfinityAsHoles()
    {
        var c = D3.Contours().Size([10, 10]);
        const double NInf = double.NegativeInfinity, NaN = double.NaN;
        double?[] values =
        [
            1, 1, 1, 1, 1, 1, 1, 1, 1, 1,
            1, NInf, 1, 1, 1, 1, 1, 1, 1, 1,
            1, 1, 1, 1, 1, 1, 1, 1, 1, 1,
            1, 1, 1, 1, 1, 1, 1, 1, 1, 1,
            1, 1, 1, null, 1, 1, 1, 1, 1, 1,
            1, 1, 1, 1, 1, 1, 1, 1, 1, 1,
            1, 1, 1, 1, 1, 1, 2, 2, 2, 1,
            1, 1, NaN, 1, 1, 1, 2, NInf, 2, 1,
            1, 1, 1, 1, 1, 1, 2, 2, 2, 1,
            1, 1, 1, 1, 1, 1, 1, 1, 1, 1
        ];
        ContourAssert.Equal("""
            {"type":"MultiPolygon","value":0,"coordinates":[[[[10,9.5],[10,8.5],[10,7.5],[10,6.5],[10,5.5],[10,4.5],[10,3.5],[10,2.5],[10,1.5],[10,0.5],[9.5,0],[8.5,0],[7.5,0],[6.5,0],[5.5,0],[4.5,0],[3.5,0],[2.5,0],[1.5,0],[0.5,0],[0,0.5],[0,1.5],[0,2.5],[0,3.5],[0,4.5],[0,5.5],[0,6.5],[0,7.5],[0,8.5],[0,9.5],[0.5,10],[1.5,10],[2.5,10],[3.5,10],[4.5,10],[5.5,10],[6.5,10],[7.5,10],[8.5,10],[9.5,10],[10,9.5]],[[1.5,2.5],[0.5,1.5],[1.5,0.5],[2.5,1.5],[1.5,2.5]],[[3.5,5.5],[2.5,4.5],[3.5,3.5],[4.5,4.5],[3.5,5.5]],[[2.5,8.5],[1.5,7.5],[2.5,6.5],[3.5,7.5],[2.5,8.5]],[[7.5,8.5],[6.5,7.5],[7.5,6.5],[8.5,7.5],[7.5,8.5]]]]}
            """, c.Contour(values, 0));
    }


    // it("contours(values) returns the expected result for a +Infinity value")
    [Fact]
    public void ContoursValuesReturnsTheExpectedResultForAInfinityValue()
    {
        var c = D3.Contours().Size([10, 10]).Thresholds([0.5]);
        double[] values =
        [
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 1, 1, 1, 0, 0, 0, 0,
            0, 0, 0, 1, double.PositiveInfinity, 1, 0, 0, 0, 0,
            0, 0, 0, 1, 1, 1, 0, 0, 0, 0,
            0, 0, 0, 1, double.PositiveInfinity, 1, 0, 0, 0, 0,
            0, 0, 0, 1, 1, 1, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0
        ];
        ContourAssert.Equal("""
            [{"type": "MultiPolygon", "value": 0.5, "coordinates": [[[[6, 7.5], [6, 6.5], [6, 5.5], [6, 4.5], [6, 3.5], [5.5, 3], [4.5, 3], [3.5, 3], [3, 3.5], [3, 4.5], [3, 5.5], [3, 6.5], [3, 7.5], [3.5, 8], [4.5, 8], [5.5, 8], [6, 7.5]]]]}]
            """, c.Invoke(values));
    }

    // it("contour(values, invalid value) throws an error")
    // JS checks NaN, null, undefined and "a string". C# null covers both null and undefined; a string threshold
    // cannot be passed to the typed C# API (its JS behaviour, +"a string" = NaN, is the NaN case).
    [Fact]
    public void ContourValuesInvalidValueThrowsAnError()
    {
        double[] grid = [1, 2, 3, 4, 5, 6, 7, 8, 9];
        foreach (var value in new double?[] { double.NaN, null, null })
        {
            var e = Assert.ThrowsAny<Exception>(() => D3.Contours().Size([3, 3]).Contour(grid, value));
            Assert.Matches("invalid value", e.Message);
        }
    }

    // it("contours(values) uses the expected nice thresholds")
    [Fact]
    public void ContoursValuesUsesTheExpectedNiceThresholds()
    {
        Assert.Equal([-150, -100, -50, 0, 50, 100, 150, 200, 250, 300], D3.Contours().Size([2, 1]).Thresholds(14).Invoke([-149.76192742819748, 321.19300631539585]).Select(c => c.Value));
        Assert.Equal([-200, -100, 0, 100, 200, 300], D3.Contours().Size([2, 1]).Thresholds(5).Invoke([-149.76192742819748, 321.19300631539585]).Select(c => c.Value));
        Assert.Equal([-350, -300, -250, -200, -150, -100, -50, 0, 50, 100], D3.Contours().Size([2, 1]).Thresholds(14).Invoke([149.76192742819748, -321.19300631539585]).Select(c => c.Value));
        Assert.Equal([-400, -300, -200, -100, 0, 100], D3.Contours().Size([2, 1]).Thresholds(5).Invoke([149.76192742819748, -321.19300631539585]).Select(c => c.Value));
        Assert.Equal([-30, -25, -20, -15, -10, -5, 0, 5, 10, 15, 20, 25, 30, 35, 40, 45], D3.Contours().Size([2, 1]).Thresholds(12).Invoke([-29, 50]).Select(c => c.Value));
        Assert.Equal([-50, 0, 50, 100, 150, 200], D3.Contours().Size([2, 1]).Thresholds(10).Invoke([-41, 245]).Select(c => c.Value));
        Assert.Equal([-50, 0, 50, 100, 150, 200], D3.Contours().Size([2, 1]).Thresholds(9).Invoke([-22, 242]).Select(c => c.Value));
    }
}
