// Port of d3-interpolate/test/transformCss-test.js
namespace D3Net.Tests;

// Upstream, the whole file is commented out (and excluded in vitest.config.js: "commented out; see file"): it needed
// node-canvas's DOMMatrix, and its expectations do not follow the DOMMatrix spec ("3em" is a relative length, and
// "skewX(-60)" without a unit is invalid CSS; both make a browser's DOMMatrix throw a SyntaxError). The single `it`
// is ported verbatim below and skipped like upstream. ExtraInterpolateTransformTest covers interpolateTransformCss with spec
// behaviour, including the second (valid) case of this test, which does pass.
public class InterpolateTransformCssTest
{
    // it("interpolateTransformCss(a, b) transforms as expected")
    [Fact(Skip = "Commented out upstream (needs node-canvas DOMMatrix; cases 1 and 3 are invalid per the DOMMatrix spec). See ExtraInterpolateTransformTest.")]
    public void InterpolateTransformCssTransformsAsExpected()
    {
        Assert.Equal("translate(24px, 6px) rotate(2.5deg) scale(1.5,1.5)", D3.InterpolateTransformCss(
            "translateY(12px) scale(2)",
            "translateX(3em) rotate(5deg)"
        )(0.5));
        Assert.Equal("translate(4px, 48px) rotate(-58.282525588538995deg) skewX(-39.847576765616985deg) scale(-0.6180339887498949,0.9472135954999579)", D3.InterpolateTransformCss(
            "matrix(1.0, 2.0, 3.0, 4.0, 5.0, 6.0)",
            "translate(3px,90px)"
        )(0.5));
        Assert.Equal("translate(140, 0) skewX(0)", D3.InterpolateTransformCss(
            "skewX(-60)",
            "skewX(60) translate(280,0)"
        )(0.5));
    }
}
