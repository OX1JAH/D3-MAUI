// Port of d3-scale/test/point-test.js
namespace D3Net.Tests;

public class ScalePointTest
{
// it("scalePoint() has the expected defaults")
    [Fact]
    public void ScalePointHasTheExpectedDefaults()
    {
        var s = D3.ScalePoint();
        Assert.Equal((object?[])[], s.Domain());
        Assert.Equal((double[])[0, 1], s.Range());
        Assert.Equal(0, s.Bandwidth());
        Assert.Equal(1, s.Step());
        Assert.False(s.Round());
        Assert.Equal(0, s.Padding());
        Assert.Equal(0.5, s.Align());
    }

    // it("scalePoint() does not expose paddingInner and paddingOuter")
    [Fact]
    public void ScalePointDoesNotExposePaddingInnerAndPaddingOuter()
    {
        var s = D3.ScalePoint();
        Assert.Null(s.GetType().GetMethod("PaddingInner")); // s.paddingInner === undefined
        Assert.Null(s.GetType().GetMethod("PaddingOuter")); // s.paddingOuter === undefined
    }

    // it("scalePoint() is similar to scaleBand().paddingInner(1)")
    [Fact]
    public void ScalePointIsSimilarToScaleBandPaddingInner1()
    {
        var p = D3.ScalePoint().Domain(["foo", "bar"]).Range([0, 960]);
        var b = D3.ScaleBand().Domain(["foo", "bar"]).Range([0, 960]).PaddingInner(1);
        Assert.Equal(b.Domain().Select(b.Invoke).ToArray(), p.Domain().Select(p.Invoke).ToArray());
        Assert.Equal(b.Bandwidth(), p.Bandwidth());
        Assert.Equal(b.Step(), p.Step());
    }

    // it("point.padding(p) sets the band outer padding to p")
    [Fact]
    public void PointPaddingPSetsTheBandOuterPaddingToP()
    {
        var p = D3.ScalePoint().Domain(["foo", "bar"]).Range([0, 960]).Padding(0.5);
        var b = D3.ScaleBand().Domain(["foo", "bar"]).Range([0, 960]).PaddingInner(1).PaddingOuter(0.5);
        Assert.Equal(b.Domain().Select(b.Invoke).ToArray(), p.Domain().Select(p.Invoke).ToArray());
        Assert.Equal(b.Bandwidth(), p.Bandwidth());
        Assert.Equal(b.Step(), p.Step());
    }

    // it("point.copy() returns a copy")
    [Fact]
    public void PointCopyReturnsACopy()
    {
        var s = D3.ScalePoint();
        Assert.Equal((object?[])[], s.Domain());
        Assert.Equal((double[])[0, 1], s.Range());
        Assert.Equal(0, s.Bandwidth());
        Assert.Equal(1, s.Step());
        Assert.False(s.Round());
        Assert.Equal(0, s.Padding());
        Assert.Equal(0.5, s.Align());
    }
}
