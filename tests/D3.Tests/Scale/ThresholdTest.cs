// Port of d3-scale/test/threshold-test.js
namespace D3Net.Tests;

public class ScaleThresholdTest
{
    // it("scaleThreshold() has the expected defaults", () => {
    [Fact]
    public void ScaleThresholdHasTheExpectedDefaults()
    {
        var x = D3.ScaleThreshold();
        ScaleAssert.DeepEqual([0.5], x.Domain());
        ScaleAssert.DeepEqual([0, 1], x.Range());
        ScaleAssert.StrictEqual(1, x.Invoke(0.50));
        ScaleAssert.StrictEqual(0, x.Invoke(0.49));
    }

    // it("threshold(x) maps a number to a discrete value in the range", () => {
    [Fact]
    public void ThresholdXMapsANumberToADiscreteValueInTheRange()
    {
        var x = D3.ScaleThreshold<double, string>().Domain([1.0 / 3, 2.0 / 3]).Range(["a", "b", "c"]);
        Assert.Equal("a", x.Invoke(0));
        Assert.Equal("a", x.Invoke(0.2));
        Assert.Equal("b", x.Invoke(0.4));
        Assert.Equal("b", x.Invoke(0.6));
        Assert.Equal("c", x.Invoke(0.8));
        Assert.Equal("c", x.Invoke(1));
    }

    // it("threshold(x) returns undefined if the specified value x is not orderable", () => {
    [Fact]
    public void ThresholdXReturnsUndefinedIfTheSpecifiedValueXIsNotOrderable()
    {
        // JS numbers as a dynamically typed domain so that undefined/null can be passed.
        var x = D3.ScaleThreshold<object?, string>().Domain([1.0 / 3, 2.0 / 3]).Range(["a", "b", "c"]);
        Assert.Null(x.Invoke(null)); // x()
        Assert.Null(x.Invoke(null)); // x(undefined)
        Assert.Null(x.Invoke(double.NaN));
        Assert.Null(x.Invoke(null)); // x(null)
    }

    // it("threshold.domain(…) supports arbitrary orderable values", () => {
    [Fact]
    public void ThresholdDomainSupportsArbitraryOrderableValues()
    {
        var x = D3.ScaleThreshold<string, double>().Domain(["10", "2"]).Range([0, 1, 2]);
        Assert.Equal("10", x.Domain()[0]);
        Assert.Equal("2", x.Domain()[1]);
        ScaleAssert.StrictEqual(0, x.Invoke("0"));
        ScaleAssert.StrictEqual(1, x.Invoke("12"));
        ScaleAssert.StrictEqual(2, x.Invoke("3"));
    }

    // it("threshold.domain(…) accepts an iterable", () => {
    [Fact]
    public void ThresholdDomainAcceptsAnIterable()
    {
        var x = D3.ScaleThreshold<string, double>().Domain(new HashSet<string> { "10", "2" }).Range([0, 1, 2]);
        Assert.Equal(["10", "2"], x.Domain());
    }

    // it("threshold.range(…) supports arbitrary values", () => {
    [Fact]
    public void ThresholdRangeSupportsArbitraryValues()
    {
        object a = new(), b = new(), c = new();
        var x = D3.ScaleThreshold<double, object>().Domain([1.0 / 3, 2.0 / 3]).Range([a, b, c]);
        Assert.Same(a, x.Invoke(0));
        Assert.Same(a, x.Invoke(0.2));
        Assert.Same(b, x.Invoke(0.4));
        Assert.Same(b, x.Invoke(0.6));
        Assert.Same(c, x.Invoke(0.8));
        Assert.Same(c, x.Invoke(1));
    }

    // it("threshold.range(…) accepts an iterable", () => {
    [Fact]
    public void ThresholdRangeAcceptsAnIterable()
    {
        var x = D3.ScaleThreshold<string, double>().Domain(["10", "2"]).Range(new HashSet<double> { 0, 1, 2 });
        ScaleAssert.DeepEqual([0, 1, 2], x.Range());
    }

    // it("threshold.invertExtent(y) returns the domain extent for the specified range value", () => {
    [Fact]
    public void ThresholdInvertExtentYReturnsTheDomainExtentForTheSpecifiedRangeValue()
    {
        object a = new(), b = new(), c = new();
        var x = D3.ScaleThreshold<double, object>().Domain([1.0 / 3, 2.0 / 3]).Range([a, b, c]);
        // undefined bounds are NaN for a double domain
        ScaleAssert.DeepEqual([double.NaN, 1.0 / 3], x.InvertExtent(a));
        ScaleAssert.DeepEqual([1.0 / 3, 2.0 / 3], x.InvertExtent(b));
        ScaleAssert.DeepEqual([2.0 / 3, double.NaN], x.InvertExtent(c));
        ScaleAssert.DeepEqual([double.NaN, double.NaN], x.InvertExtent(new object()));
    }
}
