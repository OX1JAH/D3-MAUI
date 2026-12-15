// Port of d3-format/test/format-type-%-test.js
namespace D3Net.Tests;

public class FormatTypePercentTest
{
    // it("format(\"%\") can output a whole percentage")
    [Fact]
    public void FormatPercentCanOutputAWholePercentage()
    {
        var f = D3.Format(".0%");
        Assert.Equal("0%", f.Invoke(0));
        Assert.Equal("4%", f.Invoke(0.042));
        Assert.Equal("42%", f.Invoke(0.42));
        Assert.Equal("420%", f.Invoke(4.2));
        Assert.Equal("\u22124%", f.Invoke(-.042));
        Assert.Equal("\u221242%", f.Invoke(-.42));
        Assert.Equal("\u2212420%", f.Invoke(-4.2));
    }

    // it("format(\".%\") can output a percentage with precision")
    [Fact]
    public void FormatPercentCanOutputAPercentageWithPrecision()
    {
        var f1 = D3.Format(".1%");
        Assert.Equal("23.4%", f1.Invoke(0.234));
        var f2 = D3.Format(".2%");
        Assert.Equal("23.40%", f2.Invoke(0.234));
    }

    // it("format(\"%\") fill respects suffix")
    [Fact]
    public void FormatPercentFillRespectsSuffix()
    {
        Assert.Equal("0000000000000004200%", D3.Format("020.0%").Invoke(42));
        Assert.Equal("               4200%", D3.Format("20.0%").Invoke(42));
    }

    // it("format(\"^%\") align center puts suffix adjacent to number")
    [Fact]
    public void FormatPercentAlignCenterPutsSuffixAdjacentToNumber()
    {
        Assert.Equal("         42%         ", D3.Format("^21.0%").Invoke(0.42));
        Assert.Equal("       42,200%       ", D3.Format("^21,.0%").Invoke(422));
        Assert.Equal("      \u221242,200%       ", D3.Format("^21,.0%").Invoke(-422));
    }
}
