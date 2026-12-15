// Port of d3-color/test/hcl-test.js
using static D3Net.Tests.ColorAsserts;

namespace D3Net.Tests;

public class ColorHclTest
{
    private const double NaN = double.NaN;

    // it("hcl(…) returns an instance of hcl and color")
    [Fact]
    public void HclReturnsAnInstanceOfHclAndColor()
    {
        object c = D3.Hcl(120, 40, 50);
        Assert.True(c is Hcl);
        Assert.True(c is Color);
    }

    // it("hcl(…) exposes h, c, and l channel values")
    [Fact]
    public void HclExposesHCAndLChannelValues()
    {
        AssertHclEqual(D3.Hcl("#abc"), 252.37145234745182, 11.223567114593477, 74.96879980931759, 1);
    }

    // it("hcl(…) returns defined hue and undefined chroma for black and white")
    [Fact]
    public void HclReturnsDefinedHueAndUndefinedChromaForBlackAndWhite()
    {
        AssertHclEqual(D3.Hcl("black"), NaN, NaN, 0, 1);
        AssertHclEqual(D3.Hcl("#000"), NaN, NaN, 0, 1);
        AssertHclEqual(D3.Hcl(D3.Lab("#000")), NaN, NaN, 0, 1);
        AssertHclEqual(D3.Hcl("white"), NaN, NaN, 100, 1);
        AssertHclEqual(D3.Hcl("#fff"), NaN, NaN, 100, 1);
        AssertHclEqual(D3.Hcl(D3.Lab("#fff")), NaN, NaN, 100, 1);
    }

    // it("hcl(…) returns undefined hue and zero chroma for gray")
    [Fact]
    public void HclReturnsUndefinedHueAndZeroChromaForGray()
    {
        AssertHclEqual(D3.Hcl("gray"), NaN, 0, 53.585013, 1);
        AssertHclEqual(D3.Hcl(D3.Lab("gray")), NaN, 0, 53.585013, 1);
    }

    // it("hcl.toString() converts to RGB and formats as hexadecimal")
    [Fact]
    public void HclToStringConvertsToRgbAndFormatsAsHexadecimal()
    {
        Assert.Equal("rgb(171, 205, 239)", D3.Hcl("#abcdef") + "");
        Assert.Equal("rgb(255, 228, 181)", D3.Hcl("moccasin") + "");
        Assert.Equal("rgb(102, 102, 0)", D3.Hcl("hsl(60, 100%, 20%)") + "");
        Assert.Equal("rgb(12, 34, 56)", D3.Hcl("rgb(12, 34, 56)") + "");
        Assert.Equal("rgb(12, 34, 56)", D3.Hcl(D3.Rgb(12, 34, 56)) + "");
        Assert.Equal("rgb(102, 102, 0)", D3.Hcl(D3.Hsl(60, 1, 0.2)) + "");
    }

    // it("hcl.toString() reflects h, c and l channel values")
    [Fact]
    public void HclToStringReflectsHCAndLChannelValues()
    {
        var c = D3.Hcl("#abc");
        c.H += 10; c.C += 1; c.L -= 1;
        Assert.Equal("rgb(170, 183, 204)", c + "");
    }

    // it("hcl.toString() treats undefined opacity as 1")
    [Fact]
    public void HclToStringTreatsUndefinedOpacityAs1()
    {
        var c = D3.Hcl("#abc");
        c.Opacity = NaN;
        Assert.Equal("rgb(170, 187, 204)", c + "");
    }

    // it("hcl.toString() treats undefined channel values as 0")
    [Fact]
    public void HclToStringTreatsUndefinedChannelValuesAs0()
    {
        Assert.Equal("rgb(0, 0, 0)", D3.Hcl("invalid") + "");
        Assert.Equal("rgb(0, 0, 0)", D3.Hcl("#000") + "");
        Assert.Equal("rgb(204, 204, 204)", D3.Hcl("#ccc") + "");
        Assert.Equal("rgb(255, 255, 255)", D3.Hcl("#fff") + "");
        Assert.Equal("rgb(94, 94, 94)", D3.Hcl(NaN, 20, 40) + ""); // equivalent to hcl(*, *, 40)
        Assert.Equal("rgb(94, 94, 94)", D3.Hcl(120, NaN, 40) + "");
        Assert.Equal("rgb(94, 94, 94)", D3.Hcl(0, NaN, 40) + "");
        Assert.Equal("rgb(0, 0, 0)", D3.Hcl(120, 50, NaN) + ""); // equivalent to hcl(*, *, 0)
        Assert.Equal("rgb(0, 0, 0)", D3.Hcl(0, 50, NaN) + "");
        Assert.Equal("rgb(0, 0, 0)", D3.Hcl(120, 0, NaN) + "");
    }

