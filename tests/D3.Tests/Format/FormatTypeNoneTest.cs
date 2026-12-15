// Port of d3-format/test/format-type-none-test.js
namespace D3Net.Tests;

public class FormatTypeNoneTest
{
    // it("format(\".[precision]\") uses significant precision and trims insignificant zeros")
    [Fact]
    public void FormatPrecisionUsesSignificantPrecisionAndTrimsInsignificantZeros()
    {
        Assert.Equal("5", D3.Format(".1").Invoke(4.9));
        Assert.Equal("0.5", D3.Format(".1").Invoke(0.49));
        Assert.Equal("4.9", D3.Format(".2").Invoke(4.9));
        Assert.Equal("0.49", D3.Format(".2").Invoke(0.49));
        Assert.Equal("0.45", D3.Format(".2").Invoke(0.449));
        Assert.Equal("4.9", D3.Format(".3").Invoke(4.9));
        Assert.Equal("0.49", D3.Format(".3").Invoke(0.49));
        Assert.Equal("0.449", D3.Format(".3").Invoke(0.449));
        Assert.Equal("0.445", D3.Format(".3").Invoke(0.4449));
        Assert.Equal("0.44445", D3.Format(".5").Invoke(0.444449));
    }

    // it("format(\".[precision]\") does not trim significant zeros")
    [Fact]
    public void FormatPrecisionDoesNotTrimSignificantZeros()
    {
        Assert.Equal("10", D3.Format(".5").Invoke(10));
        Assert.Equal("100", D3.Format(".5").Invoke(100));
        Assert.Equal("1000", D3.Format(".5").Invoke(1000));
        Assert.Equal("21010", D3.Format(".5").Invoke(21010));
        Assert.Equal("1.1", D3.Format(".5").Invoke(1.10001));
        Assert.Equal("1.1e+6", D3.Format(".5").Invoke(1.10001e6));
        Assert.Equal("1.10001", D3.Format(".6").Invoke(1.10001));
        Assert.Equal("1.10001e+6", D3.Format(".6").Invoke(1.10001e6));
    }

    // it("format(\".[precision]\") also trims the decimal point if there are only insignificant zeros")
    [Fact]
    public void FormatPrecisionAlsoTrimsTheDecimalPointIfThereAreOnlyInsignificantZeros()
    {
        Assert.Equal("1", D3.Format(".5").Invoke(1.00001));
        Assert.Equal("1e+6", D3.Format(".5").Invoke(1.00001e6));
        Assert.Equal("1.00001", D3.Format(".6").Invoke(1.00001));
        Assert.Equal("1.00001e+6", D3.Format(".6").Invoke(1.00001e6));
    }

    // it("format(\"$\") can output a currency")
    [Fact]
    public void FormatCanOutputACurrency()
    {
        var f = D3.Format("$");
        Assert.Equal("$0", f.Invoke(0));
        Assert.Equal("$0.042", f.Invoke(.042));
        Assert.Equal("$0.42", f.Invoke(.42));
        Assert.Equal("$4.2", f.Invoke(4.2));
        Assert.Equal("\u2212$0.042", f.Invoke(-.042));
        Assert.Equal("\u2212$0.42", f.Invoke(-.42));
        Assert.Equal("\u2212$4.2", f.Invoke(-4.2));
    }

    // it("format(\"($\") can output a currency with parentheses for negative values")
    [Fact]
    public void FormatCanOutputACurrencyWithParenthesesForNegativeValues()
    {
        var f = D3.Format("($");
        Assert.Equal("$0", f.Invoke(0));
        Assert.Equal("$0.042", f.Invoke(.042));
        Assert.Equal("$0.42", f.Invoke(.42));
        Assert.Equal("$4.2", f.Invoke(4.2));
        Assert.Equal("($0.042)", f.Invoke(-.042));
        Assert.Equal("($0.42)", f.Invoke(-.42));
        Assert.Equal("($4.2)", f.Invoke(-4.2));
    }

    // it("format(\"\") can format negative zero as zero")
    [Fact]
    public void FormatCanFormatNegativeZeroAsZero()
    {
        Assert.Equal("0", D3.Format("").Invoke(-0.0));
    }

    // it("format(\"\") can format negative infinity")
    [Fact]
    public void FormatCanFormatNegativeInfinity()
    {
        Assert.Equal("\u2212Infinity", D3.Format("").Invoke(double.NegativeInfinity));
    }
}
