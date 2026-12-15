// Port of d3-color/test/hsl-test.js
using static D3Net.Tests.ColorAsserts;

namespace D3Net.Tests;

public class ColorHslTest
{
    private const double NaN = double.NaN;

    // it("hsl(…) returns an instance of hsl and color")
    [Fact]
    public void HslReturnsAnInstanceOfHslAndColor()
    {
        object c = D3.Hsl(120, 0.4, 0.5);
        Assert.True(c is Hsl);
        Assert.True(c is Color);
    }

    // it("hsl(…) exposes h, s, and l channel values and opacity")
    [Fact]
    public void HslExposesHSAndLChannelValuesAndOpacity()
    {
        AssertHslEqual(D3.Hsl("#abc"), 210, 0.25, 0.7333333, 1);
        AssertHslEqual(D3.Hsl("hsla(60, 100%, 20%, 0.4)"), 60, 1, 0.2, 0.4);
    }

    // it("hsl.toString() converts to RGB and formats as rgb(…) or rgba(…)")
    [Fact]
    public void HslToStringConvertsToRgbAndFormatsAsRgbOrRgba()
    {
        Assert.Equal("rgb(171, 205, 239)", D3.Hsl("#abcdef") + "");
        Assert.Equal("rgb(255, 228, 181)", D3.Hsl("moccasin") + "");
        Assert.Equal("rgb(102, 102, 0)", D3.Hsl("hsl(60, 100%, 20%)") + "");
        Assert.Equal("rgba(102, 102, 0, 0.4)", D3.Hsl("hsla(60, 100%, 20%, 0.4)") + "");
        Assert.Equal("rgb(12, 34, 56)", D3.Hsl("rgb(12, 34, 56)") + "");
        Assert.Equal("rgb(12, 34, 56)", D3.Hsl(D3.Rgb(12, 34, 56)) + "");
        Assert.Equal("rgb(102, 102, 0)", D3.Hsl(D3.Hsl(60, 1, 0.2)) + "");
        Assert.Equal("rgba(102, 102, 0, 0.4)", D3.Hsl(D3.Hsl(60, 1, 0.2, 0.4)) + "");
    }

    // it("hsl.formatRgb() formats as rgb(…) or rgba(…)")
    [Fact]
    public void HslFormatRgbFormatsAsRgbOrRgba()
    {
        Assert.Equal("rgb(171, 205, 239)", D3.Hsl("#abcdef").FormatRgb());
        Assert.Equal("rgb(102, 102, 0)", D3.Hsl("hsl(60, 100%, 20%)").FormatRgb());
        Assert.Equal("rgba(31, 87, 143, 0.4)", D3.Hsl("rgba(12%, 34%, 56%, 0.4)").FormatRgb());
        Assert.Equal("rgba(102, 102, 0, 0.4)", D3.Hsl("hsla(60, 100%, 20%, 0.4)").FormatRgb());
    }

    // it("hsl.formatHsl() formats as hsl(…) or hsla(…)")
    [Fact]
    public void HslFormatHslFormatsAsHslOrHsla()
    {
        Assert.Equal("hsl(210, 68%, 80.3921568627451%)", D3.Hsl("#abcdef").FormatHsl());
        Assert.Equal("hsl(60, 100%, 20%)", D3.Hsl("hsl(60, 100%, 20%)").FormatHsl());
        Assert.Equal("hsla(210, 64.70588235294117%, 34%, 0.4)", D3.Hsl("rgba(12%, 34%, 56%, 0.4)").FormatHsl());
        Assert.Equal("hsla(60, 100%, 20%, 0.4)", D3.Hsl("hsla(60, 100%, 20%, 0.4)").FormatHsl());
    }

    // it("hsl.formatHsl() clamps to the expected range")
    [Fact]
    public void HslFormatHslClampsToTheExpectedRange()
    {
        Assert.Equal("hsl(180, 0%, 0%)", D3.Hsl(180, -100, -50).FormatHsl());
        Assert.Equal("hsl(180, 100%, 100%)", D3.Hsl(180, 150, 200).FormatHsl());
        Assert.Equal("hsl(270, 100%, 100%)", D3.Hsl(-90, 50, 50).FormatHsl());
        Assert.Equal("hsl(60, 100%, 100%)", D3.Hsl(420, 50, 50).FormatHsl());
    }

