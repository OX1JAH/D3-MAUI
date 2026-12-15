// Port of d3-scale/test/pow-test.js
namespace D3Net.Tests;

// JS scalePow() is untyped; here a numeric scale is D3.ScalePow() (double → double), a scale with string range
// values is D3.ScalePow<string>(), and a scale mixing range types is D3.ScalePow<object?>(). JS objects are
// Dictionary<string, object?>, JS arrays object?[].
public class ScalePowTest
{
    private const double SQRT1_2 = 0.7071067811865476; // Math.SQRT1_2

    private static Dictionary<string, object?> O(string key, object? value) => new() { [key] = value };

    private static double[] R(double[] ticks) => ticks.Select(ScaleAssert.RoundEpsilon).ToArray();

    private static double[] Rev(double[] values) => values.Reverse().ToArray();

    // it("scalePow() has the expected defaults", () => {
    [Fact]
    public void ScalePowHasTheExpectedDefaults()
    {
        var s = D3.ScalePow();
        ScaleAssert.DeepEqual([0, 1], s.Domain());
        ScaleAssert.DeepEqual([0, 1], s.Range());
        Assert.False(s.Clamp());
        ScaleAssert.StrictEqual(1, s.Exponent());
        // The numeric scale's default interpolator is d3.interpolate itself (numeric overload); an untyped scale's
        // default interpolator is d3.interpolate for arbitrary values:
        Assert.Equal((Func<double, double, Func<double, double>>)D3.Interpolate, s.Interpolate());
        ArrayAssert.DeepStrictEqual(O("array", new object?[] { "rgb(128, 0, 128)" }),
            D3.ScalePow<object?>().Interpolate()(O("array", new object?[] { "red" }), O("array", new object?[] { "blue" }))(0.5));
    }

    // it("pow(x) maps a domain value x to a range value y", () => {
    [Fact]
    public void PowXMapsADomainValueXToARangeValueY()
    {
        ScaleAssert.StrictEqual(SQRT1_2, D3.ScalePow().Exponent(0.5).Invoke(0.5));
    }

    // it("pow(x) ignores extra range values if the domain is smaller than the range", () => {
    [Fact]
    public void PowXIgnoresExtraRangeValuesIfTheDomainIsSmallerThanTheRange()
    {
        Assert.Equal("rgb(255, 128, 128)", D3.ScalePow<string>().Domain([-10, 0]).Range(["red", "white", "green"]).Clamp(true).Invoke(-5));
        Assert.Equal("rgb(255, 255, 255)", D3.ScalePow<string>().Domain([-10, 0]).Range(["red", "white", "green"]).Clamp(true).Invoke(50));
    }

    // it("pow(x) ignores extra domain values if the range is smaller than the domain", () => {
    [Fact]
    public void PowXIgnoresExtraDomainValuesIfTheRangeIsSmallerThanTheDomain()
    {
        Assert.Equal("rgb(255, 128, 128)", D3.ScalePow<string>().Domain([-10, 0, 100]).Range(["red", "white"]).Clamp(true).Invoke(-5));
        Assert.Equal("rgb(255, 255, 255)", D3.ScalePow<string>().Domain([-10, 0, 100]).Range(["red", "white"]).Clamp(true).Invoke(50));
    }

    // it("pow(x) maps an empty domain to the middle of the range", () => {
    [Fact]
    public void PowXMapsAnEmptyDomainToTheMiddleOfTheRange()
    {
        ScaleAssert.StrictEqual(1.5, D3.ScalePow().Domain([0, 0]).Range([1, 2]).Invoke(0));
        ScaleAssert.StrictEqual(1.5, D3.ScalePow().Domain([0, 0]).Range([2, 1]).Invoke(1));
    }

    // it("pow(x) can map a bipow domain with two values to the corresponding range", () => {
    [Fact]
    public void PowXCanMapABipowDomainWithTwoValuesToTheCorrespondingRange()
    {
        var s = D3.ScalePow().Domain([1, 2]);
        ScaleAssert.DeepEqual([1, 2], s.Domain());
        ScaleAssert.StrictEqual(-0.5, s.Invoke(0.5));
        ScaleAssert.StrictEqual(0.0, s.Invoke(1.0));
        ScaleAssert.StrictEqual(0.5, s.Invoke(1.5));
        ScaleAssert.StrictEqual(1.0, s.Invoke(2.0));
        ScaleAssert.StrictEqual(1.5, s.Invoke(2.5));
        ScaleAssert.StrictEqual(0.5, s.Invert(-0.5));
        ScaleAssert.StrictEqual(1.0, s.Invert(0.0));
        ScaleAssert.StrictEqual(1.5, s.Invert(0.5));
        ScaleAssert.StrictEqual(2.0, s.Invert(1.0));
        ScaleAssert.StrictEqual(2.5, s.Invert(1.5));
    }

