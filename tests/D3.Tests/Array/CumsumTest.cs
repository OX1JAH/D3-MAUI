// Port of d3-array/test/cumsum-test.js
namespace D3Net.Tests;

public class CumsumTest
{
    private sealed record Box(object? Value);

    private static Box[] Boxes(params object?[] values) => values.Select(v => new Box(v)).ToArray();

    private static object? Unbox(Box box) => box.Value;

    // it("cumsum(array) returns the cumulative sum of the specified numbers")
    [Fact]
    public void CumsumArrayReturnsTheCumulativeSumOfTheSpecifiedNumbers()
    {
        ArrayAssert.DeepStrictEqual(new double[] { 1 }, D3.Cumsum(new[] { 1.0 }));
        ArrayAssert.DeepStrictEqual(new double[] { 5, 6, 8, 11, 15 }, D3.Cumsum(new double[] { 5, 1, 2, 3, 4 }));
        ArrayAssert.DeepStrictEqual(new double[] { 20, 23 }, D3.Cumsum(new double[] { 20, 3 }));
        ArrayAssert.DeepStrictEqual(new double[] { 3, 23 }, D3.Cumsum(new double[] { 3, 20 }));
    }

    // it("cumsum(array) observes values that can be coerced to numbers")
    [Fact]
    public void CumsumArrayObservesValuesThatCanBeCoercedToNumbers()
    {
        ArrayAssert.DeepStrictEqual(new double[] { 20, 23 }, D3.Cumsum(new[] { "20", "3" }));
        ArrayAssert.DeepStrictEqual(new double[] { 3, 23 }, D3.Cumsum(new[] { "3", "20" }));
        ArrayAssert.DeepStrictEqual(new double[] { 3, 23 }, D3.Cumsum(new object?[] { "3", 20.0 }));
        ArrayAssert.DeepStrictEqual(new double[] { 20, 23 }, D3.Cumsum(new object?[] { 20.0, "3" }));
        ArrayAssert.DeepStrictEqual(new double[] { 3, 23 }, D3.Cumsum(new object?[] { 3.0, "20" }));
        ArrayAssert.DeepStrictEqual(new double[] { 20, 23 }, D3.Cumsum(new object?[] { "20", 3.0 }));
    }

    // it("cumsum(array) ignores non-numeric values")
    [Fact]
    public void CumsumArrayIgnoresNonNumericValues()
    {
        ArrayAssert.DeepStrictEqual(new double[] { 0, 0, 0 }, D3.Cumsum(new[] { "a", "b", "c" }));
        ArrayAssert.DeepStrictEqual(new double[] { 0, 1, 3 }, D3.Cumsum(new object?[] { "a", 1.0, "2" }));
    }

    // it("cumsum(array) ignores null, undefined and NaN")
    [Fact]
    public void CumsumArrayIgnoresNullUndefinedAndNaN()
    {
        ArrayAssert.DeepStrictEqual(new double[] { 0, 1, 3, 6, 10, 15 }, D3.Cumsum(new double[] { double.NaN, 1, 2, 3, 4, 5 }));
        ArrayAssert.DeepStrictEqual(new double[] { 1, 3, 6, 10, 15, 15 }, D3.Cumsum(new double[] { 1, 2, 3, 4, 5, double.NaN }));
        ArrayAssert.DeepStrictEqual(new double[] { 10, 10, 13, 13, 18, 18 }, D3.Cumsum(new double?[] { 10, null, 3, null, 5, double.NaN }));
    }