    // it("hsl.formatHex() formats as #rrggbb")
    [Fact]
    public void HslFormatHexFormatsAsRrggbb()
    {
        Assert.Equal("#abcdef", D3.Hsl("#abcdef").FormatHex());
        Assert.Equal("#666600", D3.Hsl("hsl(60, 100%, 20%)").FormatHex());
        Assert.Equal("#1f578f", D3.Hsl("rgba(12%, 34%, 56%, 0.4)").FormatHex());
        Assert.Equal("#666600", D3.Hsl("hsla(60, 100%, 20%, 0.4)").FormatHex());
    }

    // it("hsl.toString() reflects h, s and l channel values and opacity")
    [Fact]
    public void HslToStringReflectsHSAndLChannelValuesAndOpacity()
    {
        var c = D3.Hsl("#abc");
        c.H += 10; c.S += 0.01; c.L -= 0.01; c.Opacity = 0.4;
        Assert.Equal("rgba(166, 178, 203, 0.4)", c + "");
    }

    // it("hsl.toString() treats undefined channel values as 0")
    [Fact]
    public void HslToStringTreatsUndefinedChannelValuesAs0()
    {
        Assert.Equal("rgb(0, 0, 0)", D3.Hsl("invalid") + "");
        Assert.Equal("rgb(0, 0, 0)", D3.Hsl("#000") + "");
        Assert.Equal("rgb(204, 204, 204)", D3.Hsl("#ccc") + "");
        Assert.Equal("rgb(255, 255, 255)", D3.Hsl("#fff") + "");
        Assert.Equal("rgb(102, 102, 102)", D3.Hsl(NaN, 0.5, 0.4) + ""); // equivalent to hsl(*, 0, 0.4)
        Assert.Equal("rgb(102, 102, 102)", D3.Hsl(120, NaN, 0.4) + "");
        Assert.Equal("rgb(102, 102, 102)", D3.Hsl(NaN, NaN, 0.4) + "");
        Assert.Equal("rgb(0, 0, 0)", D3.Hsl(120, 0.5, NaN) + ""); // equivalent to hsl(120, 0.5, 0)
    }

    // it("hsl.toString() treats undefined opacity as 1")
    [Fact]
    public void HslToStringTreatsUndefinedOpacityAs1()
    {
        var c = D3.Hsl("#abc");
        c.Opacity = NaN;
        Assert.Equal("rgb(170, 187, 204)", c + "");
    }

    // it("hsl(h, s, l) does not wrap hue to [0,360)")
    [Fact]
    public void HslHSLDoesNotWrapHueTo0360()
    {
        AssertHslEqual(D3.Hsl(-10, 0.4, 0.5), -10, 0.4, 0.5, 1);
        AssertHslEqual(D3.Hsl(0, 0.4, 0.5), 0, 0.4, 0.5, 1);
        AssertHslEqual(D3.Hsl(360, 0.4, 0.5), 360, 0.4, 0.5, 1);
        AssertHslEqual(D3.Hsl(370, 0.4, 0.5), 370, 0.4, 0.5, 1);
    }

    // it("hsl(h, s, l) does not clamp s and l channel values to [0,1]")
    [Fact]
    public void HslHSLDoesNotClampSAndLChannelValuesTo01()
    {
        AssertHslEqual(D3.Hsl(120, -0.1, 0.5), 120, -0.1, 0.5, 1);
        AssertHslEqual(D3.Hsl(120, 1.1, 0.5), 120, 1.1, 0.5, 1);
        AssertHslEqual(D3.Hsl(120, 0.2, -0.1), 120, 0.2, -0.1, 1);
        AssertHslEqual(D3.Hsl(120, 0.2, 1.1), 120, 0.2, 1.1, 1);
    }

