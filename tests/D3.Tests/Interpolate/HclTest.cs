// Port of d3-interpolate/test/hcl-test.js
namespace D3Net.Tests;

public class InterpolateHclTest
{
    // it("interpolateHcl(a, b) converts a and b to HCL colors")
    [Fact]
    public void InterpolateHclABConvertsAAndBToHCLColors()
    {
        Assert.Equal(D3.Rgb("steelblue") + "", D3.InterpolateHcl("steelblue", "brown")(0));
        Assert.Equal(D3.Rgb("brown") + "", D3.InterpolateHcl("steelblue", D3.Hcl("brown"))(1));
        Assert.Equal(D3.Rgb("brown") + "", D3.InterpolateHcl("steelblue", D3.Rgb("brown"))(1));
    }

    // it("interpolateHcl(a, b) interpolates in HCL and returns an RGB string")
    [Fact]
    public void InterpolateHclABInterpolatesInHCLAndReturnsAnRGBString()
    {
        Assert.Equal("rgb(106, 121, 206)", D3.InterpolateHcl("steelblue", "#f00")(0.2));
        Assert.Equal("rgba(106, 121, 206, 0.84)", D3.InterpolateHcl("rgba(70, 130, 180, 1)", "rgba(255, 0, 0, 0.2)")(0.2));
    }

    // it("interpolateHcl(a, b) uses the shortest path when interpolating hue difference greater than 180°")
    [Fact]
    public void InterpolateHclABUsesTheShortestPathWhenInterpolatingHueDifferenceGreaterThan180()
    {
        var i = D3.InterpolateHcl(D3.Hcl(10, 50, 50), D3.Hcl(350, 50, 50));
        Assert.Equal("rgb(194, 78, 107)", i(0.0));
        Assert.Equal("rgb(194, 78, 113)", i(0.2));
        Assert.Equal("rgb(193, 78, 118)", i(0.4));
        Assert.Equal("rgb(192, 78, 124)", i(0.6));
        Assert.Equal("rgb(191, 78, 130)", i(0.8));
        Assert.Equal("rgb(189, 79, 136)", i(1.0));
    }

    // it("interpolateHcl(a, b) uses the shortest path when interpolating hue difference greater than 360°")
    [Fact]
    public void InterpolateHclABUsesTheShortestPathWhenInterpolatingHueDifferenceGreaterThan360()
    {
        var i = D3.InterpolateHcl(D3.Hcl(10, 50, 50), D3.Hcl(380, 50, 50));
        Assert.Equal("rgb(194, 78, 107)", i(0.0));
        Assert.Equal("rgb(194, 78, 104)", i(0.2));
        Assert.Equal("rgb(194, 79, 101)", i(0.4));
        Assert.Equal("rgb(194, 79, 98)", i(0.6));
        Assert.Equal("rgb(194, 80, 96)", i(0.8));
        Assert.Equal("rgb(194, 80, 93)", i(1.0));
    }

    // it("interpolateHcl(a, b) uses the shortest path when interpolating hue difference greater than 540°")
    [Fact]
    public void InterpolateHclABUsesTheShortestPathWhenInterpolatingHueDifferenceGreaterThan540()
    {
        var i = D3.InterpolateHcl(D3.Hcl(10, 50, 50), D3.Hcl(710, 50, 50));
        Assert.Equal("rgb(194, 78, 107)", i(0.0));
        Assert.Equal("rgb(194, 78, 113)", i(0.2));
        Assert.Equal("rgb(193, 78, 118)", i(0.4));
        Assert.Equal("rgb(192, 78, 124)", i(0.6));
        Assert.Equal("rgb(191, 78, 130)", i(0.8));
        Assert.Equal("rgb(189, 79, 136)", i(1.0));
    }

    // it("interpolateHcl(a, b) uses the shortest path when interpolating hue difference greater than 720°")
    [Fact]
    public void InterpolateHclABUsesTheShortestPathWhenInterpolatingHueDifferenceGreaterThan720()
    {
        var i = D3.InterpolateHcl(D3.Hcl(10, 50, 50), D3.Hcl(740, 50, 50));
        Assert.Equal("rgb(194, 78, 107)", i(0.0));
        Assert.Equal("rgb(194, 78, 104)", i(0.2));
        Assert.Equal("rgb(194, 79, 101)", i(0.4));
        Assert.Equal("rgb(194, 79, 98)", i(0.6));
        Assert.Equal("rgb(194, 80, 96)", i(0.8));
        Assert.Equal("rgb(194, 80, 93)", i(1.0));
    }

    // it("interpolateHcl(a, b) uses a’s hue when b’s hue is undefined")
    [Fact]
    public void InterpolateHclABUsesAsHueWhenBsHueIsUndefined()
    {
        Assert.Equal("rgb(155, 0, 0)", D3.InterpolateHcl("#f60", D3.Hcl(double.NaN, double.NaN, 0))(0.5));
        Assert.Equal("rgb(0, 129, 0)", D3.InterpolateHcl("#6f0", D3.Hcl(double.NaN, double.NaN, 0))(0.5));
    }

    // it("interpolateHcl(a, b) uses b’s hue when a’s hue is undefined")
    [Fact]
    public void InterpolateHclABUsesBsHueWhenAsHueIsUndefined()
    {
        Assert.Equal("rgb(155, 0, 0)", D3.InterpolateHcl(D3.Hcl(double.NaN, double.NaN, 0), "#f60")(0.5));
        Assert.Equal("rgb(0, 129, 0)", D3.InterpolateHcl(D3.Hcl(double.NaN, double.NaN, 0), "#6f0")(0.5));
    }

    // it("interpolateHcl(a, b) uses a’s chroma when b’s chroma is undefined")
    [Fact]
    public void InterpolateHclABUsesAsChromaWhenBsChromaIsUndefined()
    {
        Assert.Equal("rgb(97, 97, 97)", D3.InterpolateHcl("#ccc", D3.Hcl(double.NaN, double.NaN, 0))(0.5));
        Assert.Equal("rgb(166, 0, 0)", D3.InterpolateHcl("#f00", D3.Hcl(double.NaN, double.NaN, 0))(0.5));
    }

    // it("interpolateHcl(a, b) uses b’s chroma when a’s chroma is undefined")
    [Fact]
    public void InterpolateHclABUsesBsChromaWhenAsChromaIsUndefined()
    {
        Assert.Equal("rgb(97, 97, 97)", D3.InterpolateHcl(D3.Hcl(double.NaN, double.NaN, 0), "#ccc")(0.5));
        Assert.Equal("rgb(166, 0, 0)", D3.InterpolateHcl(D3.Hcl(double.NaN, double.NaN, 0), "#f00")(0.5));
    }

    // it("interpolateHcl(a, b) uses b’s luminance when a’s luminance is undefined")
    [Fact]
    public void InterpolateHclABUsesBsLuminanceWhenAsLuminanceIsUndefined()
    {
        Assert.Equal("rgb(230, 13, 79)", D3.InterpolateHcl(null, D3.Hcl(20, 80, 50))(0.5));
    }

    // it("interpolateHcl(a, b) uses a’s luminance when b’s luminance is undefined")
    [Fact]
    public void InterpolateHclABUsesAsLuminanceWhenBsLuminanceIsUndefined()
    {
        Assert.Equal("rgb(230, 13, 79)", D3.InterpolateHcl(D3.Hcl(20, 80, 50), null)(0.5));
    }
}
