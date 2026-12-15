// Port of d3-array/test/tickStep-test.js
namespace D3Net.Tests;

public class TickStepTest
{
    // it("tickStep(start, stop, count) returns NaN if any argument is NaN")
    [Fact]
    public void TickStepStartStopCountReturnsNaNIfAnyArgumentIsNaN()
    {
        Assert.True(double.IsNaN(D3.TickStep(double.NaN, 1, 1)));
        Assert.True(double.IsNaN(D3.TickStep(0, double.NaN, 1)));
        Assert.True(double.IsNaN(D3.TickStep(0, 1, double.NaN)));
        Assert.True(double.IsNaN(D3.TickStep(double.NaN, double.NaN, 1)));
        Assert.True(double.IsNaN(D3.TickStep(0, double.NaN, double.NaN)));
        Assert.True(double.IsNaN(D3.TickStep(double.NaN, 1, double.NaN)));
        Assert.True(double.IsNaN(D3.TickStep(double.NaN, double.NaN, double.NaN)));
    }

    // it("tickStep(start, stop, count) returns NaN or 0 if start === stop")
    [Fact]
    public void TickStepStartStopCountReturnsNaNOr0IfStartStop()
    {
        Assert.True(double.IsNaN(D3.TickStep(1, 1, -1)));
        Assert.True(double.IsNaN(D3.TickStep(1, 1, 0)));
        Assert.True(double.IsNaN(D3.TickStep(1, 1, double.NaN)));
        ArrayAssert.StrictEqual(0, D3.TickStep(1, 1, 1));
        ArrayAssert.StrictEqual(0, D3.TickStep(1, 1, 10));
    }

    // it("tickStep(start, stop, count) returns 0 or Infinity if count is not positive")
    [Fact]
    public void TickStepStartStopCountReturns0OrInfinityIfCountIsNotPositive()
    {
        ArrayAssert.StrictEqual(double.PositiveInfinity, D3.TickStep(0, 1, -1));
        ArrayAssert.StrictEqual(double.PositiveInfinity, D3.TickStep(0, 1, 0));
    }

    // it("tickStep(start, stop, count) returns 0 if count is infinity")
    [Fact]
    public void TickStepStartStopCountReturns0IfCountIsInfinity()
    {
        ArrayAssert.StrictEqual(0, D3.TickStep(0, 1, double.PositiveInfinity));
    }

    // it("tickStep(start, stop, count) returns approximately count + 1 tickStep when start < stop")
    [Fact]
    public void TickStepStartStopCountReturnsApproximatelyCount1TickStepWhenStartStop()
    {
        ArrayAssert.StrictEqual(0.1, D3.TickStep(  0,  1, 10));
        ArrayAssert.StrictEqual(0.1, D3.TickStep(  0,  1,  9));
        ArrayAssert.StrictEqual(0.1, D3.TickStep(  0,  1,  8));
        ArrayAssert.StrictEqual(0.2, D3.TickStep(  0,  1,  7));
        ArrayAssert.StrictEqual(0.2, D3.TickStep(  0,  1,  6));
        ArrayAssert.StrictEqual(0.2, D3.TickStep(  0,  1,  5));
        ArrayAssert.StrictEqual(0.2, D3.TickStep(  0,  1,  4));
        ArrayAssert.StrictEqual(0.5, D3.TickStep(  0,  1,  3));
        ArrayAssert.StrictEqual(0.5, D3.TickStep(  0,  1,  2));
        ArrayAssert.StrictEqual(1.0, D3.TickStep(  0,  1,  1));
        ArrayAssert.StrictEqual(1, D3.TickStep(  0, 10, 10));
        ArrayAssert.StrictEqual(1, D3.TickStep(  0, 10,  9));
        ArrayAssert.StrictEqual(1, D3.TickStep(  0, 10,  8));
        ArrayAssert.StrictEqual(2, D3.TickStep(  0, 10,  7));
        ArrayAssert.StrictEqual(2, D3.TickStep(  0, 10,  6));
        ArrayAssert.StrictEqual(2, D3.TickStep(  0, 10,  5));
        ArrayAssert.StrictEqual(2, D3.TickStep(  0, 10,  4));
        ArrayAssert.StrictEqual(5, D3.TickStep(  0, 10,  3));
        ArrayAssert.StrictEqual(5, D3.TickStep(  0, 10,  2));
        ArrayAssert.StrictEqual(10, D3.TickStep(  0, 10,  1));
        ArrayAssert.StrictEqual(2, D3.TickStep(-10, 10, 10));
        ArrayAssert.StrictEqual(2, D3.TickStep(-10, 10,  9));
        ArrayAssert.StrictEqual(2, D3.TickStep(-10, 10,  8));
        ArrayAssert.StrictEqual(2, D3.TickStep(-10, 10,  7));
        ArrayAssert.StrictEqual(5, D3.TickStep(-10, 10,  6));
        ArrayAssert.StrictEqual(5, D3.TickStep(-10, 10,  5));
        ArrayAssert.StrictEqual(5, D3.TickStep(-10, 10,  4));
        ArrayAssert.StrictEqual(5, D3.TickStep(-10, 10,  3));
        ArrayAssert.StrictEqual(10, D3.TickStep(-10, 10,  2));
        ArrayAssert.StrictEqual(20, D3.TickStep(-10, 10,  1));
    }

