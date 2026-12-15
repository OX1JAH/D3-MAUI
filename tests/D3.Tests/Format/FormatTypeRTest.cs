// Port of d3-format/test/format-type-r-test.js
namespace D3Net.Tests;

public class FormatTypeRTest
{
    // it("format(\"r\") can round to significant digits")
    [Fact]
    public void FormatRCanRoundToSignificantDigits()
    {
        Assert.Equal("0.05", D3.Format(".1r").Invoke(0.049));
        Assert.Equal("\u22120.05", D3.Format(".1r").Invoke(-0.049));
        Assert.Equal("0.5", D3.Format(".1r").Invoke(0.49));
        Assert.Equal("\u22120.5", D3.Format(".1r").Invoke(-0.49));
        Assert.Equal("0.45", D3.Format(".2r").Invoke(0.449));
        Assert.Equal("0.445", D3.Format(".3r").Invoke(0.4449));
        Assert.Equal("1.00", D3.Format(".3r").Invoke(1.00));
        Assert.Equal("1.00", D3.Format(".3r").Invoke(0.9995));
        Assert.Equal("0.44445", D3.Format(".5r").Invoke(0.444449));
        Assert.Equal("123.450", D3.Format("r").Invoke(123.45));
        Assert.Equal("100", D3.Format(".1r").Invoke(123.45));
        Assert.Equal("120", D3.Format(".2r").Invoke(123.45));
        Assert.Equal("123", D3.Format(".3r").Invoke(123.45));
        Assert.Equal("123.5", D3.Format(".4r").Invoke(123.45));
        Assert.Equal("123.45", D3.Format(".5r").Invoke(123.45));
        Assert.Equal("123.450", D3.Format(".6r").Invoke(123.45));
        Assert.Equal("0.9", D3.Format(".1r").Invoke(.9));
        Assert.Equal("0.09", D3.Format(".1r").Invoke(.09));
        Assert.Equal("0.9", D3.Format(".1r").Invoke(.949));
        Assert.Equal("0.09", D3.Format(".1r").Invoke(.0949));
        Assert.Equal("0.00000001", D3.Format(".1r").Invoke(.0000000129));
        Assert.Equal("0.000000013", D3.Format(".2r").Invoke(.0000000129));
        Assert.Equal("0.0000000013", D3.Format(".2r").Invoke(.00000000129));
        Assert.Equal("0.00000000129", D3.Format(".3r").Invoke(.00000000129));
        Assert.Equal("0.000000001290", D3.Format(".4r").Invoke(.00000000129));
        Assert.Equal("0.9999999999", D3.Format(".10r").Invoke(.9999999999));
        Assert.Equal("0.999999999999999", D3.Format(".15r").Invoke(.999999999999999));
    }

    // it("format(\"r\") can round zero")
    [Fact]
    public void FormatRCanRoundZero()
    {
        Assert.Equal("0", D3.Format(".2r").Invoke(0));
        Assert.Equal("0", D3.Format(".1r").Invoke(0));
        Assert.Equal("0", D3.Format("r").Invoke(0));
    }

    // it("format(\"r\") can round very small numbers")
    [Fact]
    public void FormatRCanRoundVerySmallNumbers()
    {
        var f = D3.Format(".2r");
        Assert.Equal("0.00000000000000000000010", f.Invoke(1e-22));
    }
}
