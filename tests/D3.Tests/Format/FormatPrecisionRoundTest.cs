// Port of d3-format/test/precisionRound-test.js
namespace D3Net.Tests;

public class FormatPrecisionRoundTest
{
    // it("precisionRound(step, max) returns the expected value")
    [Fact]
    public void PrecisionRoundStepMaxReturnsTheExpectedValue()
    {
        Assert.Equal(2, D3.PrecisionRound(0.1, 1.1)); // "1.0", "1.1"
        Assert.Equal(2, D3.PrecisionRound(0.01, 0.99)); // "0.98", "0.99"
        Assert.Equal(2, D3.PrecisionRound(0.01, 1.00)); // "0.99", "1.0"
        Assert.Equal(3, D3.PrecisionRound(0.01, 1.01)); // "1.00", "1.01"
    }

    // it("precisionRound(0, max) returns NaN")
    [Fact]
    public void PrecisionRound0MaxReturnsNaN()
    {
        Assert.True(double.IsNaN(D3.PrecisionRound(0, 1)));
    }

    // it("precisionRound(NaN, max) returns NaN")
    [Fact]
    public void PrecisionRoundNaNMaxReturnsNaN()
    {
        Assert.True(double.IsNaN(D3.PrecisionRound(double.NaN, 1)));
    }

    // it("precisionRound(Infinity, max) returns NaN")
    [Fact]
    public void PrecisionRoundInfinityMaxReturnsNaN()
    {
        Assert.True(double.IsNaN(D3.PrecisionRound(double.PositiveInfinity, 1)));
        Assert.True(double.IsNaN(D3.PrecisionRound(double.NegativeInfinity, 1)));
    }
}
