// Port of d3-interpolate/test/discrete-test.js
namespace D3Net.Tests;

public class InterpolateDiscreteTest
{
    // it("interpolateDiscrete(values)(t) returns the expected values")
    [Fact]
    public void InterpolateDiscreteValuesTReturnsTheExpectedValues()
    {
        var i = D3.InterpolateDiscrete("abcde".Select(c => c.ToString()).ToArray());
        Assert.Equal("a", i(-1));
        Assert.Equal("a", i(0));
        Assert.Equal("a", i(0.19));
        Assert.Equal("b", i(0.21));
        Assert.Equal("e", i(1));
    }

    // it("interpolateDiscrete([0, 1]) is equivalent to similar to Math.round")
    [Fact]
    public void InterpolateDiscrete01IsEquivalentToSimilarToMathRound()
    {
        var i = D3.InterpolateDiscrete(new double[] { 0, 1 });
        Assert.Equal(0, i(-1));
        Assert.Equal(0, i(0));
        Assert.Equal(0, i(0.49));
        Assert.Equal(1, i(0.51));
        Assert.Equal(1, i(1));
        Assert.Equal(1, i(2));
    }

    // it("interpolateDiscrete(…)(NaN) returned undefined")
    [Fact]
    public void InterpolateDiscreteNaNReturnedUndefined()
    {
        var i = D3.InterpolateDiscrete(new double[] { 0, 1 });
        Assert.Null(i(double.NaN));
    }
}
