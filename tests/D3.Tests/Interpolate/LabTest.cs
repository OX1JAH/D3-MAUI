// Port of d3-interpolate/test/lab-test.js
namespace D3Net.Tests;

public class InterpolateLabTest
{
    // it("interpolateLab(a, b) converts a and b to Lab colors")
    [Fact]
    public void InterpolateLabABConvertsAAndBToLabColors()
    {
        Assert.Equal(D3.Rgb("steelblue") + "", D3.InterpolateLab("steelblue", "brown")(0));
        Assert.Equal(D3.Rgb("brown") + "", D3.InterpolateLab("steelblue", D3.Hsl("brown"))(1));
        Assert.Equal(D3.Rgb("brown") + "", D3.InterpolateLab("steelblue", D3.Rgb("brown"))(1));
    }

    // it("interpolateLab(a, b) interpolates in Lab and returns an RGB string")
    [Fact]
    public void InterpolateLabABInterpolatesInLabAndReturnsAnRGBString()
    {
        Assert.Equal("rgb(134, 120, 146)", D3.InterpolateLab("steelblue", "#f00")(0.2));
        Assert.Equal("rgba(134, 120, 146, 0.84)", D3.InterpolateLab("rgba(70, 130, 180, 1)", "rgba(255, 0, 0, 0.2)")(0.2));
    }

    // it("interpolateLab(a, b) uses b’s channel value when a’s channel value is undefined")
    [Fact]
    public void InterpolateLabABUsesBsChannelValueWhenAsChannelValueIsUndefined()
    {
        Assert.Equal(D3.Lab(20, 40, 60) + "", D3.InterpolateLab(null, D3.Lab(20, 40, 60))(0.5));
        Assert.Equal(D3.Lab(60, 50, 70) + "", D3.InterpolateLab(D3.Lab(double.NaN, 20, 40), D3.Lab(60, 80, 100))(0.5));
        Assert.Equal(D3.Lab(40, 80, 70) + "", D3.InterpolateLab(D3.Lab(20, double.NaN, 40), D3.Lab(60, 80, 100))(0.5));
        Assert.Equal(D3.Lab(40, 60, 100) + "", D3.InterpolateLab(D3.Lab(20, 40, double.NaN), D3.Lab(60, 80, 100))(0.5));
    }

    // it("interpolateLab(a, b) uses a’s channel value when b’s channel value is undefined")
    [Fact]
    public void InterpolateLabABUsesAsChannelValueWhenBsChannelValueIsUndefined()
    {
        Assert.Equal(D3.Lab(20, 40, 60) + "", D3.InterpolateLab(D3.Lab(20, 40, 60), null)(0.5));
        Assert.Equal(D3.Lab(60, 50, 70) + "", D3.InterpolateLab(D3.Lab(60, 80, 100), D3.Lab(double.NaN, 20, 40))(0.5));
        Assert.Equal(D3.Lab(40, 80, 70) + "", D3.InterpolateLab(D3.Lab(60, 80, 100), D3.Lab(20, double.NaN, 40))(0.5));
        Assert.Equal(D3.Lab(40, 60, 100) + "", D3.InterpolateLab(D3.Lab(60, 80, 100), D3.Lab(20, 40, double.NaN))(0.5));
    }
}