    // it("hcl(yellow) is displayable")
    [Fact]
    public void HclYellowIsDisplayable()
    {
        Assert.True(D3.Hcl("yellow").Displayable());
        Assert.Equal("rgb(255, 255, 0)", D3.Hcl("yellow") + "");
    }

    // it("hcl(h, c, l) does not wrap hue to [0,360)")
    [Fact]
    public void HclHCLDoesNotWrapHueTo0360()
    {
        AssertHclEqual(D3.Hcl(-10, 40, 50), -10, 40, 50, 1);
        AssertHclEqual(D3.Hcl(0, 40, 50), 0, 40, 50, 1);
        AssertHclEqual(D3.Hcl(360, 40, 50), 360, 40, 50, 1);
        AssertHclEqual(D3.Hcl(370, 40, 50), 370, 40, 50, 1);
    }

    // it("hcl(h, c, l) does not clamp l channel value")
    [Fact]
    public void HclHCLDoesNotClampLChannelValue()
    {
        AssertHclEqual(D3.Hcl(120, 20, -10), 120, 20, -10, 1);
        AssertHclEqual(D3.Hcl(120, 20, 0), 120, 20, 0, 1);
        AssertHclEqual(D3.Hcl(120, 20, 100), 120, 20, 100, 1);
        AssertHclEqual(D3.Hcl(120, 20, 110), 120, 20, 110, 1);
    }

    // it("hcl(h, c, l, opacity) does not clamp opacity to [0,1]")
    [Fact]
    public void HclHCLOpacityDoesNotClampOpacityTo01()
    {
        AssertHclEqual(D3.Hcl(120, 20, 100, -0.2), 120, 20, 100, -0.2);
        AssertHclEqual(D3.Hcl(120, 20, 110, 1.2), 120, 20, 110, 1.2);
    }

    // it("hcl(h, c, l) coerces channel values to numbers")
    [Fact]
    public void HclHCLCoercesChannelValuesToNumbers()
    {
        AssertHclEqual(D3.Hcl("120", "40", "50"), 120, 40, 50, 1);
    }

    // it("hcl(h, c, l, opacity) coerces opacity to number")
    [Fact]
    public void HclHCLOpacityCoercesOpacityToNumber()
    {
        AssertHclEqual(D3.Hcl(120, 40, 50, "0.2"), 120, 40, 50, 0.2);
    }

    // it("hcl(h, c, l) allows undefined channel values")
    [Fact]
    public void HclHCLAllowsUndefinedChannelValues()
    {
        AssertHclEqual(D3.Hcl(null, NaN, "foo"), NaN, NaN, NaN, 1);
        AssertHclEqual(D3.Hcl(null, 40, 50), NaN, 40, 50, 1);
        AssertHclEqual(D3.Hcl(42, null, 50), 42, NaN, 50, 1);
        AssertHclEqual(D3.Hcl(42, 40, null), 42, 40, NaN, 1);
    }

    // it("hcl(h, c, l, opacity) converts undefined opacity to 1")
    [Fact]
    public void HclHCLOpacityConvertsUndefinedOpacityTo1()
    {
        AssertHclEqual(D3.Hcl(10, 20, 30, null), 10, 20, 30, 1);
        AssertHclEqual(D3.Hcl(10, 20, 30, null), 10, 20, 30, 1); // JS: hcl(10, 20, 30, undefined)
    }

