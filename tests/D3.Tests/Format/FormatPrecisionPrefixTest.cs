// Port of d3-format/test/precisionPrefix-test.js
namespace D3Net.Tests;

public class FormatPrecisionPrefixTest
{
    // it("precisionPrefix(step, value) returns zero if step has the same units as value")
    [Fact]
    public void PrecisionPrefixStepValueReturnsZeroIfStepHasTheSameUnitsAsValue()
    {
        for (var i = -24; i <= 24; i += 3)
        {
            for (var j = i; j < i + 3; ++j)
            {
                Assert.Equal(0, D3.PrecisionPrefix(Js.ToNumber("1e" + i), Js.ToNumber("1e" + j)));
            }
        }
    }

    // it("precisionPrefix(step, value) returns greater than zero if fractional digits are needed")
    [Fact]
    public void PrecisionPrefixStepValueReturnsGreaterThanZeroIfFractionalDigitsAreNeeded()
    {
        for (var i = -24; i <= 24; i += 3)
        {
            for (var j = i - 4; j < i; ++j)
            {
                Assert.Equal(i - j, D3.PrecisionPrefix(Js.ToNumber("1e" + j), Js.ToNumber("1e" + i)));
            }
        }
    }

    // it("precisionPrefix(step, value) returns the expected precision when value is less than one yocto")
    [Fact]
    public void PrecisionPrefixStepValueReturnsTheExpectedPrecisionWhenValueIsLessThanOneYocto()
    {
        Assert.Equal(0, D3.PrecisionPrefix(1e-24, 1e-24)); // 1y
        Assert.Equal(1, D3.PrecisionPrefix(1e-25, 1e-25)); // 0.1y
        Assert.Equal(2, D3.PrecisionPrefix(1e-26, 1e-26)); // 0.01y
        Assert.Equal(3, D3.PrecisionPrefix(1e-27, 1e-27)); // 0.001y
        Assert.Equal(4, D3.PrecisionPrefix(1e-28, 1e-28)); // 0.0001y
    }

    // it("precisionPrefix(step, value) returns the expected precision when value is greater than than one yotta")
    [Fact]
    public void PrecisionPrefixStepValueReturnsTheExpectedPrecisionWhenValueIsGreaterThanThanOneYotta()
    {
        Assert.Equal(0, D3.PrecisionPrefix(1e24, 1e24)); // 1Y
        Assert.Equal(0, D3.PrecisionPrefix(1e24, 1e25)); // 10Y
        Assert.Equal(0, D3.PrecisionPrefix(1e24, 1e26)); // 100Y
        Assert.Equal(0, D3.PrecisionPrefix(1e24, 1e27)); // 1000Y
        Assert.Equal(1, D3.PrecisionPrefix(1e23, 1e27)); // 1000.0Y
    }

    // it("precisionPrefix(0, value) returns NaN")
    [Fact]
    public void PrecisionPrefix0ValueReturnsNaN()
    {
        Assert.True(double.IsNaN(D3.PrecisionPrefix(0, 1)));
    }

    // it("precisionPrefix(NaN, value) returns NaN")
    [Fact]
    public void PrecisionPrefixNaNValueReturnsNaN()
    {
        Assert.True(double.IsNaN(D3.PrecisionPrefix(double.NaN, 1)));
    }

    // it("precisionPrefix(Infinity, value) returns NaN")
    [Fact]
    public void PrecisionPrefixInfinityValueReturnsNaN()
    {
        Assert.True(double.IsNaN(D3.PrecisionPrefix(double.PositiveInfinity, 1)));
        Assert.True(double.IsNaN(D3.PrecisionPrefix(double.NegativeInfinity, 1)));
    }
}
