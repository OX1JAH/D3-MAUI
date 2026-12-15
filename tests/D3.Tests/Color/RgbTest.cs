// Port of d3-color/test/rgb-test.js
using static D3Net.Tests.ColorAsserts;

namespace D3Net.Tests;

public class ColorRgbTest
{
    private const double NaN = double.NaN;

    // it("rgb(…) returns an instance of rgb and color")
    [Fact]
    public void RgbReturnsAnInstanceOfRgbAndColor()
    {
        object c = D3.Rgb(70, 130, 180);
        Assert.True(c is Rgb);
        Assert.True(c is Color);
    }

    // it("rgb(…) exposes r, g and b channel values and opacity")
    [Fact]
    public void RgbExposesRGAndBChannelValuesAndOpacity()
    {
        AssertRgbApproxEqual(D3.Rgb("#abc"), 170, 187, 204, 1);
        AssertRgbApproxEqual(D3.Rgb("rgba(170, 187, 204, 0.4)"), 170, 187, 204, 0.4);
    }

    // it("rgb.toString() formats as rgb(…) or rgba(…)")
    [Fact]
    public void RgbToStringFormatsAsRgbOrRgba()
    {
        Assert.Equal("rgb(171, 205, 239)", D3.Rgb("#abcdef") + "");
        Assert.Equal("rgb(255, 228, 181)", D3.Rgb("moccasin") + "");
        Assert.Equal("rgb(102, 102, 0)", D3.Rgb("hsl(60, 100%, 20%)") + "");
        Assert.Equal("rgb(12, 34, 56)", D3.Rgb("rgb(12, 34, 56)") + "");
        Assert.Equal("rgb(12, 34, 56)", D3.Rgb(D3.Rgb(12, 34, 56)) + "");
        Assert.Equal("rgb(102, 102, 0)", D3.Rgb(D3.Hsl(60, 1, 0.2)) + "");
        Assert.Equal("rgba(12, 34, 56, 0.4)", D3.Rgb("rgba(12, 34, 56, 0.4)") + "");
        Assert.Equal("rgba(31, 87, 143, 0.4)", D3.Rgb("rgba(12%, 34%, 56%, 0.4)") + "");
        Assert.Equal("rgba(102, 102, 0, 0.4)", D3.Rgb("hsla(60, 100%, 20%, 0.4)") + "");
    }

    // it("rgb.formatRgb() formats as rgb(…) or rgba(…)")
    [Fact]
    public void RgbFormatRgbFormatsAsRgbOrRgba()
    {
        Assert.Equal("rgb(171, 205, 239)", D3.Rgb("#abcdef").FormatRgb());
        Assert.Equal("rgb(102, 102, 0)", D3.Rgb("hsl(60, 100%, 20%)").FormatRgb());
        Assert.Equal("rgba(31, 87, 143, 0.4)", D3.Rgb("rgba(12%, 34%, 56%, 0.4)").FormatRgb());
        Assert.Equal("rgba(102, 102, 0, 0.4)", D3.Rgb("hsla(60, 100%, 20%, 0.4)").FormatRgb());
    }

    // it("rgb.formatHsl() formats as hsl(…) or hsla(…)")
    [Fact]
    public void RgbFormatHslFormatsAsHslOrHsla()
    {
        Assert.Equal("hsl(210, 68%, 80.3921568627451%)", D3.Rgb("#abcdef").FormatHsl());
        Assert.Equal("hsl(60, 100%, 20%)", D3.Rgb("hsl(60, 100%, 20%)").FormatHsl());
        Assert.Equal("hsla(210, 64.70588235294117%, 34%, 0.4)", D3.Rgb("rgba(12%, 34%, 56%, 0.4)").FormatHsl());
        Assert.Equal("hsla(60, 100%, 20%, 0.4)", D3.Rgb("hsla(60, 100%, 20%, 0.4)").FormatHsl());
    }

    // it("rgb.formatHex() formats as #rrggbb")
    [Fact]
    public void RgbFormatHexFormatsAsRrggbb()
    {
        Assert.Equal("#abcdef", D3.Rgb("#abcdef").FormatHex());
        Assert.Equal("#666600", D3.Rgb("hsl(60, 100%, 20%)").FormatHex());
        Assert.Equal("#1f578f", D3.Rgb("rgba(12%, 34%, 56%, 0.4)").FormatHex());
        Assert.Equal("#666600", D3.Rgb("hsla(60, 100%, 20%, 0.4)").FormatHex());
    }

