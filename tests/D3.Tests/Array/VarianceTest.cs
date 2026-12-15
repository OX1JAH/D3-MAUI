// Port of d3-array/test/variance-test.js
namespace D3Net.Tests;

public class VarianceTest
{
    private sealed record Box(object? Value);

    private static Box[] Boxes(params object?[] values) => values.Select(v => new Box(v)).ToArray();

    private static object? Unbox(Box box) => box.Value;

    // it("variance(array) returns the variance of the specified numbers")
    [Fact]
    public void VarianceArrayReturnsTheVarianceOfTheSpecifiedNumbers()
    {
        ArrayAssert.StrictEqual(2.5, D3.Variance(new double[] { 5, 1, 2, 3, 4 }));
        ArrayAssert.StrictEqual(144.5, D3.Variance(new double[] { 20, 3 }));
        ArrayAssert.StrictEqual(144.5, D3.Variance(new double[] { 3, 20 }));
    }

    // it("variance(array) ignores null, undefined and NaN")
    [Fact]
    public void VarianceArrayIgnoresNullUndefinedAndNaN()
    {
        ArrayAssert.StrictEqual(2.5, D3.Variance(new double[] { double.NaN, 1, 2, 3, 4, 5 }));
        ArrayAssert.StrictEqual(2.5, D3.Variance(new double[] { 1, 2, 3, 4, 5, double.NaN }));
        ArrayAssert.StrictEqual(13, D3.Variance(new double?[] { 10, null, 3, null, 5, double.NaN }));
    }

    // it("variance(array) can handle large numbers without overflowing")
    [Fact]
    public void VarianceArrayCanHandleLargeNumbersWithoutOverflowing()
    {
        ArrayAssert.StrictEqual(0, D3.Variance(new[] { double.MaxValue, double.MaxValue }));
        ArrayAssert.StrictEqual(0, D3.Variance(new[] { -double.MaxValue, -double.MaxValue }));
    }

    // it("variance(array) returns undefined if the array has fewer than two numbers")
    [Fact]
    public void VarianceArrayReturnsUndefinedIfTheArrayHasFewerThanTwoNumbers()
    {
        ArrayAssert.StrictEqual(null, D3.Variance(new double[] { 1 }));
        ArrayAssert.StrictEqual(null, D3.Variance(System.Array.Empty<double>()));
        ArrayAssert.StrictEqual(null, D3.Variance(new double?[] { null }));
        ArrayAssert.StrictEqual(null, D3.Variance(new object?[] { null })); // [undefined]
        ArrayAssert.StrictEqual(null, D3.Variance(new[] { double.NaN }));
        ArrayAssert.StrictEqual(null, D3.Variance(new[] { double.NaN, double.NaN }));
    }

    // it("variance(array, f) returns the variance of the specified numbers")
    [Fact]
    public void VarianceArrayFReturnsTheVarianceOfTheSpecifiedNumbers()
    {
        ArrayAssert.StrictEqual(2.5, D3.Variance(Boxes(5.0, 1.0, 2.0, 3.0, 4.0), Unbox));
        ArrayAssert.StrictEqual(144.5, D3.Variance(Boxes(20.0, 3.0), Unbox));
        ArrayAssert.StrictEqual(144.5, D3.Variance(Boxes(3.0, 20.0), Unbox));
    }

    // it("variance(array, f) ignores null, undefined and NaN")
    [Fact]
    public void VarianceArrayFIgnoresNullUndefinedAndNaN()
    {
        ArrayAssert.StrictEqual(2.5, D3.Variance(Boxes(double.NaN, 1.0, 2.0, 3.0, 4.0, 5.0), Unbox));
        ArrayAssert.StrictEqual(2.5, D3.Variance(Boxes(1.0, 2.0, 3.0, 4.0, 5.0, double.NaN), Unbox));
        ArrayAssert.StrictEqual(13, D3.Variance(Boxes(10.0, null, 3.0, null, 5.0, double.NaN), Unbox));
    }

    // it("variance(array, f) can handle large numbers without overflowing")
    [Fact]
    public void VarianceArrayFCanHandleLargeNumbersWithoutOverflowing()
    {
        ArrayAssert.StrictEqual(0, D3.Variance(Boxes(double.MaxValue, double.MaxValue), Unbox));
        ArrayAssert.StrictEqual(0, D3.Variance(Boxes(-double.MaxValue, -double.MaxValue), Unbox));
    }

    // it("variance(array, f) returns undefined if the array has fewer than two numbers")
    [Fact]
    public void VarianceArrayFReturnsUndefinedIfTheArrayHasFewerThanTwoNumbers()
    {
        ArrayAssert.StrictEqual(null, D3.Variance(Boxes(1.0), Unbox));
        ArrayAssert.StrictEqual(null, D3.Variance(Boxes(), Unbox));
        ArrayAssert.StrictEqual(null, D3.Variance(Boxes((object?)null), Unbox));
        ArrayAssert.StrictEqual(null, D3.Variance(Boxes((object?)null), Unbox)); // [undefined]
        ArrayAssert.StrictEqual(null, D3.Variance(Boxes(double.NaN), Unbox));
        ArrayAssert.StrictEqual(null, D3.Variance(Boxes(double.NaN, double.NaN), Unbox));
    }

    // it("variance(array, f) passes the accessor d, i, and array")
    [Fact]
    public void VarianceArrayFPassesTheAccessorDIAndArray()
    {
        var results = new List<(string, int, IEnumerable<string>)>();
        var array = new[] { "a", "b", "c" };
        D3.Variance(array, (d, i, a) => { results.Add((d, i, a)); return results.Count; });
        Assert.Equal(new (string, int, IEnumerable<string>)[] { ("a", 0, array), ("b", 1, array), ("c", 2, array) }, results);
    }

    // it("variance(array, f) uses the undefined context")
    [Fact]
    public void VarianceArrayFUsesTheUndefinedContext()
    {
        // C# delegates have no `this` binding: the accessor is called once per element without a context.
        var results = new List<object?>();
        D3.Variance(new[] { 1.0, 2.0 }, d => { results.Add(null); return d; });
        Assert.Equal(new object?[] { null, null }, results);
    }
}
