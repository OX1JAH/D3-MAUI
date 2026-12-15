// Port of d3-scale/test/diverging-test.js
namespace D3Net.Tests;

public class ScaleDivergingTest
{
    // it("scaleDiverging() has the expected defaults", () => {
    [Fact]
    public void ScaleDivergingHasTheExpectedDefaults()
    {
        var s = D3.ScaleDiverging();
        ScaleAssert.DeepEqual([0, 0.5, 1], s.Domain());
        ScaleAssert.StrictEqual(0.42, s.Interpolator()(0.42));
        Assert.False(s.Clamp());
        ScaleAssert.StrictEqual(-0.5, s.Invoke(-0.5));
        ScaleAssert.StrictEqual(0.0, s.Invoke(0.0));
        ScaleAssert.StrictEqual(0.5, s.Invoke(0.5));
        ScaleAssert.StrictEqual(1.0, s.Invoke(1.0));
        ScaleAssert.StrictEqual(1.5, s.Invoke(1.5));
    }

    // it("diverging.clamp(true) enables clamping", () => {
    [Fact]
    public void DivergingClampTrueEnablesClamping()
    {
        var s = D3.ScaleDiverging().Clamp(true);
        Assert.True(s.Clamp());
        ScaleAssert.StrictEqual(0.0, s.Invoke(-0.5));
        ScaleAssert.StrictEqual(0.0, s.Invoke(0.0));
        ScaleAssert.StrictEqual(0.5, s.Invoke(0.5));
        ScaleAssert.StrictEqual(1.0, s.Invoke(1.0));
        ScaleAssert.StrictEqual(1.0, s.Invoke(1.5));
    }

    // it("diverging.domain() coerces domain values to numbers", () => {
    [Fact]
    public void DivergingDomainCoercesDomainValuesToNumbers()
    {
        var s = D3.ScaleDiverging().Domain(["-1.20", " 0", "2.40"]);
        ScaleAssert.DeepEqual([-1.2, 0, 2.4], s.Domain());
        ScaleAssert.StrictEqual(0.000, s.Invoke(-1.2));
        ScaleAssert.StrictEqual(0.625, s.Invoke(0.6));
        ScaleAssert.StrictEqual(1.000, s.Invoke(2.4));
    }

    // it("diverging.domain() accepts an iterable", () => {
    [Fact]
    public void DivergingDomainAcceptsAnIterable()
    {
        var s = D3.ScaleDiverging().Domain(new HashSet<double> { -1.2, 0, 2.4 });
        ScaleAssert.DeepEqual([-1.2, 0, 2.4], s.Domain());
    }

    // it("diverging.domain() handles a degenerate domain", () => {
    [Fact]
    public void DivergingDomainHandlesADegenerateDomain()
    {
        var s = D3.ScaleDiverging().Domain([2, 2, 3]);
        ScaleAssert.DeepEqual([2, 2, 3], s.Domain());
        ScaleAssert.StrictEqual(0.5, s.Invoke(-1.2));
        ScaleAssert.StrictEqual(0.5, s.Invoke(0.6));
        ScaleAssert.StrictEqual(0.7, s.Invoke(2.4));
        ScaleAssert.DeepEqual([1, 2, 2], s.Domain([1, 2, 2]).Domain());
        ScaleAssert.StrictEqual(-1, s.Invoke(-1.0));
        ScaleAssert.StrictEqual(-0.25, s.Invoke(0.5));
        ScaleAssert.StrictEqual(0.5, s.Invoke(2.4));
        ScaleAssert.DeepEqual([2, 2, 2], s.Domain([2, 2, 2]).Domain());
        ScaleAssert.StrictEqual(0.5, s.Invoke(-1.0));
        ScaleAssert.StrictEqual(0.5, s.Invoke(0.5));
        ScaleAssert.StrictEqual(0.5, s.Invoke(2.4));
    }

    // it("diverging.domain() handles a descending domain", () => {
    [Fact]
    public void DivergingDomainHandlesADescendingDomain()
    {
        var s = D3.ScaleDiverging().Domain([4, 2, 1]);
        ScaleAssert.DeepEqual([4, 2, 1], s.Domain());
        ScaleAssert.StrictEqual(0.9, s.Invoke(1.2));
        ScaleAssert.StrictEqual(0.5, s.Invoke(2.0));
        ScaleAssert.StrictEqual(0.25, s.Invoke(3.0));
    }

    // it("divergingLog.domain() handles a descending domain", () => {
    [Fact]
    public void DivergingLogDomainHandlesADescendingDomain()
    {
        var s = D3.ScaleDivergingLog().Domain([3, 2, 1]);
        ScaleAssert.DeepEqual([3, 2, 1], s.Domain());
        ScaleAssert.StrictEqual(1 - 0.1315172029168969, s.Invoke(1.2));
        ScaleAssert.StrictEqual(1 - 0.5000000000000000, s.Invoke(2.0));
        ScaleAssert.StrictEqual(1 - 0.9149213210862197, s.Invoke(2.8));
    }

    // it("divergingLog.domain() handles a descending negative domain", () => {
    [Fact]
    public void DivergingLogDomainHandlesADescendingNegativeDomain()
    {
        var s = D3.ScaleDivergingLog().Domain([-1, -2, -3]);
        ScaleAssert.DeepEqual([-1, -2, -3], s.Domain());
        ScaleAssert.StrictEqual(0.1315172029168969, s.Invoke(-1.2));
        ScaleAssert.StrictEqual(0.5000000000000000, s.Invoke(-2.0));
        ScaleAssert.StrictEqual(0.9149213210862197, s.Invoke(-2.8));
    }

