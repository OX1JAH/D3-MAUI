// Port of d3-array/test/max-test.js
namespace D3Net.Tests;

public class MaxTest
{
    private sealed record Box(object? Value);

    private static Box[] Boxes(params object?[] values) => values.Select(v => new Box(v)).ToArray();

    private static object? Unbox(Box box) => box.Value;

    // it("max(array) returns the greatest numeric value for numbers")
    [Fact]
    public void MaxArrayReturnsTheGreatestNumericValueForNumbers()
    {
        ArrayAssert.StrictEqual(1, D3.Max(new[] { 1.0 }));
        ArrayAssert.StrictEqual(5, D3.Max(new double[] { 5, 1, 2, 3, 4 }));
        ArrayAssert.StrictEqual(20, D3.Max(new double[] { 20, 3 }));
        ArrayAssert.StrictEqual(20, D3.Max(new double[] { 3, 20 }));
    }

    // it("max(array) returns the greatest lexicographic value for strings")
    [Fact]
    public void MaxArrayReturnsTheGreatestLexicographicValueForStrings()
    {
        Assert.Equal("c", D3.Max(new[] { "c", "a", "b" }));
        Assert.Equal("3", D3.Max(new[] { "20", "3" }));
        Assert.Equal("3", D3.Max(new[] { "3", "20" }));
    }

    // it("max(array) ignores null, undefined and NaN")
    [Fact]
    public void MaxArrayIgnoresNullUndefinedAndNaN()
    {
        var o = ValueOfObject.NaN();
        ArrayAssert.StrictEqual(5, D3.Max(new double[] { double.NaN, 1, 2, 3, 4, 5 }));
        ArrayAssert.DeepStrictEqual(5, D3.Max(new object?[] { o, 1, 2, 3, 4, 5 }));
        ArrayAssert.StrictEqual(5, D3.Max(new double[] { 1, 2, 3, 4, 5, double.NaN }));
        ArrayAssert.DeepStrictEqual(5, D3.Max(new object?[] { 1, 2, 3, 4, 5, o }));
        ArrayAssert.StrictEqual(10, D3.Max(new double?[] { 10, null, 3, null, 5, double.NaN }));
        ArrayAssert.StrictEqual(-1, D3.Max(new double?[] { -1, null, -3, null, -5, double.NaN }));
    }

    // it("max(array) compares heterogenous types as numbers")
    [Fact]
    public void MaxArrayComparesHeterogenousTypesAsNumbers()
    {
        Assert.Equal(20.0, D3.Max(new object?[] { 20.0, "3" }));
        Assert.Equal("20", D3.Max(new object?[] { "20", 3.0 }));
        Assert.Equal("20", D3.Max(new object?[] { 3.0, "20" }));
        Assert.Equal(20.0, D3.Max(new object?[] { "3", 20.0 }));
    }

    // it("max(array) returns undefined if the array contains no numbers")
    [Fact]
    public void MaxArrayReturnsUndefinedIfTheArrayContainsNoNumbers()
    {
        Assert.Null(D3.Max(System.Array.Empty<double>()));
        Assert.Null(D3.Max(new double?[] { null }));
        Assert.Null(D3.Max(new object?[] { null }));
        Assert.Null(D3.Max(new[] { double.NaN }));
        Assert.Null(D3.Max(new[] { double.NaN, double.NaN }));
    }

    // it("max(array, f) returns the greatest numeric value for numbers")
    [Fact]
    public void MaxArrayFReturnsTheGreatestNumericValueForNumbers()
    {
        ArrayAssert.DeepStrictEqual(1, D3.Max(Boxes(1.0), Unbox));
        ArrayAssert.DeepStrictEqual(5, D3.Max(Boxes(5.0, 1.0, 2.0, 3.0, 4.0), Unbox));
        ArrayAssert.DeepStrictEqual(20, D3.Max(Boxes(20.0, 3.0), Unbox));
        ArrayAssert.DeepStrictEqual(20, D3.Max(Boxes(3.0, 20.0), Unbox));
    }

