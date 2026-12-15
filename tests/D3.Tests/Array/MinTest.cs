// Port of d3-array/test/min-test.js
namespace D3Net.Tests;

public class MinTest
{
    private sealed record Box(object? Value);

    private static Box[] Boxes(params object?[] values) => values.Select(v => new Box(v)).ToArray();

    private static object? Unbox(Box box) => box.Value;

    // it("min(array) returns the least numeric value for numbers")
    [Fact]
    public void MinArrayReturnsTheLeastNumericValueForNumbers()
    {
        ArrayAssert.StrictEqual(1, D3.Min(new[] { 1.0 }));
        ArrayAssert.StrictEqual(1, D3.Min(new double[] { 5, 1, 2, 3, 4 }));
        ArrayAssert.StrictEqual(3, D3.Min(new double[] { 20, 3 }));
        ArrayAssert.StrictEqual(3, D3.Min(new double[] { 3, 20 }));
    }

    // it("min(array) returns the least lexicographic value for strings")
    [Fact]
    public void MinArrayReturnsTheLeastLexicographicValueForStrings()
    {
        Assert.Equal("a", D3.Min(new[] { "c", "a", "b" }));
        Assert.Equal("20", D3.Min(new[] { "20", "3" }));
        Assert.Equal("20", D3.Min(new[] { "3", "20" }));
    }

    // it("min(array) ignores null, undefined and NaN")
    [Fact]
    public void MinArrayIgnoresNullUndefinedAndNaN()
    {
        var o = ValueOfObject.NaN();
        ArrayAssert.StrictEqual(1, D3.Min(new double[] { double.NaN, 1, 2, 3, 4, 5 }));
        ArrayAssert.DeepStrictEqual(1, D3.Min(new object?[] { o, 1, 2, 3, 4, 5 }));
        ArrayAssert.StrictEqual(1, D3.Min(new double[] { 1, 2, 3, 4, 5, double.NaN }));
        ArrayAssert.DeepStrictEqual(1, D3.Min(new object?[] { 1, 2, 3, 4, 5, o }));
        ArrayAssert.StrictEqual(3, D3.Min(new double?[] { 10, null, 3, null, 5, double.NaN }));
        ArrayAssert.StrictEqual(-5, D3.Min(new double?[] { -1, null, -3, null, -5, double.NaN }));
    }

    // it("min(array) compares heterogenous types as numbers")
    [Fact]
    public void MinArrayComparesHeterogenousTypesAsNumbers()
    {
        Assert.Equal("3", D3.Min(new object?[] { 20.0, "3" }));
        Assert.Equal(3.0, D3.Min(new object?[] { "20", 3.0 }));
        Assert.Equal(3.0, D3.Min(new object?[] { 3.0, "20" }));
        Assert.Equal("3", D3.Min(new object?[] { "3", 20.0 }));
    }

    // it("min(array) returns undefined if the array contains no numbers")
    [Fact]
    public void MinArrayReturnsUndefinedIfTheArrayContainsNoNumbers()
    {
        Assert.Null(D3.Min(System.Array.Empty<double>()));
        Assert.Null(D3.Min(new double?[] { null }));
        Assert.Null(D3.Min(new object?[] { null }));
        Assert.Null(D3.Min(new[] { double.NaN }));
        Assert.Null(D3.Min(new[] { double.NaN, double.NaN }));
    }

    // it("min(array, f) returns the least numeric value for numbers")
    [Fact]
    public void MinArrayFReturnsTheLeastNumericValueForNumbers()
    {
        ArrayAssert.DeepStrictEqual(1, D3.Min(Boxes(1.0), Unbox));
        ArrayAssert.DeepStrictEqual(1, D3.Min(Boxes(5.0, 1.0, 2.0, 3.0, 4.0), Unbox));
        ArrayAssert.DeepStrictEqual(3, D3.Min(Boxes(20.0, 3.0), Unbox));
        ArrayAssert.DeepStrictEqual(3, D3.Min(Boxes(3.0, 20.0), Unbox));
    }

    // it("min(array, f) returns the least lexicographic value for strings")
    [Fact]
    public void MinArrayFReturnsTheLeastLexicographicValueForStrings()
    {
        Assert.Equal("a", D3.Min(Boxes("c", "a", "b"), Unbox));
        Assert.Equal("20", D3.Min(Boxes("20", "3"), Unbox));
        Assert.Equal("20", D3.Min(Boxes("3", "20"), Unbox));
    }

    // it("min(array, f) ignores null, undefined and NaN")
    [Fact]
    public void MinArrayFIgnoresNullUndefinedAndNaN()
    {
        var o = ValueOfObject.NaN();
        ArrayAssert.DeepStrictEqual(1, D3.Min(Boxes(double.NaN, 1.0, 2.0, 3.0, 4.0, 5.0), Unbox));
        ArrayAssert.DeepStrictEqual(1, D3.Min(Boxes(o, 1.0, 2.0, 3.0, 4.0, 5.0), Unbox));
        ArrayAssert.DeepStrictEqual(1, D3.Min(Boxes(1.0, 2.0, 3.0, 4.0, 5.0, double.NaN), Unbox));
        ArrayAssert.DeepStrictEqual(1, D3.Min(Boxes(1.0, 2.0, 3.0, 4.0, 5.0, o), Unbox));
        ArrayAssert.DeepStrictEqual(3, D3.Min(Boxes(10.0, null, 3.0, null, 5.0, double.NaN), Unbox));
        ArrayAssert.DeepStrictEqual(-5, D3.Min(Boxes(-1.0, null, -3.0, null, -5.0, double.NaN), Unbox));
    }

    // it("min(array, f) compares heterogenous types as numbers")
    [Fact]
    public void MinArrayFComparesHeterogenousTypesAsNumbers()
    {
        Assert.Equal("3", D3.Min(Boxes(20.0, "3"), Unbox));
        Assert.Equal(3.0, D3.Min(Boxes("20", 3.0), Unbox));
        Assert.Equal(3.0, D3.Min(Boxes(3.0, "20"), Unbox));
        Assert.Equal("3", D3.Min(Boxes("3", 20.0), Unbox));
    }

    // it("min(array, f) returns undefined if the array contains no observed values")
    [Fact]
    public void MinArrayFReturnsUndefinedIfTheArrayContainsNoObservedValues()
    {
        Assert.Null(D3.Min(Boxes(), Unbox));
        Assert.Null(D3.Min(Boxes((object?)null), Unbox));
        Assert.Null(D3.Min(Boxes((object?)null), Unbox)); // [undefined] is the same as [null] in C#.
        Assert.Null(D3.Min(Boxes(double.NaN), Unbox));
        Assert.Null(D3.Min(Boxes(double.NaN, double.NaN), Unbox));
    }

    // it("min(array, f) passes the accessor d, i, and array")
    [Fact]
    public void MinArrayFPassesTheAccessorDIAndArray()
    {
        var results = new List<(string, int, IEnumerable<string>)>();
        var array = new[] { "a", "b", "c" };
        D3.Min(array, (d, i, a) => { results.Add((d, i, a)); return (double?)null; });
        Assert.Equal(new (string, int, IEnumerable<string>)[] { ("a", 0, array), ("b", 1, array), ("c", 2, array) }, results);
    }

    // it("min(array, f) uses the undefined context")
    [Fact]
    public void MinArrayFUsesTheUndefinedContext()
    {
        // C# delegates have no `this` binding: the accessor is called once per element without a context.
        var results = new List<object?>();
        D3.Min(new[] { 1.0, 2.0 }, d => { results.Add(null); return d; });
        Assert.Equal(new object?[] { null, null }, results);
    }
}
