// Port of d3-array/test/extent-test.js
namespace D3Net.Tests;

public class ExtentTest
{
    private sealed record Box(object? Value);

    private static Box[] Boxes(params object?[] values) => values.Select(v => new Box(v)).ToArray();

    private static object? Unbox(Box box) => box.Value;

    // it("extent(array) returns the least and greatest numeric values for numbers")
    [Fact]
    public void ExtentArrayReturnsTheLeastAndGreatestNumericValuesForNumbers()
    {
        ArrayAssert.DeepStrictEqual(new double[] { 1, 1 }, D3.Extent(new[] { 1.0 }));
        ArrayAssert.DeepStrictEqual(new double[] { 1, 5 }, D3.Extent(new double[] { 5, 1, 2, 3, 4 }));
        ArrayAssert.DeepStrictEqual(new double[] { 3, 20 }, D3.Extent(new double[] { 20, 3 }));
        ArrayAssert.DeepStrictEqual(new double[] { 3, 20 }, D3.Extent(new double[] { 3, 20 }));
    }

    // it("extent(array) returns the least and greatest lexicographic value for strings")
    [Fact]
    public void ExtentArrayReturnsTheLeastAndGreatestLexicographicValueForStrings()
    {
        ArrayAssert.DeepStrictEqual(new[] { "a", "c" }, D3.Extent(new[] { "c", "a", "b" }));
        ArrayAssert.DeepStrictEqual(new[] { "20", "3" }, D3.Extent(new[] { "20", "3" }));
        ArrayAssert.DeepStrictEqual(new[] { "20", "3" }, D3.Extent(new[] { "3", "20" }));
    }

    // it("extent(array) ignores null, undefined and NaN")
    [Fact]
    public void ExtentArrayIgnoresNullUndefinedAndNaN()
    {
        var o = ValueOfObject.NaN();
        ArrayAssert.DeepStrictEqual(new double[] { 1, 5 }, D3.Extent(new double[] { double.NaN, 1, 2, 3, 4, 5 }));
        ArrayAssert.DeepStrictEqual(new double[] { 1, 5 }, D3.Extent(new object?[] { o, 1.0, 2.0, 3.0, 4.0, 5.0 }));
        ArrayAssert.DeepStrictEqual(new double[] { 1, 5 }, D3.Extent(new double[] { 1, 2, 3, 4, 5, double.NaN }));
        ArrayAssert.DeepStrictEqual(new double[] { 1, 5 }, D3.Extent(new object?[] { 1.0, 2.0, 3.0, 4.0, 5.0, o }));
        ArrayAssert.DeepStrictEqual(new double[] { 3, 10 }, D3.Extent(new double?[] { 10, null, 3, null, 5, double.NaN }));
        ArrayAssert.DeepStrictEqual(new double[] { -5, -1 }, D3.Extent(new double?[] { -1, null, -3, null, -5, double.NaN }));
    }

    // it("extent(array) compares heterogenous types as numbers")
    [Fact]
    public void ExtentArrayComparesHeterogenousTypesAsNumbers()
    {
        ArrayAssert.DeepStrictEqual(new object?[] { "3", 20.0 }, D3.Extent(new object?[] { 20.0, "3" }));
        ArrayAssert.DeepStrictEqual(new object?[] { 3.0, "20" }, D3.Extent(new object?[] { "20", 3.0 }));
        ArrayAssert.DeepStrictEqual(new object?[] { 3.0, "20" }, D3.Extent(new object?[] { 3.0, "20" }));
        ArrayAssert.DeepStrictEqual(new object?[] { "3", 20.0 }, D3.Extent(new object?[] { "3", 20.0 }));
    }

    // it("extent(array) returns undefined if the array contains no numbers")
    [Fact]
    public void ExtentArrayReturnsUndefinedIfTheArrayContainsNoNumbers()
    {
        ArrayAssert.DeepStrictEqual(new object?[] { null, null }, D3.Extent(System.Array.Empty<double>()));
        ArrayAssert.DeepStrictEqual(new object?[] { null, null }, D3.Extent(new double?[] { null }));
        ArrayAssert.DeepStrictEqual(new object?[] { null, null }, D3.Extent(new object?[] { null })); // [undefined]
        ArrayAssert.DeepStrictEqual(new object?[] { null, null }, D3.Extent(new[] { double.NaN }));
        ArrayAssert.DeepStrictEqual(new object?[] { null, null }, D3.Extent(new[] { double.NaN, double.NaN }));
    }

    // it("extent(array, f) returns the least and greatest numeric value for numbers")
    [Fact]
    public void ExtentArrayFReturnsTheLeastAndGreatestNumericValueForNumbers()
    {
        ArrayAssert.DeepStrictEqual(new double[] { 1, 1 }, D3.Extent(Boxes(1.0), Unbox));
        ArrayAssert.DeepStrictEqual(new double[] { 1, 5 }, D3.Extent(Boxes(5.0, 1.0, 2.0, 3.0, 4.0), Unbox));
        ArrayAssert.DeepStrictEqual(new double[] { 3, 20 }, D3.Extent(Boxes(20.0, 3.0), Unbox));
        ArrayAssert.DeepStrictEqual(new double[] { 3, 20 }, D3.Extent(Boxes(3.0, 20.0), Unbox));
    }

