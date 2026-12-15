// Port of d3-interpolate/test/cubehelix-test.js
namespace D3Net.Tests;

public class InterpolateCubehelixTest
{
    // it("interpolateCubehelix(a, b) converts a and b to Cubehelix colors")
    [Fact]
    public void InterpolateCubehelixABConvertsAAndBToCubehelixColors()
    {
        Assert.Equal(D3.Rgb("steelblue") + "", D3.InterpolateCubehelix("steelblue", "brown")(0));
        Assert.Equal(D3.Rgb("brown") + "", D3.InterpolateCubehelix("steelblue", D3.Hcl("brown"))(1));
        Assert.Equal(D3.Rgb("brown") + "", D3.InterpolateCubehelix("steelblue", D3.Rgb("brown"))(1));
    }

    // it("interpolateCubehelix(a, b) interpolates in Cubehelix and returns an RGB string")
    [Fact]
    public void InterpolateCubehelixABInterpolatesInCubehelixAndReturnsAnRGBString()
    {
        Assert.Equal("rgb(88, 100, 218)", D3.InterpolateCubehelix("steelblue", "#f00")(0.2));
        Assert.Equal("rgba(88, 100, 218, 0.84)", D3.InterpolateCubehelix("rgba(70, 130, 180, 1)", "rgba(255, 0, 0, 0.2)")(0.2));
    }

    // it("interpolateCubehelix.gamma(3)(a, b) returns the expected values")
    [Fact]
    public void InterpolateCubehelixGamma3ABReturnsTheExpectedValues()
    {
        Assert.Equal("rgb(96, 107, 228)", D3.InterpolateCubehelix.Gamma(3)("steelblue", "#f00")(0.2));
    }

    // it("interpolateCubehelix.gamma(g) coerces the specified gamma to a number")
    [Fact]
    public void InterpolateCubehelixGammaGCoercesTheSpecifiedGammaToANumber()
    {
        Assert.Equal("rgb(96, 107, 228)", D3.InterpolateCubehelix.Gamma(new InterpolateValueOfObject(3.0))("steelblue", "#f00")(0.2));
    }

    // it("interpolateCubehelix(a, b) is equivalent to interpolateCubehelix.gamma(1)(a, b)")
    [Fact]
    public void InterpolateCubehelixABIsEquivalentToInterpolateCubehelixGamma1AB()
    {
        var i0 = D3.InterpolateCubehelix.Gamma(1)("purple", "orange");
        var i1 = D3.InterpolateCubehelix("purple", "orange");
        Assert.Equal(i0(0.0), i1(0.0));
        Assert.Equal(i0(0.2), i1(0.2));
        Assert.Equal(i0(0.4), i1(0.4));
        Assert.Equal(i0(0.6), i1(0.6));
        Assert.Equal(i0(0.8), i1(0.8));
        Assert.Equal(i0(1.0), i1(1.0));
    }

    // it("interpolateCubehelix(a, b) uses the shortest path when interpolating hue difference greater than 180°")
    [Fact]
    public void InterpolateCubehelixABUsesTheShortestPathWhenInterpolatingHueDifferenceGreaterThan180()
    {
        var i = D3.InterpolateCubehelix("purple", "orange");
        Assert.Equal("rgb(128, 0, 128)", i(0.0));
        Assert.Equal("rgb(208, 1, 127)", i(0.2));
        Assert.Equal("rgb(255, 17, 93)", i(0.4));
        Assert.Equal("rgb(255, 52, 43)", i(0.6));
        Assert.Equal("rgb(255, 105, 5)", i(0.8));
        Assert.Equal("rgb(255, 165, 0)", i(1.0));
    }

    // it("interpolateCubehelix(a, b) uses a’s hue when b’s hue is undefined")
    [Fact]
    public void InterpolateCubehelixABUsesAsHueWhenBsHueIsUndefined()
    {
        Assert.Equal("rgb(162, 41, 0)", D3.InterpolateCubehelix("#f60", D3.Cubehelix(double.NaN, double.NaN, 0))(0.5));
        Assert.Equal("rgb(3, 173, 0)", D3.InterpolateCubehelix("#6f0", D3.Cubehelix(double.NaN, double.NaN, 0))(0.5));
    }

    // it("interpolateCubehelix(a, b) uses b’s hue when a’s hue is undefined")
    [Fact]
    public void InterpolateCubehelixABUsesBsHueWhenAsHueIsUndefined()
    {
        Assert.Equal("rgb(162, 41, 0)", D3.InterpolateCubehelix(D3.Cubehelix(double.NaN, double.NaN, 0), "#f60")(0.5));
        Assert.Equal("rgb(3, 173, 0)", D3.InterpolateCubehelix(D3.Cubehelix(double.NaN, double.NaN, 0), "#6f0")(0.5));
    }

    // it("interpolateCubehelix(a, b) uses a’s chroma when b’s chroma is undefined")
    [Fact]
    public void InterpolateCubehelixABUsesAsChromaWhenBsChromaIsUndefined()
    {
        Assert.Equal("rgb(102, 102, 102)", D3.InterpolateCubehelix("#ccc", D3.Cubehelix(double.NaN, double.NaN, 0))(0.5));
        Assert.Equal("rgb(147, 0, 0)", D3.InterpolateCubehelix("#f00", D3.Cubehelix(double.NaN, double.NaN, 0))(0.5));
    }

    // it("interpolateCubehelix(a, b) uses b’s chroma when a’s chroma is undefined")
    [Fact]
    public void InterpolateCubehelixABUsesBsChromaWhenAsChromaIsUndefined()
    {
        Assert.Equal("rgb(102, 102, 102)", D3.InterpolateCubehelix(D3.Cubehelix(double.NaN, double.NaN, 0), "#ccc")(0.5));
        Assert.Equal("rgb(147, 0, 0)", D3.InterpolateCubehelix(D3.Cubehelix(double.NaN, double.NaN, 0), "#f00")(0.5));
    }

    // it("interpolateCubehelix(a, b) uses b’s luminance when a’s luminance is undefined")
    [Fact]
    public void InterpolateCubehelixABUsesBsLuminanceWhenAsLuminanceIsUndefined()
    {
        Assert.Equal("rgb(248, 93, 0)", D3.InterpolateCubehelix(null, D3.Cubehelix(20, 1.5, 0.5))(0.5));
    }

    // it("interpolateCubehelix(a, b) uses a’s luminance when b’s luminance is undefined")
    [Fact]
    public void InterpolateCubehelixABUsesAsLuminanceWhenBsLuminanceIsUndefined()
    {
        Assert.Equal("rgb(248, 93, 0)", D3.InterpolateCubehelix(D3.Cubehelix(20, 1.5, 0.5), null)(0.5));
    }
}
