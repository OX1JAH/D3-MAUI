// Port of d3-array/test/greatest-test.js
namespace D3Net.Tests;

public class GreatestTest
{
    private sealed record Named(string Name);
    private sealed record NamedValue(string Name, double V);
    private sealed record Box(double Value, int Index);

    private static Box[] Boxes(params double[] values) => values.Select((v, i) => new Box(v, i)).ToArray();

    private static double AscendingValue(Box a, Box b) => a.Value - b.Value;

    private static double DescendingValue(Box a, Box b) => b.Value - a.Value;

    // it("greatest(array) compares using natural order")
    [Fact]
    public void GreatestArrayComparesUsingNaturalOrder()
    {
        ArrayAssert.StrictEqual(1, D3.Greatest(new double[] { 0, 1 }));
        ArrayAssert.StrictEqual(1, D3.Greatest(new double[] { 1, 0 }));
        Assert.Equal("1", D3.Greatest(new object?[] { 0.0, "1" }));
        Assert.Equal("1", D3.Greatest(new object?[] { "1", 0.0 }));
        Assert.Equal("2", D3.Greatest(new[] { "10", "2" }));
        Assert.Equal("2", D3.Greatest(new[] { "2", "10" }));
        Assert.Equal("2", D3.Greatest(new object?[] { "10", "2", double.NaN }));
        Assert.Equal("2", D3.Greatest(new object?[] { double.NaN, "10", "2" }));
        Assert.Equal("2", D3.Greatest(new object?[] { "2", double.NaN, "10" }));
        ArrayAssert.StrictEqual(10, D3.Greatest(new[] { 2, double.NaN, 10 }));
        ArrayAssert.StrictEqual(10, D3.Greatest(new[] { 10, 2, double.NaN }));
        ArrayAssert.StrictEqual(10, D3.Greatest(new[] { double.NaN, 10, 2 }));
    }

    // it("greatest(array, compare) compares using the specified compare function")
    [Fact]
    public void GreatestArrayCompareComparesUsingTheSpecifiedCompareFunction()
    {
        var a = new Named("a");
        var b = new Named("b");
        ArrayAssert.DeepStrictEqual(new Named("b"), D3.Greatest(new[] { a, b }, (x, y) => string.CompareOrdinal(x.Name, y.Name)));
        ArrayAssert.StrictEqual(0, D3.Greatest(new double[] { 1, 0 }, D3.Descending));
        Assert.Equal(0.0, D3.Greatest(new object?[] { "1", 0.0 }, D3.Descending));
        Assert.Equal("10", D3.Greatest(new[] { "2", "10" }, D3.Descending));
        Assert.Equal("10", D3.Greatest(new object?[] { "2", double.NaN, "10" }, D3.Descending));
        ArrayAssert.StrictEqual(2, D3.Greatest(new[] { 2, double.NaN, 10 }, D3.Descending));
    }

    // it("greatest(array, accessor) uses the specified accessor function")
    [Fact]
    public void GreatestArrayAccessorUsesTheSpecifiedAccessorFunction()
    {
        var a = new NamedValue("a", 42);
        var b = new NamedValue("b", 0.42);
        ArrayAssert.DeepStrictEqual(b, D3.Greatest(new[] { a, b }, d => d.Name));
        ArrayAssert.DeepStrictEqual(a, D3.Greatest(new[] { a, b }, d => d.V));
    }

    // it("greatest(array) returns undefined if the array is empty")
    [Fact]
    public void GreatestArrayReturnsUndefinedIfTheArrayIsEmpty()
    {
        Assert.Null(D3.Greatest(System.Array.Empty<double>()));
        Assert.Null(D3.Greatest(System.Array.Empty<object?>()));
    }

    // it("greatest(array) returns undefined if the array contains only incomparable values")
    [Fact]
    public void GreatestArrayReturnsUndefinedIfTheArrayContainsOnlyIncomparableValues()
    {
        Assert.Null(D3.Greatest(new object?[] { double.NaN, null }));
        Assert.Null(D3.Greatest(new object?[] { double.NaN, "foo" }, (a, b) => ArrayJs.Subtract(a, b)));
    }

    // it("greatest(array) returns the first of equal values")
    [Fact]
    public void GreatestArrayReturnsTheFirstOfEqualValues()
    {
        ArrayAssert.DeepStrictEqual(new Box(0, 4), D3.Greatest(Boxes(2, 2, 1, 1, 0, 0, 0, 3, 0), DescendingValue));
        ArrayAssert.DeepStrictEqual(new Box(3, 0), D3.Greatest(Boxes(3, 2, 2, 1, 1, 0, 0, 0, 3, 0), AscendingValue));
    }

    // it("greatest(array) ignores null and undefined")
    [Fact]
    public void GreatestArrayIgnoresNullAndUndefined()
    {
        ArrayAssert.DeepStrictEqual(-2, D3.Greatest(new double?[] { null, -2, null }));
    }

    // it("greatest(array, accessor) ignores null and undefined")
    [Fact]
    public void GreatestArrayAccessorIgnoresNullAndUndefined()
    {
        ArrayAssert.DeepStrictEqual(-2, D3.Greatest(new double?[] { null, -2, null }, d => d));
    }
}
