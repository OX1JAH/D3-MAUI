// Port of d3-array/test/deviation-test.js
namespace D3Net.Tests;

public class DeviationTest
{
    private sealed record Box(object? Value);

    private static Box[] Boxes(params object?[] values) => values.Select(v => new Box(v)).ToArray();

    private static object? Unbox(Box box) => box.Value;

    // it("deviation(array) returns the standard deviation of the specified numbers")
    [Fact]
    public void DeviationArrayReturnsTheStandardDeviationOfTheSpecifiedNumbers()
    {
        ArrayAssert.StrictEqual(0, D3.Deviation(new double[] { 1, 1, 1, 1, 1 }));
        ArrayAssert.StrictEqual(Math.Sqrt(2.5), D3.Deviation(new double[] { 5, 1, 2, 3, 4 }));
        ArrayAssert.StrictEqual(Math.Sqrt(144.5), D3.Deviation(new double[] { 20, 3 }));
        ArrayAssert.StrictEqual(Math.Sqrt(144.5), D3.Deviation(new double[] { 3, 20 }));
    }

    // it("deviation(array) ignores null, undefined and NaN")
    [Fact]
    public void DeviationArrayIgnoresNullUndefinedAndNaN()
    {
        ArrayAssert.StrictEqual(Math.Sqrt(2.5), D3.Deviation(new double[] { double.NaN, 1, 2, 3, 4, 5 }));
        ArrayAssert.StrictEqual(Math.Sqrt(2.5), D3.Deviation(new double[] { 1, 2, 3, 4, 5, double.NaN }));
        ArrayAssert.StrictEqual(Math.Sqrt(13), D3.Deviation(new double?[] { 10, null, 3, null, 5, double.NaN }));
    }

    // it("deviation(array) can handle large numbers without overflowing")
    [Fact]
    public void DeviationArrayCanHandleLargeNumbersWithoutOverflowing()
    {
        ArrayAssert.StrictEqual(0, D3.Deviation(new[] { double.MaxValue, double.MaxValue }));
        ArrayAssert.StrictEqual(0, D3.Deviation(new[] { -double.MaxValue, -double.MaxValue }));
    }

    // it("deviation(array) returns undefined if the array has fewer than two numbers")
    [Fact]
    public void DeviationArrayReturnsUndefinedIfTheArrayHasFewerThanTwoNumbers()
    {
        ArrayAssert.StrictEqual(null, D3.Deviation(new double[] { 1 }));
        ArrayAssert.StrictEqual(null, D3.Deviation(System.Array.Empty<double>()));
        ArrayAssert.StrictEqual(null, D3.Deviation(new double?[] { null }));
        ArrayAssert.StrictEqual(null, D3.Deviation(new object?[] { null })); // [undefined]
        ArrayAssert.StrictEqual(null, D3.Deviation(new[] { double.NaN }));
        ArrayAssert.StrictEqual(null, D3.Deviation(new[] { double.NaN, double.NaN }));
    }

    // it("deviation(array, f) returns the deviation of the specified numbers")
    [Fact]
    public void DeviationArrayFReturnsTheDeviationOfTheSpecifiedNumbers()
    {
        ArrayAssert.StrictEqual(Math.Sqrt(2.5), D3.Deviation(Boxes(5.0, 1.0, 2.0, 3.0, 4.0), Unbox));
        ArrayAssert.StrictEqual(Math.Sqrt(144.5), D3.Deviation(Boxes(20.0, 3.0), Unbox));
        ArrayAssert.StrictEqual(Math.Sqrt(144.5), D3.Deviation(Boxes(3.0, 20.0), Unbox));
    }

    // it("deviation(array, f) ignores null, undefined and NaN")
    [Fact]
    public void DeviationArrayFIgnoresNullUndefinedAndNaN()
    {
        ArrayAssert.StrictEqual(Math.Sqrt(2.5), D3.Deviation(Boxes(double.NaN, 1.0, 2.0, 3.0, 4.0, 5.0), Unbox));
        ArrayAssert.StrictEqual(Math.Sqrt(2.5), D3.Deviation(Boxes(1.0, 2.0, 3.0, 4.0, 5.0, double.NaN), Unbox));
        ArrayAssert.StrictEqual(Math.Sqrt(13), D3.Deviation(Boxes(10.0, null, 3.0, null, 5.0, double.NaN), Unbox));
    }

    // it("deviation(array, f) can handle large numbers without overflowing")
    [Fact]
    public void DeviationArrayFCanHandleLargeNumbersWithoutOverflowing()
    {
        ArrayAssert.StrictEqual(0, D3.Deviation(Boxes(double.MaxValue, double.MaxValue), Unbox));
        ArrayAssert.StrictEqual(0, D3.Deviation(Boxes(-double.MaxValue, -double.MaxValue), Unbox));
    }

    // it("deviation(array, f) returns undefined if the array has fewer than two numbers")
    [Fact]
    public void DeviationArrayFReturnsUndefinedIfTheArrayHasFewerThanTwoNumbers()
    {
        ArrayAssert.StrictEqual(null, D3.Deviation(Boxes(1.0), Unbox));
        ArrayAssert.StrictEqual(null, D3.Deviation(Boxes(), Unbox));
        ArrayAssert.StrictEqual(null, D3.Deviation(Boxes((object?)null), Unbox));
        ArrayAssert.StrictEqual(null, D3.Deviation(Boxes((object?)null), Unbox)); // [undefined]
        ArrayAssert.StrictEqual(null, D3.Deviation(Boxes(double.NaN), Unbox));
        ArrayAssert.StrictEqual(null, D3.Deviation(Boxes(double.NaN, double.NaN), Unbox));
    }
}
