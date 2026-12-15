// Port of d3-scale/test/quantile-test.js
namespace D3Net.Tests;

public class ScaleQuantileTest
{
    private static readonly double[] Data = [3, 6, 7, 8, 8, 10, 13, 15, 16, 20];

    private static double[] Map(ScaleQuantile<double> s, double[] xs) => xs.Select(x => s.Invoke(x)).ToArray();

    private static object[] Map(ScaleQuantile<object> s, double[] xs) => xs.Select(x => s.Invoke(x)).ToArray();

    // it("scaleQuantile() has the expected default", () => {
    [Fact]
    public void ScaleQuantileHasTheExpectedDefault()
    {
        var s = D3.ScaleQuantile();
        ScaleAssert.DeepEqual([], s.Domain());
        ScaleAssert.DeepEqual([], s.Range());
        Assert.True(double.IsNaN(s.Unknown())); // undefined
    }

    // it("quantile(x) uses the R-7 algorithm to compute quantiles", () => {
    [Fact]
    public void QuantileXUsesTheR7AlgorithmToComputeQuantiles()
    {
        var s = D3.ScaleQuantile().Domain(Data).Range([0, 1, 2, 3]);
        ScaleAssert.DeepEqual([0, 0, 0, 0, 0], Map(s, [3, 6, 6.9, 7, 7.1]));
        ScaleAssert.DeepEqual([1, 1], Map(s, [8, 8.9]));
        ScaleAssert.DeepEqual([2, 2, 2, 2], Map(s, [9, 9.1, 10, 13]));
        ScaleAssert.DeepEqual([3, 3, 3, 3, 3], Map(s, [14.9, 15, 15.1, 16, 20]));
        s.Domain([3, 6, 7, 8, 8, 9, 10, 13, 15, 16, 20]).Range([0, 1, 2, 3]);
        ScaleAssert.DeepEqual([0, 0, 0, 0, 0], Map(s, [3, 6, 6.9, 7, 7.1]));
        ScaleAssert.DeepEqual([1, 1], Map(s, [8, 8.9]));
        ScaleAssert.DeepEqual([2, 2, 2, 2], Map(s, [9, 9.1, 10, 13]));
        ScaleAssert.DeepEqual([3, 3, 3, 3, 3], Map(s, [14.9, 15, 15.1, 16, 20]));
    }

    // it("quantile(x) returns undefined if the input value is NaN", () => {
    [Fact]
    public void QuantileXReturnsUndefinedIfTheInputValueIsNaN()
    {
        var s = D3.ScaleQuantile<object?>().Domain(Data).Range([0.0, 1.0, 2.0, 3.0]);
        Assert.Null(s.Invoke(double.NaN));
    }

    // it("quantile.domain() values are sorted in ascending order", () => {
    [Fact]
    public void QuantileDomainValuesAreSortedInAscendingOrder()
    {
        var s = D3.ScaleQuantile().Domain([6, 3, 7, 8, 8, 13, 20, 15, 16, 10]);
        ScaleAssert.DeepEqual(Data, s.Domain());
    }

    // it("quantile.domain() values are coerced to numbers", () => {
    [Fact]
    public void QuantileDomainValuesAreCoercedToNumbers()
    {
        var s = D3.ScaleQuantile().Domain(["6", "13", "20"]);
        ScaleAssert.DeepEqual([6, 13, 20], s.Domain());
    }

    // it("quantile.domain() accepts an iterable", () => {
    [Fact]
    public void QuantileDomainAcceptsAnIterable()
    {
        var s = D3.ScaleQuantile().Domain(new HashSet<double> { 6, 13, 20 });
        ScaleAssert.DeepEqual([6, 13, 20], s.Domain());
    }

    // it("quantile.domain() values are allowed to be zero", () => {
    [Fact]
    public void QuantileDomainValuesAreAllowedToBeZero()
    {
        var s = D3.ScaleQuantile().Domain(new object?[] { 1, 2, 0, 0, null });
        ScaleAssert.DeepEqual([0, 0, 1, 2], s.Domain());
    }

    // it("quantile.domain() non-numeric values are ignored", () => {
    [Fact]
    public void QuantileDomainNonNumericValuesAreIgnored()
    {
        var s = D3.ScaleQuantile().Domain(new object?[] { 6, 3, double.NaN, null, 7, 8, 8, 13, null, 20, 15, 16, 10, double.NaN });
        ScaleAssert.DeepEqual(Data, s.Domain());
    }

    // it("quantile.quantiles() returns the inner thresholds", () => {
    [Fact]
    public void QuantileQuantilesReturnsTheInnerThresholds()
    {
        var s = D3.ScaleQuantile().Domain(Data).Range([0, 1, 2, 3]);
        ScaleAssert.DeepEqual([7.25, 9, 14.5], s.Quantiles());
        s.Domain([3, 6, 7, 8, 8, 9, 10, 13, 15, 16, 20]).Range([0, 1, 2, 3]);
        ScaleAssert.DeepEqual([7.5, 9, 14], s.Quantiles());
    }

