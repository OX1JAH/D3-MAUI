// Port of d3-scale/test/radial-test.js
namespace D3Net.Tests;

// ScaleRadial is numeric (double outputs); JS undefined output is NaN (the default unknown).
public class ScaleRadialTest
{
    // it("scaleRadial() has the expected defaults", () => {
    [Fact]
    public void ScaleRadialHasTheExpectedDefaults()
    {
        var s = D3.ScaleRadial();
        ScaleAssert.DeepEqual([0, 1], s.Domain());
        ScaleAssert.DeepEqual([0, 1], s.Range());
        Assert.False(s.Clamp());
        Assert.False(s.Round());
    }

    // it("scaleRadial(range) sets the range", () => {
    [Fact]
    public void ScaleRadialRangeSetsTheRange()
    {
        var s = D3.ScaleRadial([100, 200]);
        ScaleAssert.DeepEqual([0, 1], s.Domain());
        ScaleAssert.DeepEqual([100, 200], s.Range());
        ScaleAssert.StrictEqual(158.11388300841898, s.Invoke(0.5));
    }

    // it("scaleRadial(domain, range) sets the range", () => {
    [Fact]
    public void ScaleRadialDomainRangeSetsTheRange()
    {
        var s = D3.ScaleRadial([1, 2], [10, 20]);
        ScaleAssert.DeepEqual([1, 2], s.Domain());
        ScaleAssert.DeepEqual([10, 20], s.Range());
        ScaleAssert.StrictEqual(15.811388300841896, s.Invoke(1.5));
    }

    // it("radial(x) maps a domain value x to a range value y", () => {
    [Fact]
    public void RadialXMapsADomainValueXToARangeValueY()
    {
        ScaleAssert.StrictEqual(1.5811388300841898, D3.ScaleRadial([1, 2]).Invoke(0.5));
    }

    // it("radial(x) ignores extra range values if the domain is smaller than the range", () => {
    [Fact]
    public void RadialXIgnoresExtraRangeValuesIfTheDomainIsSmallerThanTheRange()
    {
        ScaleAssert.StrictEqual(2.5495097567963922, D3.ScaleRadial().Domain([-10, 0]).Range([2, 3, 4]).Clamp(true).Invoke(-5));
        ScaleAssert.StrictEqual(3, D3.ScaleRadial().Domain([-10, 0]).Range([2, 3, 4]).Clamp(true).Invoke(50));
    }

    // it("radial(x) ignores extra domain values if the range is smaller than the domain", () => {
    [Fact]
    public void RadialXIgnoresExtraDomainValuesIfTheRangeIsSmallerThanTheDomain()
    {
        ScaleAssert.StrictEqual(2.5495097567963922, D3.ScaleRadial().Domain([-10, 0, 100]).Range([2, 3]).Clamp(true).Invoke(-5));
        ScaleAssert.StrictEqual(3, D3.ScaleRadial().Domain([-10, 0, 100]).Range([2, 3]).Clamp(true).Invoke(50));
    }

    // it("radial(x) maps an empty domain to the middle of the range", () => {
    [Fact]
    public void RadialXMapsAnEmptyDomainToTheMiddleOfTheRange()
    {
        ScaleAssert.StrictEqual(1.5811388300841898, D3.ScaleRadial().Domain([0, 0]).Range([1, 2]).Invoke(0));
        ScaleAssert.StrictEqual(1.5811388300841898, D3.ScaleRadial().Domain([0, 0]).Range([2, 1]).Invoke(1));
    }

    // it("radial(x) can map a bilinear domain with two values to the corresponding range", () => {
    [Fact]
    public void RadialXCanMapABilinearDomainWithTwoValuesToTheCorrespondingRange()
    {
        var s = D3.ScaleRadial().Domain([1, 2]);
        ScaleAssert.DeepEqual([1, 2], s.Domain());
        ScaleAssert.StrictEqual(-0.7071067811865476, s.Invoke(0.5));
        ScaleAssert.StrictEqual(0.0, s.Invoke(1.0));
        ScaleAssert.StrictEqual(0.7071067811865476, s.Invoke(1.5));
        ScaleAssert.StrictEqual(1.0, s.Invoke(2.0));
        ScaleAssert.StrictEqual(1.224744871391589, s.Invoke(2.5));
        ScaleAssert.StrictEqual(0.75, s.Invert(-0.5));
        ScaleAssert.StrictEqual(1.0, s.Invert(0.0));
        ScaleAssert.StrictEqual(1.25, s.Invert(0.5));
        ScaleAssert.StrictEqual(2.0, s.Invert(1.0));
        ScaleAssert.StrictEqual(3.25, s.Invert(1.5));
    }

    // it("radial(NaN) returns undefined", () => {
    [Fact]
    public void RadialNaNReturnsUndefined()
    {
        var s = D3.ScaleRadial();
        Assert.True(double.IsNaN(s.Invoke(double.NaN)));
        Assert.True(double.IsNaN(s.Invoke((object?)null))); // undefined
        Assert.True(double.IsNaN(s.Invoke("foo")));
        Assert.True(double.IsNaN(s.Invoke(new Dictionary<string, object?>()))); // {}
    }

    // it("radial.unknown(unknown)(NaN) returns the specified unknown value", () => {
    //   assert.strictEqual(scaleRadial().unknown("foo")(NaN), "foo");
    // ScaleRadial's output (and so its unknown value) is typed double, so a string unknown is not expressible; the
    // same behaviour is checked with a numeric unknown value.
    [Fact]
    public void RadialUnknownUnknownNaNReturnsTheSpecifiedUnknownValue()
    {
        ScaleAssert.StrictEqual(-42, D3.ScaleRadial().Unknown(-42).Invoke(double.NaN));
    }

    // it("radial(x) can handle a negative range", () => {
    [Fact]
    public void RadialXCanHandleANegativeRange()
    {
        ScaleAssert.StrictEqual(-1.5811388300841898, D3.ScaleRadial([-1, -2]).Invoke(0.5));
    }

    // it("radial(x) can clamp negative values", () => {
    [Fact]
    public void RadialXCanClampNegativeValues()
    {
        ScaleAssert.StrictEqual(-1, D3.ScaleRadial([-1, -2]).Clamp(true).Invoke(-0.5));
        ScaleAssert.StrictEqual(0, D3.ScaleRadial().Clamp(true).Invoke(-0.5));
        ScaleAssert.StrictEqual(1, D3.ScaleRadial([-0.25, 0], [1, 2]).Clamp(true).Invoke(-0.5));
    }
}