    // it("pow(x) can map a polypow domain with more than two values to the corresponding range", () => {
    // The JS scale switches from colour strings to numbers, so it is an untyped (object?) scale here.
    [Fact]
    public void PowXCanMapAPolypowDomainWithMoreThanTwoValuesToTheCorrespondingRange()
    {
        var s = D3.ScalePow<object?>().Domain([-10, 0, 100]).Range(["red", "white", "green"]);
        ScaleAssert.DeepEqual([-10, 0, 100], s.Domain());
        Assert.Equal("rgb(255, 128, 128)", s.Invoke(-5));
        Assert.Equal("rgb(128, 192, 128)", s.Invoke(50));
        Assert.Equal("rgb(64, 160, 64)", s.Invoke(75));
        s.Domain([4, 2, 1]).Range([1.0, 2.0, 4.0]);
        ScaleAssert.StrictEqual(3, (double)s.Invoke(1.5)!);
        ScaleAssert.StrictEqual(1.5, (double)s.Invoke(3)!);
        ScaleAssert.StrictEqual(3, s.Invert(1.5));
        ScaleAssert.StrictEqual(1.5, s.Invert(3));
        s.Domain([1, 2, 4]).Range([4.0, 2.0, 1.0]);
        ScaleAssert.StrictEqual(3, (double)s.Invoke(1.5)!);
        ScaleAssert.StrictEqual(1.5, (double)s.Invoke(3)!);
        ScaleAssert.StrictEqual(3, s.Invert(1.5));
        ScaleAssert.StrictEqual(1.5, s.Invert(3));
    }

    // it("pow.invert(y) maps a range value y to a domain value x", () => {
    [Fact]
    public void PowInvertYMapsARangeValueYToADomainValueX()
    {
        ScaleAssert.StrictEqual(0.5, D3.ScalePow().Range([1, 2]).Invert(1.5));
    }

    // it("pow.invert(y) maps an empty range to the middle of the domain", () => {
    [Fact]
    public void PowInvertYMapsAnEmptyRangeToTheMiddleOfTheDomain()
    {
        ScaleAssert.StrictEqual(1.5, D3.ScalePow().Domain([1, 2]).Range([0, 0]).Invert(0));
        ScaleAssert.StrictEqual(1.5, D3.ScalePow().Domain([2, 1]).Range([0, 0]).Invert(1));
    }

    // it("pow.invert(y) coerces range values to numbers", () => {
    [Fact]
    public void PowInvertYCoercesRangeValuesToNumbers()
    {
        ScaleAssert.StrictEqual(0.5, D3.ScalePow<string>().Range(["0", "2"]).Invert("1"));
        ScaleAssert.StrictEqual(0.5, D3.ScalePow<object?>()
            .Range(new object?[] { TimeTestDate.LocalJs(1990, 0, 1), TimeTestDate.LocalJs(1991, 0, 1) })
            .Invert((object?)TimeTestDate.LocalJs(1990, 6, 2, 13)));
    }

    // it("pow.invert(y) returns NaN if the range is not coercible to number", () => {
    [Fact]
    public void PowInvertYReturnsNaNIfTheRangeIsNotCoercibleToNumber()
    {
        Assert.True(double.IsNaN(D3.ScalePow<string>().Range(["#000", "#fff"]).Invert("#999")));
        Assert.True(double.IsNaN(D3.ScalePow<object?>().Range([0.0, "#fff"]).Invert("#999")));
    }

    // it("pow.exponent(exponent) sets the exponent to the specified value", () => {
    [Fact]
    public void PowExponentExponentSetsTheExponentToTheSpecifiedValue()
    {
        var x = D3.ScalePow().Exponent(0.5).Domain([1, 2]);
        ScaleAssert.InDelta(x.Invoke(1), 0, 1e-6);
        ScaleAssert.InDelta(x.Invoke(1.5), 0.5425821, 1e-6);
        ScaleAssert.InDelta(x.Invoke(2), 1, 1e-6);
        ScaleAssert.StrictEqual(0.5, x.Exponent());
        x.Exponent(2).Domain([1, 2]);
        ScaleAssert.InDelta(x.Invoke(1), 0, 1e-6);
        ScaleAssert.InDelta(x.Invoke(1.5), 0.41666667, 1e-6);
        ScaleAssert.InDelta(x.Invoke(2), 1, 1e-6);
        ScaleAssert.StrictEqual(2, x.Exponent());
        x.Exponent(-1).Domain([1, 2]);
        ScaleAssert.InDelta(x.Invoke(1), 0, 1e-6);
        ScaleAssert.InDelta(x.Invoke(1.5), 0.6666667, 1e-6);
        ScaleAssert.InDelta(x.Invoke(2), 1, 1e-6);
        ScaleAssert.StrictEqual(-1, x.Exponent());
    }

    // it("pow.exponent(exponent) changing the exponent does not change the domain or range", () => {
    [Fact]
    public void PowExponentExponentChangingTheExponentDoesNotChangeTheDomainOrRange()
    {
        var x = D3.ScalePow().Domain([1, 2]).Range([3, 4]);
        x.Exponent(0.5);
        ScaleAssert.DeepEqual([1, 2], x.Domain());
        ScaleAssert.DeepEqual([3, 4], x.Range());
        x.Exponent(2);
        ScaleAssert.DeepEqual([1, 2], x.Domain());
        ScaleAssert.DeepEqual([3, 4], x.Range());
        x.Exponent(-1);
        ScaleAssert.DeepEqual([1, 2], x.Domain());
        ScaleAssert.DeepEqual([3, 4], x.Range());
    }