    // it("hsl(h, s, l).clamp() clamps channel values")
    [Fact]
    public void HslHSLClampClampsChannelValues()
    {
        AssertHslEqual(D3.Hsl(120, -0.1, -0.2).Clamp(), 120, 0, 0, 1);
        AssertHslEqual(D3.Hsl(120, 1.1, 1.2).Clamp(), 120, 1, 1, 1);
        AssertHslEqual(D3.Hsl(120, 2.1, 2.2).Clamp(), 120, 1, 1, 1);
        AssertHslEqual(D3.Hsl(420, -0.1, -0.2).Clamp(), 60, 0, 0, 1);
        AssertHslEqual(D3.Hsl(-420, -0.1, -0.2).Clamp(), 300, 0, 0, 1);
        Assert.Equal(1, D3.Hsl(-420, -0.1, -0.2, NaN).Clamp().Opacity);
        Assert.Equal(0.5, D3.Hsl(-420, -0.1, -0.2, 0.5).Clamp().Opacity);
        Assert.Equal(0, D3.Hsl(-420, -0.1, -0.2, -1).Clamp().Opacity);
        Assert.Equal(1, D3.Hsl(-420, -0.1, -0.2, 2).Clamp().Opacity);
    }

    // it("hsl(h, s, l, opacity) does not clamp opacity to [0,1]")
    [Fact]
    public void HslHSLOpacityDoesNotClampOpacityTo01()
    {
        AssertHslEqual(D3.Hsl(120, 0.1, 0.5, -0.2), 120, 0.1, 0.5, -0.2);
        AssertHslEqual(D3.Hsl(120, 0.9, 0.5, 1.2), 120, 0.9, 0.5, 1.2);
    }

    // it("hsl(h, s, l) coerces channel values to numbers")
    [Fact]
    public void HslHSLCoercesChannelValuesToNumbers()
    {
        AssertHslEqual(D3.Hsl("120", ".4", ".5"), 120, 0.4, 0.5, 1);
    }

    // it("hsl(h, s, l, opacity) coerces opacity to number")
    [Fact]
    public void HslHSLOpacityCoercesOpacityToNumber()
    {
        AssertHslEqual(D3.Hsl(120, 0.1, 0.5, "0.2"), 120, 0.1, 0.5, 0.2);
        AssertHslEqual(D3.Hsl(120, 0.9, 0.5, "0.9"), 120, 0.9, 0.5, 0.9);
    }

    // it("hsl(h, s, l) allows undefined channel values")
    [Fact]
    public void HslHSLAllowsUndefinedChannelValues()
    {
        AssertHslEqual(D3.Hsl(null, NaN, "foo"), NaN, NaN, NaN, 1);
        AssertHslEqual(D3.Hsl(null, 0.4, 0.5), NaN, 0.4, 0.5, 1);
        AssertHslEqual(D3.Hsl(42, null, 0.5), 42, NaN, 0.5, 1);
        AssertHslEqual(D3.Hsl(42, 0.4, null), 42, 0.4, NaN, 1);
    }

    // it("hsl(h, s, l, opacity) converts undefined opacity to 1")
    [Fact]
    public void HslHSLOpacityConvertsUndefinedOpacityTo1()
    {
        AssertHslEqual(D3.Hsl(10, 0.2, 0.3, null), 10, 0.2, 0.3, 1);
        AssertHslEqual(D3.Hsl(10, 0.2, 0.3, null), 10, 0.2, 0.3, 1); // JS: hsl(10, 0.2, 0.3, undefined)
    }

    // it("hsl(h, s, l) preserves explicit hue, even for grays")
    [Fact]
    public void HslHSLPreservesExplicitHueEvenForGrays()
    {
        AssertHslEqual(D3.Hsl(0, 0, 0), 0, 0, 0, 1);
        AssertHslEqual(D3.Hsl(42, 0, 0.5), 42, 0, 0.5, 1);
        AssertHslEqual(D3.Hsl(118, 0, 1), 118, 0, 1, 1);
    }

    // it("hsl(h, s, l) preserves explicit saturation, even for white or black")
    [Fact]
    public void HslHSLPreservesExplicitSaturationEvenForWhiteOrBlack()
    {
        AssertHslEqual(D3.Hsl(0, 0, 0), 0, 0, 0, 1);
        AssertHslEqual(D3.Hsl(0, 0.18, 0), 0, 0.18, 0, 1);
        AssertHslEqual(D3.Hsl(0, 0.42, 1), 0, 0.42, 1, 1);
        AssertHslEqual(D3.Hsl(0, 1, 1), 0, 1, 1, 1);
    }

