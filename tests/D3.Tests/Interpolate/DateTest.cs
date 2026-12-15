// Port of d3-interpolate/test/date-test.js
namespace D3Net.Tests;

public class InterpolateDateTest
{
    // it("interpolateDate(a, b) interpolates between two dates a and b")
    [Fact]
    public void InterpolateDateInterpolatesBetweenTwoDatesAAndB()
    {
        var i = D3.InterpolateDate(new JsDate(2000, 0, 1), new JsDate(2000, 0, 2));
        Assert.IsType<JsDate>(i(0.0));
        Assert.IsType<JsDate>(i(0.5));
        Assert.IsType<JsDate>(i(1.0));
        Assert.Equal(+new JsDate(2000, 0, 1, 4, 48), +i(0.2));
        Assert.Equal(+new JsDate(2000, 0, 1, 9, 36), +i(0.4));
    }

    // it("interpolateDate(a, b) reuses the output datea")
    [Fact]
    public void InterpolateDateReusesTheOutputDatea()
    {
        var i = D3.InterpolateDate(new JsDate(2000, 0, 1), new JsDate(2000, 0, 2));
        Assert.Same(i(0.2), i(0.4));
    }

    // it("interpolateDate(a, b) gives exact ends for t=0 and t=1")
    [Fact]
    public void InterpolateDateGivesExactEndsForT0AndT1()
    {
        JsDate a = new(1e8 * 24 * 60 * 60 * 1000), b = new(-1e8 * 24 * 60 * 60 * 1000 + 1);
        Assert.Equal(+b, +D3.InterpolateDate(a, b)(1));
        Assert.Equal(+a, +D3.InterpolateDate(a, b)(0));
    }
}