    // it("pow.domain(domain) accepts an array of numbers", () => {
    [Fact]
    public void PowDomainDomainAcceptsAnArrayOfNumbers()
    {
        ScaleAssert.DeepEqual([], D3.ScalePow().Domain(Array.Empty<double>()).Domain());
        ScaleAssert.DeepEqual([1, 0], D3.ScalePow().Domain([1, 0]).Domain());
        ScaleAssert.DeepEqual([1, 2, 3], D3.ScalePow().Domain([1, 2, 3]).Domain());
    }

    // it("pow.domain(domain) coerces domain values to numbers", () => {
    [Fact]
    public void PowDomainDomainCoercesDomainValuesToNumbers()
    {
        ScaleAssert.DeepEqual([631180800000, 662716800000],
            D3.ScalePow().Domain(new object?[] { TimeTestDate.LocalJs(1990, 0, 1), TimeTestDate.LocalJs(1991, 0, 1) }).Domain());
        ScaleAssert.DeepEqual([0, 1], D3.ScalePow().Domain(new object?[] { "0.0", "1.0" }).Domain());
        ScaleAssert.DeepEqual([0, 1], D3.ScalePow().Domain(new object?[] { new InterpolateValueOfObject(0.0), new InterpolateValueOfObject(1.0) }).Domain());
    }

    // it("pow.domain(domain) makes a copy of domain values", () => {
    [Fact]
    public void PowDomainDomainMakesACopyOfDomainValues()
    {
        var d = new List<double> { 1, 2 };
        var s = D3.ScalePow().Domain(d);
        ScaleAssert.DeepEqual([1, 2], s.Domain());
        d.Add(3);
        ScaleAssert.DeepEqual([1, 2], s.Domain());
        ScaleAssert.DeepEqual([1, 2, 3], d);
    }

    // it("pow.domain() returns a copy of domain values", () => {
    [Fact]
    public void PowDomainReturnsACopyOfDomainValues()
    {
        var s = D3.ScalePow();
        var d = s.Domain();
        ScaleAssert.DeepEqual([0, 1], d);
        d[0] = 3; // a C# array cannot grow (d.push(3)); mutate the returned copy instead
        ScaleAssert.DeepEqual([0, 1], s.Domain());
    }

    // it("pow.range(range) does not coerce range to numbers", () => {
    [Fact]
    public void PowRangeRangeDoesNotCoerceRangeToNumbers()
    {
        var s = D3.ScalePow<string>().Range(["0px", "2px"]);
        Assert.Equal(["0px", "2px"], s.Range());
        Assert.Equal("1px", s.Invoke(0.5));
    }

    // it("pow.range(range) can accept range values as colors", () => {
    [Fact]
    public void PowRangeRangeCanAcceptRangeValuesAsColors()
    {
        Assert.Equal("rgb(128, 0, 128)", D3.ScalePow<string>().Range(["red", "blue"]).Invoke(0.5));
        Assert.Equal("rgb(128, 0, 128)", D3.ScalePow<string>().Range(["#ff0000", "#0000ff"]).Invoke(0.5));
        Assert.Equal("rgb(128, 0, 128)", D3.ScalePow<string>().Range(["#f00", "#00f"]).Invoke(0.5));
        Assert.Equal("rgb(128, 0, 128)", D3.ScalePow<string>().Range(["rgb(255,0,0)", "hsl(240,100%,50%)"]).Invoke(0.5));
        Assert.Equal("rgb(128, 0, 128)", D3.ScalePow<string>().Range(["rgb(100%,0%,0%)", "hsl(240,100%,50%)"]).Invoke(0.5));
        Assert.Equal("rgb(128, 0, 128)", D3.ScalePow<string>().Range(["hsl(0,100%,50%)", "hsl(240,100%,50%)"]).Invoke(0.5));
    }

    // it("pow.range(range) can accept range values as arrays or objects", () => {
    [Fact]
    public void PowRangeRangeCanAcceptRangeValuesAsArraysOrObjects()
    {
        ArrayAssert.DeepStrictEqual(O("color", "rgb(128, 0, 128)"),
            D3.ScalePow<object?>().Range([O("color", "red"), O("color", "blue")]).Invoke(0.5));
        ArrayAssert.DeepStrictEqual(new object?[] { "rgb(128, 0, 128)" },
            D3.ScalePow<object?>().Range([new object?[] { "red" }, new object?[] { "blue" }]).Invoke(0.5));
    }

    // it("pow.range(range) makes a copy of range values", () => {
    [Fact]
    public void PowRangeRangeMakesACopyOfRangeValues()
    {
        var r = new List<double> { 1, 2 };
        var s = D3.ScalePow().Range(r);
        ScaleAssert.DeepEqual([1, 2], s.Range());
        r.Add(3);
        ScaleAssert.DeepEqual([1, 2], s.Range());
        ScaleAssert.DeepEqual([1, 2, 3], r);
    }

