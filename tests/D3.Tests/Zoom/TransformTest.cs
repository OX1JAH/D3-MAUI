// Port of d3-zoom/test/transform-test.js
namespace D3Net.Tests;

public class ZoomTransformTest
{
    // it("zoomIdentity transform contains k = 1, x = y = 0")
    [Fact]
    public void ZoomIdentityTransformContainsK1XY0()
    {
        Assert.Equal(new ZoomTransform(1, 0, 0), D3.ZoomIdentity);
    }

    // it("transform.scale(k) returns a new transform scaled with k")
    [Fact]
    public void TransformScaleReturnsANewTransformScaledWithK()
    {
        var transform = D3.ZoomIdentity.Scale(2.5);
        Assert.Equal(new ZoomTransform(5, 0, 0), transform.Scale(2));
    }

    // it("transform.translate(x, y) returns a new transform translated with x and y")
    [Fact]
    public void TransformTranslateReturnsANewTransformTranslatedWithXAndY()
    {
        var transform = D3.ZoomIdentity.Translate(2, 3);
        Assert.Equal(new ZoomTransform(1, -2, 7), transform.Translate(-4, 4));
        Assert.Equal(new ZoomTransform(2, -6, 11), transform.Scale(2).Translate(-4, 4));
    }

    // it("transform.apply([x, y]) returns the transformation of the specified point")
    [Fact]
    public void TransformApplyReturnsTheTransformationOfTheSpecifiedPoint()
    {
        Assert.Equal([10, 13], D3.ZoomIdentity.Translate(2, 3).Scale(2).Apply([4, 5]));
    }

    // it("transform.applyX(x) returns the transformation of the specified x-coordinate")
    [Fact]
    public void TransformApplyXReturnsTheTransformationOfTheSpecifiedXCoordinate()
    {
        Assert.Equal(10, D3.ZoomIdentity.Translate(2, 0).Scale(2).ApplyX(4));
    }

    // it("transform.applyY(y) returns the transformation of the specified y-coordinate")
    [Fact]
    public void TransformApplyYReturnsTheTransformationOfTheSpecifiedYCoordinate()
    {
        Assert.Equal(13, D3.ZoomIdentity.Translate(0, 3).Scale(2).ApplyY(5));
    }

    // it("transform.invert([x, y]) returns the inverse transformation of the specified point")
    [Fact]
    public void TransformInvertReturnsTheInverseTransformationOfTheSpecifiedPoint()
    {
        Assert.Equal([1, 1], D3.ZoomIdentity.Translate(2, 3).Scale(2).Invert([4, 5]));
    }

    // it("transform.invertX(x) returns the inverse transformation of the specified x-coordinate")
    [Fact]
    public void TransformInvertXReturnsTheInverseTransformationOfTheSpecifiedXCoordinate()
    {
        Assert.Equal(1, D3.ZoomIdentity.Translate(2, 0).Scale(2).InvertX(4));
    }

    // it("transform.invertY(y) returns the inverse transformation of the specified y-coordinate")
    [Fact]
    public void TransformInvertYReturnsTheInverseTransformationOfTheSpecifiedYCoordinate()
    {
        Assert.Equal(1, D3.ZoomIdentity.Translate(0, 3).Scale(2).InvertY(5));
    }

    // transform.rescaleX(x)

    // transform.rescaleY(y)

    // it("transform.toString() returns a string representing the SVG transform")
    [Fact]
    public void TransformToStringReturnsAStringRepresentingTheSvgTransform()
    {
        Assert.Equal("translate(0,0) scale(1)", D3.ZoomIdentity.ToString());
    }
}
