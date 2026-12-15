// Port of d3-interpolate/test/rgb-test.js
namespace D3Net.Tests;

public class InterpolateRgbTest
{
    // it("interpolateRgb(a, b) converts a and b to RGB colors")
    [Fact]
    public void InterpolateRgbABConvertsAAndBToRGBColors()
    {
        Assert.Equal(D3.Rgb("steelblue") + "", D3.InterpolateRgb("steelblue", "brown")(0));
        Assert.Equal(D3.Rgb("brown") + "", D3.InterpolateRgb("steelblue", D3.Hsl("brown"))(1));
        Assert.Equal(D3.Rgb("brown") + "", D3.InterpolateRgb("steelblue", D3.Rgb("brown"))(1));
    }

    // it("interpolateRgb(a, b) interpolates in RGB and returns an RGB string")
    [Fact]
    public void InterpolateRgbABInterpolatesInRGBAndReturnsAnRGBString()
    {
        Assert.Equal("rgb(107, 104, 144)", D3.InterpolateRgb("steelblue", "#f00")(0.2));
        Assert.Equal("rgba(107, 104, 144, 0.84)", D3.InterpolateRgb("rgba(70, 130, 180, 1)", "rgba(255, 0, 0, 0.2)")(0.2));
    }

    // it("interpolateRgb(a, b) uses b’s channel value when a’s channel value is undefined")
    [Fact]
    public void InterpolateRgbABUsesBsChannelValueWhenAsChannelValueIsUndefined()
    {
        Assert.Equal(D3.Rgb(20, 40, 60) + "", D3.InterpolateRgb(null, D3.Rgb(20, 40, 60))(0.5));
        Assert.Equal(D3.Rgb(60, 50, 70) + "", D3.InterpolateRgb(D3.Rgb(double.NaN, 20, 40), D3.Rgb(60, 80, 100))(0.5));
        Assert.Equal(D3.Rgb(40, 80, 70) + "", D3.InterpolateRgb(D3.Rgb(20, double.NaN, 40), D3.Rgb(60, 80, 100))(0.5));
        Assert.Equal(D3.Rgb(40, 60, 100) + "", D3.InterpolateRgb(D3.Rgb(20, 40, double.NaN), D3.Rgb(60, 80, 100))(0.5));
    }

    // it("interpolateRgb(a, b) uses a’s channel value when b’s channel value is undefined")
    [Fact]
    public void InterpolateRgbABUsesAsChannelValueWhenBsChannelValueIsUndefined()
    {
        Assert.Equal(D3.Rgb(20, 40, 60) + "", D3.InterpolateRgb(D3.Rgb(20, 40, 60), null)(0.5));
        Assert.Equal(D3.Rgb(60, 50, 70) + "", D3.InterpolateRgb(D3.Rgb(60, 80, 100), D3.Rgb(double.NaN, 20, 40))(0.5));
        Assert.Equal(D3.Rgb(40, 80, 70) + "", D3.InterpolateRgb(D3.Rgb(60, 80, 100), D3.Rgb(20, double.NaN, 40))(0.5));
        Assert.Equal(D3.Rgb(40, 60, 100) + "", D3.InterpolateRgb(D3.Rgb(60, 80, 100), D3.Rgb(20, 40, double.NaN))(0.5));
    }

    // it("interpolateRgb.gamma(3)(a, b) returns the expected values")
    [Fact]
    public void InterpolateRgbGamma3ABReturnsTheExpectedValues()
    {
        Assert.Equal("rgb(153, 121, 167)", D3.InterpolateRgb.Gamma(3)("steelblue", "#f00")(0.2));
    }

    // it("interpolateRgb.gamma(3)(a, b) uses linear interpolation for opacity")
    [Fact]
    public void InterpolateRgbGamma3ABUsesLinearInterpolationForOpacity()
    {
        Assert.Equal("rgba(255, 0, 0, 0.2)", D3.InterpolateRgb.Gamma(3)("transparent", "#f00")(0.2));
    }

    // it("interpolateRgb.gamma(g) coerces the specified gamma to a number")
    [Fact]
    public void InterpolateRgbGammaGCoercesTheSpecifiedGammaToANumber()
    {
        Assert.Equal("rgb(153, 121, 167)", D3.InterpolateRgb.Gamma(new InterpolateValueOfObject(3.0))("steelblue", "#f00")(0.2));
    }

    // it("interpolateRgb(a, b) is equivalent to interpolateRgb.gamma(1)(a, b)")
    [Fact]
    public void InterpolateRgbABIsEquivalentToInterpolateRgbGamma1AB()
    {
        var i0 = D3.InterpolateRgb.Gamma(1)("purple", "orange");
        var i1 = D3.InterpolateRgb("purple", "orange");
        Assert.Equal(i0(0.0), i1(0.0));
        Assert.Equal(i0(0.2), i1(0.2));
        Assert.Equal(i0(0.4), i1(0.4));
        Assert.Equal(i0(0.6), i1(0.6));
        Assert.Equal(i0(0.8), i1(0.8));
        Assert.Equal(i0(1.0), i1(1.0));
    }
}