    // it("pow.range() returns a copy of range values", () => {
    [Fact]
    public void PowRangeReturnsACopyOfRangeValues()
    {
        var s = D3.ScalePow();
        var r = s.Range();
        ScaleAssert.DeepEqual([0, 1], r);
        r[0] = 3; // a C# array cannot grow (r.push(3)); mutate the returned copy instead
        ScaleAssert.DeepEqual([0, 1], s.Range());
    }

    // it("pow.rangeRound(range) is an alias for pow.range(range).interpolate(interpolateRound)", () => {
    [Fact]
    public void PowRangeRoundRangeIsAnAliasForPowRangeRangeInterpolateInterpolateRound()
    {
        ScaleAssert.StrictEqual(6, D3.ScalePow().RangeRound([0, 10]).Invoke(0.59));
    }

    // it("pow.clamp() is false by default", () => {
    [Fact]
    public void PowClampIsFalseByDefault()
    {
        Assert.False(D3.ScalePow().Clamp());
        ScaleAssert.StrictEqual(30, D3.ScalePow().Range([10, 20]).Invoke(2));
        ScaleAssert.StrictEqual(0, D3.ScalePow().Range([10, 20]).Invoke(-1));
        ScaleAssert.StrictEqual(2, D3.ScalePow().Range([10, 20]).Invert(30));
        ScaleAssert.StrictEqual(-1, D3.ScalePow().Range([10, 20]).Invert(0));
    }

    // it("pow.clamp(true) restricts output values to the range", () => {
    [Fact]
    public void PowClampTrueRestrictsOutputValuesToTheRange()
    {
        ScaleAssert.StrictEqual(20, D3.ScalePow().Clamp(true).Range([10, 20]).Invoke(2));
        ScaleAssert.StrictEqual(10, D3.ScalePow().Clamp(true).Range([10, 20]).Invoke(-1));
    }

    // it("pow.clamp(true) restricts input values to the domain", () => {
    [Fact]
    public void PowClampTrueRestrictsInputValuesToTheDomain()
    {
        ScaleAssert.StrictEqual(1, D3.ScalePow().Clamp(true).Range([10, 20]).Invert(30));
        ScaleAssert.StrictEqual(0, D3.ScalePow().Clamp(true).Range([10, 20]).Invert(0));
    }

    // it("pow.clamp(clamp) coerces the specified clamp value to a boolean", () => {
    // Clamp(object?) coerces with JS truthiness, as the JS does (Cleanup 4; Clamp(bool) is the typed form).
    [Fact]
    public void PowClampClampCoercesTheSpecifiedClampValueToABoolean()
    {
        Assert.True(D3.ScalePow().Clamp("true").Clamp());
        Assert.True(D3.ScalePow().Clamp(1).Clamp());
        Assert.False(D3.ScalePow().Clamp("").Clamp());
        Assert.False(D3.ScalePow().Clamp(0).Clamp());
    }

    // it("pow.interpolate(interpolate) takes a custom interpolator factory", () => {
    [Fact]
    public void PowInterpolateInterpolateTakesACustomInterpolatorFactory()
    {
        Func<string, string, Func<double, object?[]>> interpolate = (a, b) => t => [a, b, t];
        var s = D3.ScalePow<string, object?[]>().Domain([10, 20]).Range(["a", "b"]).Interpolate(interpolate);
        Assert.Same(interpolate, s.Interpolate());
        ArrayAssert.DeepStrictEqual(new object?[] { "a", "b", 0.5 }, s.Invoke(15));
    }

    // it("pow.nice() is an alias for pow.nice(10)", () => {
    [Fact]
    public void PowNiceIsAnAliasForPowNice10()
    {
        ScaleAssert.DeepEqual([0, 1], D3.ScalePow().Domain([0, 0.96]).Nice().Domain());
        ScaleAssert.DeepEqual([0, 100], D3.ScalePow().Domain([0, 96]).Nice().Domain());
    }

    // it("pow.nice(count) extends the domain to match the desired ticks", () => {
    [Fact]
    public void PowNiceCountExtendsTheDomainToMatchTheDesiredTicks()
    {
        ScaleAssert.DeepEqual([0, 1], D3.ScalePow().Domain([0, 0.96]).Nice(10).Domain());
        ScaleAssert.DeepEqual([0, 100], D3.ScalePow().Domain([0, 96]).Nice(10).Domain());
        ScaleAssert.DeepEqual([1, 0], D3.ScalePow().Domain([0.96, 0]).Nice(10).Domain());
        ScaleAssert.DeepEqual([100, 0], D3.ScalePow().Domain([96, 0]).Nice(10).Domain());
        ScaleAssert.DeepEqual([0, -1], D3.ScalePow().Domain([0, -0.96]).Nice(10).Domain());
        ScaleAssert.DeepEqual([0, -100], D3.ScalePow().Domain([0, -96]).Nice(10).Domain());
        ScaleAssert.DeepEqual([-1, 0], D3.ScalePow().Domain([-0.96, 0]).Nice(10).Domain());
        ScaleAssert.DeepEqual([-100, 0], D3.ScalePow().Domain([-96, 0]).Nice(10).Domain());
    }

