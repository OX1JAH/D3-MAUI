// Port of d3-array/test/ticks-test.js
namespace D3Net.Tests;

public class TicksTest
{
    // it("ticks(start, stop, count) returns the empty array if any argument is NaN")
    [Fact]
    public void TicksStartStopCountReturnsTheEmptyArrayIfAnyArgumentIsNaN()
    {
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Ticks(double.NaN, 1, 1));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Ticks(0, double.NaN, 1));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Ticks(0, 1, double.NaN));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Ticks(double.NaN, double.NaN, 1));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Ticks(0, double.NaN, double.NaN));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Ticks(double.NaN, 1, double.NaN));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Ticks(double.NaN, double.NaN, double.NaN));
    }

    // it("ticks(start, stop, count) returns the empty array if start === stop and count is non-positive")
    [Fact]
    public void TicksStartStopCountReturnsTheEmptyArrayIfStartStopAndCountIsNonPositive()
    {
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Ticks(1, 1, -1));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Ticks(1, 1, 0));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Ticks(1, 1, double.NaN));
    }

    // it("ticks(start, stop, count) returns the empty array if start === stop and count is positive")
    [Fact]
    public void TicksStartStopCountReturnsTheEmptyArrayIfStartStopAndCountIsPositive()
    {
        ArrayAssert.DeepStrictEqual(new double[] { 1 }, D3.Ticks(1, 1, 1));
        ArrayAssert.DeepStrictEqual(new double[] { 1 }, D3.Ticks(1, 1, 10));
    }

    // it("ticks(start, stop, count) returns the empty array if count is not positive")
    [Fact]
    public void TicksStartStopCountReturnsTheEmptyArrayIfCountIsNotPositive()
    {
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Ticks(0, 1, 0));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Ticks(0, 1, -1));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Ticks(0, 1, double.NaN));
    }

    // it("ticks(start, stop, count) returns the empty array if count is infinity")
    [Fact]
    public void TicksStartStopCountReturnsTheEmptyArrayIfCountIsInfinity()
    {
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Ticks(0, 1, double.PositiveInfinity));
    }

    // it("ticks(start, stop, count) does not include negative zero")
    [Fact]
    public void TicksStartStopCountDoesNotIncludeNegativeZero()
    {
        ArrayAssert.StrictEqual(double.PositiveInfinity, 1 / D3.Ticks(-1, 0, 5).Last());
    }

    // it("ticks(start, stop, count) remains within the domain")
    [Fact]
    public void TicksStartStopCountRemainsWithinTheDomain()
    {
        ArrayAssert.DeepStrictEqual(new double[] { 0, 1, 2 }, D3.Ticks(0, 2.2, 3));
    }

    // it("ticks(start, stop, count) returns approximately count + 1 ticks when start < stop")
    [Fact]
    public void TicksStartStopCountReturnsApproximatelyCount1TicksWhenStartStop()
    {
        ArrayAssert.DeepStrictEqual(new double[] { 0.0, 0.1, 0.2, 0.3, 0.4, 0.5, 0.6, 0.7, 0.8, 0.9, 1.0 }, D3.Ticks(  0,  1, 10));
        ArrayAssert.DeepStrictEqual(new double[] { 0.0, 0.1, 0.2, 0.3, 0.4, 0.5, 0.6, 0.7, 0.8, 0.9, 1.0 }, D3.Ticks(  0,  1,  9));
        ArrayAssert.DeepStrictEqual(new double[] { 0.0, 0.1, 0.2, 0.3, 0.4, 0.5, 0.6, 0.7, 0.8, 0.9, 1.0 }, D3.Ticks(  0,  1,  8));
        ArrayAssert.DeepStrictEqual(new double[] { 0.0,      0.2,      0.4,      0.6,      0.8,      1.0 }, D3.Ticks(  0,  1,  7));
        ArrayAssert.DeepStrictEqual(new double[] { 0.0,      0.2,      0.4,      0.6,      0.8,      1.0 }, D3.Ticks(  0,  1,  6));
        ArrayAssert.DeepStrictEqual(new double[] { 0.0,      0.2,      0.4,      0.6,      0.8,      1.0 }, D3.Ticks(  0,  1,  5));
        ArrayAssert.DeepStrictEqual(new double[] { 0.0,      0.2,      0.4,      0.6,      0.8,      1.0 }, D3.Ticks(  0,  1,  4));
        ArrayAssert.DeepStrictEqual(new double[] { 0.0,                     0.5,                     1.0 }, D3.Ticks(  0,  1,  3));
        ArrayAssert.DeepStrictEqual(new double[] { 0.0,                     0.5,                     1.0 }, D3.Ticks(  0,  1,  2));
        ArrayAssert.DeepStrictEqual(new double[] { 0.0,                                              1.0 }, D3.Ticks(  0,  1,  1));
        ArrayAssert.DeepStrictEqual(new double[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }, D3.Ticks(  0, 10, 10));
        ArrayAssert.DeepStrictEqual(new double[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }, D3.Ticks(  0, 10,  9));
        ArrayAssert.DeepStrictEqual(new double[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }, D3.Ticks(  0, 10,  8));
        ArrayAssert.DeepStrictEqual(new double[] { 0,    2,    4,    6,    8,    10 }, D3.Ticks(  0, 10,  7));
        ArrayAssert.DeepStrictEqual(new double[] { 0,    2,    4,    6,    8,    10 }, D3.Ticks(  0, 10,  6));
        ArrayAssert.DeepStrictEqual(new double[] { 0,    2,    4,    6,    8,    10 }, D3.Ticks(  0, 10,  5));
        ArrayAssert.DeepStrictEqual(new double[] { 0,    2,    4,    6,    8,    10 }, D3.Ticks(  0, 10,  4));
        ArrayAssert.DeepStrictEqual(new double[] { 0,             5,             10 }, D3.Ticks(  0, 10,  3));
        ArrayAssert.DeepStrictEqual(new double[] { 0,             5,             10 }, D3.Ticks(  0, 10,  2));
        ArrayAssert.DeepStrictEqual(new double[] { 0,                            10 }, D3.Ticks(  0, 10,  1));
        ArrayAssert.DeepStrictEqual(new double[] { -10, -8, -6, -4, -2, 0, 2, 4, 6, 8, 10 }, D3.Ticks(-10, 10, 10));
        ArrayAssert.DeepStrictEqual(new double[] { -10, -8, -6, -4, -2, 0, 2, 4, 6, 8, 10 }, D3.Ticks(-10, 10,  9));
        ArrayAssert.DeepStrictEqual(new double[] { -10, -8, -6, -4, -2, 0, 2, 4, 6, 8, 10 }, D3.Ticks(-10, 10,  8));
        ArrayAssert.DeepStrictEqual(new double[] { -10, -8, -6, -4, -2, 0, 2, 4, 6, 8, 10 }, D3.Ticks(-10, 10,  7));
        ArrayAssert.DeepStrictEqual(new double[] { -10,       -5,       0,      5,     10 }, D3.Ticks(-10, 10,  6));
        ArrayAssert.DeepStrictEqual(new double[] { -10,       -5,       0,      5,     10 }, D3.Ticks(-10, 10,  5));
        ArrayAssert.DeepStrictEqual(new double[] { -10,       -5,       0,      5,     10 }, D3.Ticks(-10, 10,  4));
        ArrayAssert.DeepStrictEqual(new double[] { -10,       -5,       0,      5,     10 }, D3.Ticks(-10, 10,  3));
        ArrayAssert.DeepStrictEqual(new double[] { -10,                 0,             10 }, D3.Ticks(-10, 10,  2));
        ArrayAssert.DeepStrictEqual(new double[] { 0, }, D3.Ticks(-10, 10,  1));
    }

    // it("ticks(start, stop, count) returns the reverse of ticks(stop, start, count)")
    [Fact]
    public void TicksStartStopCountReturnsTheReverseOfTicksStopStartCount()
    {
        ArrayAssert.DeepStrictEqual(Enumerable.Reverse(D3.Ticks(  0,  1, 10)).ToArray(), D3.Ticks( 1,   0, 10));
        ArrayAssert.DeepStrictEqual(Enumerable.Reverse(D3.Ticks(  0,  1,  9)).ToArray(), D3.Ticks( 1,   0,  9));
        ArrayAssert.DeepStrictEqual(Enumerable.Reverse(D3.Ticks(  0,  1,  8)).ToArray(), D3.Ticks( 1,   0,  8));
        ArrayAssert.DeepStrictEqual(Enumerable.Reverse(D3.Ticks(  0,  1,  7)).ToArray(), D3.Ticks( 1,   0,  7));
        ArrayAssert.DeepStrictEqual(Enumerable.Reverse(D3.Ticks(  0,  1,  6)).ToArray(), D3.Ticks( 1,   0,  6));
        ArrayAssert.DeepStrictEqual(Enumerable.Reverse(D3.Ticks(  0,  1,  5)).ToArray(), D3.Ticks( 1,   0,  5));
        ArrayAssert.DeepStrictEqual(Enumerable.Reverse(D3.Ticks(  0,  1,  4)).ToArray(), D3.Ticks( 1,   0,  4));
        ArrayAssert.DeepStrictEqual(Enumerable.Reverse(D3.Ticks(  0,  1,  3)).ToArray(), D3.Ticks( 1,   0,  3));
        ArrayAssert.DeepStrictEqual(Enumerable.Reverse(D3.Ticks(  0,  1,  2)).ToArray(), D3.Ticks( 1,   0,  2));
        ArrayAssert.DeepStrictEqual(Enumerable.Reverse(D3.Ticks(  0,  1,  1)).ToArray(), D3.Ticks( 1,   0,  1));
        ArrayAssert.DeepStrictEqual(Enumerable.Reverse(D3.Ticks(  0, 10, 10)).ToArray(), D3.Ticks(10,   0, 10));
        ArrayAssert.DeepStrictEqual(Enumerable.Reverse(D3.Ticks(  0, 10,  9)).ToArray(), D3.Ticks(10,   0,  9));
        ArrayAssert.DeepStrictEqual(Enumerable.Reverse(D3.Ticks(  0, 10,  8)).ToArray(), D3.Ticks(10,   0,  8));
        ArrayAssert.DeepStrictEqual(Enumerable.Reverse(D3.Ticks(  0, 10,  7)).ToArray(), D3.Ticks(10,   0,  7));
        ArrayAssert.DeepStrictEqual(Enumerable.Reverse(D3.Ticks(  0, 10,  6)).ToArray(), D3.Ticks(10,   0,  6));
        ArrayAssert.DeepStrictEqual(Enumerable.Reverse(D3.Ticks(  0, 10,  5)).ToArray(), D3.Ticks(10,   0,  5));
        ArrayAssert.DeepStrictEqual(Enumerable.Reverse(D3.Ticks(  0, 10,  4)).ToArray(), D3.Ticks(10,   0,  4));
        ArrayAssert.DeepStrictEqual(Enumerable.Reverse(D3.Ticks(  0, 10,  3)).ToArray(), D3.Ticks(10,   0,  3));
        ArrayAssert.DeepStrictEqual(Enumerable.Reverse(D3.Ticks(  0, 10,  2)).ToArray(), D3.Ticks(10,   0,  2));
        ArrayAssert.DeepStrictEqual(Enumerable.Reverse(D3.Ticks(  0, 10,  1)).ToArray(), D3.Ticks(10,   0,  1));
        ArrayAssert.DeepStrictEqual(Enumerable.Reverse(D3.Ticks(-10, 10, 10)).ToArray(), D3.Ticks(10, -10, 10));
        ArrayAssert.DeepStrictEqual(Enumerable.Reverse(D3.Ticks(-10, 10,  9)).ToArray(), D3.Ticks(10, -10,  9));
        ArrayAssert.DeepStrictEqual(Enumerable.Reverse(D3.Ticks(-10, 10,  8)).ToArray(), D3.Ticks(10, -10,  8));
        ArrayAssert.DeepStrictEqual(Enumerable.Reverse(D3.Ticks(-10, 10,  7)).ToArray(), D3.Ticks(10, -10,  7));
        ArrayAssert.DeepStrictEqual(Enumerable.Reverse(D3.Ticks(-10, 10,  6)).ToArray(), D3.Ticks(10, -10,  6));
        ArrayAssert.DeepStrictEqual(Enumerable.Reverse(D3.Ticks(-10, 10,  5)).ToArray(), D3.Ticks(10, -10,  5));
        ArrayAssert.DeepStrictEqual(Enumerable.Reverse(D3.Ticks(-10, 10,  4)).ToArray(), D3.Ticks(10, -10,  4));
        ArrayAssert.DeepStrictEqual(Enumerable.Reverse(D3.Ticks(-10, 10,  3)).ToArray(), D3.Ticks(10, -10,  3));
        ArrayAssert.DeepStrictEqual(Enumerable.Reverse(D3.Ticks(-10, 10,  2)).ToArray(), D3.Ticks(10, -10,  2));
        ArrayAssert.DeepStrictEqual(Enumerable.Reverse(D3.Ticks(-10, 10,  1)).ToArray(), D3.Ticks(10, -10,  1));
    }

    // it("ticks(start, stop, count) handles precision problems")
    [Fact]
    public void TicksStartStopCountHandlesPrecisionProblems()
    {
        ArrayAssert.DeepStrictEqual(new double[] { 0.98, 1, 1.02, 1.04, 1.06, 1.08, 1.1, 1.12, 1.14 }, D3.Ticks(0.98, 1.14, 10));
    }

    // it("ticks(start, stop, count) tries to return at least one tick if count >= 0.5")
    [Fact]
    public void TicksStartStopCountTriesToReturnAtLeastOneTickIfCount05()
    {
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Ticks(1, 364, 0.1));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Ticks(1, 364, 0.499));
        ArrayAssert.DeepStrictEqual(new double[] { 200 }, D3.Ticks(1, 364, 0.5));
        ArrayAssert.DeepStrictEqual(new double[] { 200 }, D3.Ticks(1, 364, 1));
        ArrayAssert.DeepStrictEqual(new double[] { 200 }, D3.Ticks(1, 364, 1.5));
        ArrayAssert.DeepStrictEqual(new double[] { 200, 400 }, D3.Ticks(1, 499, 1));
        ArrayAssert.DeepStrictEqual(new double[] { 200 }, D3.Ticks(364, 1, 0.5));
        ArrayAssert.DeepStrictEqual(new double[] { 0.2 }, D3.Ticks(0.001, 0.364, 0.5));
        ArrayAssert.DeepStrictEqual(new double[] { 0.2 }, D3.Ticks(0.364, 0.001, 0.5));
        ArrayAssert.DeepStrictEqual(new double[] { -200 }, D3.Ticks(-1, -364, 0.5));
        ArrayAssert.DeepStrictEqual(new double[] { -200 }, D3.Ticks(-364, -1, 0.5));
        ArrayAssert.DeepStrictEqual(new double[] { -0.2 }, D3.Ticks(-0.001, -0.364, 0.5));
        ArrayAssert.DeepStrictEqual(new double[] { -0.2 }, D3.Ticks(-0.364, -0.001, 0.5));
    }
}
