// Port of d3-array/test/ascending-test.js
namespace D3Net.Tests;

public class AscendingTest
{
    // it("ascending(a, b) returns a negative number if a < b")
    [Fact]
    public void AscendingABReturnsANegativeNumberIfALessThanB()
    {
        Assert.True(D3.Ascending(0, 1) < 0);
        Assert.True(D3.Ascending("a", "b") < 0);
    }

    // it("ascending(a, b) returns a positive number if a > b")
    [Fact]
    public void AscendingABReturnsAPositiveNumberIfAGreaterThanB()
    {
        Assert.True(D3.Ascending(1, 0) > 0);
        Assert.True(D3.Ascending("b", "a") > 0);
    }

    // it("ascending(a, b) returns zero if a >= b and a <= b")
    [Fact]
    public void AscendingABReturnsZeroIfAGreaterOrEqualBAndALessOrEqualB()
    {
        ArrayAssert.StrictEqual(0, D3.Ascending(0, 0));
        ArrayAssert.StrictEqual(0, D3.Ascending("a", "a"));
        ArrayAssert.StrictEqual(0, D3.Ascending("0", 0));
        ArrayAssert.StrictEqual(0, D3.Ascending(0, "0"));
    }

    // it("ascending(a, b) returns NaN if a and b are not comparable")
    [Fact]
    public void AscendingABReturnsNaNIfAAndBAreNotComparable()
    {
        Assert.True(double.IsNaN(D3.Ascending(0, (object?)null)));
        Assert.True(double.IsNaN(D3.Ascending((object?)null, 0)));
        Assert.True(double.IsNaN(D3.Ascending((object?)null, (object?)null)));
        Assert.True(double.IsNaN(D3.Ascending(0, double.NaN)));
        Assert.True(double.IsNaN(D3.Ascending(double.NaN, 0)));
        Assert.True(double.IsNaN(D3.Ascending(double.NaN, double.NaN)));
    }
}