    // it("cumsum(array) returns zeros if there are no numbers")
    [Fact]
    public void CumsumArrayReturnsZerosIfThereAreNoNumbers()
    {
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Cumsum(System.Array.Empty<double>()));
        ArrayAssert.DeepStrictEqual(new double[] { 0 }, D3.Cumsum(new[] { double.NaN }));
        ArrayAssert.DeepStrictEqual(new double[] { 0 }, D3.Cumsum(new object?[] { null }));
        ArrayAssert.DeepStrictEqual(new double[] { 0, 0 }, D3.Cumsum(new object?[] { null, double.NaN }));
        ArrayAssert.DeepStrictEqual(new double[] { 0, 0, 0 }, D3.Cumsum(new object?[] { null, double.NaN, new object() }));
    }

    // it("cumsum(array, f) returns the cumsum of the specified numbers")
    [Fact]
    public void CumsumArrayFReturnsTheCumsumOfTheSpecifiedNumbers()
    {
        ArrayAssert.DeepStrictEqual(new double[] { 1 }, D3.Cumsum(Boxes(1.0), Unbox));
        ArrayAssert.DeepStrictEqual(new double[] { 5, 6, 8, 11, 15 }, D3.Cumsum(Boxes(5.0, 1.0, 2.0, 3.0, 4.0), Unbox));
        ArrayAssert.DeepStrictEqual(new double[] { 20, 23 }, D3.Cumsum(Boxes(20.0, 3.0), Unbox));
        ArrayAssert.DeepStrictEqual(new double[] { 3, 23 }, D3.Cumsum(Boxes(3.0, 20.0), Unbox));
    }

    // it("cumsum(array, f) observes values that can be coerced to numbers")
    [Fact]
    public void CumsumArrayFObservesValuesThatCanBeCoercedToNumbers()
    {
        ArrayAssert.DeepStrictEqual(new double[] { 20, 23 }, D3.Cumsum(Boxes("20", "3"), Unbox));
        ArrayAssert.DeepStrictEqual(new double[] { 3, 23 }, D3.Cumsum(Boxes("3", "20"), Unbox));
        ArrayAssert.DeepStrictEqual(new double[] { 3, 23 }, D3.Cumsum(Boxes("3", 20.0), Unbox));
        ArrayAssert.DeepStrictEqual(new double[] { 20, 23 }, D3.Cumsum(Boxes(20.0, "3"), Unbox));
        ArrayAssert.DeepStrictEqual(new double[] { 3, 23 }, D3.Cumsum(Boxes(3.0, "20"), Unbox));
        ArrayAssert.DeepStrictEqual(new double[] { 20, 23 }, D3.Cumsum(Boxes("20", 3.0), Unbox));
    }

    // it("cumsum(array, f) ignores non-numeric values")
    [Fact]
    public void CumsumArrayFIgnoresNonNumericValues()
    {
        ArrayAssert.DeepStrictEqual(new double[] { 0, 0, 0 }, D3.Cumsum(Boxes("a", "b", "c"), Unbox));
        ArrayAssert.DeepStrictEqual(new double[] { 0, 1, 3 }, D3.Cumsum(Boxes("a", 1.0, "2"), Unbox));
    }

    // it("cumsum(array, f) ignores null, undefined and NaN")
    [Fact]
    public void CumsumArrayFIgnoresNullUndefinedAndNaN()
    {
        ArrayAssert.DeepStrictEqual(new double[] { 0, 1, 3, 6, 10, 15 }, D3.Cumsum(Boxes(double.NaN, 1.0, 2.0, 3.0, 4.0, 5.0), Unbox));
        ArrayAssert.DeepStrictEqual(new double[] { 1, 3, 6, 10, 15, 15 }, D3.Cumsum(Boxes(1.0, 2.0, 3.0, 4.0, 5.0, double.NaN), Unbox));
        ArrayAssert.DeepStrictEqual(new double[] { 10, 10, 13, 13, 18, 18 }, D3.Cumsum(Boxes(10.0, null, 3.0, null, 5.0, double.NaN), Unbox));
    }

    // it("cumsum(array, f) returns zeros if there are no numbers")
    [Fact]
    public void CumsumArrayFReturnsZerosIfThereAreNoNumbers()
    {
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Cumsum(Boxes(), Unbox));
        ArrayAssert.DeepStrictEqual(new double[] { 0 }, D3.Cumsum(Boxes(double.NaN), Unbox));
        ArrayAssert.DeepStrictEqual(new double[] { 0 }, D3.Cumsum(Boxes((object?)null), Unbox));
        ArrayAssert.DeepStrictEqual(new double[] { 0, 0 }, D3.Cumsum(Boxes(null, double.NaN), Unbox));
        ArrayAssert.DeepStrictEqual(new double[] { 0, 0, 0 }, D3.Cumsum(Boxes(null, double.NaN, new object()), Unbox));
    }

    // it("cumsum(array, f) passes the accessor d, i, and array")
    [Fact]
    public void CumsumArrayFPassesTheAccessorDIAndArray()
    {
        var results = new List<(string, int, IEnumerable<string>)>();
        var array = new[] { "a", "b", "c" };
        D3.Cumsum(array, (d, i, a) => { results.Add((d, i, a)); return results.Count; });
        Assert.Equal(new (string, int, IEnumerable<string>)[] { ("a", 0, array), ("b", 1, array), ("c", 2, array) }, results);
    }

    // it("cumsum(array, f) uses the undefined context")
    [Fact]
    public void CumsumArrayFUsesTheUndefinedContext()
    {
        // C# delegates have no `this` binding: the accessor is called once per element without a context.
        var results = new List<object?>();
        D3.Cumsum(new[] { 1.0, 2.0 }, d => { results.Add(null); return d; });
        Assert.Equal(new object?[] { null, null }, results);
    }
}
