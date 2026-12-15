// Port of d3-interpolate/test/quantize-test.js
using static D3Net.Tests.InterpolateAsserts;

namespace D3Net.Tests;

public class InterpolateQuantizeTest
{
    // it("quantize(interpolate, n) returns n uniformly-spaced samples from the specified interpolator")
    [Fact]
    public void QuantizeInterpolateNReturnsNUniformlySpacedSamplesFromTheSpecifiedInterpolator()
    {
        DeepStrictEqual(new double[]
        {
            0.0 / 4,
            1.0 / 4,
            2.0 / 4,
            3.0 / 4,
            4.0 / 4,
        }, D3.Quantize(D3.InterpolateNumber(0, 1), 5));
        DeepStrictEqual(new[]
        {
            "rgb(70, 130, 180)",
            "rgb(94, 108, 146)",
            "rgb(118, 86, 111)",
            "rgb(141, 64, 77)",
            "rgb(165, 42, 42)",
        }, D3.Quantize(D3.InterpolateRgb("steelblue", "brown"), 5));
    }
}