    // it("tickStep(start, stop, count) returns -tickStep(stop, start, count)")
    [Fact]
    public void TickStepStartStopCountReturnsTickStepStopStartCount()
    {
        ArrayAssert.StrictEqual(-D3.TickStep( 1,   0, 10), D3.TickStep(  0,  1, 10));
        ArrayAssert.StrictEqual(-D3.TickStep( 1,   0,  9), D3.TickStep(  0,  1,  9));
        ArrayAssert.StrictEqual(-D3.TickStep( 1,   0,  8), D3.TickStep(  0,  1,  8));
        ArrayAssert.StrictEqual(-D3.TickStep( 1,   0,  7), D3.TickStep(  0,  1,  7));
        ArrayAssert.StrictEqual(-D3.TickStep( 1,   0,  6), D3.TickStep(  0,  1,  6));
        ArrayAssert.StrictEqual(-D3.TickStep( 1,   0,  5), D3.TickStep(  0,  1,  5));
        ArrayAssert.StrictEqual(-D3.TickStep( 1,   0,  4), D3.TickStep(  0,  1,  4));
        ArrayAssert.StrictEqual(-D3.TickStep( 1,   0,  3), D3.TickStep(  0,  1,  3));
        ArrayAssert.StrictEqual(-D3.TickStep( 1,   0,  2), D3.TickStep(  0,  1,  2));
        ArrayAssert.StrictEqual(-D3.TickStep( 1,   0,  1), D3.TickStep(  0,  1,  1));
        ArrayAssert.StrictEqual(-D3.TickStep(10,   0, 10), D3.TickStep(  0, 10, 10));
        ArrayAssert.StrictEqual(-D3.TickStep(10,   0,  9), D3.TickStep(  0, 10,  9));
        ArrayAssert.StrictEqual(-D3.TickStep(10,   0,  8), D3.TickStep(  0, 10,  8));
        ArrayAssert.StrictEqual(-D3.TickStep(10,   0,  7), D3.TickStep(  0, 10,  7));
        ArrayAssert.StrictEqual(-D3.TickStep(10,   0,  6), D3.TickStep(  0, 10,  6));
        ArrayAssert.StrictEqual(-D3.TickStep(10,   0,  5), D3.TickStep(  0, 10,  5));
        ArrayAssert.StrictEqual(-D3.TickStep(10,   0,  4), D3.TickStep(  0, 10,  4));
        ArrayAssert.StrictEqual(-D3.TickStep(10,   0,  3), D3.TickStep(  0, 10,  3));
        ArrayAssert.StrictEqual(-D3.TickStep(10,   0,  2), D3.TickStep(  0, 10,  2));
        ArrayAssert.StrictEqual(-D3.TickStep(10,   0,  1), D3.TickStep(  0, 10,  1));
        ArrayAssert.StrictEqual(-D3.TickStep(10, -10, 10), D3.TickStep(-10, 10, 10));
        ArrayAssert.StrictEqual(-D3.TickStep(10, -10,  9), D3.TickStep(-10, 10,  9));
        ArrayAssert.StrictEqual(-D3.TickStep(10, -10,  8), D3.TickStep(-10, 10,  8));
        ArrayAssert.StrictEqual(-D3.TickStep(10, -10,  7), D3.TickStep(-10, 10,  7));
        ArrayAssert.StrictEqual(-D3.TickStep(10, -10,  6), D3.TickStep(-10, 10,  6));
        ArrayAssert.StrictEqual(-D3.TickStep(10, -10,  5), D3.TickStep(-10, 10,  5));
        ArrayAssert.StrictEqual(-D3.TickStep(10, -10,  4), D3.TickStep(-10, 10,  4));
        ArrayAssert.StrictEqual(-D3.TickStep(10, -10,  3), D3.TickStep(-10, 10,  3));
        ArrayAssert.StrictEqual(-D3.TickStep(10, -10,  2), D3.TickStep(-10, 10,  2));
        ArrayAssert.StrictEqual(-D3.TickStep(10, -10,  1), D3.TickStep(-10, 10,  1));
    }
}