    // it("hcl(format) parses the specified format and converts to HCL")
    [Fact]
    public void HclFormatParsesTheSpecifiedFormatAndConvertsToHcl()
    {
        AssertHclEqual(D3.Hcl("#abcdef"), 254.0079700170605, 21.62257586147983, 80.77135418262527, 1);
        AssertHclEqual(D3.Hcl("#abc"), 252.37145234745182, 11.223567114593477, 74.96879980931759, 1);
        AssertHclEqual(D3.Hcl("rgb(12, 34, 56)"), 262.8292023352897, 17.30347233219686, 12.404844123471648, 1);
        AssertHclEqual(D3.Hcl("rgb(12%, 34%, 56%)"), 266.117653326772, 37.03612078188506, 35.48300043476593, 1);
        AssertHclEqual(D3.Hcl("rgba(12%, 34%, 56%, 0.4)"), 266.117653326772, 37.03612078188506, 35.48300043476593, 0.4);
        AssertHclEqual(D3.Hcl("hsl(60,100%,20%)"), 99.57458688693686, 48.327323183108916, 41.97125732118659, 1);
        AssertHclEqual(D3.Hcl("hsla(60,100%,20%,0.4)"), 99.57458688693686, 48.327323183108916, 41.97125732118659, 0.4);
        AssertHclEqual(D3.Hcl("aliceblue"), 247.7353849904697, 4.681732046417135, 97.12294991108756, 1);
    }

    // it("hcl(format) returns undefined channel values for unknown formats")
    [Fact]
    public void HclFormatReturnsUndefinedChannelValuesForUnknownFormats()
    {
        AssertHclEqual(D3.Hcl("invalid"), NaN, NaN, NaN, NaN);
    }

    // it("hcl(hcl) copies an HCL color")
    [Fact]
    public void HclHclCopiesAnHclColor()
    {
        var c1 = D3.Hcl(120, 30, 50, 0.4);
        var c2 = D3.Hcl(c1);
        AssertHclEqual(c1, 120, 30, 50, 0.4);
        c1.H = c1.C = c1.L = c1.Opacity = 0;
        AssertHclEqual(c1, 0, 0, 0, 0);
        AssertHclEqual(c2, 120, 30, 50, 0.4);
    }

    // it("hcl(lab) returns h = NaN if a and b are zero")
    [Fact]
    public void HclLabReturnsHNaNIfAAndBAreZero()
    {
        AssertHclEqual(D3.Hcl(D3.Lab(0, 0, 0)), NaN, NaN, 0, 1);
        AssertHclEqual(D3.Hcl(D3.Lab(50, 0, 0)), NaN, 0, 50, 1);
        AssertHclEqual(D3.Hcl(D3.Lab(100, 0, 0)), NaN, NaN, 100, 1);
        AssertHclEqual(D3.Hcl(D3.Lab(0, 10, 0)), 0, 10, 0, 1);
        AssertHclEqual(D3.Hcl(D3.Lab(50, 10, 0)), 0, 10, 50, 1);
        AssertHclEqual(D3.Hcl(D3.Lab(100, 10, 0)), 0, 10, 100, 1);
        AssertHclEqual(D3.Hcl(D3.Lab(0, 0, 10)), 90, 10, 0, 1);
        AssertHclEqual(D3.Hcl(D3.Lab(50, 0, 10)), 90, 10, 50, 1);
        AssertHclEqual(D3.Hcl(D3.Lab(100, 0, 10)), 90, 10, 100, 1);
    }

    // it("hcl(rgb) converts from RGB")
    [Fact]
    public void HclRgbConvertsFromRgb()
    {
        AssertHclEqual(D3.Hcl(D3.Rgb(255, 0, 0, 0.4)), 40.85261277607024, 106.83899941284552, 54.29173376861782, 0.4);
    }

    // it("hcl(color) converts from another colorspace via rgb()")
    [Fact]
    public void HclColorConvertsFromAnotherColorspaceViaRgb()
    {
        AssertHclEqual(D3.Hcl(new ColorTestColor()), 262.8292023352897, 17.30347233219686, 12.404844123471648, 0.4);
    }