    // it("hsl(format) parses the specified format and converts to HSL")
    [Fact]
    public void HslFormatParsesTheSpecifiedFormatAndConvertsToHsl()
    {
        AssertHslEqual(D3.Hsl("#abcdef"), 210, 0.68, 0.8039215, 1);
        AssertHslEqual(D3.Hsl("#abc"), 210, 0.25, 0.733333333, 1);
        AssertHslEqual(D3.Hsl("rgb(12, 34, 56)"), 210, 0.647058, 0.1333333, 1);
        AssertHslEqual(D3.Hsl("rgb(12%, 34%, 56%)"), 210, 0.647058, 0.34, 1);
        AssertHslEqual(D3.Hsl("hsl(60,100%,20%)"), 60, 1, 0.2, 1);
        AssertHslEqual(D3.Hsl("hsla(60,100%,20%,0.4)"), 60, 1, 0.2, 0.4);
        AssertHslEqual(D3.Hsl("aliceblue"), 208, 1, 0.9705882, 1);
        AssertHslEqual(D3.Hsl("transparent"), NaN, NaN, NaN, 0);
    }

    // it("hsl(format) ignores the hue if the saturation is <= 0")
    [Fact]
    public void HslFormatIgnoresTheHueIfTheSaturationIsLessThanOrEqualTo0()
    {
        AssertHslEqual(D3.Hsl("hsl(120,0%,20%)"), NaN, 0, 0.2, 1);
        AssertHslEqual(D3.Hsl("hsl(120,-10%,20%)"), NaN, -0.1, 0.2, 1);
    }

    // it("hsl(format) ignores the hue and saturation if the lightness is <= 0 or >= 1")
    [Fact]
    public void HslFormatIgnoresTheHueAndSaturationIfTheLightnessIsLessThanOrEqualTo0OrGreaterThanOrEqualTo1()
    {
        AssertHslEqual(D3.Hsl("hsl(120,20%,-10%)"), NaN, NaN, -0.1, 1);
        AssertHslEqual(D3.Hsl("hsl(120,20%,0%)"), NaN, NaN, 0.0, 1);
        AssertHslEqual(D3.Hsl("hsl(120,20%,100%)"), NaN, NaN, 1.0, 1);
        AssertHslEqual(D3.Hsl("hsl(120,20%,120%)"), NaN, NaN, 1.2, 1);
    }

    // it("hsl(format) ignores all channels if the alpha is <= 0")
    [Fact]
    public void HslFormatIgnoresAllChannelsIfTheAlphaIsLessThanOrEqualTo0()
    {
        AssertHslEqual(D3.Hsl("hsla(120,20%,10%,0)"), NaN, NaN, NaN, 0);
        AssertHslEqual(D3.Hsl("hsla(120,20%,10%,-0.1)"), NaN, NaN, NaN, -0.1);
    }

    // it("hsl(format) does not lose precision when parsing HSL formats")
    [Fact]
    public void HslFormatDoesNotLosePrecisionWhenParsingHslFormats()
    {
        AssertHslEqual(D3.Hsl("hsl(325,50%,40%)"), 325, 0.5, 0.4, 1);
    }

    // it("hsl(format) returns undefined channel values for unknown formats")
    [Fact]
    public void HslFormatReturnsUndefinedChannelValuesForUnknownFormats()
    {
        AssertHslEqual(D3.Hsl("invalid"), NaN, NaN, NaN, NaN);
    }

    // it("hsl(hsl) copies an HSL color")
    [Fact]
    public void HslHslCopiesAnHslColor()
    {
        var c1 = D3.Hsl("hsla(120,30%,50%,0.4)");
        var c2 = D3.Hsl(c1);
        AssertHslEqual(c1, 120, 0.3, 0.5, 0.4);
        c1.H = c1.S = c1.L = c1.Opacity = 0;
        AssertHslEqual(c1, 0, 0, 0, 0);
        AssertHslEqual(c2, 120, 0.3, 0.5, 0.4);
    }