    // it("pow.nice(count) nices the domain, extending it to round numbers", () => {
    [Fact]
    public void PowNiceCountNicesTheDomainExtendingItToRoundNumbers()
    {
        ScaleAssert.DeepEqual([1, 11], D3.ScalePow().Domain([1.1, 10.9]).Nice(10).Domain());
        ScaleAssert.DeepEqual([11, 1], D3.ScalePow().Domain([10.9, 1.1]).Nice(10).Domain());
        ScaleAssert.DeepEqual([0, 12], D3.ScalePow().Domain([0.7, 11.001]).Nice(10).Domain());
        ScaleAssert.DeepEqual([130, 0], D3.ScalePow().Domain([123.1, 6.7]).Nice(10).Domain());
        ScaleAssert.DeepEqual([0, 0.5], D3.ScalePow().Domain([0, 0.49]).Nice(10).Domain());
    }

    // it("pow.nice(count) has no effect on degenerate domains", () => {
    [Fact]
    public void PowNiceCountHasNoEffectOnDegenerateDomains()
    {
        ScaleAssert.DeepEqual([0, 0], D3.ScalePow().Domain([0, 0]).Nice(10).Domain());
        ScaleAssert.DeepEqual([0.5, 0.5], D3.ScalePow().Domain([0.5, 0.5]).Nice(10).Domain());
    }

    // it("pow.nice(count) nicing a polypow domain only affects the extent", () => {
    [Fact]
    public void PowNiceCountNicingAPolypowDomainOnlyAffectsTheExtent()
    {
        ScaleAssert.DeepEqual([1, 1, 2, 3, 11], D3.ScalePow().Domain([1.1, 1, 2, 3, 10.9]).Nice(10).Domain());
        ScaleAssert.DeepEqual([130, 1, 2, 3, -10], D3.ScalePow().Domain([123.1, 1, 2, 3, -0.9]).Nice(10).Domain());
    }

    // it("pow.nice(count) accepts a tick count to control nicing step", () => {
    [Fact]
    public void PowNiceCountAcceptsATickCountToControlNicingStep()
    {
        ScaleAssert.DeepEqual([0, 100], D3.ScalePow().Domain([12, 87]).Nice(5).Domain());
        ScaleAssert.DeepEqual([10, 90], D3.ScalePow().Domain([12, 87]).Nice(10).Domain());
        ScaleAssert.DeepEqual([12, 87], D3.ScalePow().Domain([12, 87]).Nice(100).Domain());
    }

    // it("pow.ticks(count) returns the expected ticks for an ascending domain", () => {
    [Fact]
    public void PowTicksCountReturnsTheExpectedTicksForAnAscendingDomain()
    {
        var s = D3.ScalePow();
        ScaleAssert.DeepEqual([0.0, 0.1, 0.2, 0.3, 0.4, 0.5, 0.6, 0.7, 0.8, 0.9, 1.0], R(s.Ticks(10)));
        ScaleAssert.DeepEqual([0.0, 0.1, 0.2, 0.3, 0.4, 0.5, 0.6, 0.7, 0.8, 0.9, 1.0], R(s.Ticks(9)));
        ScaleAssert.DeepEqual([0.0, 0.1, 0.2, 0.3, 0.4, 0.5, 0.6, 0.7, 0.8, 0.9, 1.0], R(s.Ticks(8)));
        ScaleAssert.DeepEqual([0.0, 0.2, 0.4, 0.6, 0.8, 1.0], R(s.Ticks(7)));
        ScaleAssert.DeepEqual([0.0, 0.2, 0.4, 0.6, 0.8, 1.0], R(s.Ticks(6)));
        ScaleAssert.DeepEqual([0.0, 0.2, 0.4, 0.6, 0.8, 1.0], R(s.Ticks(5)));
        ScaleAssert.DeepEqual([0.0, 0.2, 0.4, 0.6, 0.8, 1.0], R(s.Ticks(4)));
        ScaleAssert.DeepEqual([0.0, 0.5, 1.0], R(s.Ticks(3)));
        ScaleAssert.DeepEqual([0.0, 0.5, 1.0], R(s.Ticks(2)));
        ScaleAssert.DeepEqual([0.0, 1.0], R(s.Ticks(1)));
        s.Domain([-100, 100]);
        ScaleAssert.DeepEqual([-100, -80, -60, -40, -20, 0, 20, 40, 60, 80, 100], s.Ticks(10));
        ScaleAssert.DeepEqual([-100, -80, -60, -40, -20, 0, 20, 40, 60, 80, 100], s.Ticks(9));
        ScaleAssert.DeepEqual([-100, -80, -60, -40, -20, 0, 20, 40, 60, 80, 100], s.Ticks(8));
        ScaleAssert.DeepEqual([-100, -80, -60, -40, -20, 0, 20, 40, 60, 80, 100], s.Ticks(7));
        ScaleAssert.DeepEqual([-100, -50, 0, 50, 100], s.Ticks(6));
        ScaleAssert.DeepEqual([-100, -50, 0, 50, 100], s.Ticks(5));
        ScaleAssert.DeepEqual([-100, -50, 0, 50, 100], s.Ticks(4));
        ScaleAssert.DeepEqual([-100, -50, 0, 50, 100], s.Ticks(3));
        ScaleAssert.DeepEqual([-100, 0, 100], s.Ticks(2));
        ScaleAssert.DeepEqual([0], s.Ticks(1));
    }

