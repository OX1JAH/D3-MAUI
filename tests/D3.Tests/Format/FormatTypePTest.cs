// Port of d3-format/test/format-type-p-test.js
namespace D3Net.Tests;

public class FormatTypePTest
{
    // it("format(\"p\") can output a percentage")
    [Fact]
    public void FormatPCanOutputAPercentage()
    {
        var f = D3.Format("p");
        Assert.Equal("0.123000%", f.Invoke(.00123));
        Assert.Equal("1.23000%", f.Invoke(.0123));
        Assert.Equal("12.3000%", f.Invoke(.123));
        Assert.Equal("23.4000%", f.Invoke(.234));
        Assert.Equal("123.000%", f.Invoke(1.23));
        Assert.Equal("\u22120.123000%", f.Invoke(-.00123));
        Assert.Equal("\u22121.23000%", f.Invoke(-.0123));
        Assert.Equal("\u221212.3000%", f.Invoke(-.123));
        Assert.Equal("\u2212123.000%", f.Invoke(-1.23));
    }

    // it("format(\"+p\") can output a percentage with rounding and sign")
    [Fact]
    public void FormatPCanOutputAPercentageWithRoundingAndSign()
    {
        var f = D3.Format("+.2p");
        Assert.Equal("+0.12%", f.Invoke(.00123));
        Assert.Equal("+1.2%", f.Invoke(.0123));
        Assert.Equal("+12%", f.Invoke(.123));
        Assert.Equal("+120%", f.Invoke(1.23));
        Assert.Equal("\u22120.12%", f.Invoke(-.00123));
        Assert.Equal("\u22121.2%", f.Invoke(-.0123));
        Assert.Equal("\u221212%", f.Invoke(-.123));
        Assert.Equal("\u2212120%", f.Invoke(-1.23));
    }
}
