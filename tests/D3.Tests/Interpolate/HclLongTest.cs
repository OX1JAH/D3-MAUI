// Port of d3-interpolate/test/hclLong-test.js
namespace D3Net.Tests;

public class InterpolateHclLongTest
{
    // it("interpolateHclLong(a, b) converts a and b to HCL colors")
    [Fact]
    public void InterpolateHclLongABConvertsAAndBToHCLColors()
    {
        Assert.Equal(D3.Rgb("steelblue") + "", D3.InterpolateHclLong("steelblue", "brown")(0));
        Assert.Equal(D3.Rgb("brown") + "", D3.InterpolateHclLong("steelblue", D3.Hcl("brown"))(1));
        Assert.Equal(D3.Rgb("brown") + "", D3.InterpolateHclLong("steelblue", D3.Rgb("brown"))(1));
    }

    // it("interpolateHclLong(a, b) interpolates in HCL and returns an RGB string")
    [Fact]
    public void InterpolateHclLongABInterpolatesInHCLAndReturnsAnRGBString()
    {
        Assert.Equal("rgb(0, 144, 169)", D3.InterpolateHclLong("steelblue", "#f00")(0.2));
        Assert.Equal("rgba(0, 144, 169, 0.84)", D3.InterpolateHclLong("rgba(70, 130, 180, 1)", "rgba(255, 0, 0, 0.2)")(0.2));
    }

    // it("interpolateHclLong(a, b) does not use the shortest path when interpolating hue")
    [Fact]
    public void InterpolateHclLongABDoesNotUseTheShortestPathWhenInterpolatingHue()
    {
        var i = D3.InterpolateHclLong(D3.Hcl(10, 50, 50), D3.Hcl(350, 50, 50));
        Assert.Equal("rgb(194, 78, 107)", i(0.0));
        Assert.Equal("rgb(151, 111, 28)", i(0.2));
        Assert.Equal("rgb(35, 136, 68)", i(0.4));
        Assert.Equal("rgb(0, 138, 165)", i(0.6));
        Assert.Equal("rgb(91, 116, 203)", i(0.8));
        Assert.Equal("rgb(189, 79, 136)", i(1.0));
    }

    // it("interpolateHclLong(a, b) uses a’s hue when b’s hue is undefined")
    [Fact]
    public void InterpolateHclLongABUsesAsHueWhenBsHueIsUndefined()
    {
        Assert.Equal("rgb(155, 0, 0)", D3.InterpolateHclLong("#f60", D3.Hcl(double.NaN, double.NaN, 0))(0.5));
        Assert.Equal("rgb(0, 129, 0)", D3.InterpolateHclLong("#6f0", D3.Hcl(double.NaN, double.NaN, 0))(0.5));
    }

    // it("interpolateHclLong(a, b) uses b’s hue when a’s hue is undefined")
    [Fact]
    public void InterpolateHclLongABUsesBsHueWhenAsHueIsUndefined()
    {
        Assert.Equal("rgb(155, 0, 0)", D3.InterpolateHclLong(D3.Hcl(double.NaN, double.NaN, 0), "#f60")(0.5));
        Assert.Equal("rgb(0, 129, 0)", D3.InterpolateHclLong(D3.Hcl(double.NaN, double.NaN, 0), "#6f0")(0.5));
    }

    // it("interpolateHclLong(a, b) uses a’s chroma when b’s chroma is undefined")
    [Fact]
    public void InterpolateHclLongABUsesAsChromaWhenBsChromaIsUndefined()
    {
        Assert.Equal("rgb(97, 97, 97)", D3.InterpolateHclLong("#ccc", D3.Hcl(double.NaN, double.NaN, 0))(0.5));
        Assert.Equal("rgb(166, 0, 0)", D3.InterpolateHclLong("#f00", D3.Hcl(double.NaN, double.NaN, 0))(0.5));
    }

    // it("interpolateHclLong(a, b) uses b’s chroma when a’s chroma is undefined")
    [Fact]
    public void InterpolateHclLongABUsesBsChromaWhenAsChromaIsUndefined()
    {
        Assert.Equal("rgb(97, 97, 97)", D3.InterpolateHclLong(D3.Hcl(double.NaN, double.NaN, 0), "#ccc")(0.5));
        Assert.Equal("rgb(166, 0, 0)", D3.InterpolateHclLong(D3.Hcl(double.NaN, double.NaN, 0), "#f00")(0.5));
    }

    // it("interpolateHclLong(a, b) uses b’s luminance when a’s luminance is undefined")
    [Fact]
    public void InterpolateHclLongABUsesBsLuminanceWhenAsLuminanceIsUndefined()
    {
        Assert.Equal("rgb(230, 13, 79)", D3.InterpolateHclLong(null, D3.Hcl(20, 80, 50))(0.5));
    }

    // it("interpolateHclLong(a, b) uses a’s luminance when b’s luminance is undefined")
    [Fact]
    public void InterpolateHclLongABUsesAsLuminanceWhenBsLuminanceIsUndefined()
    {
        Assert.Equal("rgb(230, 13, 79)", D3.InterpolateHclLong(D3.Hcl(20, 80, 50), null)(0.5));
    }
}
