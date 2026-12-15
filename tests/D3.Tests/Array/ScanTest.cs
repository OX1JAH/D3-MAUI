// Port of d3-array/test/scan-test.js
namespace D3Net.Tests;

public class ScanTest
{
    private sealed record Named(string Name);

    // it("scan(array) compares using natural order")
    [Fact]
    public void ScanArrayComparesUsingNaturalOrder()
    {
        Assert.Equal(0, D3.Scan(new double[] { 0, 1 }));
        Assert.Equal(1, D3.Scan(new double[] { 1, 0 }));
        Assert.Equal(0, D3.Scan(new object?[] { 0.0, "1" }));
        Assert.Equal(1, D3.Scan(new object?[] { "1", 0.0 }));
        Assert.Equal(0, D3.Scan(new[] { "10", "2" }));
        Assert.Equal(1, D3.Scan(new[] { "2", "10" }));
        Assert.Equal(0, D3.Scan(new object?[] { "10", "2", double.NaN }));
        Assert.Equal(1, D3.Scan(new object?[] { double.NaN, "10", "2" }));
        Assert.Equal(2, D3.Scan(new object?[] { "2", double.NaN, "10" }));
        Assert.Equal(0, D3.Scan(new[] { 2, double.NaN, 10 }));
        Assert.Equal(1, D3.Scan(new[] { 10, 2, double.NaN }));
        Assert.Equal(2, D3.Scan(new[] { double.NaN, 10, 2 }));
    }

    // it("scan(array, compare) compares using the specified compare function")
    [Fact]
    public void ScanArrayCompareComparesUsingTheSpecifiedCompareFunction()
    {
        var a = new Named("a");
        var b = new Named("b");
        Assert.Equal(0, D3.Scan(new[] { a, b }, (x, y) => string.CompareOrdinal(x.Name, y.Name)));
        Assert.Equal(0, D3.Scan(new double[] { 1, 0 }, D3.Descending));
        Assert.Equal(0, D3.Scan(new object?[] { "1", 0.0 }, D3.Descending));
        Assert.Equal(0, D3.Scan(new[] { "2", "10" }, D3.Descending));
        Assert.Equal(0, D3.Scan(new object?[] { "2", double.NaN, "10" }, D3.Descending));
        Assert.Equal(2, D3.Scan(new[] { 2, double.NaN, 10 }, D3.Descending));
    }

    // it("scan(array) returns undefined if the array is empty")
    [Fact]
    public void ScanArrayReturnsUndefinedIfTheArrayIsEmpty()
    {
        Assert.Null(D3.Scan(System.Array.Empty<object?>()));
    }

    // it("scan(array) returns undefined if the array contains only incomparable values")
    [Fact]
    public void ScanArrayReturnsUndefinedIfTheArrayContainsOnlyIncomparableValues()
    {
        Assert.Null(D3.Scan(new object?[] { double.NaN, null }));
        Assert.Null(D3.Scan(new object?[] { double.NaN, "foo" }, (a, b) => ArrayJs.Subtract(a, b)));
    }

    // it("scan(array) returns the first of equal values")
    [Fact]
    public void ScanArrayReturnsTheFirstOfEqualValues()
    {
        Assert.Equal(4, D3.Scan(new double[] { 2, 2, 1, 1, 0, 0, 0, 3, 0 }));
        Assert.Equal(0, D3.Scan(new double[] { 3, 2, 2, 1, 1, 0, 0, 0, 3, 0 }, D3.Descending));
    }
}