    // it("extent(array, f) returns the least and greatest lexicographic value for strings")
    [Fact]
    public void ExtentArrayFReturnsTheLeastAndGreatestLexicographicValueForStrings()
    {
        ArrayAssert.DeepStrictEqual(new[] { "a", "c" }, D3.Extent(Boxes("c", "a", "b"), Unbox));
        ArrayAssert.DeepStrictEqual(new[] { "20", "3" }, D3.Extent(Boxes("20", "3"), Unbox));
        ArrayAssert.DeepStrictEqual(new[] { "20", "3" }, D3.Extent(Boxes("3", "20"), Unbox));
    }

    // it("extent(array, f) ignores null, undefined and NaN")
    [Fact]
    public void ExtentArrayFIgnoresNullUndefinedAndNaN()
    {
        var o = ValueOfObject.NaN();
        ArrayAssert.DeepStrictEqual(new double[] { 1, 5 }, D3.Extent(Boxes(double.NaN, 1.0, 2.0, 3.0, 4.0, 5.0), Unbox));
        ArrayAssert.DeepStrictEqual(new double[] { 1, 5 }, D3.Extent(Boxes(o, 1.0, 2.0, 3.0, 4.0, 5.0), Unbox));
        ArrayAssert.DeepStrictEqual(new double[] { 1, 5 }, D3.Extent(Boxes(1.0, 2.0, 3.0, 4.0, 5.0, double.NaN), Unbox));
        ArrayAssert.DeepStrictEqual(new double[] { 1, 5 }, D3.Extent(Boxes(1.0, 2.0, 3.0, 4.0, 5.0, o), Unbox));
        ArrayAssert.DeepStrictEqual(new double[] { 3, 10 }, D3.Extent(Boxes(10.0, null, 3.0, null, 5.0, double.NaN), Unbox));
        ArrayAssert.DeepStrictEqual(new double[] { -5, -1 }, D3.Extent(Boxes(-1.0, null, -3.0, null, -5.0, double.NaN), Unbox));
    }

    // it("extent(array, f) compares heterogenous types as numbers")
    [Fact]
    public void ExtentArrayFComparesHeterogenousTypesAsNumbers()
    {
        ArrayAssert.DeepStrictEqual(new object?[] { "3", 20.0 }, D3.Extent(Boxes(20.0, "3"), Unbox));
        ArrayAssert.DeepStrictEqual(new object?[] { 3.0, "20" }, D3.Extent(Boxes("20", 3.0), Unbox));
        ArrayAssert.DeepStrictEqual(new object?[] { 3.0, "20" }, D3.Extent(Boxes(3.0, "20"), Unbox));
        ArrayAssert.DeepStrictEqual(new object?[] { "3", 20.0 }, D3.Extent(Boxes("3", 20.0), Unbox));
    }

    // it("extent(array, f) returns undefined if the array contains no observed values")
    [Fact]
    public void ExtentArrayFReturnsUndefinedIfTheArrayContainsNoObservedValues()
    {
        ArrayAssert.DeepStrictEqual(new object?[] { null, null }, D3.Extent(Boxes(), Unbox));
        ArrayAssert.DeepStrictEqual(new object?[] { null, null }, D3.Extent(Boxes((object?)null), Unbox));
        ArrayAssert.DeepStrictEqual(new object?[] { null, null }, D3.Extent(Boxes((object?)null), Unbox)); // [undefined]
        ArrayAssert.DeepStrictEqual(new object?[] { null, null }, D3.Extent(Boxes(double.NaN), Unbox));
        ArrayAssert.DeepStrictEqual(new object?[] { null, null }, D3.Extent(Boxes(double.NaN, double.NaN), Unbox));
    }

    // it("extent(array, f) passes the accessor d, i, and array")
    [Fact]
    public void ExtentArrayFPassesTheAccessorDIAndArray()
    {
        var results = new List<(string, int, IEnumerable<string>)>();
        var array = new[] { "a", "b", "c" };
        D3.Extent(array, (d, i, a) => { results.Add((d, i, a)); return (double?)null; });
        Assert.Equal(new (string, int, IEnumerable<string>)[] { ("a", 0, array), ("b", 1, array), ("c", 2, array) }, results);
    }

    // it("extent(array, f) uses the undefined context")
    [Fact]
    public void ExtentArrayFUsesTheUndefinedContext()
    {
        // C# delegates have no `this` binding: the accessor is called once per element without a context.
        var results = new List<object?>();
        D3.Extent(new[] { 1.0, 2.0 }, d => { results.Add(null); return d; });
        Assert.Equal(new object?[] { null, null }, results);
    }
}
