// Port of d3-scale/test/quantize-test.js
namespace D3Net.Tests;

public class ScaleQuantizeTest
{
    // it("scaleQuantize() has the expected defaults", () => {
    [Fact]
    public void ScaleQuantizeHasTheExpectedDefaults()
    {
        var s = D3.ScaleQuantize();
        ScaleAssert.DeepEqual([0, 1], s.Domain());
        ScaleAssert.DeepEqual([0, 1], s.Range());
        ScaleAssert.DeepEqual([0.5], s.Thresholds());
        ScaleAssert.StrictEqual(0, s.Invoke(0.25));
        ScaleAssert.StrictEqual(1, s.Invoke(0.75));
    }

    // it("quantize(value) maps a number to a discrete value in the range", () => {
    [Fact]
    public void QuantizeValueMapsANumberToADiscreteValueInTheRange()
    {
        var s = D3.ScaleQuantize().Range([0, 1, 2]);
        ScaleAssert.DeepEqual([1.0 / 3, 2.0 / 3], s.Thresholds());
        ScaleAssert.StrictEqual(0, s.Invoke(0.0));
        ScaleAssert.StrictEqual(0, s.Invoke(0.2));
        ScaleAssert.StrictEqual(1, s.Invoke(0.4));
        ScaleAssert.StrictEqual(1, s.Invoke(0.6));
        ScaleAssert.StrictEqual(2, s.Invoke(0.8));
        ScaleAssert.StrictEqual(2, s.Invoke(1.0));
    }

    // it("quantize(value) clamps input values to the domain", () => {
    [Fact]
    public void QuantizeValueClampsInputValuesToTheDomain()
    {
        object a = new(), b = new(), c = new();
        var s = D3.ScaleQuantize<object>().Range([a, b, c]);
        Assert.Same(a, s.Invoke(-0.5));
        Assert.Same(c, s.Invoke(+1.5));
    }

    // it("quantize.unknown(value) sets the return value for undefined, null, and NaN input", () => {
    [Fact]
    public void QuantizeUnknownValueSetsTheReturnValueForUndefinedNullAndNaNInput()
    {
        var s = D3.ScaleQuantize().Range([0, 1, 2]).Unknown(-1);
        ScaleAssert.StrictEqual(-1, s.Invoke((object?)null)); // undefined
        ScaleAssert.StrictEqual(-1, s.Invoke((object?)null)); // null
        ScaleAssert.StrictEqual(-1, s.Invoke(double.NaN));
    }

    // it("quantize.domain() coerces domain values to numbers", () => {
    [Fact]
    public void QuantizeDomainCoercesDomainValuesToNumbers()
    {
        var s = D3.ScaleQuantize().Domain(["-1.20", "2.40"]);
        ScaleAssert.DeepEqual([-1.2, 2.4], s.Domain());
        ScaleAssert.StrictEqual(0, s.Invoke(-1.2));
        ScaleAssert.StrictEqual(0, s.Invoke(0.5));
        ScaleAssert.StrictEqual(1, s.Invoke(0.7));
        ScaleAssert.StrictEqual(1, s.Invoke(2.4));
    }

    // it("quantize.domain() accepts an iterable", () => {
    [Fact]
    public void QuantizeDomainAcceptsAnIterable()
    {
        var s = D3.ScaleQuantize().Domain(new HashSet<double> { 1, 2 });
        ScaleAssert.DeepEqual([1, 2], s.Domain());
    }

    // it("quantize.domain() only considers the first and second element of the domain", () => {
    [Fact]
    public void QuantizeDomainOnlyConsidersTheFirstAndSecondElementOfTheDomain()
    {
        var s = D3.ScaleQuantize().Domain([-1, 100, 200]);
        ScaleAssert.DeepEqual([-1, 100], s.Domain());
    }

