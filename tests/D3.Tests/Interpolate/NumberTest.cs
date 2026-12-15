// Port of d3-interpolate/test/number-test.js
using static D3Net.Tests.InterpolateAsserts;

namespace D3Net.Tests;

public class InterpolateNumberTest
{
    // it("interpolateNumber(a, b) interpolates between two numbers a and b")
    [Fact]
    public void InterpolateNumberInterpolatesBetweenTwoNumbersAAndB()
    {
        var i = D3.InterpolateNumber(10, 42);
        AssertInDelta(i(0.0), 10.0);
        AssertInDelta(i(0.1), 13.2);
        AssertInDelta(i(0.2), 16.4);
        AssertInDelta(i(0.3), 19.6);
        AssertInDelta(i(0.4), 22.8);
        AssertInDelta(i(0.5), 26.0);
        AssertInDelta(i(0.6), 29.2);
        AssertInDelta(i(0.7), 32.4);
        AssertInDelta(i(0.8), 35.6);
        AssertInDelta(i(0.9), 38.8);
        AssertInDelta(i(1.0), 42.0);
    }

    // it("interpolateNumber(a, b) gives exact ends for t=0 and t=1")
    [Fact]
    public void InterpolateNumberGivesExactEndsForT0AndT1()
    {
        double a = 2e+42, b = 335;
        Assert.Equal(b, D3.InterpolateNumber(a, b)(1));
        Assert.Equal(a, D3.InterpolateNumber(a, b)(0));
    }
}
