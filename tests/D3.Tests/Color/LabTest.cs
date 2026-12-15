// Port of d3-color/test/lab-test.js
using static D3Net.Tests.ColorAsserts;

namespace D3Net.Tests;

public class ColorLabTest
{
    private const double NaN = double.NaN;

    // it("lab(…) returns an instance of lab and color")
    [Fact]
    public void LabReturnsAnInstanceOfLabAndColor()
    {
        object c = D3.Lab(120, 40, 50);
        Assert.True(c is Lab);
        Assert.True(c is Color);
    }

    // it("lab(…) exposes l, a and b channel values and opacity")
    [Fact]
    public void LabExposesLAAndBChannelValuesAndOpacity()
    {
        AssertLabEqual(D3.Lab("rgba(170, 187, 204, 0.4)"), 74.96879980931759, -3.398998724348956, -10.696507207853333, 0.4);
    }

    // it("lab.toString() converts to RGB and formats as rgb(…) or rgba(…)")
    [Fact]
    public void LabToStringConvertsToRgbAndFormatsAsRgbOrRgba()
    {
        Assert.Equal("rgb(171, 205, 239)", D3.Lab("#abcdef") + "");
        Assert.Equal("rgb(255, 228, 181)", D3.Lab("moccasin") + "");
        Assert.Equal("rgb(102, 102, 0)", D3.Lab("hsl(60, 100%, 20%)") + "");
        Assert.Equal("rgba(102, 102, 0, 0.4)", D3.Lab("hsla(60, 100%, 20%, 0.4)") + "");
        Assert.Equal("rgb(12, 34, 56)", D3.Lab("rgb(12, 34, 56)") + "");
        Assert.Equal("rgb(12, 34, 56)", D3.Lab(D3.Rgb(12, 34, 56)) + "");
        Assert.Equal("rgb(102, 102, 0)", D3.Lab(D3.Hsl(60, 1, 0.2)) + "");
        Assert.Equal("rgba(102, 102, 0, 0.4)", D3.Lab(D3.Hsl(60, 1, 0.2, 0.4)) + "");
    }

    // it("lab.toString() reflects l, a and b channel values and opacity")
    [Fact]
    public void LabToStringReflectsLAAndBChannelValuesAndOpacity()
    {
        var c = D3.Lab("#abc");
        c.L += 10; c.A -= 10; c.B += 10; c.Opacity = 0.4;
        Assert.Equal("rgba(184, 220, 213, 0.4)", c + "");
    }

    // it("lab.toString() treats undefined channel values as 0")
    [Fact]
    public void LabToStringTreatsUndefinedChannelValuesAs0()
    {
        Assert.Equal("rgb(0, 0, 0)", D3.Lab("invalid") + "");
        Assert.Equal("rgb(0, 0, 0)", D3.Lab(NaN, 0, 0) + "");
        Assert.Equal("rgb(119, 119, 119)", D3.Lab(50, NaN, 0) + "");
        Assert.Equal("rgb(119, 119, 119)", D3.Lab(50, 0, NaN) + "");
        Assert.Equal("rgb(119, 119, 119)", D3.Lab(50, NaN, NaN) + "");
    }

    // it("lab.toString() treats undefined opacity as 1")
    [Fact]
    public void LabToStringTreatsUndefinedOpacityAs1()
    {
        var c = D3.Lab("#abc");
        c.Opacity = NaN;
        Assert.Equal("rgb(170, 187, 204)", c + "");
    }

    // it("lab(l, a, b) does not clamp l channel value")
    [Fact]
    public void LabLABDoesNotClampLChannelValue()
    {
        AssertLabEqual(D3.Lab(-10, 1, 2), -10, 1, 2, 1);
        AssertLabEqual(D3.Lab(0, 1, 2), 0, 1, 2, 1);
        AssertLabEqual(D3.Lab(100, 1, 2), 100, 1, 2, 1);
        AssertLabEqual(D3.Lab(110, 1, 2), 110, 1, 2, 1);
    }

    // it("lab(l, a, b, opacity) does not clamp opacity to [0,1]")
    [Fact]
    public void LabLABOpacityDoesNotClampOpacityTo01()
    {
        AssertLabEqual(D3.Lab(50, 10, 20, -0.2), 50, 10, 20, -0.2);
        AssertLabEqual(D3.Lab(50, 10, 20, 1.2), 50, 10, 20, 1.2);
    }