    // it("quantize.range() cardinality determines the degree of quantization", () => {
    [Fact]
    public void QuantizeRangeCardinalityDeterminesTheDegreeOfQuantization()
    {
        var s = D3.ScaleQuantize();
        ScaleAssert.InDelta(s.Range(D3.Range(0, 1.001, 0.001)).Invoke(1.0 / 3), 0.333, 1e-6);
        ScaleAssert.InDelta(s.Range(D3.Range(0, 1.010, 0.010)).Invoke(1.0 / 3), 0.330, 1e-6);
        ScaleAssert.InDelta(s.Range(D3.Range(0, 1.100, 0.100)).Invoke(1.0 / 3), 0.300, 1e-6);
        ScaleAssert.InDelta(s.Range(D3.Range(0, 1.200, 0.200)).Invoke(1.0 / 3), 0.400, 1e-6);
        ScaleAssert.InDelta(s.Range(D3.Range(0, 1.250, 0.250)).Invoke(1.0 / 3), 0.250, 1e-6);
        ScaleAssert.InDelta(s.Range(D3.Range(0, 1.500, 0.500)).Invoke(1.0 / 3), 0.500, 1e-6);
        ScaleAssert.InDelta(s.Range(D3.Range(1)).Invoke(1.0 / 3), 0, 1e-6);
    }

    // it("quantize.range() values are arbitrary", () => {
    [Fact]
    public void QuantizeRangeValuesAreArbitrary()
    {
        object a = new(), b = new(), c = new();
        var s = D3.ScaleQuantize<object>().Range([a, b, c]);
        Assert.Same(a, s.Invoke(0.0));
        Assert.Same(a, s.Invoke(0.2));
        Assert.Same(b, s.Invoke(0.4));
        Assert.Same(b, s.Invoke(0.6));
        Assert.Same(c, s.Invoke(0.8));
        Assert.Same(c, s.Invoke(1.0));
    }

    // it("quantize.invertExtent() maps a value in the range to a domain extent", () => {
    [Fact]
    public void QuantizeInvertExtentMapsAValueInTheRangeToADomainExtent()
    {
        var s = D3.ScaleQuantize().Range([0, 1, 2, 3]);
        ScaleAssert.DeepEqual([0.00, 0.25], s.InvertExtent(0));
        ScaleAssert.DeepEqual([0.25, 0.50], s.InvertExtent(1));
        ScaleAssert.DeepEqual([0.50, 0.75], s.InvertExtent(2));
        ScaleAssert.DeepEqual([0.75, 1.00], s.InvertExtent(3));
    }

    // it("quantize.invertExtent() allows arbitrary range values", () => {
    [Fact]
    public void QuantizeInvertExtentAllowsArbitraryRangeValues()
    {
        object a = new(), b = new();
        var s = D3.ScaleQuantize<object>().Range([a, b]);
        ScaleAssert.DeepEqual([0.0, 0.5], s.InvertExtent(a));
        ScaleAssert.DeepEqual([0.5, 1.0], s.InvertExtent(b));
    }

    // it("quantize.invertExtent() returns [NaN, NaN] when the given value is not in the range", () => {
    [Fact]
    public void QuantizeInvertExtentReturnsNaNNaNWhenTheGivenValueIsNotInTheRange()
    {
        // Dynamically typed range values so that "a" can be passed; the default range [0, 1] is kept.
        var s = D3.ScaleQuantize<object?>();
        Assert.All(s.InvertExtent(-1.0), v => Assert.True(double.IsNaN(v)));
        Assert.All(s.InvertExtent(0.5), v => Assert.True(double.IsNaN(v)));
        Assert.All(s.InvertExtent(2.0), v => Assert.True(double.IsNaN(v)));
        Assert.All(s.InvertExtent("a"), v => Assert.True(double.IsNaN(v)));
    }

    // it("quantize.invertExtent() returns the first match if duplicate values exist in the range", () => {
    [Fact]
    public void QuantizeInvertExtentReturnsTheFirstMatchIfDuplicateValuesExistInTheRange()
    {
        var s = D3.ScaleQuantize().Range([0, 1, 2, 0]);
        ScaleAssert.DeepEqual([0.00, 0.25], s.InvertExtent(0));
        ScaleAssert.DeepEqual([0.25, 0.50], s.InvertExtent(1));
    }

    // it("quantize.invertExtent(y) is exactly consistent with quantize(x)", () => {
    [Fact]
    public void QuantizeInvertExtentYIsExactlyConsistentWithQuantizeX()
    {
        var s = D3.ScaleQuantize().Domain([4.2, 6.2]).Range(D3.Range(10));
        foreach (var y in s.Range())
        {
            var e = s.InvertExtent(y);
            ScaleAssert.StrictEqual(y, s.Invoke(e[0]));
            ScaleAssert.StrictEqual(y < 9 ? y + 1 : y, s.Invoke(e[1]));
        }
    }
}
