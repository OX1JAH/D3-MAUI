// Port of d3-array/test/range-test.js
namespace D3Net.Tests;

public class RangeTest
{
    // it("range(stop) returns [0, 1, 2, … stop - 1]")
    [Fact]
    public void RangeStopReturns012Stop1()
    {
        ArrayAssert.DeepStrictEqual(new double[] { 0, 1, 2, 3, 4 }, D3.Range(5));
        ArrayAssert.DeepStrictEqual(new double[] { 0, 1, 2 }, D3.Range(2.01));
        ArrayAssert.DeepStrictEqual(new double[] { 0 }, D3.Range(1));
        ArrayAssert.DeepStrictEqual(new double[] { 0 }, D3.Range(.5));
    }

    // it("range(stop) returns an empty array if stop <= 0")
    [Fact]
    public void RangeStopReturnsAnEmptyArrayIfStop0()
    {
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(0));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(-0.5));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(-1));
    }

    // it("range(stop) returns an empty array if stop is NaN")
    [Fact]
    public void RangeStopReturnsAnEmptyArrayIfStopIsNaN()
    {
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(double.NaN));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(double.NaN)); // range() → stop is undefined (NaN)
    }

    // it("range(start, stop) returns [start, start + 1, … stop - 1]")
    [Fact]
    public void RangeStartStopReturnsStartStart1Stop1()
    {
        ArrayAssert.DeepStrictEqual(new double[] { 0, 1, 2, 3, 4 }, D3.Range(0, 5));
        ArrayAssert.DeepStrictEqual(new double[] { 2, 3, 4 }, D3.Range(2, 5));
        ArrayAssert.DeepStrictEqual(new double[] { 2.5, 3.5, 4.5 }, D3.Range(2.5, 5));
        ArrayAssert.DeepStrictEqual(new double[] { -1, 0, 1, 2 }, D3.Range(-1, 3));
    }

    // it("range(start, stop) returns an empty array if start or stop is NaN")
    [Fact]
    public void RangeStartStopReturnsAnEmptyArrayIfStartOrStopIsNaN()
    {
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(0, double.NaN));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(1, double.NaN));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(-1, double.NaN));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(0, double.NaN));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(1, double.NaN));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(-1, double.NaN));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(double.NaN, 0));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(double.NaN, 1));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(double.NaN, -1));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(double.NaN, 0));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(double.NaN, 1));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(double.NaN, -1));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(double.NaN, double.NaN));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(double.NaN, double.NaN));
    }

    // it("range(start, stop) returns an empty array if start >= stop")
    [Fact]
    public void RangeStartStopReturnsAnEmptyArrayIfStartStop()
    {
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(0, 0));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(5, 5));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(6, 5));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(10, 10));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(20, 10));
    }

    // it("range(start, stop, step) returns [start, start + step, start + 2 * step, … stop - step]")
    [Fact]
    public void RangeStartStopStepReturnsStartStartStepStart2StepStopStep()
    {
        ArrayAssert.DeepStrictEqual(new double[] { 0, 1, 2, 3, 4 }, D3.Range(0, 5, 1));
        ArrayAssert.DeepStrictEqual(new double[] { 0, 2, 4 }, D3.Range(0, 5, 2));
        ArrayAssert.DeepStrictEqual(new double[] { 2, 4 }, D3.Range(2, 5, 2));
        ArrayAssert.DeepStrictEqual(new double[] { -1, 1 }, D3.Range(-1, 3, 2));
    }

    // it("range(start, stop, step) allows a negative step")
    [Fact]
    public void RangeStartStopStepAllowsANegativeStep()
    {
        ArrayAssert.DeepStrictEqual(new double[] { 5, 4, 3, 2, 1 }, D3.Range(5, 0, -1));
        ArrayAssert.DeepStrictEqual(new double[] { 5, 3, 1 }, D3.Range(5, 0, -2));
        ArrayAssert.DeepStrictEqual(new double[] { 5, 3 }, D3.Range(5, 2, -2));
        ArrayAssert.DeepStrictEqual(new double[] { 3, 1 }, D3.Range(3, -1, -2));
    }

    // it("range(start, stop, step) returns an empty array if start >= stop and step > 0")
    [Fact]
    public void RangeStartStopStepReturnsAnEmptyArrayIfStartGeStopAndStepGt0()
    {
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(5, 5, 2));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(6, 5, 2));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(10, 10, 1));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(10, 10, 0.5));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(0, 0, 1));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(0, 0, 0.5));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(20, 10, 2));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(20, 10, 1));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(20, 10, 0.5));
    }

    // it("range(start, stop, step) returns an empty array if start >= stop and step < 0")
    [Fact]
    public void RangeStartStopStepReturnsAnEmptyArrayIfStartGeStopAndStepLt0()
    {
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(5, 5, -2));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(5, 6, -2));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(10, 10, -1));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(10, 10, -0.5));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(0, 0, -1));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(0, 0, -0.5));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(10, 20, -2));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(10, 20, -1));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(10, 20, -0.5));
    }

    // it("range(start, stop, step) returns an empty array if start, stop or step is NaN")
    [Fact]
    public void RangeStartStopStepReturnsAnEmptyArrayIfStartStopOrStepIsNaN()
    {
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(double.NaN, 3, 2));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(3, double.NaN, 2));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(0, 5, double.NaN));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(double.NaN, double.NaN, double.NaN));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(double.NaN, double.NaN, double.NaN));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(double.NaN, double.NaN, double.NaN));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(0, 10, double.NaN));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(10, 0, double.NaN));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(0, 10, double.NaN));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(10, 0, double.NaN));
    }

    // it("range(start, stop, step) returns an empty array if step is zero")
    [Fact]
    public void RangeStartStopStepReturnsAnEmptyArrayIfStepIsZero()
    {
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Range(0, 5, 0));
    }

    // it("range(start, stop, step) returns exactly [start + step * i, …] for fractional steps")
    [Fact]
    public void RangeStartStopStepReturnsExactlyStartStepIForFractionalSteps()
    {
        ArrayAssert.DeepStrictEqual(new double[] { 0 + 0.1 * 0, 0 + 0.1 * 1, 0 + 0.1 * 2, 0 + 0.1 * 3, 0 + 0.1 * 4 }, D3.Range(0, 0.5, 0.1));
        ArrayAssert.DeepStrictEqual(new double[] { 0.5 - 0.1 * 0, 0.5 - 0.1 * 1, 0.5 - 0.1 * 2, 0.5 - 0.1 * 3, 0.5 - 0.1 * 4 }, D3.Range(0.5, 0, -0.1));
        ArrayAssert.DeepStrictEqual(new double[] { -2 + 0.1 * 0, -2 + 0.1 * 1, -2 + 0.1 * 2, -2 + 0.1 * 3, -2 + 0.1 * 4, -2 + 0.1 * 5, -2 + 0.1 * 6, -2 + 0.1 * 7 }, D3.Range(-2, -1.2, 0.1));
        ArrayAssert.DeepStrictEqual(new double[] { -1.2 - 0.1 * 0, -1.2 - 0.1 * 1, -1.2 - 0.1 * 2, -1.2 - 0.1 * 3, -1.2 - 0.1 * 4, -1.2 - 0.1 * 5, -1.2 - 0.1 * 6, -1.2 - 0.1 * 7 }, D3.Range(-1.2, -2, -0.1));
    }

    // it("range(start, stop, step) returns exactly [start + step * i, …] for very small fractional steps")
    [Fact]
    public void RangeStartStopStepReturnsExactlyStartStepIForVerySmallFractionalSteps()
    {
        ArrayAssert.DeepStrictEqual(new double[] { 2.1e-31 + 1.1e-31 * 0, 2.1e-31 + 1.1e-31 * 1, 2.1e-31 + 1.1e-31 * 2 }, D3.Range(2.1e-31, 5e-31, 1.1e-31));
        ArrayAssert.DeepStrictEqual(new double[] { 5e-31 - 1.1e-31 * 0, 5e-31 - 1.1e-31 * 1, 5e-31 - 1.1e-31 * 2 }, D3.Range(5e-31, 2.1e-31, -1.1e-31));
    }

    // it("range(start, stop, step) returns exactly [start + step * i, …] for very large fractional steps")
    [Fact]
    public void RangeStartStopStepReturnsExactlyStartStepIForVeryLargeFractionalSteps()
    {
        ArrayAssert.DeepStrictEqual(new double[] { 1e300 + 0.3e300 * 0, 1e300 + 0.3e300 * 1, 1e300 + 0.3e300 * 2, 1e300 + 0.3e300 * 3 }, D3.Range(1e300, 2e300, 0.3e300));
        ArrayAssert.DeepStrictEqual(new double[] { 2e300 - 0.3e300 * 0, 2e300 - 0.3e300 * 1, 2e300 - 0.3e300 * 2, 2e300 - 0.3e300 * 3 }, D3.Range(2e300, 1e300, -0.3e300));
    }
}