    // it("hsl(rgb) converts from RGB")
    [Fact]
    public void HslRgbConvertsFromRgb()
    {
        AssertHslEqual(D3.Hsl(D3.Rgb(255, 0, 0, 0.4)), 0, 1, 0.5, 0.4);
    }

    // it("hsl(color) returns undefined hue and zero saturation for grays (but not white and black)")
    [Fact]
    public void HslColorReturnsUndefinedHueAndZeroSaturationForGraysButNotWhiteAndBlack()
    {
        AssertHslEqual(D3.Hsl("gray"), NaN, 0, 0.5019608, 1);
        AssertHslEqual(D3.Hsl("#ccc"), NaN, 0, 0.8, 1);
        AssertHslEqual(D3.Hsl(D3.Rgb("gray")), NaN, 0, 0.5019608, 1);
    }

    // it("hsl(color) returns undefined hue and saturation for black and white")
    [Fact]
    public void HslColorReturnsUndefinedHueAndSaturationForBlackAndWhite()
    {
        AssertHslEqual(D3.Hsl("black"), NaN, NaN, 0, 1);
        AssertHslEqual(D3.Hsl("#000"), NaN, NaN, 0, 1);
        AssertHslEqual(D3.Hsl("white"), NaN, NaN, 1, 1);
        AssertHslEqual(D3.Hsl("#fff"), NaN, NaN, 1, 1);
        AssertHslEqual(D3.Hsl(D3.Rgb("#fff")), NaN, NaN, 1, 1);
    }

    // it("hsl(color) converts from another colorspace via rgb()")
    [Fact]
    public void HslColorConvertsFromAnotherColorspaceViaRgb()
    {
        AssertHslEqual(D3.Hsl(new ColorTestColor()), 210, 0.6470588, 0.1333334, 0.4);
    }

    // it("hsl.displayable() returns true if the color is within the RGB gamut and the opacity is in [0,1]")
    [Fact]
    public void HslDisplayableReturnsTrueIfTheColorIsWithinTheRgbGamutAndTheOpacityIsIn01()
    {
        Assert.True(D3.Hsl("white").Displayable());
        Assert.True(D3.Hsl("red").Displayable());
        Assert.True(D3.Hsl("black").Displayable());
        Assert.False(D3.Hsl("invalid").Displayable());
        Assert.True(D3.Hsl(NaN, NaN, 1).Displayable());
        Assert.False(D3.Hsl(NaN, NaN, 1.5).Displayable());
        Assert.False(D3.Hsl(120, -0.5, 0).Displayable());
        Assert.False(D3.Hsl(120, 1.5, 0).Displayable());
        Assert.True(D3.Hsl(0, 1, 1, 0).Displayable());
        Assert.True(D3.Hsl(0, 1, 1, 1).Displayable());
        Assert.False(D3.Hsl(0, 1, 1, -0.2).Displayable());
        Assert.False(D3.Hsl(0, 1, 1, 1.2).Displayable());
    }

    // it("hsl.brighter(k) returns a brighter color if k > 0")
    [Fact]
    public void HslBrighterKReturnsABrighterColorIfKGreaterThan0()
    {
        var c = D3.Hsl("rgba(165, 42, 42, 0.4)");
        AssertHslEqual(c.Brighter(0.5), 0, 0.5942028, 0.4851222, 0.4);
        AssertHslEqual(c.Brighter(1), 0, 0.5942028, 0.5798319, 0.4);
        AssertHslEqual(c.Brighter(2), 0, 0.5942028, 0.8283313, 0.4);
    }

    // it("hsl.brighter(k) returns a copy")
    [Fact]
    public void HslBrighterKReturnsACopy()
    {
        var c1 = D3.Hsl("rgba(70, 130, 180, 0.4)");
        var c2 = c1.Brighter(1);
        AssertHslEqual(c1, 207.272727, 0.44, 0.4901961, 0.4);
        AssertHslEqual(c2, 207.272727, 0.44, 0.7002801, 0.4);
    }