    // it("pow.ticks(count) returns the expected ticks for a descending domain", () => {
    [Fact]
    public void PowTicksCountReturnsTheExpectedTicksForADescendingDomain()
    {
        var s = D3.ScalePow().Domain([1, 0]);
        ScaleAssert.DeepEqual(Rev([0.0, 0.1, 0.2, 0.3, 0.4, 0.5, 0.6, 0.7, 0.8, 0.9, 1.0]), R(s.Ticks(10)));
        ScaleAssert.DeepEqual(Rev([0.0, 0.1, 0.2, 0.3, 0.4, 0.5, 0.6, 0.7, 0.8, 0.9, 1.0]), R(s.Ticks(9)));
        ScaleAssert.DeepEqual(Rev([0.0, 0.1, 0.2, 0.3, 0.4, 0.5, 0.6, 0.7, 0.8, 0.9, 1.0]), R(s.Ticks(8)));
        ScaleAssert.DeepEqual(Rev([0.0, 0.2, 0.4, 0.6, 0.8, 1.0]), R(s.Ticks(7)));
        ScaleAssert.DeepEqual(Rev([0.0, 0.2, 0.4, 0.6, 0.8, 1.0]), R(s.Ticks(6)));
        ScaleAssert.DeepEqual(Rev([0.0, 0.2, 0.4, 0.6, 0.8, 1.0]), R(s.Ticks(5)));
        ScaleAssert.DeepEqual(Rev([0.0, 0.2, 0.4, 0.6, 0.8, 1.0]), R(s.Ticks(4)));
        ScaleAssert.DeepEqual(Rev([0.0, 0.5, 1.0]), R(s.Ticks(3)));
        ScaleAssert.DeepEqual(Rev([0.0, 0.5, 1.0]), R(s.Ticks(2)));
        ScaleAssert.DeepEqual(Rev([0.0, 1.0]), R(s.Ticks(1)));
        s.Domain([100, -100]);
        ScaleAssert.DeepEqual(Rev([-100, -80, -60, -40, -20, 0, 20, 40, 60, 80, 100]), s.Ticks(10));
        ScaleAssert.DeepEqual(Rev([-100, -80, -60, -40, -20, 0, 20, 40, 60, 80, 100]), s.Ticks(9));
        ScaleAssert.DeepEqual(Rev([-100, -80, -60, -40, -20, 0, 20, 40, 60, 80, 100]), s.Ticks(8));
        ScaleAssert.DeepEqual(Rev([-100, -80, -60, -40, -20, 0, 20, 40, 60, 80, 100]), s.Ticks(7));
        ScaleAssert.DeepEqual(Rev([-100, -50, 0, 50, 100]), s.Ticks(6));
        ScaleAssert.DeepEqual(Rev([-100, -50, 0, 50, 100]), s.Ticks(5));
        ScaleAssert.DeepEqual(Rev([-100, -50, 0, 50, 100]), s.Ticks(4));
        ScaleAssert.DeepEqual(Rev([-100, -50, 0, 50, 100]), s.Ticks(3));
        ScaleAssert.DeepEqual(Rev([-100, 0, 100]), s.Ticks(2));
        ScaleAssert.DeepEqual(Rev([0]), s.Ticks(1));
    }

    // it("pow.ticks(count) returns the expected ticks for a polypow domain", () => {
    [Fact]
    public void PowTicksCountReturnsTheExpectedTicksForAPolypowDomain()
    {
        var s = D3.ScalePow().Domain([0, 0.25, 0.9, 1]);
        ScaleAssert.DeepEqual([0.0, 0.1, 0.2, 0.3, 0.4, 0.5, 0.6, 0.7, 0.8, 0.9, 1.0], R(s.Ticks(10)));
        ScaleAssert.DeepEqual([0.0, 0.1, 0.2, 0.3, 0.4, 0.5, 0.6, 0.7, 0.8, 0.9, 1.0], R(s.Ticks(9)));
        ScaleAssert.DeepEqual([0.0, 0.1, 0.2, 0.3, 0.4, 0.5, 0.6, 0.7, 0.8, 0.9, 1.0], R(s.Ticks(8)));
        ScaleAssert.DeepEqual([0.0, 0.2, 0.4, 0.6, 0.8, 1.0], R(s.Ticks(7)));
        ScaleAssert.DeepEqual([0.0, 0.2, 0.4, 0.6, 0.8, 1.0], R(s.Ticks(6)));
        ScaleAssert.DeepEqual([0.0, 0.2, 0.4, 0.6, 0.8, 1.0], R(s.Ticks(5)));
        ScaleAssert.DeepEqual([0.0, 0.2, 0.4, 0.6, 0.8, 1.0], R(s.Ticks(4)));
        ScaleAssert.DeepEqual([0.0, 0.5, 1.0], R(s.Ticks(3)));
        ScaleAssert.DeepEqual([0.0, 0.5, 1.0], R(s.Ticks(2)));
        ScaleAssert.DeepEqual([0.0, 1.0], R(s.Ticks(1)));
        s.Domain([-100, 0, 100]);
        ScaleAssert.DeepEqual([-100, -80, -60, -40, -20, 0, 20, 40, 60, 80, 100], s.Ticks(10));
        ScaleAssert.DeepEqual([-100, -80, -60, -40, -20, 0, 20, 40, 60, 80, 100], s.Ticks(9));
        ScaleAssert.DeepEqual([-100, -80, -60, -40, -20, 0, 20, 40, 60, 80, 100], s.Ticks(8));
        ScaleAssert.DeepEqual([-100, -80, -60, -40, -20, 0, 20, 40, 60, 80, 100], s.Ticks(7));
        ScaleAssert.DeepEqual([-100, -50, 0, 50, 100], s.Ticks(6));
        ScaleAssert.DeepEqual([-100, -50, 0, 50, 100], s.Ticks(5));
        ScaleAssert.DeepEqual([-100, -50, 0, 50, 100], s.Ticks(4));
        ScaleAssert.DeepEqual([-100, -50, 0, 50, 100], s.Ticks(3));
        ScaleAssert.DeepEqual([-100, 0, 100], s.Ticks(2));
        ScaleAssert.DeepEqual([0], s.Ticks(1));
    }

