// Port of d3-array/test/greatestIndex-test.js
namespace D3Net.Tests;

public class GreatestIndexTest
{
    private sealed record Named(string Name);
    private sealed record NamedValue(string Name, double V);

    // it("greatestIndex(array) compares using natural order")
    [Fact]
    public void GreatestIndexArrayComparesUsingNaturalOrder()
    {
        Assert.Equal(1, D3.GreatestIndex(new double[] { 0, 1 }));
        Assert.Equal(0, D3.GreatestIndex(new double[] { 1, 0 }));
        Assert.Equal(1, D3.GreatestIndex(new object?[] { 0.0, "1" }));
        Assert.Equal(0, D3.GreatestIndex(new object?[] { "1", 0.0 }));
        Assert.Equal(1, D3.GreatestIndex(new[] { "10", "2" }));
        Assert.Equal(0, D3.GreatestIndex(new[] { "2", "10" }));
        Assert.Equal(1, D3.GreatestIndex(new object?[] { "10", "2", double.NaN }));
        Assert.Equal(2, D3.GreatestIndex(new object?[] { double.NaN, "10", "2" }));
        Assert.Equal(0, D3.GreatestIndex(new object?[] { "2", double.NaN, "10" }));
        Assert.Equal(2, D3.GreatestIndex(new[] { 2, double.NaN, 10 }));
        Assert.Equal(0, D3.GreatestIndex(new[] { 10, 2, double.NaN }));
        Assert.Equal(1, D3.GreatestIndex(new[] { double.NaN, 10, 2 }));
    }

    // it("greatestIndex(array, compare) compares using the specified compare function")
    [Fact]
    public void GreatestIndexArrayCompareComparesUsingTheSpecifiedCompareFunction()
    {
        var a = new Named("a");
        var b = new Named("b");
        Assert.Equal(1, D3.GreatestIndex(new[] { a, b }, (x, y) => string.CompareOrdinal(x.Name, y.Name)));
        Assert.Equal(0, D3.GreatestIndex(new double[] { 1, 0 }, D3.Ascending));
        Assert.Equal(0, D3.GreatestIndex(new object?[] { "1", 0.0 }, D3.Ascending));
        Assert.Equal(0, D3.GreatestIndex(new[] { "2", "10" }, D3.Ascending));
        Assert.Equal(0, D3.GreatestIndex(new object?[] { "2", double.NaN, "10" }, D3.Ascending));
        Assert.Equal(2, D3.GreatestIndex(new[] { 2, double.NaN, 10 }, D3.Ascending));
    }

    // it("greatestIndex(array, accessor) uses the specified accessor function")
    [Fact]
    public void GreatestIndexArrayAccessorUsesTheSpecifiedAccessorFunction()
    {
        var a = new NamedValue("a", 42);
        var b = new NamedValue("b", 0.42);
        Assert.Equal(1, D3.GreatestIndex(new[] { a, b }, d => d.Name));
        Assert.Equal(0, D3.GreatestIndex(new[] { a, b }, d => d.V));
    }

    // it("greatestIndex(array) returns -1 if the array is empty")
    [Fact]
    public void GreatestIndexArrayReturnsMinus1IfTheArrayIsEmpty()
    {
        Assert.Equal(-1, D3.GreatestIndex(System.Array.Empty<object?>()));
    }

    // it("greatestIndex(array) returns -1 if the array contains only incomparable values")
    [Fact]
    public void GreatestIndexArrayReturnsMinus1IfTheArrayContainsOnlyIncomparableValues()
    {
        Assert.Equal(-1, D3.GreatestIndex(new object?[] { double.NaN, null }));
        Assert.Equal(-1, D3.GreatestIndex(new object?[] { double.NaN, "foo" }, (a, b) => ArrayJs.Subtract(a, b)));
    }

    // it("greatestIndex(array) returns the first of equal values")
    [Fact]
    public void GreatestIndexArrayReturnsTheFirstOfEqualValues()
    {
        Assert.Equal(4, D3.GreatestIndex(new double[] { -2, -2, -1, -1, 0, 0, 0, -3, 0 }));
        Assert.Equal(0, D3.GreatestIndex(new double[] { -3, -2, -2, -1, -1, 0, 0, 0, -3, 0 }, D3.Descending));
    }

    // it("greatestIndex(array) ignores null and undefined")
    [Fact]
    public void GreatestIndexArrayIgnoresNullAndUndefined()
    {
        Assert.Equal(1, D3.GreatestIndex(new double?[] { null, -2, null }));
    }

    // it("greatestIndex(array, accessor) ignores null and undefined")
    [Fact]
    public void GreatestIndexArrayAccessorIgnoresNullAndUndefined()
    {
        Assert.Equal(1, D3.GreatestIndex(new double?[] { null, -2, null }, d => d));
    }
}