    // it("rgb.formatHex8() formats as #rrggbbaa")
    [Fact]
    public void RgbFormatHex8FormatsAsRrggbbaa()
    {
        Assert.Equal("#abcdefff", D3.Rgb("#abcdef").FormatHex8());
        Assert.Equal("#666600ff", D3.Rgb("hsl(60, 100%, 20%)").FormatHex8());
        Assert.Equal("#1f578f66", D3.Rgb("rgba(12%, 34%, 56%, 0.4)").FormatHex8());
        Assert.Equal("#66660066", D3.Rgb("hsla(60, 100%, 20%, 0.4)").FormatHex8());
    }

    // it("rgb.hex() is an alias for rgb.formatHex()")
    // JS compares the prototype functions by identity (color.prototype.hex === color.prototype.formatHex); the
    // closest typed equivalent checks that Hex() gives FormatHex()'s result, through Color and through Rgb.
    [Fact]
    public void RgbHexIsAnAliasForRgbFormatHex()
    {
        Color color = D3.Hsl("hsla(60, 100%, 20%, 0.4)");
        Assert.Equal(color.FormatHex(), color.Hex());
        var rgb = D3.Rgb("rgba(12%, 34%, 56%, 0.4)");
        Assert.Equal(rgb.FormatHex(), rgb.Hex());
    }

    // it("rgb.toString() reflects r, g and b channel values and opacity")
    [Fact]
    public void RgbToStringReflectsRGAndBChannelValuesAndOpacity()
    {
        var c = D3.Rgb("#abc");
        ++c.R; ++c.G; ++c.B; c.Opacity = 0.5;
        Assert.Equal("rgba(171, 188, 205, 0.5)", c + "");
    }

    // it("rgb.toString() treats undefined channel values as 0")
    [Fact]
    public void RgbToStringTreatsUndefinedChannelValuesAs0()
    {
        Assert.Equal("rgb(0, 0, 0)", D3.Rgb("invalid") + "");
        Assert.Equal("rgb(0, 12, 34)", D3.Rgb(NaN, 12, 34) + "");
    }

    // it("rgb.toString() treats undefined opacity as 1")
    [Fact]
    public void RgbToStringTreatsUndefinedOpacityAs1()
    {
        var c = D3.Rgb("#abc");
        ++c.R; ++c.G; ++c.B; c.Opacity = NaN;
        Assert.Equal("rgb(171, 188, 205)", c + "");
    }

    // it("rgb.toString() clamps r, g, b and opacity channel values")
    [Fact]
    public void RgbToStringClampsRGBAndOpacityChannelValues()
    {
        Assert.Equal("rgb(0, 2, 3)", D3.Rgb(-1, 2, 3) + "");
        Assert.Equal("rgb(2, 0, 3)", D3.Rgb(2, -1, 3) + "");
        Assert.Equal("rgb(2, 3, 0)", D3.Rgb(2, 3, -1) + "");
        Assert.Equal("rgba(2, 3, 0, 0)", D3.Rgb(2, 3, -1, -0.2) + "");
        Assert.Equal("rgb(2, 3, 0)", D3.Rgb(2, 3, -1, 1.2) + "");
    }

    // it("rgb.toString() rounds r, g and b channel values")
    [Fact]
    public void RgbToStringRoundsRGAndBChannelValues()
    {
        Assert.Equal("rgb(1, 2, 3)", D3.Rgb(0.5, 2.0, 3.0) + "");
        Assert.Equal("rgb(2, 1, 3)", D3.Rgb(2.0, 0.5, 3.0) + "");
        Assert.Equal("rgb(2, 3, 1)", D3.Rgb(2.0, 3.0, 0.5) + "");
    }

    // it("rgb(r, g, b) does not round channel values")
    [Fact]
    public void RgbRGBDoesNotRoundChannelValues()
    {
        AssertRgbEqual(D3.Rgb(1.2, 2.6, 42.9), 1.2, 2.6, 42.9, 1);
    }

    // it("rgb(r, g, b) does not clamp channel values")
    [Fact]
    public void RgbRGBDoesNotClampChannelValues()
    {
        AssertRgbApproxEqual(D3.Rgb(-10, -20, -30), -10, -20, -30, 1);
        AssertRgbApproxEqual(D3.Rgb(300, 400, 500), 300, 400, 500, 1);
    }

