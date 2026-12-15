// Port of d3-interpolate/test/round-test.js
namespace D3Net.Tests;

public class InterpolateRoundTest
{
    // it("interpolateRound(a, b) interpolates between two numbers a and b, and then rounds")
    [Fact]
    public void InterpolateRoundABInterpolatesBetweenTwoNumbersAAndBAndThenRounds()
    {
        var i = D3.InterpolateRound(10, 42);
        Assert.Equal(10, i(0.0));
        Assert.Equal(13, i(0.1));
        Assert.Equal(16, i(0.2));
        Assert.Equal(20, i(0.3));
        Assert.Equal(23, i(0.4));
        Assert.Equal(26, i(0.5));
        Assert.Equal(29, i(0.6));
        Assert.Equal(32, i(0.7));
        Assert.Equal(36, i(0.8));
        Assert.Equal(39, i(0.9));
        Assert.Equal(42, i(1.0));
    }

    // it("interpolateRound(a, b) does not pre-round a and b")
    [Fact]
    public void InterpolateRoundABDoesNotPreRoundAAndB()
    {
        var i = D3.InterpolateRound(2.6, 3.6);
        Assert.Equal(3, i(0.6));
    }

    // it("interpolateRound(a, b) gives exact ends for t=0 and t=1")
    [Fact]
    public void InterpolateRoundABGivesExactEndsForT0AndT1()
    {
        double a = 2e+42, b = 335;
        Assert.Equal(b, D3.InterpolateRound(a, b)(1));
        Assert.Equal(a, D3.InterpolateRound(a, b)(0));
    }
}
