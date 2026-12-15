// Port of d3-format/test/format-type-g-test.js
namespace D3Net.Tests;

public class FormatTypeGTest
{
    // it("format(\"g\") can output general notation")
    [Fact]
    public void FormatGCanOutputGeneralNotation()
    {
        Assert.Equal("0.05", D3.Format(".1g").Invoke(0.049));
        Assert.Equal("0.5", D3.Format(".1g").Invoke(0.49));
        Assert.Equal("0.45", D3.Format(".2g").Invoke(0.449));
        Assert.Equal("0.445", D3.Format(".3g").Invoke(0.4449));
        Assert.Equal("0.44445", D3.Format(".5g").Invoke(0.444449));
        Assert.Equal("1e+2", D3.Format(".1g").Invoke(100));
        Assert.Equal("1.0e+2", D3.Format(".2g").Invoke(100));
        Assert.Equal("100", D3.Format(".3g").Invoke(100));
        Assert.Equal("100.00", D3.Format(".5g").Invoke(100));
        Assert.Equal("100.20", D3.Format(".5g").Invoke(100.2));
        Assert.Equal("0.0020", D3.Format(".2g").Invoke(0.002));
    }

    // it("format(\",g\") can group thousands with general notation")
    [Fact]
    public void FormatGCanGroupThousandsWithGeneralNotation()
    {
        var f = D3.Format(",.12g");
        Assert.Equal("0.00000000000", f.Invoke(0));
        Assert.Equal("42.0000000000", f.Invoke(42));
        Assert.Equal("42,000,000.0000", f.Invoke(42000000));
        Assert.Equal("420,000,000.000", f.Invoke(420000000));
        Assert.Equal("\u22124.00000000000", f.Invoke(-4));
        Assert.Equal("\u221242.0000000000", f.Invoke(-42));
        Assert.Equal("\u22124,200,000.00000", f.Invoke(-4200000));
        Assert.Equal("\u221242,000,000.0000", f.Invoke(-42000000));
    }
}
