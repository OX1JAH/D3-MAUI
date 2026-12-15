// Port of d3-color/test/color-test.js
using static D3Net.Tests.ColorAsserts;

namespace D3Net.Tests;

public class ColorColorTest
{
    private const double NaN = double.NaN;

    // it("color(format) parses CSS color names (e.g., \"rebeccapurple\")")
    [Fact]
    public void ColorFormatParsesCssColorNames()
    {
        AssertRgbApproxEqual(D3.Color("moccasin"), 255, 228, 181, 1);
        AssertRgbApproxEqual(D3.Color("aliceblue"), 240, 248, 255, 1);
        AssertRgbApproxEqual(D3.Color("yellow"), 255, 255, 0, 1);
        AssertRgbApproxEqual(D3.Color("moccasin"), 255, 228, 181, 1);
        AssertRgbApproxEqual(D3.Color("aliceblue"), 240, 248, 255, 1);
        AssertRgbApproxEqual(D3.Color("yellow"), 255, 255, 0, 1);
        AssertRgbApproxEqual(D3.Color("rebeccapurple"), 102, 51, 153, 1);
        AssertRgbApproxEqual(D3.Color("transparent"), NaN, NaN, NaN, 0);
    }

    // it("color(format) parses 6-digit hexadecimal (e.g., \"#abcdef\")")
    [Fact]
    public void ColorFormatParses6DigitHexadecimal()
    {
        AssertRgbApproxEqual(D3.Color("#abcdef"), 171, 205, 239, 1);
    }

    // it("color(format) parses 3-digit hexadecimal (e.g., \"#abc\")")
    [Fact]
    public void ColorFormatParses3DigitHexadecimal()
    {
        AssertRgbApproxEqual(D3.Color("#abc"), 170, 187, 204, 1);
    }

    // it("color(format) does not parse 7-digit hexadecimal (e.g., \"#abcdef3\")")
    [Fact]
    public void ColorFormatDoesNotParse7DigitHexadecimal()
    {
        Assert.Null(D3.Color("#abcdef3"));
    }

    // it("color(format) parses 8-digit hexadecimal (e.g., \"#abcdef33\")")
    [Fact]
    public void ColorFormatParses8DigitHexadecimal()
    {
        AssertRgbApproxEqual(D3.Color("#abcdef33"), 171, 205, 239, 0.2);
    }

    // it("color(format) parses 4-digit hexadecimal (e.g., \"#abc3\")")
    [Fact]
    public void ColorFormatParses4DigitHexadecimal()
    {
        AssertRgbApproxEqual(D3.Color("#abc3"), 170, 187, 204, 0.2);
    }

    // it("color(format) parses RGB integer format (e.g., \"rgb(12,34,56)\")")
    [Fact]
    public void ColorFormatParsesRgbIntegerFormat()
    {
        AssertRgbApproxEqual(D3.Color("rgb(12,34,56)"), 12, 34, 56, 1);
    }

    // it("color(format) parses RGBA integer format (e.g., \"rgba(12,34,56,0.4)\")")
    [Fact]
    public void ColorFormatParsesRgbaIntegerFormat()
    {
        AssertRgbApproxEqual(D3.Color("rgba(12,34,56,0.4)"), 12, 34, 56, 0.4);
    }

    // it("color(format) parses RGB percentage format (e.g., \"rgb(12%,34%,56%)\")")
    [Fact]
    public void ColorFormatParsesRgbPercentageFormat()
    {
        AssertRgbApproxEqual(D3.Color("rgb(12%,34%,56%)"), 31, 87, 143, 1);
        AssertRgbEqual(D3.Color("rgb(100%,100%,100%)"), 255, 255, 255, 1);
    }

    // it("color(format) parses RGBA percentage format (e.g., \"rgba(12%,34%,56%,0.4)\")")
    [Fact]
    public void ColorFormatParsesRgbaPercentageFormat()
    {
        AssertRgbApproxEqual(D3.Color("rgba(12%,34%,56%,0.4)"), 31, 87, 143, 0.4);
        AssertRgbEqual(D3.Color("rgba(100%,100%,100%,0.4)"), 255, 255, 255, 0.4);
    }

    // it("color(format) parses HSL format (e.g., \"hsl(60,100%,20%)\")")
    [Fact]
    public void ColorFormatParsesHslFormat()
    {
        AssertHslEqual(D3.Color("hsl(60,100%,20%)"), 60, 1, 0.2, 1);
    }