    // it("rgb(r, g, b).clamp() rounds and clamps channel values")
    [Fact]
    public void RgbRGBClampRoundsAndClampsChannelValues()
    {
        AssertRgbApproxEqual(D3.Rgb(-10, -20, -30).Clamp(), 0, 0, 0, 1);
        AssertRgbApproxEqual(D3.Rgb(10.5, 20.5, 30.5).Clamp(), 11, 21, 31, 1);
        AssertRgbApproxEqual(D3.Rgb(300, 400, 500).Clamp(), 255, 255, 255, 1);
        Assert.Equal(0, D3.Rgb(10.5, 20.5, 30.5, -1).Clamp().Opacity);
        Assert.Equal(0.5, D3.Rgb(10.5, 20.5, 30.5, 0.5).Clamp().Opacity);
        Assert.Equal(1, D3.Rgb(10.5, 20.5, 30.5, 2).Clamp().Opacity);
        Assert.Equal(1, D3.Rgb(10.5, 20.5, 30.5, NaN).Clamp().Opacity);
    }

    // it("rgb(r, g, b, opacity) does not clamp opacity")
    [Fact]
    public void RgbRGBOpacityDoesNotClampOpacity()
    {
        AssertRgbApproxEqual(D3.Rgb(-10, -20, -30, -0.2), -10, -20, -30, -0.2);
        AssertRgbApproxEqual(D3.Rgb(300, 400, 500, 1.2), 300, 400, 500, 1.2);
    }

    // it("rgb(r, g, b) coerces channel values to numbers")
    [Fact]
    public void RgbRGBCoercesChannelValuesToNumbers()
    {
        AssertRgbApproxEqual(D3.Rgb("12", "34", "56"), 12, 34, 56, 1);
        // JS: rgb(null, null, null) -> +null = 0. A C# null channel stands for JS undefined (NaN), so JS null is
        // coerced explicitly here, as JS does (+null).
        AssertRgbApproxEqual(D3.Rgb(Js.ToNumber((object?)null), Js.ToNumber((object?)null), Js.ToNumber((object?)null)), 0, 0, 0, 1);
    }

    // it("rgb(r, g, b, opacity) coerces opacity to number")
    [Fact]
    public void RgbRGBOpacityCoercesOpacityToNumber()
    {
        AssertRgbEqual(D3.Rgb(-10, -20, -30, "-0.2"), -10, -20, -30, -0.2);
        AssertRgbEqual(D3.Rgb(300, 400, 500, "1.2"), 300, 400, 500, 1.2);
    }

    // it("rgb(r, g, b) allows undefined channel values")
    [Fact]
    public void RgbRGBAllowsUndefinedChannelValues()
    {
        AssertRgbApproxEqual(D3.Rgb(null, NaN, "foo"), NaN, NaN, NaN, 1);
        AssertRgbApproxEqual(D3.Rgb(null, 42, 56), NaN, 42, 56, 1);
        AssertRgbApproxEqual(D3.Rgb(42, null, 56), 42, NaN, 56, 1);
        AssertRgbApproxEqual(D3.Rgb(42, 56, null), 42, 56, NaN, 1);
    }

    // it("rgb(r, g, b, opacity) converts undefined opacity to 1")
    [Fact]
    public void RgbRGBOpacityConvertsUndefinedOpacityTo1()
    {
        AssertRgbApproxEqual(D3.Rgb(10, 20, 30, null), 10, 20, 30, 1);
        AssertRgbApproxEqual(D3.Rgb(10, 20, 30, null), 10, 20, 30, 1); // JS: rgb(10, 20, 30, undefined)
    }

    // it("rgb(format) parses the specified format and converts to RGB")
    [Fact]
    public void RgbFormatParsesTheSpecifiedFormatAndConvertsToRgb()
    {
        AssertRgbApproxEqual(D3.Rgb("#abcdef"), 171, 205, 239, 1);
        AssertRgbApproxEqual(D3.Rgb("#abc"), 170, 187, 204, 1);
        AssertRgbApproxEqual(D3.Rgb("rgb(12, 34, 56)"), 12, 34, 56, 1);
        AssertRgbApproxEqual(D3.Rgb("rgb(12%, 34%, 56%)"), 31, 87, 143, 1);
        AssertRgbApproxEqual(D3.Rgb("hsl(60,100%,20%)"), 102, 102, 0, 1);
        AssertRgbApproxEqual(D3.Rgb("aliceblue"), 240, 248, 255, 1);
        AssertRgbApproxEqual(D3.Rgb("hsla(60,100%,20%,0.4)"), 102, 102, 0, 0.4);
    }