    // it("max(array, f) returns the greatest lexicographic value for strings")
    [Fact]
    public void MaxArrayFReturnsTheGreatestLexicographicValueForStrings()
    {
        Assert.Equal("c", D3.Max(Boxes("c", "a", "b"), Unbox));
        Assert.Equal("3", D3.Max(Boxes("20", "3"), Unbox));
        Assert.Equal("3", D3.Max(Boxes("3", "20"), Unbox));
    }

    // it("max(array, f) ignores null, undefined and NaN")
    [Fact]
    public void MaxArrayFIgnoresNullUndefinedAndNaN()
    {
        var o = ValueOfObject.NaN();
        ArrayAssert.DeepStrictEqual(5, D3.Max(Boxes(double.NaN, 1.0, 2.0, 3.0, 4.0, 5.0), Unbox));
        ArrayAssert.DeepStrictEqual(5, D3.Max(Boxes(o, 1.0, 2.0, 3.0, 4.0, 5.0), Unbox));
        ArrayAssert.DeepStrictEqual(5, D3.Max(Boxes(1.0, 2.0, 3.0, 4.0, 5.0, double.NaN), Unbox));
        ArrayAssert.DeepStrictEqual(5, D3.Max(Boxes(1.0, 2.0, 3.0, 4.0, 5.0, o), Unbox));
        ArrayAssert.DeepStrictEqual(10, D3.Max(Boxes(10.0, null, 3.0, null, 5.0, double.NaN), Unbox));
        ArrayAssert.DeepStrictEqual(-1, D3.Max(Boxes(-1.0, null, -3.0, null, -5.0, double.NaN), Unbox));
    }

    // it("max(array, f) compares heterogenous types as numbers")
    [Fact]
    public void MaxArrayFComparesHeterogenousTypesAsNumbers()
    {
        Assert.Equal(20.0, D3.Max(Boxes(20.0, "3"), Unbox));
        Assert.Equal("20", D3.Max(Boxes("20", 3.0), Unbox));
        Assert.Equal("20", D3.Max(Boxes(3.0, "20"), Unbox));
        Assert.Equal(20.0, D3.Max(Boxes("3", 20.0), Unbox));
    }

    // it("max(array, f) returns undefined if the array contains no observed values")
    [Fact]
    public void MaxArrayFReturnsUndefinedIfTheArrayContainsNoObservedValues()
    {
        Assert.Null(D3.Max(Boxes(), Unbox));
        Assert.Null(D3.Max(Boxes((object?)null), Unbox));
        Assert.Null(D3.Max(Boxes(double.NaN), Unbox));
        Assert.Null(D3.Max(Boxes(double.NaN, double.NaN), Unbox));
        // [undefined] is the same as [null] in C#.
        Assert.Null(D3.Max(Boxes((object?)null), Unbox));
    }

    // it("max(array, f) passes the accessor d, i, and array")
    [Fact]
    public void MaxArrayFPassesTheAccessorDIAndArray()
    {
        var results = new List<(string, int, IEnumerable<string>)>();
        var array = new[] { "a", "b", "c" };
        D3.Max(array, (d, i, a) => { results.Add((d, i, a)); return (double?)null; });
        Assert.Equal(new (string, int, IEnumerable<string>)[] { ("a", 0, array), ("b", 1, array), ("c", 2, array) }, results);
    }

    // it("max(array, f) uses the undefined context")
    [Fact]
    public void MaxArrayFUsesTheUndefinedContext()
    {
        // C# delegates have no `this` binding: the accessor is called once per element without a context.
        var results = new List<object?>();
        D3.Max(new[] { 1.0, 2.0 }, d => { results.Add(null); return d; });
        Assert.Equal(new object?[] { null, null }, results);
    }
}
