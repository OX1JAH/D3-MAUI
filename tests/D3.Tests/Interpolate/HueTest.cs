// Port of d3-interpolate/test/hue-test.js
namespace D3Net.Tests;

public class InterpolateHueTest
{
    // it("interpolateHue(a, b) interpolate numbers")
    [Fact]
    public void InterpolateHueABInterpolateNumbers()
    {
        var i = D3.InterpolateHue("10", "20");
        Assert.Equal(10, i(0.0));
        Assert.Equal(12, i(0.2));
        Assert.Equal(14, i(0.4));
        Assert.Equal(16, i(0.6));
        Assert.Equal(18, i(0.8));
        Assert.Equal(20, i(1.0));
    }

    // it("interpolateHue(a, b) returns a if b is NaN")
    [Fact]
    public void InterpolateHueABReturnsAIfBIsNaN()
    {
        var i = D3.InterpolateHue(10, double.NaN);
        Assert.Equal(10, i(0.0));
        Assert.Equal(10, i(0.5));
        Assert.Equal(10, i(1.0));
    }

    // it("interpolateHue(a, b) returns b if a is NaN")
    [Fact]
    public void InterpolateHueABReturnsBIfAIsNaN()
    {
        var i = D3.InterpolateHue(double.NaN, 20);
        Assert.Equal(20, i(0.0));
        Assert.Equal(20, i(0.5));
        Assert.Equal(20, i(1.0));
    }

    // it("interpolateHue(a, b) returns NaN if both a and b are NaN")
    [Fact]
    public void InterpolateHueABReturnsNaNIfBothAAndBAreNaN()
    {
        var i = D3.InterpolateHue(double.NaN, double.NaN);
        Assert.True(double.IsNaN(i(0.0)));
        Assert.True(double.IsNaN(i(0.5)));
        Assert.True(double.IsNaN(i(1.0)));
    }

    // it("interpolateHue(a, b) uses the shortest path")
    [Fact]
    public void InterpolateHueABUsesTheShortestPath()
    {
        var i = D3.InterpolateHue(10, 350);
        Assert.Equal(10, i(0.0));
        Assert.Equal(6, i(0.2));
        Assert.Equal(2, i(0.4));
        Assert.Equal(358, i(0.6));
        Assert.Equal(354, i(0.8));
        Assert.Equal(350, i(1.0));
    }
}