    // it("rgb(format) ignores all channels if the alpha is <= 0")
    [Fact]
    public void RgbFormatIgnoresAllChannelsIfTheAlphaIsLessThanOrEqualTo0()
    {
        AssertRgbApproxEqual(D3.Rgb("rgba(12,34,45,0)"), NaN, NaN, NaN, 0);
        AssertRgbApproxEqual(D3.Rgb("rgba(12,34,45,-0.1)"), NaN, NaN, NaN, -0.1);
    }

    // it("rgb(format) returns undefined channel values for unknown formats")
    [Fact]
    public void RgbFormatReturnsUndefinedChannelValuesForUnknownFormats()
    {
        AssertRgbApproxEqual(D3.Rgb("invalid"), NaN, NaN, NaN, NaN);
    }

    // it("rgb(rgb) copies an RGB color")
    [Fact]
    public void RgbRgbCopiesAnRgbColor()
    {
        var c1 = D3.Rgb("rgba(70, 130, 180, 0.4)");
        var c2 = D3.Rgb(c1);
        AssertRgbApproxEqual(c1, 70, 130, 180, 0.4);
        c1.R = c1.G = c1.B = c1.Opacity = 0;
        AssertRgbApproxEqual(c1, 0, 0, 0, 0);
        AssertRgbApproxEqual(c2, 70, 130, 180, 0.4);
    }

    // it("rgb(hsl) converts from HSL")
    [Fact]
    public void RgbHslConvertsFromHsl()
    {
        AssertRgbApproxEqual(D3.Rgb(D3.Hsl(0, 1, 0.5)), 255, 0, 0, 1);
        AssertRgbApproxEqual(D3.Rgb(D3.Hsl(0, 1, 0.5, 0.4)), 255, 0, 0, 0.4);
    }

    // it("rgb(color) converts from another colorspace via rgb()")
    [Fact]
    public void RgbColorConvertsFromAnotherColorspaceViaRgb()
    {
        AssertRgbApproxEqual(D3.Rgb(new ColorTestColor()), 12, 34, 56, 0.4);
    }

    // it("rgb.displayable() returns true if the color is within the RGB gamut and opacity is in [0,1]")
    [Fact]
    public void RgbDisplayableReturnsTrueIfTheColorIsWithinTheRgbGamutAndOpacityIsIn01()
    {
        Assert.True(D3.Rgb("white").Displayable());
        Assert.True(D3.Rgb("red").Displayable());
        Assert.True(D3.Rgb("black").Displayable());
        Assert.False(D3.Rgb("invalid").Displayable());
        Assert.False(D3.Rgb(-1, 0, 0).Displayable());
        Assert.False(D3.Rgb(0, -1, 0).Displayable());
        Assert.False(D3.Rgb(0, 0, -1).Displayable());
        Assert.False(D3.Rgb(256, 0, 0).Displayable());
        Assert.False(D3.Rgb(0, 256, 0).Displayable());
        Assert.False(D3.Rgb(0, 0, 256).Displayable());
        Assert.True(D3.Rgb(0, 0, 255, 0).Displayable());
        Assert.False(D3.Rgb(0, 0, 255, 1.2).Displayable());
        Assert.False(D3.Rgb(0, 0, 255, -0.2).Displayable());
    }

    // it("rgb.brighter(k) returns a brighter color if k > 0")
    [Fact]
    public void RgbBrighterKReturnsABrighterColorIfKGreaterThan0()
    {
        var c = D3.Rgb("rgba(165, 42, 42, 0.4)");
        AssertRgbApproxEqual(c.Brighter(0.5), 197, 50, 50, 0.4);
        AssertRgbApproxEqual(c.Brighter(1), 236, 60, 60, 0.4);
        AssertRgbApproxEqual(c.Brighter(2), 337, 86, 86, 0.4);
    }

