// Port of d3-array/test/descending-test.js
namespace D3Net.Tests;

public class DescendingTest
{
    // it("descending(a, b) returns a positive number if a < b")
    [Fact]
    public void DescendingABReturnsAPositiveNumberIfALessThanB()
    {
        Assert.True(D3.Descending(0, 1) > 0);
        Assert.True(D3.Descending("a", "b") > 0);
    }

    // it("descending(a, b) returns a negative number if a > b")
    [Fact]
    public void DescendingABReturnsANegativeNumberIfAGreaterThanB()
    {
        Assert.True(D3.Descending(1, 0) < 0);
        Assert.True(D3.Descending("b", "a") < 0);
    }

    // it("descending(a, b) returns zero if a >= b and a <= b")
    [Fact]
    public void DescendingABReturnsZeroIfAGreaterOrEqualBAndALessOrEqualB()
    {
        ArrayAssert.StrictEqual(0, D3.Descending(0, 0));
        ArrayAssert.StrictEqual(0, D3.Descending("a", "a"));
        ArrayAssert.StrictEqual(0, D3.Descending("0", 0));
        ArrayAssert.StrictEqual(0, D3.Descending(0, "0"));
    }

    // it("descending(a, b) returns NaN if a and b are not comparable")
    [Fact]
    public void DescendingABReturnsNaNIfAAndBAreNotComparable()
    {
        Assert.True(double.IsNaN(D3.Descending(0, (object?)null)));
        Assert.True(double.IsNaN(D3.Descending((object?)null, 0)));
        Assert.True(double.IsNaN(D3.Descending((object?)null, (object?)null)));
        Assert.True(double.IsNaN(D3.Descending(0, double.NaN)));
        Assert.True(double.IsNaN(D3.Descending(double.NaN, 0)));
        Assert.True(double.IsNaN(D3.Descending(double.NaN, double.NaN)));
    }
}
