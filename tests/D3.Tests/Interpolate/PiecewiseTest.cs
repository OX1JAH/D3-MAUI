// Port of d3-interpolate/test/piecewise-test.js
namespace D3Net.Tests;

public class InterpolatePiecewiseTest
{
    // it("piecewise(interpolate, values)(t) returns the expected values")
    [Fact]
    public void PiecewiseInterpolateValuesTReturnsTheExpectedValues()
    {
        var i = D3.Piecewise<object?, object?>(D3.Interpolate, new object?[] { 0.0, 2.0, 10.0 });
        Assert.Equal(-4.0, i(-1));
        Assert.Equal(0.0, i(0));
        Assert.Equal(0.76, i(0.19));
        Assert.Equal(0.84, i(0.21));
        Assert.Equal(2.0, i(0.5));
        Assert.Equal(6.0, i(0.75));
        Assert.Equal(10.0, i(1));
    }

    // it("piecewise(values) uses the default interpolator")
    [Fact]
    public void PiecewiseValuesUsesTheDefaultInterpolator()
    {
        var i = D3.Piecewise(new double[] { 0, 2, 10 });
        Assert.Equal(-4, i(-1));
        Assert.Equal(0, i(0));
        Assert.Equal(0.76, i(0.19));
        Assert.Equal(0.84, i(0.21));
        Assert.Equal(2, i(0.5));
        Assert.Equal(6, i(0.75));
        Assert.Equal(10, i(1));
    }

    // it("piecewise(values) uses the default interpolator/2")
    [Fact]
    public void PiecewiseValuesUsesTheDefaultInterpolator2()
    {
        var i = D3.Piecewise(new[] { "a0", "a2", "a10" });
        Assert.Equal("a-4", i(-1));
        Assert.Equal("a0", i(0));
        Assert.Equal("a0.76", i(0.19));
        Assert.Equal("a0.84", i(0.21));
        Assert.Equal("a2", i(0.5));
        Assert.Equal("a6", i(0.75));
        Assert.Equal("a10", i(1));
    }
}
