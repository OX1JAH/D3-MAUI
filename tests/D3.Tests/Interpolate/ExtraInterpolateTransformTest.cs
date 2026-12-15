// Extra tests for interpolateTransformCss / interpolateTransformSvg (not in upstream). node has no DOM, so values
// here come from the DOMMatrix / SVG specifications (see the report); the matrix → string part is the real
// d3-interpolate code, checked against node in ExtraInterpolateTest.TransformsMatchJs.
namespace D3Net.Tests;

public class ExtraInterpolateTransformTest
{
    // The valid second case of the commented-out upstream transformCss-test.js passes exactly.
    [Fact]
    public void UpstreamCommentedOutCase2Passes()
    {
        Assert.Equal("translate(4px, 48px) rotate(-58.282525588538995deg) skewX(-39.847576765616985deg) scale(-0.6180339887498949,0.9472135954999579)",
            D3.InterpolateTransformCss("matrix(1.0, 2.0, 3.0, 4.0, 5.0, 6.0)", "translate(3px,90px)")(0.5));
    }

    // Cases 1 and 3 of the commented-out test: a browser's DOMMatrix throws a SyntaxError for both ("3em" is a
    // relative length; a unitless non-zero angle is invalid). With 48px for 3em, case 1 gives the upstream string
    // except for the last bit of the angle: in double precision rotate(5deg) decomposes to
    // atan2(sin r, cos r) * 180 / π = 4.999999999999999 (JS: Math.atan2(Math.sin(5 * Math.PI / 180),
    // Math.cos(5 * Math.PI / 180)) * (180 / Math.PI)), so t = 0.5 gives 2.4999999999999996; node-canvas's DOMMatrix,
    // which the upstream expectation came from, evidently rounded its matrix differently.
    [Fact]
    public void UpstreamCommentedOutCases1And3FollowTheDomMatrixSpec()
    {
        Assert.Equal("Failed to construct 'DOMMatrix': Lengths must be absolute, not relative units.",
            Assert.Throws<ArgumentException>(() => D3.InterpolateTransformCss("translateY(12px) scale(2)", "translateX(3em) rotate(5deg)")).Message);
        Assert.Equal("translate(24px, 6px) rotate(2.4999999999999996deg) scale(1.5,1.5)",
            D3.InterpolateTransformCss("translateY(12px) scale(2)", "translateX(48px) rotate(5deg)")(0.5));
        Assert.Equal("Failed to construct 'DOMMatrix': Failed to parse 'skewX(-60)'.",
            Assert.Throws<ArgumentException>(() => D3.InterpolateTransformCss("skewX(-60)", "skewX(60) translate(280,0)")).Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("none")]
    [InlineData(" none ")]
    [InlineData("None")]
    [InlineData("/* c */ none")]
    [InlineData("translate(0)")]
    [InlineData("scale(1) rotate(0deg) translate(0px, 0px)")]
    [InlineData("matrix(1,0,0,1,0,0)")]
    [InlineData("perspective(none)")]
    [InlineData("translateZ(10px)")]
    [InlineData("rotate3d(0, 0, 0, 45deg)")]
    public void CssIdentityForms(string value)
    {
        Assert.Equal("", D3.InterpolateTransformCss(value, "none")(0.5));
    }

    [Theory]
    [InlineData(" ")]
    [InlineData("foo")]
    [InlineData("none none")]
    [InlineData("translate (1px)")]
    [InlineData("translate(1px")]
    [InlineData("translate(1px,)")]
    [InlineData("translate(1px 2px)")]
    [InlineData("translate(1)")]
    [InlineData("translate(1px, 2px, 3px)")]
    [InlineData("rotate(1)")]
    [InlineData("rotate(1.deg)")]
    [InlineData("rotate(45px)")]
    [InlineData("scale(1px)")]
    [InlineData("matrix(1,0,0,1,0)")]
    [InlineData("calc(1px)")]
    [InlineData("translate(1px),scale(2)")]
    [InlineData("perspective(-1px)")]
    public void CssInvalidListsThrowLikeDomMatrix(string value)
    {
        Assert.Equal($"Failed to construct 'DOMMatrix': Failed to parse '{value}'.",
            Assert.Throws<ArgumentException>(() => D3.InterpolateTransformCss(value, "none")).Message);
    }

    [Theory]
    [InlineData("translate(50%)")]
    [InlineData("translateX(1em)")]
    [InlineData("translate(1px, 2vw)")]
    public void CssRelativeLengthsThrowLikeDomMatrix(string value)
    {
        Assert.Equal("Failed to construct 'DOMMatrix': Lengths must be absolute, not relative units.",
            Assert.Throws<ArgumentException>(() => D3.InterpolateTransformCss(value, "none")).Message);
    }

    [Fact]
    public void CssNullIsTheStringNullWhichDoesNotParse()
    {
        Assert.Throws<ArgumentException>(() => D3.InterpolateTransformCss(null, "none"));
    }

    // Values from the CSS Transforms / DOMMatrix formulas (sin/cos via JS Math, exact for multiples of 90°).
    [Fact]
    public void CssFunctionsProduceTheSpecMatrix()
    {
        // rotate(90deg) is exact; rotate(0.25turn) and rotate(100grad) are 90° too.
        Assert.Equal("rotate(90deg)", D3.InterpolateTransformCss("none", "rotate(90deg)")(1));
        Assert.Equal("rotate(90deg)", D3.InterpolateTransformCss("none", "rotate(0.25turn)")(1));
        Assert.Equal("rotate(90deg)", D3.InterpolateTransformCss("none", "rotate(100grad)")(1));
        // rotateX(60deg): d = cos(60°) = 0.5000000000000001 (JS Math.cos(60 * Math.PI / 180)).
        Assert.Equal("scale(1,0.5000000000000001)", D3.InterpolateTransformCss("none", "rotateX(60deg)")(1));
        // 3D functions that leave the 2D part alone.
        Assert.Equal("translate(10px, 0px)", D3.InterpolateTransformCss("none", "perspective(100px) translate3d(10px, 0, 5px) scaleZ(2)")(1));
        Assert.Equal("translate(1px, 2px) scale(3,4)", D3.InterpolateTransformCss("none", "matrix3d(3,0,0,0, 0,4,0,0, 0,0,1,0, 1,2,0,1)")(1));
        // Comments and missing white space between functions are allowed.
        Assert.Equal("translate(10px, 5px) scale(2,2)", D3.InterpolateTransformCss("none", "translate(10px,5px)/* x */scale(2)")(1));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("foo")]
    [InlineData("translate(10px)")]
    [InlineData("translate(1.)")]
    [InlineData("translate(1,2,3)")]
    [InlineData("rotate(1, 2)")]
    [InlineData("scale()")]
    [InlineData("translate(1) scale(2),")]
    [InlineData("translate(1) scale(2) bar")]
    [InlineData("translateX(10)")]
    [InlineData("translate(1e)")]
    public void SvgEmptyOrInvalidListsAreTheIdentity(string? value)
    {
        Assert.Equal("", D3.InterpolateTransformSvg(value, null)(0.5));
    }

    [Fact]
    public void SvgArgumentsAreStoredAsFloatsLikeBrowsers()
    {
        Assert.Equal("translate(" + Js.NumberToString((double)0.1f) + ", " + Js.NumberToString((double)0.2f) + ")",
            D3.InterpolateTransformSvg(null, "translate(0.1, 0.2)")(1));
        Assert.Equal("translate(0.10000000149011612, 0.20000000298023224)", D3.InterpolateTransformSvg(null, "translate(0.1, 0.2)")(1));
        Assert.Equal("translate(10, 20) rotate(45) scale(2,3)", D3.InterpolateTransformSvg(null, "translate(10 20)rotate(45),scale(2 3)")(1));
        // scale(-1) then translate(15, -3): the translation is applied in the scaled system.
        Assert.Equal("translate(-15, 3) rotate(180)", D3.InterpolateTransformSvg(null, "scale(-1) , translate(+1.5e1-3)")(1));
    }
}
