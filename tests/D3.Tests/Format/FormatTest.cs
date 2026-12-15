// Port of d3-format/test/format-test.js
namespace D3Net.Tests;

public class FormatTest
{
    // it("format(specifier)(number) returns a string")
    [Fact]
    public void FormatSpecifierNumberReturnsAString()
    {
        Assert.IsType<string>(D3.Format("d").Invoke(0));
    }

    // it("format(specifier).toString() returns the normalized specifier")
    [Fact]
    public void FormatSpecifierToStringReturnsTheNormalizedSpecifier()
    {
        Assert.Equal(" >-d", D3.Format("d").ToString());
    }

    // it("format(specifier) throws an error for invalid formats")
    [Fact]
    public void FormatSpecifierThrowsAnErrorForInvalidFormats()
    {
        FormatAsserts.Throws("invalid format: foo", () => D3.Format("foo"));
        FormatAsserts.Throws("invalid format: .-2s", () => D3.Format(".-2s"));
        FormatAsserts.Throws("invalid format: .f", () => D3.Format(".f"));
    }

    // it("format(\",.\") unreasonable precision values are clamped to reasonable values")
    [Fact]
    public void FormatUnreasonablePrecisionValuesAreClampedToReasonableValues()
    {
        Assert.Equal("0.00000000000000000000", D3.Format(".30f").Invoke(0));
        Assert.Equal("1", D3.Format(".0g").Invoke(1));
    }

    // it("format(\"s\") handles very small and very large values")
    [Fact]
    public void FormatSHandlesVerySmallAndVeryLargeValues()
    {
        Assert.Equal("0.000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000005y", D3.Format("s").Invoke(double.Epsilon));
        Assert.Equal("179769000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000Y", D3.Format("s").Invoke(double.MaxValue));
    }

    // it("format(\"n\") is equivalent to format(\",g\")")
    [Fact]
    public void FormatNIsEquivalentToFormatG()
    {
        Assert.Equal("123,457", D3.Format("n").Invoke(123456.78));
        Assert.Equal("123,457", D3.Format(",g").Invoke(123456.78));
    }

    // it("format(\"012\") is equivalent to format(\"0=12\")")
    [Fact]
    public void Format012IsEquivalentToFormat012()
    {
        Assert.Equal("00000123.456", D3.Format("012").Invoke(123.456));
        Assert.Equal("00000123.456", D3.Format("0=12").Invoke(123.456));
    }
}
