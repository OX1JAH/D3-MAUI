// Port of d3-interpolate/test/cubehelixLong-test.js
namespace D3Net.Tests;

public class InterpolateCubehelixLongTest
{
    // it("interpolateCubehelixLong(a, b) converts a and b to Cubehelix colors")
    [Fact]
    public void InterpolateCubehelixLongABConvertsAAndBToCubehelixColors()
    {
        Assert.Equal(D3.Rgb("steelblue") + "", D3.InterpolateCubehelixLong("steelblue", "brown")(0));
        Assert.Equal(D3.Rgb("brown") + "", D3.InterpolateCubehelixLong("steelblue", D3.Hcl("brown"))(1));
        Assert.Equal(D3.Rgb("brown") + "", D3.InterpolateCubehelixLong("steelblue", D3.Rgb("brown"))(1));
    }

    // it("interpolateCubehelixLong(a, b) interpolates in Cubehelix and returns an RGB string")
    [Fact]
    public void InterpolateCubehelixLongABInterpolatesInCubehelixAndReturnsAnRGBString()
    {
        Assert.Equal("rgb(88, 100, 218)", D3.InterpolateCubehelixLong("steelblue", "#f00")(0.2));
        Assert.Equal("rgba(88, 100, 218, 0.84)", D3.InterpolateCubehelixLong("rgba(70, 130, 180, 1)", "rgba(255, 0, 0, 0.2)")(0.2));
    }

    // it("interpolateCubehelixLong.gamma(3)(a, b) returns the expected values")
    [Fact]
    public void InterpolateCubehelixLongGamma3ABReturnsTheExpectedValues()
    {
        Assert.Equal("rgb(96, 107, 228)", D3.InterpolateCubehelixLong.Gamma(3)("steelblue", "#f00")(0.2));
    }

    // it("interpolateCubehelixLong.gamma(g) coerces the specified gamma to a number")
    [Fact]
    public void InterpolateCubehelixLongGammaGCoercesTheSpecifiedGammaToANumber()
    {
        Assert.Equal("rgb(96, 107, 228)", D3.InterpolateCubehelixLong.Gamma(new InterpolateValueOfObject(3.0))("steelblue", "#f00")(0.2));
    }

    // it("interpolateCubehelixLong(a, b) is equivalent to interpolateCubehelixLong.gamma(1)(a, b)")
    [Fact]
    public void InterpolateCubehelixLongABIsEquivalentToInterpolateCubehelixLongGamma1AB()
    {
        var i0 = D3.InterpolateCubehelixLong.Gamma(1)("purple", "orange");
        var i1 = D3.InterpolateCubehelixLong("purple", "orange");
        Assert.Equal(i0(0.0), i1(0.0));
        Assert.Equal(i0(0.2), i1(0.2));
        Assert.Equal(i0(0.4), i1(0.4));
        Assert.Equal(i0(0.6), i1(0.6));
        Assert.Equal(i0(0.8), i1(0.8));
        Assert.Equal(i0(1.0), i1(1.0));
    }

    // it("interpolateCubehelixLong(a, b) uses the longest path when interpolating hue difference greater than 180°")
    [Fact]
    public void InterpolateCubehelixLongABUsesTheLongestPathWhenInterpolatingHueDifferenceGreaterThan180()
    {
        var i = D3.InterpolateCubehelixLong("purple", "orange");
        Assert.Equal("rgb(128, 0, 128)", i(0.0));
        Assert.Equal("rgb(63, 54, 234)", i(0.2));
        Assert.Equal("rgb(0, 151, 217)", i(0.4));
        Assert.Equal("rgb(0, 223, 83)", i(0.6));
        Assert.Equal("rgb(79, 219, 0)", i(0.8));
        Assert.Equal("rgb(255, 165, 0)", i(1.0));
    }

    // it("interpolateCubehelixLong(a, b) uses a’s hue when b’s hue is undefined")
    [Fact]
    public void InterpolateCubehelixLongABUsesAsHueWhenBsHueIsUndefined()
    {
        Assert.Equal("rgb(162, 41, 0)", D3.InterpolateCubehelixLong("#f60", D3.Hcl(double.NaN, double.NaN, 0))(0.5));
        Assert.Equal("rgb(3, 173, 0)", D3.InterpolateCubehelixLong("#6f0", D3.Hcl(double.NaN, double.NaN, 0))(0.5));
    }

    // it("interpolateCubehelixLong(a, b) uses b’s hue when a’s hue is undefined")
    [Fact]
    public void InterpolateCubehelixLongABUsesBsHueWhenAsHueIsUndefined()
    {
        Assert.Equal("rgb(162, 41, 0)", D3.InterpolateCubehelixLong(D3.Hcl(double.NaN, double.NaN, 0), "#f60")(0.5));
        Assert.Equal("rgb(3, 173, 0)", D3.InterpolateCubehelixLong(D3.Hcl(double.NaN, double.NaN, 0), "#6f0")(0.5));
    }

    // it("interpolateCubehelixLong(a, b) uses a’s chroma when b’s chroma is undefined")
    [Fact]
    public void InterpolateCubehelixLongABUsesAsChromaWhenBsChromaIsUndefined()
    {
        Assert.Equal("rgb(102, 102, 102)", D3.InterpolateCubehelixLong("#ccc", D3.Hcl(double.NaN, double.NaN, 0))(0.5));
        Assert.Equal("rgb(147, 0, 0)", D3.InterpolateCubehelixLong("#f00", D3.Hcl(double.NaN, double.NaN, 0))(0.5));
    }

    // it("interpolateCubehelixLong(a, b) uses b’s chroma when a’s chroma is undefined")
    [Fact]
    public void InterpolateCubehelixLongABUsesBsChromaWhenAsChromaIsUndefined()
    {
        Assert.Equal("rgb(102, 102, 102)", D3.InterpolateCubehelixLong(D3.Hcl(double.NaN, double.NaN, 0), "#ccc")(0.5));
        Assert.Equal("rgb(147, 0, 0)", D3.InterpolateCubehelixLong(D3.Hcl(double.NaN, double.NaN, 0), "#f00")(0.5));
    }

    // it("interpolateCubehelixLong(a, b) uses b’s luminance when a’s luminance is undefined")
    [Fact]
    public void InterpolateCubehelixLongABUsesBsLuminanceWhenAsLuminanceIsUndefined()
    {
        Assert.Equal("rgb(248, 93, 0)", D3.InterpolateCubehelixLong(null, D3.Cubehelix(20, 1.5, 0.5))(0.5));
    }

    // it("interpolateCubehelixLong(a, b) uses a’s luminance when b’s luminance is undefined")
    [Fact]
    public void InterpolateCubehelixLongABUsesAsLuminanceWhenBsLuminanceIsUndefined()
    {
        Assert.Equal("rgb(248, 93, 0)", D3.InterpolateCubehelixLong(D3.Cubehelix(20, 1.5, 0.5), null)(0.5));
    }
}