    // it("color(format) parses HSLA format (e.g., \"hsla(60,100%,20%,0.4)\")")
    [Fact]
    public void ColorFormatParsesHslaFormat()
    {
        AssertHslEqual(D3.Color("hsla(60,100%,20%,0.4)"), 60, 1, 0.2, 0.4);
    }

    // it("color(format) ignores leading and trailing whitespace")
    [Fact]
    public void ColorFormatIgnoresLeadingAndTrailingWhitespace()
    {
        AssertRgbApproxEqual(D3.Color(" aliceblue\t\n"), 240, 248, 255, 1);
        AssertRgbApproxEqual(D3.Color(" #abc\t\n"), 170, 187, 204, 1);
        AssertRgbApproxEqual(D3.Color(" #aabbcc\t\n"), 170, 187, 204, 1);
        AssertRgbApproxEqual(D3.Color(" rgb(120,30,50)\t\n"), 120, 30, 50, 1);
        AssertHslEqual(D3.Color(" hsl(120,30%,50%)\t\n"), 120, 0.3, 0.5, 1);
    }

    // it("color(format) ignores whitespace between numbers")
    [Fact]
    public void ColorFormatIgnoresWhitespaceBetweenNumbers()
    {
        AssertRgbApproxEqual(D3.Color(" rgb( 120 , 30 , 50 ) "), 120, 30, 50, 1);
        AssertHslEqual(D3.Color(" hsl( 120 , 30% , 50% ) "), 120, 0.3, 0.5, 1);
        AssertRgbApproxEqual(D3.Color(" rgba( 12 , 34 , 56 , 0.4 ) "), 12, 34, 56, 0.4);
        AssertRgbApproxEqual(D3.Color(" rgba( 12% , 34% , 56% , 0.4 ) "), 31, 87, 143, 0.4);
        AssertHslEqual(D3.Color(" hsla( 60 , 100% , 20% , 0.4 ) "), 60, 1, 0.2, 0.4);
    }

    // it("color(format) allows number signs")
    [Fact]
    public void ColorFormatAllowsNumberSigns()
    {
        AssertRgbApproxEqual(D3.Color("rgb(+120,+30,+50)"), 120, 30, 50, 1);
        AssertHslEqual(D3.Color("hsl(+120,+30%,+50%)"), 120, 0.3, 0.5, 1);
        AssertRgbApproxEqual(D3.Color("rgb(-120,-30,-50)"), -120, -30, -50, 1);
        AssertHslEqual(D3.Color("hsl(-120,-30%,-50%)"), NaN, NaN, -0.5, 1);
        AssertRgbApproxEqual(D3.Color("rgba(12,34,56,+0.4)"), 12, 34, 56, 0.4);
        AssertRgbApproxEqual(D3.Color("rgba(12,34,56,-0.4)"), NaN, NaN, NaN, -0.4);
        AssertRgbApproxEqual(D3.Color("rgba(12%,34%,56%,+0.4)"), 31, 87, 143, 0.4);
        AssertRgbApproxEqual(D3.Color("rgba(12%,34%,56%,-0.4)"), NaN, NaN, NaN, -0.4);
        AssertHslEqual(D3.Color("hsla(60,100%,20%,+0.4)"), 60, 1, 0.2, 0.4);
        AssertHslEqual(D3.Color("hsla(60,100%,20%,-0.4)"), NaN, NaN, NaN, -0.4);
    }

    // it("color(format) allows decimals for non-integer values")
    [Fact]
    public void ColorFormatAllowsDecimalsForNonIntegerValues()
    {
        AssertRgbApproxEqual(D3.Color("rgb(20.0%,30.4%,51.2%)"), 51, 78, 131, 1);
        AssertHslEqual(D3.Color("hsl(20.0,30.4%,51.2%)"), 20, 0.304, 0.512, 1);
    }

    // it("color(format) allows leading decimal for hue, opacity and percentages")
    [Fact]
    public void ColorFormatAllowsLeadingDecimalForHueOpacityAndPercentages()
    {
        AssertHslEqual(D3.Color("hsl(.9,.3%,.5%)"), 0.9, 0.003, 0.005, 1);
        AssertHslEqual(D3.Color("hsla(.9,.3%,.5%,.5)"), 0.9, 0.003, 0.005, 0.5);
        AssertRgbApproxEqual(D3.Color("rgb(.1%,.2%,.3%)"), 0, 1, 1, 1);
        AssertRgbApproxEqual(D3.Color("rgba(120,30,50,.5)"), 120, 30, 50, 0.5);
    }

