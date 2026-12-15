// Port of d3-array/test/leastIndex-test.js
namespace D3Net.Tests;

public class LeastIndexTest
{
    private sealed record Named(string Name);
    private sealed record NamedValue(string Name, double V);

    // it("leastIndex(array) compares using natural order")
    [Fact]
    public void LeastIndexArrayComparesUsingNaturalOrder()
    {
        Assert.Equal(0, D3.LeastIndex(new double[] { 0, 1 }));
        Assert.Equal(1, D3.LeastIndex(new double[] { 1, 0 }));
        Assert.Equal(0, D3.LeastIndex(new object?[] { 0.0, "1" }));
        Assert.Equal(1, D3.LeastIndex(new object?[] { "1", 0.0 }));
        Assert.Equal(0, D3.LeastIndex(new[] { "10", "2" }));
        Assert.Equal(1, D3.LeastIndex(new[] { "2", "10" }));
        Assert.Equal(0, D3.LeastIndex(new object?[] { "10", "2", double.NaN }));
        Assert.Equal(1, D3.LeastIndex(new object?[] { double.NaN, "10", "2" }));
        Assert.Equal(2, D3.LeastIndex(new object?[] { "2", double.NaN, "10" }));
        Assert.Equal(0, D3.LeastIndex(new[] { 2, double.NaN, 10 }));
        Assert.Equal(1, D3.LeastIndex(new[] { 10, 2, double.NaN }));
        Assert.Equal(2, D3.LeastIndex(new[] { double.NaN, 10, 2 }));
    }

    // it("leastIndex(array, compare) compares using the specified compare function")
    [Fact]
    public void LeastIndexArrayCompareComparesUsingTheSpecifiedCompareFunction()
    {
        var a = new Named("a");
        var b = new Named("b");
        Assert.Equal(0, D3.LeastIndex(new[] { a, b }, (x, y) => string.CompareOrdinal(x.Name, y.Name)));
        Assert.Equal(0, D3.LeastIndex(new double[] { 1, 0 }, D3.Descending));
        Assert.Equal(0, D3.LeastIndex(new object?[] { "1", 0.0 }, D3.Descending));
        Assert.Equal(0, D3.LeastIndex(new[] { "2", "10" }, D3.Descending));
        Assert.Equal(0, D3.LeastIndex(new object?[] { "2", double.NaN, "10" }, D3.Descending));
        Assert.Equal(2, D3.LeastIndex(new[] { 2, double.NaN, 10 }, D3.Descending));
    }

    // it("leastIndex(array, accessor) uses the specified accessor function")
    [Fact]
    public void LeastIndexArrayAccessorUsesTheSpecifiedAccessorFunction()
    {
        var a = new NamedValue("a", 42);
        var b = new NamedValue("b", 0.42);
        Assert.Equal(0, D3.LeastIndex(new[] { a, b }, d => d.Name));
        Assert.Equal(1, D3.LeastIndex(new[] { a, b }, d => d.V));
    }

    // it("leastIndex(array) returns -1 if the array is empty")
    [Fact]
    public void LeastIndexArrayReturnsMinus1IfTheArrayIsEmpty()
    {
        Assert.Equal(-1, D3.LeastIndex(System.Array.Empty<object?>()));
    }

    // it("leastIndex(array) returns -1 if the array contains only incomparable values")
    [Fact]
    public void LeastIndexArrayReturnsMinus1IfTheArrayContainsOnlyIncomparableValues()
    {
        Assert.Equal(-1, D3.LeastIndex(new object?[] { double.NaN, null }));
        Assert.Equal(-1, D3.LeastIndex(new object?[] { double.NaN, "foo" }, (a, b) => ArrayJs.Subtract(a, b)));
    }

    // it("leastIndex(array) returns the first of equal values")
    [Fact]
    public void LeastIndexArrayReturnsTheFirstOfEqualValues()
    {
        Assert.Equal(4, D3.LeastIndex(new double[] { 2, 2, 1, 1, 0, 0, 0, 3, 0 }));
        Assert.Equal(0, D3.LeastIndex(new double[] { 3, 2, 2, 1, 1, 0, 0, 0, 3, 0 }, D3.Descending));
    }

    // it("leastIndex(array) ignores null and undefined")
    [Fact]
    public void LeastIndexArrayIgnoresNullAndUndefined()
    {
        Assert.Equal(1, D3.LeastIndex(new double?[] { null, 2, null }));
    }

    // it("leastIndex(array, accessor) ignores null and undefined")
    [Fact]
    public void LeastIndexArrayAccessorIgnoresNullAndUndefined()
    {
        Assert.Equal(1, D3.LeastIndex(new double?[] { null, 2, null }, d => d));
    }
}