    // it("lab(l, a, b) coerces channel values to numbers")
    [Fact]
    public void LabLABCoercesChannelValuesToNumbers()
    {
        AssertLabEqual(D3.Lab("50", "4", "-5"), 50, 4, -5, 1);
    }

    // it("lab(l, a, b, opacity) coerces opacity to number")
    [Fact]
    public void LabLABOpacityCoercesOpacityToNumber()
    {
        AssertLabEqual(D3.Lab(50, 4, -5, "0.2"), 50, 4, -5, 0.2);
    }

    // it("lab(l, a, b) allows undefined channel values")
    [Fact]
    public void LabLABAllowsUndefinedChannelValues()
    {
        AssertLabEqual(D3.Lab(null, NaN, "foo"), NaN, NaN, NaN, 1);
        AssertLabEqual(D3.Lab(null, 4, -5), NaN, 4, -5, 1);
        AssertLabEqual(D3.Lab(42, null, -5), 42, NaN, -5, 1);
        AssertLabEqual(D3.Lab(42, 4, null), 42, 4, NaN, 1);
    }

    // it("lab(l, a, b, opacity) converts undefined opacity to 1")
    [Fact]
    public void LabLABOpacityConvertsUndefinedOpacityTo1()
    {
        AssertLabEqual(D3.Lab(10, 20, 30, null), 10, 20, 30, 1);
        AssertLabEqual(D3.Lab(10, 20, 30, null), 10, 20, 30, 1); // JS: lab(10, 20, 30, undefined)
    }

    // it("lab(format) parses the specified format and converts to Lab")
    [Fact]
    public void LabFormatParsesTheSpecifiedFormatAndConvertsToLab()
    {
        AssertLabEqual(D3.Lab("#abcdef"), 80.77135418262527, -5.957098328496224, -20.785782794739237, 1);
        AssertLabEqual(D3.Lab("#abc"), 74.96879980931759, -3.398998724348956, -10.696507207853333, 1);
        AssertLabEqual(D3.Lab("rgb(12, 34, 56)"), 12.404844123471648, -2.159950219712034, -17.168132391132946, 1);
        AssertLabEqual(D3.Lab("rgb(12%, 34%, 56%)"), 35.48300043476593, -2.507637675606522, -36.95112983195855, 1);
        AssertLabEqual(D3.Lab("rgba(12%, 34%, 56%, 0.4)"), 35.48300043476593, -2.507637675606522, -36.95112983195855, 0.4);
        AssertLabEqual(D3.Lab("hsl(60,100%,20%)"), 41.97125732118659, -8.03835128380484, 47.65411917854332, 1);
        AssertLabEqual(D3.Lab("hsla(60,100%,20%,0.4)"), 41.97125732118659, -8.03835128380484, 47.65411917854332, 0.4);
        AssertLabEqual(D3.Lab("aliceblue"), 97.12294991108756, -1.773836604137824, -4.332680308569969, 1);
    }

    // it("lab(format) returns undefined channel values for unknown formats")
    [Fact]
    public void LabFormatReturnsUndefinedChannelValuesForUnknownFormats()
    {
        AssertLabEqual(D3.Lab("invalid"), NaN, NaN, NaN, NaN);
    }

    // it("lab(lab) copies a Lab color")
    [Fact]
    public void LabLabCopiesALabColor()
    {
        var c1 = D3.Lab(50, 4, -5, 0.4);
        var c2 = D3.Lab(c1);
        AssertLabEqual(c1, 50, 4, -5, 0.4);
        c1.L = c1.A = c1.B = c1.Opacity = 0;
        AssertLabEqual(c1, 0, 0, 0, 0);
        AssertLabEqual(c2, 50, 4, -5, 0.4);
    }

    // it("lab(hcl(lab)) doesn’t lose a and b channels if luminance is zero")
    [Fact]
    public void LabHclLabDoesNotLoseAAndBChannelsIfLuminanceIsZero()
    {
        AssertLabEqual(D3.Lab(D3.Hcl(D3.Lab(0, 10, 0))), 0, 10, 0, 1);
    }

    // it("lab(rgb) converts from RGB")
    [Fact]
    public void LabRgbConvertsFromRgb()
    {
        AssertLabEqual(D3.Lab(D3.Rgb(255, 0, 0, 0.4)), 54.29173376861782, 80.8124553179771, 69.88504032350531, 0.4);
    }