    // it("color(format) allows exponential format for hue, opacity and percentages")
    [Fact]
    public void ColorFormatAllowsExponentialFormatForHueOpacityAndPercentages()
    {
        AssertHslEqual(D3.Color("hsl(1e1,2e1%,3e1%)"), 10, 0.2, 0.3, 1);
        AssertHslEqual(D3.Color("hsla(9e-1,3e-1%,5e-1%,5e-1)"), 0.9, 0.003, 0.005, 0.5);
        AssertRgbApproxEqual(D3.Color("rgb(1e-1%,2e-1%,3e-1%)"), 0, 1, 1, 1);
        AssertRgbApproxEqual(D3.Color("rgba(120,30,50,1e-1)"), 120, 30, 50, 0.1);
    }

    // it("color(format) does not allow decimals for integer values")
    [Fact]
    public void ColorFormatDoesNotAllowDecimalsForIntegerValues()
    {
        Assert.Null(D3.Color("rgb(120.5,30,50)"));
    }

    // it("color(format) does not allow empty decimals")
    [Fact]
    public void ColorFormatDoesNotAllowEmptyDecimals()
    {
        Assert.Null(D3.Color("rgb(120.,30,50)"));
        Assert.Null(D3.Color("rgb(120.%,30%,50%)"));
        Assert.Null(D3.Color("rgba(120,30,50,1.)"));
        Assert.Null(D3.Color("rgba(12%,30%,50%,1.)"));
        Assert.Null(D3.Color("hsla(60,100%,20%,1.)"));
    }

    // it("color(format) does not allow made-up names")
    [Fact]
    public void ColorFormatDoesNotAllowMadeUpNames()
    {
        Assert.Null(D3.Color("bostock"));
    }

    // it("color(format) allows achromatic colors")
    [Fact]
    public void ColorFormatAllowsAchromaticColors()
    {
        AssertRgbApproxEqual(D3.Color("rgba(0,0,0,0)"), NaN, NaN, NaN, 0);
        AssertRgbApproxEqual(D3.Color("#0000"), NaN, NaN, NaN, 0);
        AssertRgbApproxEqual(D3.Color("#00000000"), NaN, NaN, NaN, 0);
    }

    // it("color(format) does not allow whitespace before open paren or percent sign")
    [Fact]
    public void ColorFormatDoesNotAllowWhitespaceBeforeOpenParenOrPercentSign()
    {
        Assert.Null(D3.Color("rgb (120,30,50)"));
        Assert.Null(D3.Color("rgb (12%,30%,50%)"));
        Assert.Null(D3.Color("hsl (120,30%,50%)"));
        Assert.Null(D3.Color("hsl(120,30 %,50%)"));
        Assert.Null(D3.Color("rgba (120,30,50,1)"));
        Assert.Null(D3.Color("rgba (12%,30%,50%,1)"));
        Assert.Null(D3.Color("hsla (120,30%,50%,1)"));
    }

    // it("color(format) is case-insensitive")
    [Fact]
    public void ColorFormatIsCaseInsensitive()
    {
        AssertRgbApproxEqual(D3.Color("aLiCeBlUE"), 240, 248, 255, 1);
        AssertRgbApproxEqual(D3.Color("transPARENT"), NaN, NaN, NaN, 0);
        AssertRgbApproxEqual(D3.Color(" #aBc\t\n"), 170, 187, 204, 1);
        AssertRgbApproxEqual(D3.Color(" #aaBBCC\t\n"), 170, 187, 204, 1);
        AssertRgbApproxEqual(D3.Color(" rGB(120,30,50)\t\n"), 120, 30, 50, 1);
        AssertHslEqual(D3.Color(" HSl(120,30%,50%)\t\n"), 120, 0.3, 0.5, 1);
    }

    // it("color(format) returns undefined RGB channel values for unknown formats")
    [Fact]
    public void ColorFormatReturnsUndefinedRgbChannelValuesForUnknownFormats()
    {
        Assert.Null(D3.Color("invalid"));
        Assert.Null(D3.Color("hasOwnProperty"));
        Assert.Null(D3.Color("__proto__"));
        Assert.Null(D3.Color("#ab"));
    }

    // it("color(format).hex() returns a hexadecimal string")
    [Fact]
    public void ColorFormatHexReturnsAHexadecimalString()
    {
        Assert.Equal("#1f578f", D3.Color("rgba(12%,34%,56%,0.4)")!.Hex());
    }
}
