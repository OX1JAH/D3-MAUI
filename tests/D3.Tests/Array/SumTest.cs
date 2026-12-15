// Port of d3-array/test/sum-test.js
namespace D3Net.Tests;

public class SumTest
{
    private sealed record Box(object? Value);

    private static Box[] Boxes(params object?[] values) => values.Select(v => new Box(v)).ToArray();

    private static object? Unbox(Box box) => box.Value;

    // it("sum(array) returns the sum of the specified numbers")
    [Fact]
    public void SumArrayReturnsTheSumOfTheSpecifiedNumbers()
    {
        ArrayAssert.StrictEqual(1, D3.Sum(new[] { 1.0 }));
        ArrayAssert.StrictEqual(15, D3.Sum(new double[] { 5, 1, 2, 3, 4 }));
        ArrayAssert.StrictEqual(23, D3.Sum(new double[] { 20, 3 }));
        ArrayAssert.StrictEqual(23, D3.Sum(new double[] { 3, 20 }));
    }

    // it("sum(array) observes values that can be coerced to numbers")
    [Fact]
    public void SumArrayObservesValuesThatCanBeCoercedToNumbers()
    {
        ArrayAssert.StrictEqual(23, D3.Sum(new[] { "20", "3" }));
        ArrayAssert.StrictEqual(23, D3.Sum(new[] { "3", "20" }));
        ArrayAssert.StrictEqual(23, D3.Sum(new object?[] { "3", 20.0 }));
        ArrayAssert.StrictEqual(23, D3.Sum(new object?[] { 20.0, "3" }));
        ArrayAssert.StrictEqual(23, D3.Sum(new object?[] { 3.0, "20" }));
        ArrayAssert.StrictEqual(23, D3.Sum(new object?[] { "20", 3.0 }));
    }

    // it("sum(array) ignores non-numeric values")
    [Fact]
    public void SumArrayIgnoresNonNumericValues()
    {
        ArrayAssert.StrictEqual(0, D3.Sum(new[] { "a", "b", "c" }));
        ArrayAssert.StrictEqual(3, D3.Sum(new object?[] { "a", 1.0, "2" }));
    }

    // it("sum(array) ignores null, undefined and NaN")
    [Fact]
    public void SumArrayIgnoresNullUndefinedAndNaN()
    {
        ArrayAssert.StrictEqual(15, D3.Sum(new double[] { double.NaN, 1, 2, 3, 4, 5 }));
        ArrayAssert.StrictEqual(15, D3.Sum(new double[] { 1, 2, 3, 4, 5, double.NaN }));
        ArrayAssert.StrictEqual(18, D3.Sum(new double?[] { 10, null, 3, null, 5, double.NaN }));
    }

    // it("sum(array) returns zero if there are no numbers")
    [Fact]
    public void SumArrayReturnsZeroIfThereAreNoNumbers()
    {
        ArrayAssert.StrictEqual(0, D3.Sum(System.Array.Empty<double>()));
        ArrayAssert.StrictEqual(0, D3.Sum(new[] { double.NaN }));
        ArrayAssert.StrictEqual(0, D3.Sum(new object?[] { null }));
        ArrayAssert.StrictEqual(0, D3.Sum(new object?[] { null, double.NaN }));
        ArrayAssert.StrictEqual(0, D3.Sum(new object?[] { null, double.NaN, new object() }));
    }

    // it("sum(array, f) returns the sum of the specified numbers")
    [Fact]
    public void SumArrayFReturnsTheSumOfTheSpecifiedNumbers()
    {
        ArrayAssert.StrictEqual(1, D3.Sum(Boxes(1.0), Unbox));
        ArrayAssert.StrictEqual(15, D3.Sum(Boxes(5.0, 1.0, 2.0, 3.0, 4.0), Unbox));
        ArrayAssert.StrictEqual(23, D3.Sum(Boxes(20.0, 3.0), Unbox));
        ArrayAssert.StrictEqual(23, D3.Sum(Boxes(3.0, 20.0), Unbox));
    }

    // it("sum(array, f) observes values that can be coerced to numbers")
    [Fact]
    public void SumArrayFObservesValuesThatCanBeCoercedToNumbers()
    {
        ArrayAssert.StrictEqual(23, D3.Sum(Boxes("20", "3"), Unbox));
        ArrayAssert.StrictEqual(23, D3.Sum(Boxes("3", "20"), Unbox));
        ArrayAssert.StrictEqual(23, D3.Sum(Boxes("3", 20.0), Unbox));
        ArrayAssert.StrictEqual(23, D3.Sum(Boxes(20.0, "3"), Unbox));
        ArrayAssert.StrictEqual(23, D3.Sum(Boxes(3.0, "20"), Unbox));
        ArrayAssert.StrictEqual(23, D3.Sum(Boxes("20", 3.0), Unbox));
    }

    // it("sum(array, f) ignores non-numeric values")
    [Fact]
    public void SumArrayFIgnoresNonNumericValues()
    {
        ArrayAssert.StrictEqual(0, D3.Sum(Boxes("a", "b", "c"), Unbox));
        ArrayAssert.StrictEqual(3, D3.Sum(Boxes("a", 1.0, "2"), Unbox));
    }

    // it("sum(array, f) ignores null, undefined and NaN")
    [Fact]
    public void SumArrayFIgnoresNullUndefinedAndNaN()
    {
        ArrayAssert.StrictEqual(15, D3.Sum(Boxes(double.NaN, 1.0, 2.0, 3.0, 4.0, 5.0), Unbox));
        ArrayAssert.StrictEqual(15, D3.Sum(Boxes(1.0, 2.0, 3.0, 4.0, 5.0, double.NaN), Unbox));
        ArrayAssert.StrictEqual(18, D3.Sum(Boxes(10.0, null, 3.0, null, 5.0, double.NaN), Unbox));
    }

    // it("sum(array, f) returns zero if there are no numbers")
    [Fact]
    public void SumArrayFReturnsZeroIfThereAreNoNumbers()
    {
        ArrayAssert.StrictEqual(0, D3.Sum(Boxes(), Unbox));
        ArrayAssert.StrictEqual(0, D3.Sum(Boxes(double.NaN), Unbox));
        ArrayAssert.StrictEqual(0, D3.Sum(Boxes((object?)null), Unbox));
        ArrayAssert.StrictEqual(0, D3.Sum(Boxes(null, double.NaN), Unbox));
        ArrayAssert.StrictEqual(0, D3.Sum(Boxes(null, double.NaN, new object()), Unbox));
    }

    // it("sum(array, f) passes the accessor d, i, and array")
    [Fact]
    public void SumArrayFPassesTheAccessorDIAndArray()
    {
        var results = new List<(string, int, IEnumerable<string>)>();
        var array = new[] { "a", "b", "c" };
        D3.Sum(array, (d, i, a) => { results.Add((d, i, a)); return results.Count; });
        Assert.Equal(new (string, int, IEnumerable<string>)[] { ("a", 0, array), ("b", 1, array), ("c", 2, array) }, results);
    }

    // it("sum(array, f) uses the undefined context")
    [Fact]
    public void SumArrayFUsesTheUndefinedContext()
    {
        // C# delegates have no `this` binding: the accessor is called once per element without a context.
        var results = new List<object?>();
        D3.Sum(new[] { 1.0, 2.0 }, d => { results.Add(null); return d; });
        Assert.Equal(new object?[] { null, null }, results);
    }
}
