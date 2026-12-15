// Port of d3-format/test/format-type-e-test.js
namespace D3Net.Tests;

public class FormatTypeETest
{
    // it("format(\"e\") can output exponent notation")
    [Fact]
    public void FormatECanOutputExponentNotation()
    {
        var f = D3.Format("e");
        Assert.Equal("0.000000e+0", f.Invoke(0));
        Assert.Equal("4.200000e+1", f.Invoke(42));
        Assert.Equal("4.200000e+7", f.Invoke(42000000));
        Assert.Equal("4.200000e+8", f.Invoke(420000000));
        Assert.Equal("\u22124.000000e+0", f.Invoke(-4));
        Assert.Equal("\u22124.200000e+1", f.Invoke(-42));
        Assert.Equal("\u22124.200000e+6", f.Invoke(-4200000));
        Assert.Equal("\u22124.200000e+7", f.Invoke(-42000000));
        Assert.Equal("4e+1", D3.Format(".0e").Invoke(42));
        Assert.Equal("4.200e+1", D3.Format(".3e").Invoke(42));
    }

    // it("format(\"e\") can format negative zero as zero")
    [Fact]
    public void FormatECanFormatNegativeZeroAsZero()
    {
        Assert.Equal("0.000000e+0", D3.Format("1e").Invoke(-0.0));
        Assert.Equal("\u22121.000000e-12", D3.Format("1e").Invoke(-1e-12));
    }

    // it("format(\",e\") does not group Infinity")
    [Fact]
    public void FormatEDoesNotGroupInfinity()
    {
        Assert.Equal("Infinity", D3.Format(",e").Invoke(double.PositiveInfinity));
    }

    // it("format(\".3e\") can format negative infinity")
    [Fact]
    public void Format3eCanFormatNegativeInfinity()
    {
        Assert.Equal("\u2212Infinity", D3.Format(".3e").Invoke(double.NegativeInfinity));
    }
}
