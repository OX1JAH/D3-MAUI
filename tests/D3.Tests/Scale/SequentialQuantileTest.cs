// Port of d3-scale/test/sequentialQuantile-test.js
namespace D3Net.Tests;

public class ScaleSequentialQuantileTest
{
    // it("sequentialQuantile() clamps", () => {
    [Fact]
    public void SequentialQuantileClamps()
    {
        var s = D3.ScaleSequentialQuantile().Domain([0, 1, 2, 3, 10]);
        ScaleAssert.StrictEqual(0, s.Invoke(-1));
        ScaleAssert.StrictEqual(0, s.Invoke(0));
        ScaleAssert.StrictEqual(0.25, s.Invoke(1));
        ScaleAssert.StrictEqual(1, s.Invoke(10));
        ScaleAssert.StrictEqual(1, s.Invoke(20));
    }

    // it("sequentialQuantile().domain() sorts the domain", () => {
    [Fact]
    public void SequentialQuantileDomainSortsTheDomain()
    {
        var s = D3.ScaleSequentialQuantile().Domain([0, 2, 9, 0.1, 10]);
        ScaleAssert.DeepEqual([0, 0.1, 2, 9, 10], s.Domain());
    }

    // it("sequentialQuantile().range() returns the computed range", () => {
    [Fact]
    public void SequentialQuantileRangeReturnsTheComputedRange()
    {
        var s = D3.ScaleSequentialQuantile().Domain([0, 2, 9, 0.1, 10]);
        ScaleAssert.DeepEqual([0.0 / 4, 1.0 / 4, 2.0 / 4, 3.0 / 4, 4.0 / 4], s.Range());
    }

    // it("sequentialQuantile().quantiles(n) computes n + 1 quantiles", () => {
    [Fact]
    public void SequentialQuantileQuantilesNComputesN1Quantiles()
    {
        var s = D3.ScaleSequentialQuantile().Domain(Enumerable.Range(0, 2000).Select(i => 2.0 * i / 1999));
        ScaleAssert.DeepEqual([0, 0.5, 1, 1.5, 2], s.Quantiles(4));
    }
}