    // it("pow.ticks(count) returns the empty array if count is not a positive integer", () => {
    [Fact]
    public void PowTicksCountReturnsTheEmptyArrayIfCountIsNotAPositiveInteger()
    {
        var s = D3.ScalePow();
        ScaleAssert.DeepEqual([], s.Ticks(double.NaN));
        ScaleAssert.DeepEqual([], s.Ticks(0));
        ScaleAssert.DeepEqual([], s.Ticks(-1));
        ScaleAssert.DeepEqual([], s.Ticks(double.PositiveInfinity));
    }

    // it("pow.ticks() is an alias for pow.ticks(10)", () => {
    [Fact]
    public void PowTicksIsAnAliasForPowTicks10()
    {
        var s = D3.ScalePow();
        ScaleAssert.DeepEqual(s.Ticks(10), s.Ticks());
    }

    // it("pow.tickFormat() is an alias for pow.tickFormat(10)", () => {
    [Fact]
    public void PowTickFormatIsAnAliasForPowTickFormat10()
    {
        Assert.Equal("0.2", D3.ScalePow().TickFormat().Invoke(0.2));
        Assert.Equal("−20", D3.ScalePow().Domain([-100, 100]).TickFormat().Invoke(-20));
    }

    // it("pow.tickFormat(count) returns a format suitable for the ticks", () => {
    [Fact]
    public void PowTickFormatCountReturnsAFormatSuitableForTheTicks()
    {
        Assert.Equal("0.2", D3.ScalePow().TickFormat(10).Invoke(0.2));
        Assert.Equal("0.20", D3.ScalePow().TickFormat(20).Invoke(0.2));
        Assert.Equal("−20", D3.ScalePow().Domain([-100, 100]).TickFormat(10).Invoke(-20));
    }

    // it("pow.tickFormat(count, specifier) sets the appropriate fixed precision if not specified", () => {
    [Fact]
    public void PowTickFormatCountSpecifierSetsTheAppropriateFixedPrecisionIfNotSpecified()
    {
        Assert.Equal("+0.2", D3.ScalePow().TickFormat(10, "+f").Invoke(0.2));
        Assert.Equal("+0.20", D3.ScalePow().TickFormat(20, "+f").Invoke(0.2));
        Assert.Equal("+20%", D3.ScalePow().TickFormat(10, "+%").Invoke(0.2));
        Assert.Equal("+20.0%", D3.ScalePow().Domain([0.19, 0.21]).TickFormat(10, "+%").Invoke(0.2));
    }

    // it("pow.tickFormat(count, specifier) sets the appropriate round precision if not specified", () => {
    [Fact]
    public void PowTickFormatCountSpecifierSetsTheAppropriateRoundPrecisionIfNotSpecified()
    {
        Assert.Equal("2", D3.ScalePow().Domain([0, 9]).TickFormat(10, "").Invoke(2.10));
        Assert.Equal("2", D3.ScalePow().Domain([0, 9]).TickFormat(100, "").Invoke(2.01));
        Assert.Equal("2.1", D3.ScalePow().Domain([0, 9]).TickFormat(100, "").Invoke(2.11));
        Assert.Equal("2e+0", D3.ScalePow().Domain([0, 9]).TickFormat(10, "e").Invoke(2.10));
        Assert.Equal("2.0e+0", D3.ScalePow().Domain([0, 9]).TickFormat(100, "e").Invoke(2.01));
        Assert.Equal("2.1e+0", D3.ScalePow().Domain([0, 9]).TickFormat(100, "e").Invoke(2.11));
        Assert.Equal("2", D3.ScalePow().Domain([0, 9]).TickFormat(10, "g").Invoke(2.10));
        Assert.Equal("2.0", D3.ScalePow().Domain([0, 9]).TickFormat(100, "g").Invoke(2.01));
        Assert.Equal("2.1", D3.ScalePow().Domain([0, 9]).TickFormat(100, "g").Invoke(2.11));
        Assert.Equal("2000000", D3.ScalePow().Domain([0, 9]).TickFormat(10, "r").Invoke(2.10e6));
        Assert.Equal("2000000", D3.ScalePow().Domain([0, 9]).TickFormat(100, "r").Invoke(2.01e6));
        Assert.Equal("2100000", D3.ScalePow().Domain([0, 9]).TickFormat(100, "r").Invoke(2.11e6));
        Assert.Equal("20%", D3.ScalePow().Domain([0, 0.9]).TickFormat(10, "p").Invoke(0.210));
        Assert.Equal("20.1%", D3.ScalePow().Domain([0.19, 0.21]).TickFormat(10, "p").Invoke(0.201));
    }

