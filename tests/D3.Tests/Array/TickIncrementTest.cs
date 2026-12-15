// Port of d3-array/test/tickIncrement-test.js
namespace D3Net.Tests;

public class TickIncrementTest
{
    // it("tickIncrement(start, stop, count) returns NaN if any argument is NaN")
    [Fact]
    public void TickIncrementStartStopCountReturnsNaNIfAnyArgumentIsNaN()
    {
        Assert.True(double.IsNaN(D3.TickIncrement(double.NaN, 1, 1)));
        Assert.True(double.IsNaN(D3.TickIncrement(0, double.NaN, 1)));
        Assert.True(double.IsNaN(D3.TickIncrement(0, 1, double.NaN)));
        Assert.True(double.IsNaN(D3.TickIncrement(double.NaN, double.NaN, 1)));
        Assert.True(double.IsNaN(D3.TickIncrement(0, double.NaN, double.NaN)));
        Assert.True(double.IsNaN(D3.TickIncrement(double.NaN, 1, double.NaN)));
        Assert.True(double.IsNaN(D3.TickIncrement(double.NaN, double.NaN, double.NaN)));
    }

    // it("tickIncrement(start, stop, count) returns NaN or -Infinity if start === stop")
    [Fact]
    public void TickIncrementStartStopCountReturnsNaNOrInfinityIfStartStop()
    {
        Assert.True(double.IsNaN(D3.TickIncrement(1, 1, -1)));
        Assert.True(double.IsNaN(D3.TickIncrement(1, 1, 0)));
        Assert.True(double.IsNaN(D3.TickIncrement(1, 1, double.NaN)));
        ArrayAssert.StrictEqual(double.NegativeInfinity, D3.TickIncrement(1, 1, 1));
        ArrayAssert.StrictEqual(double.NegativeInfinity, D3.TickIncrement(1, 1, 10));
    }

    // it("tickIncrement(start, stop, count) returns 0 or Infinity if count is not positive")
    [Fact]
    public void TickIncrementStartStopCountReturns0OrInfinityIfCountIsNotPositive()
    {
        ArrayAssert.StrictEqual(double.PositiveInfinity, D3.TickIncrement(0, 1, -1));
        ArrayAssert.StrictEqual(double.PositiveInfinity, D3.TickIncrement(0, 1, 0));
    }

    // it("tickIncrement(start, stop, count) returns -Infinity if count is infinity")
    [Fact]
    public void TickIncrementStartStopCountReturnsInfinityIfCountIsInfinity()
    {
        ArrayAssert.StrictEqual(double.NegativeInfinity, D3.TickIncrement(0, 1, double.PositiveInfinity));
    }

    // it("tickIncrement(start, stop, count) returns approximately count + 1 tickIncrement when start < stop")
    [Fact]
    public void TickIncrementStartStopCountReturnsApproximatelyCount1TickIncrementWhenStartStop()
    {
        ArrayAssert.StrictEqual(-10, D3.TickIncrement(  0,  1, 10));
        ArrayAssert.StrictEqual(-10, D3.TickIncrement(  0,  1,  9));
        ArrayAssert.StrictEqual(-10, D3.TickIncrement(  0,  1,  8));
        ArrayAssert.StrictEqual(-5, D3.TickIncrement(  0,  1,  7));
        ArrayAssert.StrictEqual(-5, D3.TickIncrement(  0,  1,  6));
        ArrayAssert.StrictEqual(-5, D3.TickIncrement(  0,  1,  5));
        ArrayAssert.StrictEqual(-5, D3.TickIncrement(  0,  1,  4));
        ArrayAssert.StrictEqual(-2, D3.TickIncrement(  0,  1,  3));
        ArrayAssert.StrictEqual(-2, D3.TickIncrement(  0,  1,  2));
        ArrayAssert.StrictEqual(1, D3.TickIncrement(  0,  1,  1));
        ArrayAssert.StrictEqual(1, D3.TickIncrement(  0, 10, 10));
        ArrayAssert.StrictEqual(1, D3.TickIncrement(  0, 10,  9));
        ArrayAssert.StrictEqual(1, D3.TickIncrement(  0, 10,  8));
        ArrayAssert.StrictEqual(2, D3.TickIncrement(  0, 10,  7));
        ArrayAssert.StrictEqual(2, D3.TickIncrement(  0, 10,  6));
        ArrayAssert.StrictEqual(2, D3.TickIncrement(  0, 10,  5));
        ArrayAssert.StrictEqual(2, D3.TickIncrement(  0, 10,  4));
        ArrayAssert.StrictEqual(5, D3.TickIncrement(  0, 10,  3));
        ArrayAssert.StrictEqual(5, D3.TickIncrement(  0, 10,  2));
        ArrayAssert.StrictEqual(10, D3.TickIncrement(  0, 10,  1));
        ArrayAssert.StrictEqual(2, D3.TickIncrement(-10, 10, 10));
        ArrayAssert.StrictEqual(2, D3.TickIncrement(-10, 10,  9));
        ArrayAssert.StrictEqual(2, D3.TickIncrement(-10, 10,  8));
        ArrayAssert.StrictEqual(2, D3.TickIncrement(-10, 10,  7));
        ArrayAssert.StrictEqual(5, D3.TickIncrement(-10, 10,  6));
        ArrayAssert.StrictEqual(5, D3.TickIncrement(-10, 10,  5));
        ArrayAssert.StrictEqual(5, D3.TickIncrement(-10, 10,  4));
        ArrayAssert.StrictEqual(5, D3.TickIncrement(-10, 10,  3));
        ArrayAssert.StrictEqual(10, D3.TickIncrement(-10, 10,  2));
        ArrayAssert.StrictEqual(20, D3.TickIncrement(-10, 10,  1));
    }
}
