// Port of d3-format/test/precisionFixed-test.js
namespace D3Net.Tests;

public class FormatPrecisionFixedTest
{
    // it("precisionFixed(number) returns the expected value")
    [Fact]
    public void PrecisionFixedNumberReturnsTheExpectedValue()
    {
        Assert.Equal(0, D3.PrecisionFixed(8.9));
        Assert.Equal(0, D3.PrecisionFixed(1.1));
        Assert.Equal(1, D3.PrecisionFixed(0.89));
        Assert.Equal(1, D3.PrecisionFixed(0.11));
        Assert.Equal(2, D3.PrecisionFixed(0.089));
        Assert.Equal(2, D3.PrecisionFixed(0.011));
    }

    // it("precisionFixed(0) returns NaN")
    [Fact]
    public void PrecisionFixed0ReturnsNaN()
    {
        Assert.True(double.IsNaN(D3.PrecisionFixed(0)));
    }

    // it("precisionFixed(NaN) returns NaN")
    [Fact]
    public void PrecisionFixedNaNReturnsNaN()
    {
        Assert.True(double.IsNaN(D3.PrecisionFixed(double.NaN)));
    }

    // it("precisionFixed(Infinity) returns NaN")
    [Fact]
    public void PrecisionFixedInfinityReturnsNaN()
    {
        Assert.True(double.IsNaN(D3.PrecisionFixed(double.PositiveInfinity)));
        Assert.True(double.IsNaN(D3.PrecisionFixed(double.NegativeInfinity)));
    }
}