    // it("rgb.brighter(k) returns a copy")
    [Fact]
    public void RgbBrighterKReturnsACopy()
    {
        var c1 = D3.Rgb("rgba(70, 130, 180, 0.4)");
        var c2 = c1.Brighter(1);
        AssertRgbApproxEqual(c1, 70, 130, 180, 0.4);
        AssertRgbApproxEqual(c2, 100, 186, 257, 0.4);
    }

    // it("rgb.brighter() is equivalent to rgb.brighter(1)")
    [Fact]
    public void RgbBrighterIsEquivalentToRgbBrighter1()
    {
        var c1 = D3.Rgb("rgba(70, 130, 180, 0.4)");
        var c2 = c1.Brighter();
        var c3 = c1.Brighter(1);
        AssertRgbApproxEqual(c2, c3.R, c3.G, c3.B, 0.4);
    }

    // it("rgb.brighter(k) is equivalent to rgb.darker(-k)")
    [Fact]
    public void RgbBrighterKIsEquivalentToRgbDarkerMinusK()
    {
        var c1 = D3.Rgb("rgba(70, 130, 180, 0.4)");
        var c2 = c1.Brighter(1.5);
        var c3 = c1.Darker(-1.5);
        AssertRgbApproxEqual(c2, c3.R, c3.G, c3.B, 0.4);
    }

    // it("rgb(\"black\").brighter() still returns black")
    [Fact]
    public void RgbBlackBrighterStillReturnsBlack()
    {
        var c1 = D3.Rgb("black");
        var c2 = c1.Brighter(1);
        AssertRgbApproxEqual(c1, 0, 0, 0, 1);
        AssertRgbApproxEqual(c2, 0, 0, 0, 1);
    }

    // it("rgb.darker(k) returns a darker color if k > 0")
    [Fact]
    public void RgbDarkerKReturnsADarkerColorIfKGreaterThan0()
    {
        var c = D3.Rgb("rgba(165, 42, 42, 0.4)");
        AssertRgbApproxEqual(c.Darker(0.5), 138, 35, 35, 0.4);
        AssertRgbApproxEqual(c.Darker(1), 115, 29, 29, 0.4);
        AssertRgbApproxEqual(c.Darker(2), 81, 21, 21, 0.4);
    }

    // it("rgb.darker(k) returns a copy")
    [Fact]
    public void RgbDarkerKReturnsACopy()
    {
        var c1 = D3.Rgb("rgba(70, 130, 180, 0.4)");
        var c2 = c1.Darker(1);
        AssertRgbApproxEqual(c1, 70, 130, 180, 0.4);
        AssertRgbApproxEqual(c2, 49, 91, 126, 0.4);
    }

    // it("rgb.darker() is equivalent to rgb.darker(1)")
    [Fact]
    public void RgbDarkerIsEquivalentToRgbDarker1()
    {
        var c1 = D3.Rgb("rgba(70, 130, 180, 0.4)");
        var c2 = c1.Darker();
        var c3 = c1.Darker(1);
        AssertRgbApproxEqual(c2, c3.R, c3.G, c3.B, 0.4);
    }

    // it("rgb.darker(k) is equivalent to rgb.brighter(-k)")
    [Fact]
    public void RgbDarkerKIsEquivalentToRgbBrighterMinusK()
    {
        var c1 = D3.Rgb("rgba(70, 130, 180, 0.4)");
        var c2 = c1.Darker(1.5);
        var c3 = c1.Brighter(-1.5);
        AssertRgbApproxEqual(c2, c3.R, c3.G, c3.B, 0.4);
    }

    // it("rgb.rgb() returns this")
    [Fact]
    public void RgbRgbReturnsThis()
    {
        var c = D3.Rgb(70, 130, 180);
        Assert.Same(c, c.Rgb());
    }

    // it("rgb.copy(…) returns a new rgb with the specified channel values")
    [Fact]
    public void RgbCopyReturnsANewRgbWithTheSpecifiedChannelValues()
    {
        var c = D3.Rgb(70, 130, 180);
        Assert.True(c.Copy() is Rgb);
        Assert.Equal("rgb(70, 130, 180)", c.Copy() + "");
        Assert.Equal("rgba(70, 130, 180, 0.2)", c.Copy(opacity: 0.2) + "");
        Assert.Equal("rgb(20, 130, 180)", c.Copy(r: 20) + "");
        Assert.Equal("rgb(20, 40, 180)", c.Copy(r: 20, g: 40) + "");
    }
}