    // it("pow.tickFormat(count, specifier) sets the appropriate prefix precision if not specified", () => {
    [Fact]
    public void PowTickFormatCountSpecifierSetsTheAppropriatePrefixPrecisionIfNotSpecified()
    {
        Assert.Equal("$0.5M", D3.ScalePow().Domain([0, 1e6]).TickFormat(10, "$s").Invoke(0.51e6));
        Assert.Equal("$0.50M", D3.ScalePow().Domain([0, 1e6]).TickFormat(100, "$s").Invoke(0.501e6));
    }

    // it("pow.copy() returns a copy with changes to the domain are isolated", () => {
    [Fact]
    public void PowCopyReturnsACopyWithChangesToTheDomainAreIsolated()
    {
        var x = D3.ScalePow();
        var y = x.Copy();
        x.Domain([1, 2]);
        ScaleAssert.DeepEqual([0, 1], y.Domain());
        ScaleAssert.StrictEqual(0, x.Invoke(1));
        ScaleAssert.StrictEqual(1, y.Invoke(1));
        y.Domain([2, 3]);
        ScaleAssert.StrictEqual(1, x.Invoke(2));
        ScaleAssert.StrictEqual(0, y.Invoke(2));
        ScaleAssert.DeepEqual([1, 2], x.Domain());
        ScaleAssert.DeepEqual([2, 3], y.Domain());
        var y2 = x.Domain([1, 1.9]).Copy();
        x.Nice(5);
        ScaleAssert.DeepEqual([1, 2], x.Domain());
        ScaleAssert.DeepEqual([1, 1.9], y2.Domain());
    }

    // it("pow.copy() returns a copy with changes to the range are isolated", () => {
    [Fact]
    public void PowCopyReturnsACopyWithChangesToTheRangeAreIsolated()
    {
        var x = D3.ScalePow();
        var y = x.Copy();
        x.Range([1, 2]);
        ScaleAssert.StrictEqual(0, x.Invert(1));
        ScaleAssert.StrictEqual(1, y.Invert(1));
        ScaleAssert.DeepEqual([0, 1], y.Range());
        y.Range([2, 3]);
        ScaleAssert.StrictEqual(1, x.Invert(2));
        ScaleAssert.StrictEqual(0, y.Invert(2));
        ScaleAssert.DeepEqual([1, 2], x.Range());
        ScaleAssert.DeepEqual([2, 3], y.Range());
    }

    // it("pow.copy() returns a copy with changes to the interpolator are isolated", () => {
    [Fact]
    public void PowCopyReturnsACopyWithChangesToTheInterpolatorAreIsolated()
    {
        var x = D3.ScalePow<string>().Range(["red", "blue"]);
        var y = x.Copy();
        var i0 = x.Interpolate();
        Func<string, string, Func<double, string>> i1 = (a, b) => _ => b;
        x.Interpolate(i1);
        Assert.Same(i0, y.Interpolate());
        Assert.Equal("blue", x.Invoke(0.5));
        Assert.Equal("rgb(128, 0, 128)", y.Invoke(0.5));
    }

    // it("pow.copy() returns a copy with changes to clamping are isolated", () => {
    [Fact]
    public void PowCopyReturnsACopyWithChangesToClampingAreIsolated()
    {
        var x = D3.ScalePow().Clamp(true);
        var y = x.Copy();
        x.Clamp(false);
        ScaleAssert.StrictEqual(2, x.Invoke(2));
        ScaleAssert.StrictEqual(1, y.Invoke(2));
        Assert.True(y.Clamp());
        y.Clamp(false);
        ScaleAssert.StrictEqual(2, x.Invoke(2));
        ScaleAssert.StrictEqual(2, y.Invoke(2));
        Assert.False(x.Clamp());
    }

    // it("pow().clamp(true).invert(x) cannot return a value outside the domain", () => {
    [Fact]
    public void PowClampTrueInvertXCannotReturnAValueOutsideTheDomain()
    {
        var x = D3.ScalePow().Exponent(0.5).Domain([1, 20]).Clamp(true);
        ScaleAssert.StrictEqual(1, x.Invert(0));
        ScaleAssert.StrictEqual(20, x.Invert(1));
    }

    // it("scaleSqrt() is an alias for pow().exponent(0.5)", () => {
    [Fact]
    public void ScaleSqrtIsAnAliasForPowExponent05()
    {
        var s = D3.ScaleSqrt();
        ScaleAssert.StrictEqual(0.5, s.Exponent());
        ScaleAssert.InDelta(s.Invoke(0.5), SQRT1_2, 1e-6);
        ScaleAssert.InDelta(s.Invert(SQRT1_2), 0.5, 1e-6);
    }
}
