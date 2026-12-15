// Port of d3-interpolate/test/hslLong-test.js
namespace D3Net.Tests;

public class InterpolateHslLongTest
{
    // it("interpolateHslLong(a, b) converts a and b to HSL colors")
    [Fact]
    public void InterpolateHslLongABConvertsAAndBToHSLColors()
    {
        Assert.Equal(D3.Rgb("steelblue") + "", D3.InterpolateHslLong("steelblue", "brown")(0));
        Assert.Equal(D3.Rgb("brown") + "", D3.InterpolateHslLong("steelblue", D3.Hsl("brown"))(1));
        Assert.Equal(D3.Rgb("brown") + "", D3.InterpolateHslLong("steelblue", D3.Rgb("brown"))(1));
    }

    // it("interpolateHslLong(a, b) interpolates in HSL and returns an RGB string")
    [Fact]
    public void InterpolateHslLongABInterpolatesInHSLAndReturnsAnRGBString()
    {
        Assert.Equal("rgb(56, 195, 162)", D3.InterpolateHslLong("steelblue", "#f00")(0.2));
        Assert.Equal("rgba(56, 195, 162, 0.84)", D3.InterpolateHslLong("rgba(70, 130, 180, 1)", "rgba(255, 0, 0, 0.2)")(0.2));
    }

    // it("interpolateHslLong(a, b) does not use the shortest path when interpolating hue")
    [Fact]
    public void InterpolateHslLongABDoesNotUseTheShortestPathWhenInterpolatingHue()
    {
        var i = D3.InterpolateHslLong("hsl(10,50%,50%)", "hsl(350,50%,50%)");
        Assert.Equal("rgb(191, 85, 64)", i(0.0));
        Assert.Equal("rgb(153, 191, 64)", i(0.2));
        Assert.Equal("rgb(64, 191, 119)", i(0.4));
        Assert.Equal("rgb(64, 119, 191)", i(0.6));
        Assert.Equal("rgb(153, 64, 191)", i(0.8));
        Assert.Equal("rgb(191, 64, 85)", i(1.0));
    }

    // it("interpolateHslLong(a, b) uses a’s hue when b’s hue is undefined")
    [Fact]
    public void InterpolateHslLongABUsesAsHueWhenBsHueIsUndefined()
    {
        Assert.Equal("rgb(128, 51, 0)", D3.InterpolateHslLong("#f60", "#000")(0.5));
        Assert.Equal("rgb(179, 255, 128)", D3.InterpolateHslLong("#6f0", "#fff")(0.5));
    }

    // it("interpolateHslLong(a, b) uses b’s hue when a’s hue is undefined")
    [Fact]
    public void InterpolateHslLongABUsesBsHueWhenAsHueIsUndefined()
    {
        Assert.Equal("rgb(128, 51, 0)", D3.InterpolateHslLong("#000", "#f60")(0.5));
        Assert.Equal("rgb(179, 255, 128)", D3.InterpolateHslLong("#fff", "#6f0")(0.5));
    }

    // it("interpolateHslLong(a, b) uses a’s saturation when b’s saturation is undefined")
    [Fact]
    public void InterpolateHslLongABUsesAsSaturationWhenBsSaturationIsUndefined()
    {
        Assert.Equal("rgb(102, 102, 102)", D3.InterpolateHslLong("#ccc", "#000")(0.5));
        Assert.Equal("rgb(128, 0, 0)", D3.InterpolateHslLong("#f00", "#000")(0.5));
    }

    // it("interpolateHslLong(a, b) uses b’s saturation when a’s saturation is undefined")
    [Fact]
    public void InterpolateHslLongABUsesBsSaturationWhenAsSaturationIsUndefined()
    {
        Assert.Equal("rgb(102, 102, 102)", D3.InterpolateHslLong("#000", "#ccc")(0.5));
        Assert.Equal("rgb(128, 0, 0)", D3.InterpolateHslLong("#000", "#f00")(0.5));
    }

    // it("interpolateHslLong(a, b) uses b’s lightness when a’s lightness is undefined")
    [Fact]
    public void InterpolateHslLongABUsesBsLightnessWhenAsLightnessIsUndefined()
    {
        Assert.Equal("rgb(255, 85, 0)", D3.InterpolateHslLong(null, D3.Hsl(20, 1.0, 0.5))(0.5));
    }

    // it("interpolateHslLong(a, b) uses a’s lightness when b’s lightness is undefined")
    [Fact]
    public void InterpolateHslLongABUsesAsLightnessWhenBsLightnessIsUndefined()
    {
        Assert.Equal("rgb(255, 85, 0)", D3.InterpolateHslLong(D3.Hsl(20, 1.0, 0.5), null)(0.5));
    }
}