    // it("hcl.brighter(k) returns a brighter color if k > 0")
    [Fact]
    public void HclBrighterKReturnsABrighterColorIfKGreaterThan0()
    {
        var c = D3.Hcl("rgba(165, 42, 42, 0.4)");
        AssertHclEqual(c.Brighter(0.5), 32.28342524928155, 59.60231039142763, 47.149667346714935, 0.4);
        AssertHclEqual(c.Brighter(1), 32.28342524928155, 59.60231039142763, 56.149667346714935, 0.4);
        AssertHclEqual(c.Brighter(2), 32.28342524928155, 59.60231039142763, 74.14966734671493, 0.4);
    }

    // it("hcl.brighter(k) returns a copy")
    [Fact]
    public void HclBrighterKReturnsACopy()
    {
        var c1 = D3.Hcl("rgba(70, 130, 180, 0.4)");
        var c2 = c1.Brighter(1);
        AssertHclEqual(c1, 255.71009124439382, 33.88100417355615, 51.98624890550498, 0.4);
        AssertHclEqual(c2, 255.71009124439382, 33.88100417355615, 69.98624890550498, 0.4);
    }

    // it("hcl.brighter() is equivalent to hcl.brighter(1)")
    [Fact]
    public void HclBrighterIsEquivalentToHclBrighter1()
    {
        var c1 = D3.Hcl("rgba(70, 130, 180, 0.4)");
        var c2 = c1.Brighter();
        var c3 = c1.Brighter(1);
        AssertHclEqual(c2, c3.H, c3.C, c3.L, 0.4);
    }

    // it("hcl.brighter(k) is equivalent to hcl.darker(-k)")
    [Fact]
    public void HclBrighterKIsEquivalentToHclDarkerMinusK()
    {
        var c1 = D3.Hcl("rgba(70, 130, 180, 0.4)");
        var c2 = c1.Brighter(1.5);
        var c3 = c1.Darker(-1.5);
        AssertHclEqual(c2, c3.H, c3.C, c3.L, 0.4);
    }

    // it("hcl.darker(k) returns a darker color if k > 0")
    [Fact]
    public void HclDarkerKReturnsADarkerColorIfKGreaterThan0()
    {
        var c = D3.Hcl("rgba(165, 42, 42, 0.4)");
        AssertHclEqual(c.Darker(0.5), 32.28342524928155, 59.60231039142763, 29.149667346714935, 0.4);
        AssertHclEqual(c.Darker(1), 32.28342524928155, 59.60231039142763, 20.149667346714935, 0.4);
        AssertHclEqual(c.Darker(2), 32.28342524928155, 59.60231039142763, 2.149667346714935, 0.4);
    }

    // it("hcl.darker(k) returns a copy")
    [Fact]
    public void HclDarkerKReturnsACopy()
    {
        var c1 = D3.Hcl("rgba(70, 130, 180, 0.4)");
        var c2 = c1.Darker(1);
        AssertHclEqual(c1, 255.71009124439382, 33.88100417355615, 51.98624890550498, 0.4);
        AssertHclEqual(c2, 255.71009124439382, 33.88100417355615, 33.98624890550498, 0.4);
    }

    // it("hcl.darker() is equivalent to hcl.darker(1)")
    [Fact]
    public void HclDarkerIsEquivalentToHclDarker1()
    {
        var c1 = D3.Hcl("rgba(70, 130, 180, 0.4)");
        var c2 = c1.Darker();
        var c3 = c1.Darker(1);
        AssertHclEqual(c2, c3.H, c3.C, c3.L, 0.4);
    }

    // it("hcl.darker(k) is equivalent to hcl.brighter(-k)")
    [Fact]
    public void HclDarkerKIsEquivalentToHclBrighterMinusK()
    {
        var c1 = D3.Hcl("rgba(70, 130, 180, 0.4)");
        var c2 = c1.Darker(1.5);
        var c3 = c1.Brighter(-1.5);
        AssertHclEqual(c2, c3.H, c3.C, c3.L, 0.4);
    }

    // it("hcl.rgb() converts to RGB")
    [Fact]
    public void HclRgbConvertsToRgb()
    {
        var c = D3.Hcl(120, 30, 50, 0.4);
        AssertRgbApproxEqual(c.Rgb(), 105, 126, 73, 0.4);
    }
}
