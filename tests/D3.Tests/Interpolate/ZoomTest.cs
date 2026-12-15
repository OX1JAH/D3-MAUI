// Port of d3-interpolate/test/zoom-test.js
using static D3Net.Tests.InterpolateAsserts;

namespace D3Net.Tests;

public class InterpolateZoomTest
{
    // it("interpolateZoom(a, b) handles nearly-coincident points")
    [Fact]
    public void InterpolateZoomHandlesNearlyCoincidentPoints()
    {
        DeepStrictEqual(new double[] { 324.68721093135775, 59.43501601748262, 3.7323313186268305 },
            D3.InterpolateZoom([324.68721096803614, 59.43501602433761, 1.8827137399562621], [324.6872108946794, 59.43501601062763, 7.399052110984391]).Invoke(0.5));
    }

    // it("interpolateZoom returns the expected duration")
    [Fact]
    public void InterpolateZoomReturnsTheExpectedDuration()
    {
        AssertInDelta(D3.InterpolateZoom([0, 0, 1], [0, 0, 1.1]).Duration, 67, 1);
        AssertInDelta(D3.InterpolateZoom([0, 0, 1], [0, 0, 2]).Duration, 490, 1);
        AssertInDelta(D3.InterpolateZoom([0, 0, 1], [10, 0, 8]).Duration, 2872.5, 1);
    }

    // it("interpolateZoom parameter rho() defaults to sqrt(2)")
    [Fact]
    public void InterpolateZoomParameterRhoDefaultsToSqrt2()
    {
        AssertInDelta(D3.InterpolateZoom([0, 0, 1], [10, 10, 5]).Invoke(0.5), D3.InterpolateZoom.Rho(Math.Sqrt(2))([0, 0, 1], [10, 10, 5]).Invoke(0.5));
    }

    // it("interpolateZoom.rho(0) is (almost) linear")
    [Fact]
    public void InterpolateZoomRho0IsAlmostLinear()
    {
        var interp = D3.InterpolateZoom.Rho(0)([0, 0, 1], [10, 0, 8]);
        AssertInDelta(interp.Invoke(0.5), [1.111, 0, Math.Sqrt(8)], 1e-3);
        Assert.Equal(1470, Js.Round(interp.Duration));
    }

    // it("interpolateZoom parameter rho(2) has a high curvature and takes more time")
    [Fact]
    public void InterpolateZoomParameterRho2HasAHighCurvatureAndTakesMoreTime()
    {
        var interp = D3.InterpolateZoom.Rho(2)([0, 0, 1], [10, 0, 8]);
        AssertInDelta(interp.Invoke(0.5), [1.111, 0, 12.885], 1e-3);
        Assert.Equal(3775, Js.Round(interp.Duration));
    }
}
