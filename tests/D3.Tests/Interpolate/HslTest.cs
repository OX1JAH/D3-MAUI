// Port of d3-interpolate/test/hsl-test.js
namespace D3Net.Tests;

public class InterpolateHslTest
{
    // it("interpolateHsl(a, b) converts a and b to HSL colors")
    [Fact]
    public void InterpolateHslABConvertsAAndBToHSLColors()
    {
        Assert.Equal(D3.Rgb("steelblue") + "", D3.InterpolateHsl("steelblue", "brown")(0));
        Assert.Equal(D3.Rgb("brown") + "", D3.InterpolateHsl("steelblue", D3.Hsl("brown"))(1));
        Assert.Equal(D3.Rgb("brown") + "", D3.InterpolateHsl("steelblue", D3.Rgb("brown"))(1));
    }

    // it("interpolateHsl(a, b) interpolates in HSL and returns an RGB string")
    [Fact]
    public void InterpolateHslABInterpolatesInHSLAndReturnsAnRGBString()
    {
        Assert.Equal("rgb(56, 61, 195)", D3.InterpolateHsl("steelblue", "#f00")(0.2));
        Assert.Equal("rgba(56, 61, 195, 0.84)", D3.InterpolateHsl("rgba(70, 130, 180, 1)", "rgba(255, 0, 0, 0.2)")(0.2));
    }

    // it("interpolateHsl(a, b) uses the shortest path when interpolating hue")
    [Fact]
    public void InterpolateHslABUsesTheShortestPathWhenInterpolatingHue()
    {
        var i = D3.InterpolateHsl("hsl(10,50%,50%)", "hsl(350,50%,50%)");
        Assert.Equal("rgb(191, 85, 64)", i(0.0));
        Assert.Equal("rgb(191, 77, 64)", i(0.2));
        Assert.Equal("rgb(191, 68, 64)", i(0.4));
        Assert.Equal("rgb(191, 64, 68)", i(0.6));
        Assert.Equal("rgb(191, 64, 77)", i(0.8));
        Assert.Equal("rgb(191, 64, 85)", i(1.0));
    }

    // it("interpolateHsl(a, b) uses a’s hue when b’s hue is undefined")
    [Fact]
    public void InterpolateHslABUsesAsHueWhenBsHueIsUndefined()
    {
        Assert.Equal("rgb(128, 51, 0)", D3.InterpolateHsl("#f60", "#000")(0.5));
        Assert.Equal("rgb(179, 255, 128)", D3.InterpolateHsl("#6f0", "#fff")(0.5));
    }

    // it("interpolateHsl(a, b) uses b’s hue when a’s hue is undefined")
    [Fact]
    public void InterpolateHslABUsesBsHueWhenAsHueIsUndefined()
    {
        Assert.Equal("rgb(128, 51, 0)", D3.InterpolateHsl("#000", "#f60")(0.5));
        Assert.Equal("rgb(179, 255, 128)", D3.InterpolateHsl("#fff", "#6f0")(0.5));
    }

    // it("interpolateHsl(a, b) uses a’s saturation when b’s saturation is undefined")
    [Fact]
    public void InterpolateHslABUsesAsSaturationWhenBsSaturationIsUndefined()
    {
        Assert.Equal("rgb(102, 102, 102)", D3.InterpolateHsl("#ccc", "#000")(0.5));
        Assert.Equal("rgb(128, 0, 0)", D3.InterpolateHsl("#f00", "#000")(0.5));
    }

    // it("interpolateHsl(a, b) uses b’s saturation when a’s saturation is undefined")
    [Fact]
    public void InterpolateHslABUsesBsSaturationWhenAsSaturationIsUndefined()
    {
        Assert.Equal("rgb(102, 102, 102)", D3.InterpolateHsl("#000", "#ccc")(0.5));
        Assert.Equal("rgb(128, 0, 0)", D3.InterpolateHsl("#000", "#f00")(0.5));
    }

    // it("interpolateHsl(a, b) uses b’s lightness when a’s lightness is undefined")
    [Fact]
    public void InterpolateHslABUsesBsLightnessWhenAsLightnessIsUndefined()
    {
        Assert.Equal("rgb(255, 85, 0)", D3.InterpolateHsl(null, D3.Hsl(20, 1.0, 0.5))(0.5));
    }

    // it("interpolateHsl(a, b) uses a’s lightness when b’s lightness is undefined")
    [Fact]
    public void InterpolateHslABUsesAsLightnessWhenBsLightnessIsUndefined()
    {
        Assert.Equal("rgb(255, 85, 0)", D3.InterpolateHsl(D3.Hsl(20, 1.0, 0.5), null)(0.5));
    }
}