    // it("lab(color) converts from another colorspace via rgb()")
    [Fact]
    public void LabColorConvertsFromAnotherColorspaceViaRgb()
    {
        AssertLabEqual(D3.Lab(new ColorTestColor()), 12.404844123471648, -2.159950219712034, -17.168132391132946, 0.4);
    }

    // it("lab.brighter(k) returns a brighter color if k > 0")
    [Fact]
    public void LabBrighterKReturnsABrighterColorIfKGreaterThan0()
    {
        var c = D3.Lab("rgba(165, 42, 42, 0.4)");
        AssertLabEqual(c.Brighter(0.5), 47.149667346714935, 50.388769337115, 31.834059255569358, 0.4);
        AssertLabEqual(c.Brighter(1), 56.149667346714935, 50.388769337115, 31.834059255569358, 0.4);
        AssertLabEqual(c.Brighter(2), 74.14966734671493, 50.388769337115, 31.834059255569358, 0.4);
    }

    // it("lab.brighter(k) returns a copy")
    [Fact]
    public void LabBrighterKReturnsACopy()
    {
        var c1 = D3.Lab("rgba(70, 130, 180, 0.4)");
        var c2 = c1.Brighter(1);
        AssertLabEqual(c1, 51.98624890550498, -8.362792037014344, -32.832699449697685, 0.4);
        AssertLabEqual(c2, 69.98624890550498, -8.362792037014344, -32.832699449697685, 0.4);
    }

    // it("lab.brighter() is equivalent to lab.brighter(1)")
    [Fact]
    public void LabBrighterIsEquivalentToLabBrighter1()
    {
        var c1 = D3.Lab("rgba(70, 130, 180, 0.4)");
        var c2 = c1.Brighter();
        var c3 = c1.Brighter(1);
        AssertLabEqual(c2, c3.L, c3.A, c3.B, 0.4);
    }

    // it("lab.brighter(k) is equivalent to lab.darker(-k)")
    [Fact]
    public void LabBrighterKIsEquivalentToLabDarkerMinusK()
    {
        var c1 = D3.Lab("rgba(70, 130, 180, 0.4)");
        var c2 = c1.Brighter(1.5);
        var c3 = c1.Darker(-1.5);
        AssertLabEqual(c2, c3.L, c3.A, c3.B, 0.4);
    }

    // it("lab.darker(k) returns a darker color if k > 0")
    [Fact]
    public void LabDarkerKReturnsADarkerColorIfKGreaterThan0()
    {
        var c = D3.Lab("rgba(165, 42, 42, 0.4)");
        AssertLabEqual(c.Darker(0.5), 29.149667346714935, 50.388769337115, 31.834059255569358, 0.4);
        AssertLabEqual(c.Darker(1), 20.149667346714935, 50.388769337115, 31.834059255569358, 0.4);
        AssertLabEqual(c.Darker(2), 2.149667346714935, 50.388769337115, 31.834059255569358, 0.4);
    }

    // it("lab.darker(k) returns a copy")
    [Fact]
    public void LabDarkerKReturnsACopy()
    {
        var c1 = D3.Lab("rgba(70, 130, 180, 0.4)");
        var c2 = c1.Darker(1);
        AssertLabEqual(c1, 51.98624890550498, -8.362792037014344, -32.832699449697685, 0.4);
        AssertLabEqual(c2, 33.98624890550498, -8.362792037014344, -32.832699449697685, 0.4);
    }

    // it("lab.darker() is equivalent to lab.darker(1)")
    [Fact]
    public void LabDarkerIsEquivalentToLabDarker1()
    {
        var c1 = D3.Lab("rgba(70, 130, 180, 0.4)");
        var c2 = c1.Darker();
        var c3 = c1.Darker(1);
        AssertLabEqual(c2, c3.L, c3.A, c3.B, 0.4);
    }

    // it("lab.darker(k) is equivalent to lab.brighter(-k)")
    [Fact]
    public void LabDarkerKIsEquivalentToLabBrighterMinusK()
    {
        var c1 = D3.Lab("rgba(70, 130, 180, 0.4)");
        var c2 = c1.Darker(1.5);
        var c3 = c1.Brighter(-1.5);
        AssertLabEqual(c2, c3.L, c3.A, c3.B, 0.4);
    }

    // it("lab.rgb() converts to RGB")
    [Fact]
    public void LabRgbConvertsToRgb()
    {
        var c = D3.Lab(50, 4, -5, 0.4);
        AssertRgbApproxEqual(c.Rgb(), 123, 117, 128, 0.4);
    }
}
