// Port of d3-format/test/format-type-f-test.js
namespace D3Net.Tests;

public class FormatTypeFTest
{
    // it("format(\"f\") can output fixed-point notation")
    [Fact]
    public void FormatFCanOutputFixedPointNotation()
    {
        Assert.Equal("0.5", D3.Format(".1f").Invoke(0.49));
        Assert.Equal("0.45", D3.Format(".2f").Invoke(0.449));
        Assert.Equal("0.445", D3.Format(".3f").Invoke(0.4449));
        Assert.Equal("0.44445", D3.Format(".5f").Invoke(0.444449));
        Assert.Equal("100.0", D3.Format(".1f").Invoke(100));
        Assert.Equal("100.00", D3.Format(".2f").Invoke(100));
        Assert.Equal("100.000", D3.Format(".3f").Invoke(100));
        Assert.Equal("100.00000", D3.Format(".5f").Invoke(100));
    }

    // it("format(\"+$,f\") can output a currency with comma-grouping and sign")
    [Fact]
    public void FormatFCanOutputACurrencyWithCommaGroupingAndSign()
    {
        var f = D3.Format("+$,.2f");
        Assert.Equal("+$0.00", f.Invoke(0));
        Assert.Equal("+$0.43", f.Invoke(0.429));
        Assert.Equal("\u2212$0.43", f.Invoke(-0.429));
        Assert.Equal("\u2212$1.00", f.Invoke(-1));
        Assert.Equal("+$10,000.00", f.Invoke(1e4));
    }

    // it("format(\",.f\") can group thousands, space fill, and round to significant digits")
    [Fact]
    public void FormatFCanGroupThousandsSpaceFillAndRoundToSignificantDigits()
    {
        Assert.Equal(" 123,456.5", D3.Format("10,.1f").Invoke(123456.49));
        Assert.Equal("1,234,567.45", D3.Format("10,.2f").Invoke(1234567.449));
        Assert.Equal("12,345,678.445", D3.Format("10,.3f").Invoke(12345678.4449));
        Assert.Equal("123,456,789.44445", D3.Format("10,.5f").Invoke(123456789.444449));
        Assert.Equal(" 123,456.0", D3.Format("10,.1f").Invoke(123456));
        Assert.Equal("1,234,567.00", D3.Format("10,.2f").Invoke(1234567));
        Assert.Equal("12,345,678.000", D3.Format("10,.3f").Invoke(12345678));
        Assert.Equal("123,456,789.00000", D3.Format("10,.5f").Invoke(123456789));
    }

    // it("format(\"f\") can display integers in fixed-point notation")
    [Fact]
    public void FormatFCanDisplayIntegersInFixedPointNotation()
    {
        Assert.Equal("42.000000", D3.Format("f").Invoke(42));
    }

    // it("format(\"f\") can format negative zero as zero")
    [Fact]
    public void FormatFCanFormatNegativeZeroAsZero()
    {
        Assert.Equal("0.000000", D3.Format("f").Invoke(-0.0));
        Assert.Equal("0.000000", D3.Format("f").Invoke(-1e-12));
    }

    // it("format(\"+f\") signs negative zero correctly")
    [Fact]
    public void FormatFSignsNegativeZeroCorrectly()
    {
        Assert.Equal("\u22120.000000", D3.Format("+f").Invoke(-0.0));
        Assert.Equal("+0.000000", D3.Format("+f").Invoke(+0));
        Assert.Equal("\u22120.000000", D3.Format("+f").Invoke(-1e-12));
        Assert.Equal("+0.000000", D3.Format("+f").Invoke(+1e-12));
    }

    // it("format(\"f\") can format negative infinity")
    [Fact]
    public void FormatFCanFormatNegativeInfinity()
    {
        Assert.Equal("\u2212Infinity", D3.Format("f").Invoke(double.NegativeInfinity));
    }

    // it("format(\",f\") does not group Infinity")
    [Fact]
    public void FormatFDoesNotGroupInfinity()
    {
        Assert.Equal("Infinity", D3.Format(",f").Invoke(double.PositiveInfinity));
    }
}