    // it("quantile.range() cardinality determines the number of quantiles", () => {
    [Fact]
    public void QuantileRangeCardinalityDeterminesTheNumberOfQuantiles()
    {
        var s = D3.ScaleQuantile<object?>().Domain(Data);
        ScaleAssert.DeepEqual([7.25, 9, 14.5], s.Range([0.0, 1.0, 2.0, 3.0]).Quantiles());
        ScaleAssert.DeepEqual([9], s.Range([0.0, 1.0]).Quantiles());
        ScaleAssert.DeepEqual([6.8, 8, 11.2, 15.2], s.Range(new object?[5]).Quantiles()); // [,,,,,]
        ScaleAssert.DeepEqual([6.5, 8, 9, 13, 15.5], s.Range(new object?[6]).Quantiles()); // [,,,,,,]
    }

    // it("quantile.range() accepts an iterable", () => {
    [Fact]
    public void QuantileRangeAcceptsAnIterable()
    {
        var s = D3.ScaleQuantile().Domain(Data).Range(new HashSet<double> { 0, 1, 2, 3 });
        ScaleAssert.DeepEqual([0, 1, 2, 3], s.Range());
    }

    // it("quantile.range() values are arbitrary", () => {
    [Fact]
    public void QuantileRangeValuesAreArbitrary()
    {
        object a = new(), b = new(), c = new();
        var s = D3.ScaleQuantile<object>().Domain(Data).Range([a, b, c, a]);
        Assert.Equal([a, a, a, a, a], Map(s, [3, 6, 6.9, 7, 7.1]));
        Assert.Equal([b, b], Map(s, [8, 8.9]));
        Assert.Equal([c, c, c, c], Map(s, [9, 9.1, 10, 13]));
        Assert.Equal([a, a, a, a, a], Map(s, [14.9, 15, 15.1, 16, 20]));
    }

    // it("quantile.invertExtent() maps a value in the range to a domain extent", () => {
    [Fact]
    public void QuantileInvertExtentMapsAValueInTheRangeToADomainExtent()
    {
        var s = D3.ScaleQuantile().Domain(Data).Range([0, 1, 2, 3]);
        ScaleAssert.DeepEqual([3, 7.25], s.InvertExtent(0));
        ScaleAssert.DeepEqual([7.25, 9], s.InvertExtent(1));
        ScaleAssert.DeepEqual([9, 14.5], s.InvertExtent(2));
        ScaleAssert.DeepEqual([14.5, 20], s.InvertExtent(3));
    }

    // it("quantile.invertExtent() allows arbitrary range values", () => {
    [Fact]
    public void QuantileInvertExtentAllowsArbitraryRangeValues()
    {
        object a = new(), b = new();
        var s = D3.ScaleQuantile<object>().Domain(Data).Range([a, b]);
        ScaleAssert.DeepEqual([3, 9], s.InvertExtent(a));
        ScaleAssert.DeepEqual([9, 20], s.InvertExtent(b));
    }

    // it("quantile.invertExtent() returns [NaN, NaN] when the given value is not in the range", () => {
    [Fact]
    public void QuantileInvertExtentReturnsNaNNaNWhenTheGivenValueIsNotInTheRange()
    {
        var s = D3.ScaleQuantile<object?>().Domain(Data);
        Assert.All(s.InvertExtent(-1.0), v => Assert.True(double.IsNaN(v)));
        Assert.All(s.InvertExtent(0.5), v => Assert.True(double.IsNaN(v)));
        Assert.All(s.InvertExtent(2.0), v => Assert.True(double.IsNaN(v)));
        Assert.All(s.InvertExtent("a"), v => Assert.True(double.IsNaN(v)));
    }

    // it("quantile.invertExtent() returns the first match if duplicate values exist in the range", () => {
    [Fact]
    public void QuantileInvertExtentReturnsTheFirstMatchIfDuplicateValuesExistInTheRange()
    {
        var s = D3.ScaleQuantile().Domain(Data).Range([0, 1, 2, 0]);
        ScaleAssert.DeepEqual([3, 7.25], s.InvertExtent(0));
        ScaleAssert.DeepEqual([7.25, 9], s.InvertExtent(1));
        ScaleAssert.DeepEqual([9, 14.5], s.InvertExtent(2));
    }

    // it("quantile.unknown(value) sets the return value for undefined, null, and NaN input", () => {
    [Fact]
    public void QuantileUnknownValueSetsTheReturnValueForUndefinedNullAndNaNInput()
    {
        var s = D3.ScaleQuantile().Domain(Data).Range([0, 1, 2, 3]).Unknown(-1);
        ScaleAssert.StrictEqual(-1, s.Invoke((object?)null)); // undefined
        ScaleAssert.StrictEqual(-1, s.Invoke((object?)null)); // null
        ScaleAssert.StrictEqual(-1, s.Invoke(double.NaN));
        ScaleAssert.StrictEqual(-1, s.Invoke("N/A"));
        ScaleAssert.StrictEqual(0, s.Invoke(2));
        ScaleAssert.StrictEqual(0, s.Invoke(3));
        ScaleAssert.StrictEqual(3, s.Invoke(21));
    }
}
