// Port of d3-format/test/format-trim-test.js
namespace D3Net.Tests;

public class FormatTrimTest
{
    // it("format(\"~r\") trims insignificant zeros")
    [Fact]
    public void FormatRTrimsInsignificantZeros()
    {
        var f = D3.Format("~r");
        Assert.Equal("1", f.Invoke(1));
        Assert.Equal("0.1", f.Invoke(0.1));
        Assert.Equal("0.01", f.Invoke(0.01));
        Assert.Equal("10.0001", f.Invoke(10.0001));
        Assert.Equal("123.45", f.Invoke(123.45));
        Assert.Equal("123.456", f.Invoke(123.456));
        Assert.Equal("123.457", f.Invoke(123.4567));
        Assert.Equal("0.000009", f.Invoke(0.000009));
        Assert.Equal("0.0000009", f.Invoke(0.0000009));
        Assert.Equal("0.00000009", f.Invoke(0.00000009));
        Assert.Equal("0.111119", f.Invoke(0.111119));
        Assert.Equal("0.111112", f.Invoke(0.1111119));
        Assert.Equal("0.111111", f.Invoke(0.11111119));
    }

    // it("format(\"~e\") trims insignificant zeros")
    [Fact]
    public void FormatETrimsInsignificantZeros()
    {
        var f = D3.Format("~e");
        Assert.Equal("0e+0", f.Invoke(0));
        Assert.Equal("4.2e+1", f.Invoke(42));
        Assert.Equal("4.2e+7", f.Invoke(42000000));
        Assert.Equal("4.2e-2", f.Invoke(0.042));
        Assert.Equal("\u22124e+0", f.Invoke(-4));
        Assert.Equal("\u22124.2e+1", f.Invoke(-42));
        Assert.Equal("4.2e+10", f.Invoke(42000000000));
        Assert.Equal("4.2e-10", f.Invoke(0.00000000042));
    }

    // it("format(\".4~e\") trims insignificant zeros")
    [Fact]
    public void Format4ETrimsInsignificantZeros()
    {
        var f = D3.Format(".4~e");
        Assert.Equal("1.2345e-10", f.Invoke(0.00000000012345));
        Assert.Equal("1.234e-10", f.Invoke(0.00000000012340));
        Assert.Equal("1.23e-10", f.Invoke(0.00000000012300));
        Assert.Equal("\u22121.2345e-10", f.Invoke(-0.00000000012345));
        Assert.Equal("\u22121.234e-10", f.Invoke(-0.00000000012340));
        Assert.Equal("\u22121.23e-10", f.Invoke(-0.00000000012300));
        Assert.Equal("1.2345e+10", f.Invoke(12345000000));
        Assert.Equal("1.234e+10", f.Invoke(12340000000));
        Assert.Equal("1.23e+10", f.Invoke(12300000000));
        Assert.Equal("\u22121.2345e+10", f.Invoke(-12345000000));
        Assert.Equal("\u22121.234e+10", f.Invoke(-12340000000));
        Assert.Equal("\u22121.23e+10", f.Invoke(-12300000000));
    }

    // it("format(\"~s\") trims insignificant zeros")
    [Fact]
    public void FormatSTrimsInsignificantZeros()
    {
        var f = D3.Format("~s");
        Assert.Equal("0", f.Invoke(0));
        Assert.Equal("1", f.Invoke(1));
        Assert.Equal("10", f.Invoke(10));
        Assert.Equal("100", f.Invoke(100));
        Assert.Equal("999.5", f.Invoke(999.5));
        Assert.Equal("999.5k", f.Invoke(999500));
        Assert.Equal("1k", f.Invoke(1000));
        Assert.Equal("1.4k", f.Invoke(1400));
        Assert.Equal("1.5k", f.Invoke(1500));
        Assert.Equal("1.5005k", f.Invoke(1500.5));
        Assert.Equal("1f", f.Invoke(1e-15));
        Assert.Equal("1p", f.Invoke(1e-12));
        Assert.Equal("1n", f.Invoke(1e-9));
        Assert.Equal("1\u00b5", f.Invoke(1e-6));
        Assert.Equal("1m", f.Invoke(1e-3));
        Assert.Equal("1", f.Invoke(1e0));
        Assert.Equal("1k", f.Invoke(1e3));
        Assert.Equal("1M", f.Invoke(1e6));
        Assert.Equal("1G", f.Invoke(1e9));
        Assert.Equal("1T", f.Invoke(1e12));
        Assert.Equal("1P", f.Invoke(1e15));
    }

    // it("format(\"~%\") trims insignificant zeros")
    [Fact]
    public void FormatPercentTrimsInsignificantZeros()
    {
        var f = D3.Format("~%");
        Assert.Equal("0%", f.Invoke(0));
        Assert.Equal("10%", f.Invoke(0.1));
        Assert.Equal("1%", f.Invoke(0.01));
        Assert.Equal("0.1%", f.Invoke(0.001));
        Assert.Equal("0.01%", f.Invoke(0.0001));
    }

    // it("trimming respects commas")
    [Fact]
    public void TrimmingRespectsCommas()
    {
        var f = D3.Format(",~g");
        Assert.Equal("10,000", f.Invoke(10000.0));
        Assert.Equal("10,000.1", f.Invoke(10000.1));
    }
}
