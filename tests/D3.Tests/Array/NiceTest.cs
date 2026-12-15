// Port of d3-array/test/nice-test.js
namespace D3Net.Tests;

public class NiceTest
{
    // it("nice(start, stop, count) returns [start, stop] if any argument is NaN")
    [Fact]
    public void NiceStartStopCountReturnsStartStopIfAnyArgumentIsNaN()
    {
        ArrayAssert.DeepStrictEqual(new double[] { double.NaN, 1 }, D3.Nice(double.NaN, 1, 1));
        ArrayAssert.DeepStrictEqual(new double[] { 0, double.NaN }, D3.Nice(0, double.NaN, 1));
        ArrayAssert.DeepStrictEqual(new double[] { 0, 1 }, D3.Nice(0, 1, double.NaN));
        ArrayAssert.DeepStrictEqual(new double[] { double.NaN, double.NaN }, D3.Nice(double.NaN, double.NaN, 1));
        ArrayAssert.DeepStrictEqual(new double[] { 0, double.NaN }, D3.Nice(0, double.NaN, double.NaN));
        ArrayAssert.DeepStrictEqual(new double[] { double.NaN, 1 }, D3.Nice(double.NaN, 1, double.NaN));
        ArrayAssert.DeepStrictEqual(new double[] { double.NaN, double.NaN }, D3.Nice(double.NaN, double.NaN, double.NaN));
    }

    // it("nice(start, stop, count) returns [start, stop] if start === stop")
    [Fact]
    public void NiceStartStopCountReturnsStartStopIfStartStop()
    {
        ArrayAssert.DeepStrictEqual(new double[] { 1, 1 }, D3.Nice(1, 1, -1));
        ArrayAssert.DeepStrictEqual(new double[] { 1, 1 }, D3.Nice(1, 1, 0));
        ArrayAssert.DeepStrictEqual(new double[] { 1, 1 }, D3.Nice(1, 1, double.NaN));
        ArrayAssert.DeepStrictEqual(new double[] { 1, 1 }, D3.Nice(1, 1, 1));
        ArrayAssert.DeepStrictEqual(new double[] { 1, 1 }, D3.Nice(1, 1, 10));
    }

    // it("nice(start, stop, count) returns [start, stop] if count is not positive")
    [Fact]
    public void NiceStartStopCountReturnsStartStopIfCountIsNotPositive()
    {
        ArrayAssert.DeepStrictEqual(new double[] { 0, 1 }, D3.Nice(0, 1, -1));
        ArrayAssert.DeepStrictEqual(new double[] { 0, 1 }, D3.Nice(0, 1, 0));
    }

    // it("nice(start, stop, count) returns [start, stop] if count is infinity")
    [Fact]
    public void NiceStartStopCountReturnsStartStopIfCountIsInfinity()
    {
        ArrayAssert.DeepStrictEqual(new double[] { 0, 1 }, D3.Nice(0, 1, double.PositiveInfinity));
    }

    // it("nice(start, stop, count) returns the expected values")
    [Fact]
    public void NiceStartStopCountReturnsTheExpectedValues()
    {
        ArrayAssert.DeepStrictEqual(new double[] { 0.132, 0.876 }, D3.Nice(0.132, 0.876, 1000));
        ArrayAssert.DeepStrictEqual(new double[] { 0.13, 0.88 }, D3.Nice(0.132, 0.876, 100));
        ArrayAssert.DeepStrictEqual(new double[] { 0.12, 0.88 }, D3.Nice(0.132, 0.876, 30));
        ArrayAssert.DeepStrictEqual(new double[] { 0.1, 0.9 }, D3.Nice(0.132, 0.876, 10));
        ArrayAssert.DeepStrictEqual(new double[] { 0.1, 0.9 }, D3.Nice(0.132, 0.876, 6));
        ArrayAssert.DeepStrictEqual(new double[] { 0, 1 }, D3.Nice(0.132, 0.876, 5));
        ArrayAssert.DeepStrictEqual(new double[] { 0, 1 }, D3.Nice(0.132, 0.876, 1));
        ArrayAssert.DeepStrictEqual(new double[] { 132, 876 }, D3.Nice(132, 876, 1000));
        ArrayAssert.DeepStrictEqual(new double[] { 130, 880 }, D3.Nice(132, 876, 100));
        ArrayAssert.DeepStrictEqual(new double[] { 120, 880 }, D3.Nice(132, 876, 30));
        ArrayAssert.DeepStrictEqual(new double[] { 100, 900 }, D3.Nice(132, 876, 10));
        ArrayAssert.DeepStrictEqual(new double[] { 100, 900 }, D3.Nice(132, 876, 6));
        ArrayAssert.DeepStrictEqual(new double[] { 0, 1000 }, D3.Nice(132, 876, 5));
        ArrayAssert.DeepStrictEqual(new double[] { 0, 1000 }, D3.Nice(132, 876, 1));
    }

    // it("nice(start, stop, count) handles small steps precisely")
    [Fact]
    public void NiceStartStopCountHandlesSmallStepsPrecisely()
    {
        ArrayAssert.DeepStrictEqual(new double[] { 0.92998, 1.07 }, D3.Nice(0.9299999999999999, 1.07, 5000));
        ArrayAssert.DeepStrictEqual(new double[] { -1.07, -0.92998 }, D3.Nice(-1.07, -0.9299999999999999, 5000));
        ArrayAssert.DeepStrictEqual(new double[] { 0.92998, 1.07 }, D3.Nice(0.929999999999999, 1.07, 5000));
        ArrayAssert.DeepStrictEqual(new double[] { -1.07, -0.92998 }, D3.Nice(-1.07, -0.929999999999999, 5000));
        ArrayAssert.DeepStrictEqual(new double[] { 0.92998, 1.07 }, D3.Nice(0.92999999999999, 1.07, 5000));
        ArrayAssert.DeepStrictEqual(new double[] { -1.07, -0.92998 }, D3.Nice(-1.07, -0.92999999999999, 5000));
        ArrayAssert.DeepStrictEqual(new double[] { 0.93, 1.07 }, D3.Nice(0.930000000000001, 1.07, 5000));
        ArrayAssert.DeepStrictEqual(new double[] { -1.07, -0.93 }, D3.Nice(-1.07, -0.930000000000001, 5000));
    }

    // it("nice(start, stop, count) handles large steps precisely")
    [Fact]
    public void NiceStartStopCountHandlesLargeStepsPrecisely()
    {
        ArrayAssert.DeepStrictEqual(new double[] { 0.92998e10, 1.07e10 }, D3.Nice(0.929999999999999e10, 1.07e10, 5000));
        ArrayAssert.DeepStrictEqual(new double[] { -1.07e10, -0.92998e10 }, D3.Nice(-1.07e10, -0.929999999999999e10, 5000));
    }
}