    // it("diverging.domain() handles a non-numeric domain", () => {
    [Fact]
    public void DivergingDomainHandlesANonNumericDomain()
    {
        var s = D3.ScaleDiverging().Domain([double.NaN, 2, 3]);
        Assert.True(double.IsNaN(s.Domain()[0]));
        Assert.True(double.IsNaN(s.Invoke(-1.2)));
        Assert.True(double.IsNaN(s.Invoke(0.6)));
        ScaleAssert.StrictEqual(0.7, s.Invoke(2.4));
        Assert.True(double.IsNaN(s.Domain([1, double.NaN, 2]).Domain()[1]));
        Assert.True(double.IsNaN(s.Invoke(-1.0)));
        Assert.True(double.IsNaN(s.Invoke(0.5)));
        Assert.True(double.IsNaN(s.Invoke(2.4)));
        Assert.True(double.IsNaN(s.Domain([0, 1, double.NaN]).Domain()[2]));
        ScaleAssert.StrictEqual(-0.5, s.Invoke(-1.0));
        ScaleAssert.StrictEqual(0.25, s.Invoke(0.5));
        Assert.True(double.IsNaN(s.Invoke(2.4)));
    }

    // it("diverging.domain() only considers the first three elements of the domain", () => {
    [Fact]
    public void DivergingDomainOnlyConsidersTheFirstThreeElementsOfTheDomain()
    {
        var s = D3.ScaleDiverging().Domain([-1, 100, 200, 3]);
        ScaleAssert.DeepEqual([-1, 100, 200], s.Domain());
    }

    // it("diverging.copy() returns an isolated copy of the scale", () => {
    [Fact]
    public void DivergingCopyReturnsAnIsolatedCopyOfTheScale()
    {
        var s1 = D3.ScaleDiverging().Domain([1, 2, 3]).Clamp(true);
        var s2 = s1.Copy();
        ScaleAssert.DeepEqual([1, 2, 3], s2.Domain());
        Assert.True(s2.Clamp());
        s1.Domain([-1, 1, 2]);
        ScaleAssert.DeepEqual([1, 2, 3], s2.Domain());
        s1.Clamp(false);
        Assert.True(s2.Clamp());
        s2.Domain([3, 4, 5]);
        ScaleAssert.DeepEqual([-1, 1, 2], s1.Domain());
        s2.Clamp(true);
        Assert.False(s1.Clamp());
    }

    // it("diverging.range() returns the computed range", () => {
    [Fact]
    public void DivergingRangeReturnsTheComputedRange()
    {
        var s = D3.ScaleDiverging((double t) => t * 2 + 1);
        ScaleAssert.DeepEqual([1, 2, 3], s.Range());
    }

    // it("diverging.interpolator(interpolator) sets the interpolator", () => {
    [Fact]
    public void DivergingInterpolatorInterpolatorSetsTheInterpolator()
    {
        Func<double, double> i0 = t => t;
        Func<double, double> i1 = t => t * 2;
        var s = D3.ScaleDiverging(i0);
        Assert.Same(i0, s.Interpolator());
        Assert.Same(s, s.Interpolator(i1));
        Assert.Same(i1, s.Interpolator());
        ScaleAssert.StrictEqual(-1.0, s.Invoke(-0.5));
        ScaleAssert.StrictEqual(0.0, s.Invoke(0.0));
        ScaleAssert.StrictEqual(1.0, s.Invoke(0.5));
    }

    // it("diverging.range(range) sets the interpolator", () => {
    [Fact]
    public void DivergingRangeRangeSetsTheInterpolator()
    {
        var s = D3.ScaleDiverging().Range([1, 3, 10]);
        ScaleAssert.StrictEqual(3, s.Interpolator()(0.5));
        ScaleAssert.DeepEqual([1, 3, 10], s.Range());
    }

    // it("diverging.range(range) ignores additional values", () => {
    [Fact]
    public void DivergingRangeRangeIgnoresAdditionalValues()
    {
        var s = D3.ScaleDiverging().Range([1, 3, 10, 20]);
        ScaleAssert.StrictEqual(3, s.Interpolator()(0.5));
        ScaleAssert.DeepEqual([1, 3, 10], s.Range());
    }

    // it("scaleDiverging(range) sets the interpolator", () => {
    [Fact]
    public void ScaleDivergingRangeSetsTheInterpolator()
    {
        var s = D3.ScaleDiverging([1, 3, 10]);
        ScaleAssert.StrictEqual(3, s.Interpolator()(0.5));
        ScaleAssert.DeepEqual([1, 3, 10], s.Range());
    }

    // it("diverging.unknown(value) sets the return value for undefined, null, and NaN input", () => {
    [Fact]
    public void DivergingUnknownValueSetsTheReturnValueForUndefinedNullAndNaNInput()
    {
        var s = D3.ScaleDiverging().Unknown(-1);
        ScaleAssert.StrictEqual(-1, s.Invoke((object?)null)); // null
        ScaleAssert.StrictEqual(-1, s.Invoke((object?)null)); // undefined
        ScaleAssert.StrictEqual(-1, s.Invoke(double.NaN));
        ScaleAssert.StrictEqual(-1, s.Invoke("N/A"));
        ScaleAssert.StrictEqual(0.4, s.Invoke(0.4));
    }
}
