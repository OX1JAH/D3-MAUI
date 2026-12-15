// Port of d3-scale/test/sequential-test.js
namespace D3Net.Tests;

public class ScaleSequentialTest
{
    // it("scaleSequential() has the expected defaults", () => {
    [Fact]
    public void ScaleSequentialHasTheExpectedDefaults()
    {
        var s = D3.ScaleSequential();
        ScaleAssert.DeepEqual([0, 1], s.Domain());
        ScaleAssert.StrictEqual(0.42, s.Interpolator()(0.42));
        Assert.False(s.Clamp());
        Assert.True(double.IsNaN(s.Unknown())); // undefined
        ScaleAssert.StrictEqual(-0.5, s.Invoke(-0.5));
        ScaleAssert.StrictEqual(0.0, s.Invoke(0.0));
        ScaleAssert.StrictEqual(0.5, s.Invoke(0.5));
        ScaleAssert.StrictEqual(1.0, s.Invoke(1.0));
        ScaleAssert.StrictEqual(1.5, s.Invoke(1.5));
    }

    // it("sequential.clamp(true) enables clamping", () => {
    [Fact]
    public void SequentialClampTrueEnablesClamping()
    {
        var s = D3.ScaleSequential().Clamp(true);
        Assert.True(s.Clamp());
        ScaleAssert.StrictEqual(0.0, s.Invoke(-0.5));
        ScaleAssert.StrictEqual(0.0, s.Invoke(0.0));
        ScaleAssert.StrictEqual(0.5, s.Invoke(0.5));
        ScaleAssert.StrictEqual(1.0, s.Invoke(1.0));
        ScaleAssert.StrictEqual(1.0, s.Invoke(1.5));
    }

    // it("sequential.unknown(value) sets the return value for undefined and NaN input", () => {
    [Fact]
    public void SequentialUnknownValueSetsTheReturnValueForUndefinedAndNaNInput()
    {
        var s = D3.ScaleSequential().Unknown(-1);
        ScaleAssert.StrictEqual(-1, s.Unknown());
        ScaleAssert.StrictEqual(-1, s.Invoke((object?)null)); // undefined
        ScaleAssert.StrictEqual(-1, s.Invoke(double.NaN));
        ScaleAssert.StrictEqual(-1, s.Invoke("N/A"));
        ScaleAssert.StrictEqual(0.4, s.Invoke(0.4));
    }

    // it("sequential.domain() coerces domain values to numbers", () => {
    [Fact]
    public void SequentialDomainCoercesDomainValuesToNumbers()
    {
        var s = D3.ScaleSequential().Domain(["-1.20", "2.40"]);
        ScaleAssert.DeepEqual([-1.2, 2.4], s.Domain());
        ScaleAssert.StrictEqual(0.0, s.Invoke(-1.2));
        ScaleAssert.StrictEqual(0.5, s.Invoke(0.6));
        ScaleAssert.StrictEqual(1.0, s.Invoke(2.4));
    }

    // it("sequential.domain() accepts an iterable", () => {
    [Fact]
    public void SequentialDomainAcceptsAnIterable()
    {
        var s = D3.ScaleSequential().Domain(new HashSet<string> { "-1.20", "2.40" });
        ScaleAssert.DeepEqual([-1.2, 2.4], s.Domain());
    }

    // it("sequential.domain() handles a degenerate domain", () => {
    [Fact]
    public void SequentialDomainHandlesADegenerateDomain()
    {
        var s = D3.ScaleSequential().Domain([2, 2]);
        ScaleAssert.DeepEqual([2, 2], s.Domain());
        ScaleAssert.StrictEqual(0.5, s.Invoke(-1.2));
        ScaleAssert.StrictEqual(0.5, s.Invoke(0.6));
        ScaleAssert.StrictEqual(0.5, s.Invoke(2.4));
    }

    // it("sequential.domain() handles a non-numeric domain", () => {
    [Fact]
    public void SequentialDomainHandlesANonNumericDomain()
    {
        var s = D3.ScaleSequential().Domain([double.NaN, 2]);
        Assert.True(double.IsNaN(s.Domain()[0]));
        ScaleAssert.StrictEqual(2, s.Domain()[1]);
        Assert.True(double.IsNaN(s.Invoke(-1.2)));
        Assert.True(double.IsNaN(s.Invoke(0.6)));
        Assert.True(double.IsNaN(s.Invoke(2.4)));
    }

    // it("sequential.domain() only considers the first and second element of the domain", () => {
    [Fact]
    public void SequentialDomainOnlyConsidersTheFirstAndSecondElementOfTheDomain()
    {
        var s = D3.ScaleSequential().Domain([-1, 100, 200]);
        ScaleAssert.DeepEqual([-1, 100], s.Domain());
    }

    // it("sequential.copy() returns an isolated copy of the scale", () => {
    [Fact]
    public void SequentialCopyReturnsAnIsolatedCopyOfTheScale()
    {
        var s1 = D3.ScaleSequential().Domain([1, 3]).Clamp(true);
        var s2 = s1.Copy();
        ScaleAssert.DeepEqual([1, 3], s2.Domain());
        Assert.True(s2.Clamp());
        s1.Domain([-1, 2]);
        ScaleAssert.DeepEqual([1, 3], s2.Domain());
        s1.Clamp(false);
        Assert.True(s2.Clamp());
        s2.Domain([3, 4]);
        ScaleAssert.DeepEqual([-1, 2], s1.Domain());
        s2.Clamp(true);
        Assert.False(s1.Clamp());
    }

    // it("sequential.interpolator(interpolator) sets the interpolator", () => {
    [Fact]
    public void SequentialInterpolatorInterpolatorSetsTheInterpolator()
    {
        Func<double, double> i0 = t => t;
        Func<double, double> i1 = t => t * 2;
        var s = D3.ScaleSequential(i0);
        Assert.Same(i0, s.Interpolator());
        Assert.Same(s, s.Interpolator(i1));
        Assert.Same(i1, s.Interpolator());
        ScaleAssert.StrictEqual(-1.0, s.Invoke(-0.5));
        ScaleAssert.StrictEqual(0.0, s.Invoke(0.0));
        ScaleAssert.StrictEqual(1.0, s.Invoke(0.5));
    }

    // it("sequential.range() returns the computed range", () => {
    [Fact]
    public void SequentialRangeReturnsTheComputedRange()
    {
        var s = D3.ScaleSequential((double t) => t * 2 + 1);
        ScaleAssert.DeepEqual([1, 3], s.Range());
    }

    // it("sequential.range(range) sets the interpolator", () => {
    [Fact]
    public void SequentialRangeRangeSetsTheInterpolator()
    {
        var s = D3.ScaleSequential().Range([1, 3]);
        ScaleAssert.StrictEqual(2, s.Interpolator()(0.5));
        ScaleAssert.DeepEqual([1, 3], s.Range());
    }

    // it("sequential.range(range) ignores additional values", () => {
    [Fact]
    public void SequentialRangeRangeIgnoresAdditionalValues()
    {
        var s = D3.ScaleSequential().Range([1, 3, 10]);
        ScaleAssert.StrictEqual(2, s.Interpolator()(0.5));
        ScaleAssert.DeepEqual([1, 3], s.Range());
    }

    // it("scaleSequential(range) sets the interpolator", () => {
    [Fact]
    public void ScaleSequentialRangeSetsTheInterpolator()
    {
        var s = D3.ScaleSequential([1, 3]);
        ScaleAssert.StrictEqual(2, s.Interpolator()(0.5));
        ScaleAssert.DeepEqual([1, 3], s.Range());
    }
}