    // it("hsl.brighter() is equivalent to hsl.brighter(1)")
    [Fact]
    public void HslBrighterIsEquivalentToHslBrighter1()
    {
        var c1 = D3.Hsl("rgba(70, 130, 180, 0.4)");
        var c2 = c1.Brighter();
        var c3 = c1.Brighter(1);
        AssertHslEqual(c2, c3.H, c3.S, c3.L, 0.4);
    }

    // it("hsl.brighter(k) is equivalent to hsl.darker(-k)")
    [Fact]
    public void HslBrighterKIsEquivalentToHslDarkerMinusK()
    {
        var c1 = D3.Hsl("rgba(70, 130, 180, 0.4)");
        var c2 = c1.Brighter(1.5);
        var c3 = c1.Darker(-1.5);
        AssertHslEqual(c2, c3.H, c3.S, c3.L, 0.4);
    }

    // it("hsl(\"black\").brighter() still returns black")
    [Fact]
    public void HslBlackBrighterStillReturnsBlack()
    {
        var c1 = D3.Hsl("black");
        var c2 = c1.Brighter(1);
        AssertHslEqual(c1, NaN, NaN, 0, 1);
        AssertHslEqual(c2, NaN, NaN, 0, 1);
    }

    // it("hsl.darker(k) returns a darker color if k > 0")
    [Fact]
    public void HslDarkerKReturnsADarkerColorIfKGreaterThan0()
    {
        var c = D3.Hsl("rgba(165, 42, 42, 0.4)");
        AssertHslEqual(c.Darker(0.5), 0, 0.5942029, 0.3395855, 0.4);
        AssertHslEqual(c.Darker(1), 0, 0.5942029, 0.2841176, 0.4);
        AssertHslEqual(c.Darker(2), 0, 0.5942029, 0.1988823, 0.4);
    }

    // it("hsl.darker(k) returns a copy")
    [Fact]
    public void HslDarkerKReturnsACopy()
    {
        var c1 = D3.Hsl("rgba(70, 130, 180, 0.4)");
        var c2 = c1.Darker(1);
        AssertHslEqual(c1, 207.272727, 0.44, 0.4901961, 0.4);
        AssertHslEqual(c2, 207.272727, 0.44, 0.3431373, 0.4);
    }

    // it("hsl.darker() is equivalent to hsl.darker(1)")
    [Fact]
    public void HslDarkerIsEquivalentToHslDarker1()
    {
        var c1 = D3.Hsl("rgba(70, 130, 180, 0.4)");
        var c2 = c1.Darker();
        var c3 = c1.Darker(1);
        AssertHslEqual(c2, c3.H, c3.S, c3.L, 0.4);
    }

    // it("hsl.darker(k) is equivalent to hsl.brighter(-k)")
    [Fact]
    public void HslDarkerKIsEquivalentToHslBrighterMinusK()
    {
        var c1 = D3.Hsl("rgba(70, 130, 180, 0.4)");
        var c2 = c1.Darker(1.5);
        var c3 = c1.Brighter(-1.5);
        AssertHslEqual(c2, c3.H, c3.S, c3.L, 0.4);
    }

    // it("hsl.rgb() converts to RGB")
    [Fact]
    public void HslRgbConvertsToRgb()
    {
        var c = D3.Hsl(120, 0.3, 0.5, 0.4);
        AssertRgbApproxEqual(c.Rgb(), 89, 166, 89, 0.4);
    }

    // it("hsl.copy(…) returns a new hsl with the specified channel values")
    [Fact]
    public void HslCopyReturnsANewHslWithTheSpecifiedChannelValues()
    {
        var c = D3.Hsl(120, 0.3, 0.5, 0.4);
        Assert.True(c.Copy() is Hsl);
        Assert.Equal("hsla(120, 30%, 50%, 0.4)", c.Copy().FormatHsl());
        Assert.Equal("hsl(120, 30%, 50%)", c.Copy(opacity: 1).FormatHsl());
        Assert.Equal("hsla(20, 30%, 50%, 0.4)", c.Copy(h: 20).FormatHsl());
        Assert.Equal("hsla(20, 40%, 50%, 0.4)", c.Copy(h: 20, s: 0.4).FormatHsl());
    }
}
