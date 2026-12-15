// Port of d3-scale/test/linear-test.js
namespace D3Net.Tests;

// JS scaleLinear() is untyped; here a numeric scale is D3.ScaleLinear() (double → double), a scale with string range
// values (colours, "0px") is D3.ScaleLinear<string>(), and a scale mixing range types (objects, arrays, numbers and
// strings) is D3.ScaleLinear<object?>(). JS objects are Dictionary<string, object?>, JS arrays object?[].
public class ScaleLinearTest
{
    private static Dictionary<string, object?> O(string key, object? value) => new() { [key] = value };

    // new Set([...]): an iterable that is not an array.
    private static IEnumerable<double> Set(params double[] values)
    {
        foreach (var v in values.Distinct()) yield return v;
    }

    // it("scaleLinear() has the expected defaults", () => {
    [Fact]
    public void ScaleLinearHasTheExpectedDefaults()
    {
        var s = D3.ScaleLinear();
        ScaleAssert.DeepEqual([0, 1], s.Domain());
        ScaleAssert.DeepEqual([0, 1], s.Range());
        Assert.False(s.Clamp());
        Assert.True(double.IsNaN(s.Unknown())); // undefined
        // The numeric scale's default interpolator is d3.interpolate itself (numeric overload) …
        Assert.Equal((Func<double, double, Func<double, double>>)D3.Interpolate, s.Interpolate());
        // … and an untyped scale's default interpolator is d3.interpolate for arbitrary values:
        var u = D3.ScaleLinear<object?>();
        ArrayAssert.DeepStrictEqual(O("array", new object?[] { "rgb(128, 0, 128)" }),
            u.Interpolate()(O("array", new object?[] { "red" }), O("array", new object?[] { "blue" }))(0.5));
    }

    // it("scaleLinear(range) sets the range", () => {
    [Fact]
    public void ScaleLinearRangeSetsTheRange()
    {
        var s = D3.ScaleLinear([1, 2]);
        ScaleAssert.DeepEqual([0, 1], s.Domain());
        ScaleAssert.DeepEqual([1, 2], s.Range());
        ScaleAssert.StrictEqual(1.5, s.Invoke(0.5));
    }

    // it("scaleLinear(domain, range) sets the domain and range", () => {
    [Fact]
    public void ScaleLinearDomainRangeSetsTheDomainAndRange()
    {
        var s = D3.ScaleLinear([1, 2], [3, 4]);
        ScaleAssert.DeepEqual([1, 2], s.Domain());
        ScaleAssert.DeepEqual([3, 4], s.Range());
        ScaleAssert.StrictEqual(3.5, s.Invoke(1.5));
    }

    // it("linear(x) maps a domain value x to a range value y", () => {
    [Fact]
    public void LinearXMapsADomainValueXToARangeValueY()
    {
        ScaleAssert.StrictEqual(1.5, D3.ScaleLinear().Range([1, 2]).Invoke(0.5));
    }

    // it("linear(x) ignores extra range values if the domain is smaller than the range", () => {
    [Fact]
    public void LinearXIgnoresExtraRangeValuesIfTheDomainIsSmallerThanTheRange()
    {
        ScaleAssert.StrictEqual(0.5, D3.ScaleLinear().Domain([-10, 0]).Range([0, 1, 2]).Clamp(true).Invoke(-5));
        ScaleAssert.StrictEqual(1, D3.ScaleLinear().Domain([-10, 0]).Range([0, 1, 2]).Clamp(true).Invoke(50));
    }

    // it("linear(x) ignores extra domain values if the range is smaller than the domain", () => {
    [Fact]
    public void LinearXIgnoresExtraDomainValuesIfTheRangeIsSmallerThanTheDomain()
    {
        ScaleAssert.StrictEqual(0.5, D3.ScaleLinear().Domain([-10, 0, 100]).Range([0, 1]).Clamp(true).Invoke(-5));
        ScaleAssert.StrictEqual(1, D3.ScaleLinear().Domain([-10, 0, 100]).Range([0, 1]).Clamp(true).Invoke(50));
    }

    // it("linear(x) maps an empty domain to the middle of the range", () => {
    [Fact]
    public void LinearXMapsAnEmptyDomainToTheMiddleOfTheRange()
    {
        ScaleAssert.StrictEqual(1.5, D3.ScaleLinear().Domain([0, 0]).Range([1, 2]).Invoke(0));
        ScaleAssert.StrictEqual(1.5, D3.ScaleLinear().Domain([0, 0]).Range([2, 1]).Invoke(1));
    }

    // it("linear(x) can map a bilinear domain with two values to the corresponding range", () => {
    [Fact]
    public void LinearXCanMapABilinearDomainWithTwoValuesToTheCorrespondingRange()
    {
        var s = D3.ScaleLinear().Domain([1, 2]);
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

    // it("linear(x) can map a polylinear domain with more than two values to the corresponding range", () => {
    // The JS scale switches from colour strings to numbers, so it is an untyped (object?) scale here.
    [Fact]
    public void LinearXCanMapAPolylinearDomainWithMoreThanTwoValuesToTheCorrespondingRange()
    {
        var s = D3.ScaleLinear<object?>().Domain([-10, 0, 100]).Range(["red", "white", "green"]);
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

    // it("linear.invert(y) maps a range value y to a domain value x", () => {
    [Fact]
    public void LinearInvertYMapsARangeValueYToADomainValueX()
    {
        ScaleAssert.StrictEqual(0.5, D3.ScaleLinear().Range([1, 2]).Invert(1.5));
    }

    // it("linear.invert(y) maps an empty range to the middle of the domain", () => {
    [Fact]
    public void LinearInvertYMapsAnEmptyRangeToTheMiddleOfTheDomain()
    {
        ScaleAssert.StrictEqual(1.5, D3.ScaleLinear().Domain([1, 2]).Range([0, 0]).Invert(0));
        ScaleAssert.StrictEqual(1.5, D3.ScaleLinear().Domain([2, 1]).Range([0, 0]).Invert(1));
    }

    // it("linear.invert(y) coerces range values to numbers", () => {
    [Fact]
    public void LinearInvertYCoercesRangeValuesToNumbers()
    {
        ScaleAssert.StrictEqual(0.5, D3.ScaleLinear<string>().Range(["0", "2"]).Invert("1"));
        ScaleAssert.StrictEqual(0.5, D3.ScaleLinear<object?>()
            .Range(new object?[] { TimeTestDate.LocalJs(1990, 0, 1), TimeTestDate.LocalJs(1991, 0, 1) })
            .Invert((object?)TimeTestDate.LocalJs(1990, 6, 2, 13)));
    }

    // it("linear.invert(y) returns NaN if the range is not coercible to number", () => {
    [Fact]
    public void LinearInvertYReturnsNaNIfTheRangeIsNotCoercibleToNumber()
    {
        Assert.True(double.IsNaN(D3.ScaleLinear<string>().Range(["#000", "#fff"]).Invert("#999")));
        Assert.True(double.IsNaN(D3.ScaleLinear<object?>().Range([0.0, "#fff"]).Invert("#999")));
    }

    // it("linear.domain(domain) accepts an array of numbers", () => {
    [Fact]
    public void LinearDomainDomainAcceptsAnArrayOfNumbers()
    {
        ScaleAssert.DeepEqual([], D3.ScaleLinear().Domain(Array.Empty<double>()).Domain());
        ScaleAssert.DeepEqual([1, 0], D3.ScaleLinear().Domain([1, 0]).Domain());
        ScaleAssert.DeepEqual([1, 2, 3], D3.ScaleLinear().Domain([1, 2, 3]).Domain());
    }

    // it("linear.domain(domain) coerces domain values to numbers", () => {
    [Fact]
    public void LinearDomainDomainCoercesDomainValuesToNumbers()
    {
        ScaleAssert.DeepEqual([631180800000, 662716800000],
            D3.ScaleLinear().Domain(new object?[] { TimeTestDate.LocalJs(1990, 0, 1), TimeTestDate.LocalJs(1991, 0, 1) }).Domain());
        ScaleAssert.DeepEqual([0, 1], D3.ScaleLinear().Domain(new object?[] { "0.0", "1.0" }).Domain());
        ScaleAssert.DeepEqual([0, 1], D3.ScaleLinear().Domain(new object?[] { new InterpolateValueOfObject(0.0), new InterpolateValueOfObject(1.0) }).Domain());
    }

    // it("linear.domain(domain) accepts an iterable", () => {
    [Fact]
    public void LinearDomainDomainAcceptsAnIterable()
    {
        ScaleAssert.DeepEqual([1, 2], D3.ScaleLinear().Domain(Set(1, 2)).Domain());
    }

    // it("linear.domain(domain) makes a copy of domain values", () => {
    [Fact]
    public void LinearDomainDomainMakesACopyOfDomainValues()
    {
        var d = new List<double> { 1, 2 };
        var s = D3.ScaleLinear().Domain(d);
        ScaleAssert.DeepEqual([1, 2], s.Domain());
        d.Add(3);
        ScaleAssert.DeepEqual([1, 2], s.Domain());
        ScaleAssert.DeepEqual([1, 2, 3], d);
    }

    // it("linear.domain() returns a copy of domain values", () => {
    [Fact]
    public void LinearDomainReturnsACopyOfDomainValues()
    {
        var s = D3.ScaleLinear();
        var d = s.Domain();
        ScaleAssert.DeepEqual([0, 1], d);
        d[0] = 3; // a C# array cannot grow (d.push(3)); mutate the returned copy instead
        ScaleAssert.DeepEqual([0, 1], s.Domain());
    }

    // it("linear.range(range) does not coerce range to numbers", () => {
    [Fact]
    public void LinearRangeRangeDoesNotCoerceRangeToNumbers()
    {
        var s = D3.ScaleLinear<string>().Range(["0px", "2px"]);
        Assert.Equal(["0px", "2px"], s.Range());
        Assert.Equal("1px", s.Invoke(0.5));
    }

    // it("linear.range(range) accepts an iterable", () => {
    [Fact]
    public void LinearRangeRangeAcceptsAnIterable()
    {
        ScaleAssert.DeepEqual([1, 2], D3.ScaleLinear().Range(Set(1, 2)).Range());
    }

    // it("linear.range(range) can accept range values as colors", () => {
    [Fact]
    public void LinearRangeRangeCanAcceptRangeValuesAsColors()
    {
        Assert.Equal("rgb(128, 0, 128)", D3.ScaleLinear<string>().Range(["red", "blue"]).Invoke(0.5));
        Assert.Equal("rgb(128, 0, 128)", D3.ScaleLinear<string>().Range(["#ff0000", "#0000ff"]).Invoke(0.5));
        Assert.Equal("rgb(128, 0, 128)", D3.ScaleLinear<string>().Range(["#f00", "#00f"]).Invoke(0.5));
        Assert.Equal("rgb(128, 0, 128)", D3.ScaleLinear<string>().Range(["rgb(255,0,0)", "hsl(240,100%,50%)"]).Invoke(0.5));
        Assert.Equal("rgb(128, 0, 128)", D3.ScaleLinear<string>().Range(["rgb(100%,0%,0%)", "hsl(240,100%,50%)"]).Invoke(0.5));
        Assert.Equal("rgb(128, 0, 128)", D3.ScaleLinear<string>().Range(["hsl(0,100%,50%)", "hsl(240,100%,50%)"]).Invoke(0.5));
    }

    // it("linear.range(range) can accept range values as arrays or objects", () => {
    [Fact]
    public void LinearRangeRangeCanAcceptRangeValuesAsArraysOrObjects()
    {
        ArrayAssert.DeepStrictEqual(O("color", "rgb(128, 0, 128)"),
            D3.ScaleLinear<object?>().Range([O("color", "red"), O("color", "blue")]).Invoke(0.5));
        ArrayAssert.DeepStrictEqual(new object?[] { "rgb(128, 0, 128)" },
            D3.ScaleLinear<object?>().Range([new object?[] { "red" }, new object?[] { "blue" }]).Invoke(0.5));
    }

    // it("linear.range(range) makes a copy of range values", () => {
    [Fact]
    public void LinearRangeRangeMakesACopyOfRangeValues()
    {
        var r = new List<double> { 1, 2 };
        var s = D3.ScaleLinear().Range(r);
        ScaleAssert.DeepEqual([1, 2], s.Range());
        r.Add(3);
        ScaleAssert.DeepEqual([1, 2], s.Range());
        ScaleAssert.DeepEqual([1, 2, 3], r);
    }

    // it("linear.range() returns a copy of range values", () => {
    [Fact]
    public void LinearRangeReturnsACopyOfRangeValues()
    {
        var s = D3.ScaleLinear();
        var r = s.Range();
        ScaleAssert.DeepEqual([0, 1], r);
        r[0] = 3; // a C# array cannot grow (r.push(3)); mutate the returned copy instead
        ScaleAssert.DeepEqual([0, 1], s.Range());
    }

    // it("linear.rangeRound(range) is an alias for linear.range(range).interpolate(interpolateRound)", () => {
    [Fact]
    public void LinearRangeRoundRangeIsAnAliasForLinearRangeRangeInterpolateInterpolateRound()
    {
        ScaleAssert.StrictEqual(6, D3.ScaleLinear().RangeRound([0, 10]).Invoke(0.59));
    }

    // it("linear.rangeRound(range) accepts an iterable", () => {
    [Fact]
    public void LinearRangeRoundRangeAcceptsAnIterable()
    {
        ScaleAssert.DeepEqual([1, 2], D3.ScaleLinear().RangeRound(Set(1, 2)).Range());
    }

    // it("linear.unknown(value) sets the return value for undefined, null, and NaN input", () => {
    [Fact]
    public void LinearUnknownValueSetsTheReturnValueForUndefinedNullAndNaNInput()
    {
        var s = D3.ScaleLinear().Unknown(-1);
        ScaleAssert.StrictEqual(-1, s.Invoke(null));      // null
        ScaleAssert.StrictEqual(-1, s.Invoke((object?)null)); // undefined
        ScaleAssert.StrictEqual(-1, s.Invoke(double.NaN));
        ScaleAssert.StrictEqual(-1, s.Invoke("N/A"));
        ScaleAssert.StrictEqual(0.4, s.Invoke(0.4));
    }

    // it("linear.clamp() is false by default", () => {
    [Fact]
    public void LinearClampIsFalseByDefault()
    {
        Assert.False(D3.ScaleLinear().Clamp());
        ScaleAssert.StrictEqual(30, D3.ScaleLinear().Range([10, 20]).Invoke(2));
        ScaleAssert.StrictEqual(0, D3.ScaleLinear().Range([10, 20]).Invoke(-1));
        ScaleAssert.StrictEqual(2, D3.ScaleLinear().Range([10, 20]).Invert(30));
        ScaleAssert.StrictEqual(-1, D3.ScaleLinear().Range([10, 20]).Invert(0));
    }

    // it("linear.clamp(true) restricts output values to the range", () => {
    [Fact]
    public void LinearClampTrueRestrictsOutputValuesToTheRange()
    {
        ScaleAssert.StrictEqual(20, D3.ScaleLinear().Clamp(true).Range([10, 20]).Invoke(2));
        ScaleAssert.StrictEqual(10, D3.ScaleLinear().Clamp(true).Range([10, 20]).Invoke(-1));
    }

    // it("linear.clamp(true) restricts input values to the domain", () => {
    [Fact]
    public void LinearClampTrueRestrictsInputValuesToTheDomain()
    {
        ScaleAssert.StrictEqual(1, D3.ScaleLinear().Clamp(true).Range([10, 20]).Invert(30));
        ScaleAssert.StrictEqual(0, D3.ScaleLinear().Clamp(true).Range([10, 20]).Invert(0));
    }

    // it("linear.clamp(clamp) coerces the specified clamp value to a boolean", () => {
    // Clamp(object?) coerces with JS truthiness, as the JS does (Cleanup 4; Clamp(bool) is the typed form).
    [Fact]
    public void LinearClampClampCoercesTheSpecifiedClampValueToABoolean()
    {
        Assert.True(D3.ScaleLinear().Clamp("true").Clamp());
        Assert.True(D3.ScaleLinear().Clamp(1).Clamp());
        Assert.False(D3.ScaleLinear().Clamp("").Clamp());
        Assert.False(D3.ScaleLinear().Clamp(0).Clamp());
    }

    // it("linear.interpolate(interpolate) takes a custom interpolator factory", () => {
    [Fact]
    public void LinearInterpolateInterpolateTakesACustomInterpolatorFactory()
    {
        Func<string, string, Func<double, object?[]>> interpolate = (a, b) => t => [a, b, t];
        var s = D3.ScaleLinear<string, object?[]>().Domain([10, 20]).Range(["a", "b"]).Interpolate(interpolate);
        Assert.Same(interpolate, s.Interpolate());
        ArrayAssert.DeepStrictEqual(new object?[] { "a", "b", 0.5 }, s.Invoke(15));
    }

    // it("linear.nice() is an alias for linear.nice(10)", () => {
    [Fact]
    public void LinearNiceIsAnAliasForLinearNice10()
    {
        ScaleAssert.DeepEqual([0, 1], D3.ScaleLinear().Domain([0, 0.96]).Nice().Domain());
        ScaleAssert.DeepEqual([0, 100], D3.ScaleLinear().Domain([0, 96]).Nice().Domain());
    }

    // it("linear.nice(count) extends the domain to match the desired ticks", () => {
    [Fact]
    public void LinearNiceCountExtendsTheDomainToMatchTheDesiredTicks()
    {
        ScaleAssert.DeepEqual([0, 1], D3.ScaleLinear().Domain([0, 0.96]).Nice(10).Domain());
        ScaleAssert.DeepEqual([0, 100], D3.ScaleLinear().Domain([0, 96]).Nice(10).Domain());
        ScaleAssert.DeepEqual([1, 0], D3.ScaleLinear().Domain([0.96, 0]).Nice(10).Domain());
        ScaleAssert.DeepEqual([100, 0], D3.ScaleLinear().Domain([96, 0]).Nice(10).Domain());
        ScaleAssert.DeepEqual([0, -1], D3.ScaleLinear().Domain([0, -0.96]).Nice(10).Domain());
        ScaleAssert.DeepEqual([0, -100], D3.ScaleLinear().Domain([0, -96]).Nice(10).Domain());
        ScaleAssert.DeepEqual([-1, 0], D3.ScaleLinear().Domain([-0.96, 0]).Nice(10).Domain());
        ScaleAssert.DeepEqual([-100, 0], D3.ScaleLinear().Domain([-96, 0]).Nice(10).Domain());
        ScaleAssert.DeepEqual([-10, 60], D3.ScaleLinear().Domain([-0.1, 51.1]).Nice(8).Domain());
    }

    // it("linear.nice(count) nices the domain, extending it to round numbers", () => {
    [Fact]
    public void LinearNiceCountNicesTheDomainExtendingItToRoundNumbers()
    {
        ScaleAssert.DeepEqual([1, 11], D3.ScaleLinear().Domain([1.1, 10.9]).Nice(10).Domain());
        ScaleAssert.DeepEqual([11, 1], D3.ScaleLinear().Domain([10.9, 1.1]).Nice(10).Domain());
        ScaleAssert.DeepEqual([0, 12], D3.ScaleLinear().Domain([0.7, 11.001]).Nice(10).Domain());
        ScaleAssert.DeepEqual([130, 0], D3.ScaleLinear().Domain([123.1, 6.7]).Nice(10).Domain());
        ScaleAssert.DeepEqual([0, 0.5], D3.ScaleLinear().Domain([0, 0.49]).Nice(10).Domain());
        ScaleAssert.DeepEqual([0, 20], D3.ScaleLinear().Domain([0, 14.1]).Nice(5).Domain());
        ScaleAssert.DeepEqual([0, 20], D3.ScaleLinear().Domain([0, 15]).Nice(5).Domain());
    }

    // it("linear.nice(count) has no effect on degenerate domains", () => {
    [Fact]
    public void LinearNiceCountHasNoEffectOnDegenerateDomains()
    {
        ScaleAssert.DeepEqual([0, 0], D3.ScaleLinear().Domain([0, 0]).Nice(10).Domain());
        ScaleAssert.DeepEqual([0.5, 0.5], D3.ScaleLinear().Domain([0.5, 0.5]).Nice(10).Domain());
    }

    // it("linear.nice(count) nicing a polylinear domain only affects the extent", () => {
    [Fact]
    public void LinearNiceCountNicingAPolylinearDomainOnlyAffectsTheExtent()
    {
        ScaleAssert.DeepEqual([1, 1, 2, 3, 11], D3.ScaleLinear().Domain([1.1, 1, 2, 3, 10.9]).Nice(10).Domain());
        ScaleAssert.DeepEqual([130, 1, 2, 3, -10], D3.ScaleLinear().Domain([123.1, 1, 2, 3, -0.9]).Nice(10).Domain());
    }

    // it("linear.nice(count) accepts a tick count to control nicing step", () => {
    [Fact]
    public void LinearNiceCountAcceptsATickCountToControlNicingStep()
    {
        ScaleAssert.DeepEqual([0, 100], D3.ScaleLinear().Domain([12, 87]).Nice(5).Domain());
        ScaleAssert.DeepEqual([10, 90], D3.ScaleLinear().Domain([12, 87]).Nice(10).Domain());
        ScaleAssert.DeepEqual([12, 87], D3.ScaleLinear().Domain([12, 87]).Nice(100).Domain());
    }

    private static double[] R(double[] ticks) => ticks.Select(ScaleAssert.RoundEpsilon).ToArray();

    private static double[] Rev(double[] values) => values.Reverse().ToArray();

    // it("linear.ticks(count) returns the expected ticks for an ascending domain", () => {
    [Fact]
    public void LinearTicksCountReturnsTheExpectedTicksForAnAscendingDomain()
    {
        var s = D3.ScaleLinear();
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

    // it("linear.ticks(count) returns the expected ticks for a descending domain", () => {
    [Fact]
    public void LinearTicksCountReturnsTheExpectedTicksForADescendingDomain()
    {
        var s = D3.ScaleLinear().Domain([1, 0]);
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

    // it("linear.ticks(count) returns the expected ticks for a polylinear domain", () => {
    [Fact]
    public void LinearTicksCountReturnsTheExpectedTicksForAPolylinearDomain()
    {
        var s = D3.ScaleLinear().Domain([0, 0.25, 0.9, 1]);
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

    // it("linear.ticks(X) spans linear.nice(X).domain()", () => {
    [Fact]
    public void LinearTicksXSpansLinearNiceXDomain()
    {
        static void Check(double[] domain, double count)
        {
            var s = D3.ScaleLinear().Domain(domain).Nice(count);
            var ticks = s.Ticks(count);
            ScaleAssert.DeepEqual(s.Domain(), [ticks[0], ticks[^1]]);
        }
        Check([1, 9], 2);
        Check([1, 9], 3);
        Check([1, 9], 4);
        Check([8, 9], 2);
        Check([8, 9], 3);
        Check([8, 9], 4);
        Check([1, 21], 2);
        Check([2, 21], 2);
        Check([3, 21], 2);
        Check([4, 21], 2);
        Check([5, 21], 2);
        Check([6, 21], 2);
        Check([7, 21], 2);
        Check([8, 21], 2);
        Check([9, 21], 2);
        Check([10, 21], 2);
        Check([11, 21], 2);
    }

    // it("linear.ticks(count) returns the empty array if count is not a positive integer", () => {
    [Fact]
    public void LinearTicksCountReturnsTheEmptyArrayIfCountIsNotAPositiveInteger()
    {
        var s = D3.ScaleLinear();
        ScaleAssert.DeepEqual([], s.Ticks(double.NaN));
        ScaleAssert.DeepEqual([], s.Ticks(0));
        ScaleAssert.DeepEqual([], s.Ticks(-1));
        ScaleAssert.DeepEqual([], s.Ticks(double.PositiveInfinity));
    }

    // it("linear.ticks() is an alias for linear.ticks(10)", () => {
    [Fact]
    public void LinearTicksIsAnAliasForLinearTicks10()
    {
        var s = D3.ScaleLinear();
        ScaleAssert.DeepEqual(s.Ticks(10), s.Ticks());
    }

    // it("linear.tickFormat() is an alias for linear.tickFormat(10)", () => {
    [Fact]
    public void LinearTickFormatIsAnAliasForLinearTickFormat10()
    {
        Assert.Equal("0.2", D3.ScaleLinear().TickFormat().Invoke(0.2));
        Assert.Equal("−20", D3.ScaleLinear().Domain([-100, 100]).TickFormat().Invoke(-20));
    }

    // it("linear.tickFormat(count) returns a format suitable for the ticks", () => {
    [Fact]
    public void LinearTickFormatCountReturnsAFormatSuitableForTheTicks()
    {
        Assert.Equal("0.2", D3.ScaleLinear().TickFormat(10).Invoke(0.2));
        Assert.Equal("0.20", D3.ScaleLinear().TickFormat(20).Invoke(0.2));
        Assert.Equal("−20", D3.ScaleLinear().Domain([-100, 100]).TickFormat(10).Invoke(-20));
    }

    // it("linear.tickFormat(count, specifier) sets the appropriate fixed precision if not specified", () => {
    [Fact]
    public void LinearTickFormatCountSpecifierSetsTheAppropriateFixedPrecisionIfNotSpecified()
    {
        Assert.Equal("+0.2", D3.ScaleLinear().TickFormat(10, "+f").Invoke(0.2));
        Assert.Equal("+0.20", D3.ScaleLinear().TickFormat(20, "+f").Invoke(0.2));
        Assert.Equal("+20%", D3.ScaleLinear().TickFormat(10, "+%").Invoke(0.2));
        Assert.Equal("+20.0%", D3.ScaleLinear().Domain([0.19, 0.21]).TickFormat(10, "+%").Invoke(0.2));
    }

    // it("linear.tickFormat(count, specifier) sets the appropriate round precision if not specified", () => {
    [Fact]
    public void LinearTickFormatCountSpecifierSetsTheAppropriateRoundPrecisionIfNotSpecified()
    {
        Assert.Equal("2", D3.ScaleLinear().Domain([0, 9]).TickFormat(10, "").Invoke(2.10));
        Assert.Equal("2", D3.ScaleLinear().Domain([0, 9]).TickFormat(100, "").Invoke(2.01));
        Assert.Equal("2.1", D3.ScaleLinear().Domain([0, 9]).TickFormat(100, "").Invoke(2.11));
        Assert.Equal("2e+0", D3.ScaleLinear().Domain([0, 9]).TickFormat(10, "e").Invoke(2.10));
        Assert.Equal("2.0e+0", D3.ScaleLinear().Domain([0, 9]).TickFormat(100, "e").Invoke(2.01));
        Assert.Equal("2.1e+0", D3.ScaleLinear().Domain([0, 9]).TickFormat(100, "e").Invoke(2.11));
        Assert.Equal("2", D3.ScaleLinear().Domain([0, 9]).TickFormat(10, "g").Invoke(2.10));
        Assert.Equal("2.0", D3.ScaleLinear().Domain([0, 9]).TickFormat(100, "g").Invoke(2.01));
        Assert.Equal("2.1", D3.ScaleLinear().Domain([0, 9]).TickFormat(100, "g").Invoke(2.11));
        Assert.Equal("2000000", D3.ScaleLinear().Domain([0, 9]).TickFormat(10, "r").Invoke(2.10e6));
        Assert.Equal("2000000", D3.ScaleLinear().Domain([0, 9]).TickFormat(100, "r").Invoke(2.01e6));
        Assert.Equal("2100000", D3.ScaleLinear().Domain([0, 9]).TickFormat(100, "r").Invoke(2.11e6));
        Assert.Equal("20%", D3.ScaleLinear().Domain([0, 0.9]).TickFormat(10, "p").Invoke(0.210));
        Assert.Equal("20.1%", D3.ScaleLinear().Domain([0.19, 0.21]).TickFormat(10, "p").Invoke(0.201));
    }

    // it("linear.tickFormat(count, specifier) sets the appropriate prefix precision if not specified", () => {
    [Fact]
    public void LinearTickFormatCountSpecifierSetsTheAppropriatePrefixPrecisionIfNotSpecified()
    {
        Assert.Equal("$0.5M", D3.ScaleLinear().Domain([0, 1e6]).TickFormat(10, "$s").Invoke(0.51e6));
        Assert.Equal("$0.50M", D3.ScaleLinear().Domain([0, 1e6]).TickFormat(100, "$s").Invoke(0.501e6));
    }

    // it("linear.tickFormat() uses the default precision when the domain is invalid", () => {
    [Fact]
    public void LinearTickFormatUsesTheDefaultPrecisionWhenTheDomainIsInvalid()
    {
        var f = D3.ScaleLinear().Domain([0, double.NaN]).TickFormat();
        Assert.Equal(" >-,f", f.ToString());
        Assert.Equal("0.120000", f.Invoke(0.12));
    }

    // it("linear.copy() returns a copy with changes to the domain are isolated", () => {
    [Fact]
    public void LinearCopyReturnsACopyWithChangesToTheDomainAreIsolated()
    {
        var x = D3.ScaleLinear();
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

    // it("linear.copy() returns a copy with changes to the range are isolated", () => {
    [Fact]
    public void LinearCopyReturnsACopyWithChangesToTheRangeAreIsolated()
    {
        var x = D3.ScaleLinear();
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

    // it("linear.copy() returns a copy with changes to the interpolator are isolated", () => {
    [Fact]
    public void LinearCopyReturnsACopyWithChangesToTheInterpolatorAreIsolated()
    {
        var x = D3.ScaleLinear<string>().Range(["red", "blue"]);
        var y = x.Copy();
        var i0 = x.Interpolate();
        Func<string, string, Func<double, string>> i1 = (a, b) => _ => b;
        x.Interpolate(i1);
        Assert.Same(i0, y.Interpolate());
        Assert.Equal("blue", x.Invoke(0.5));
        Assert.Equal("rgb(128, 0, 128)", y.Invoke(0.5));
    }

    // it("linear.copy() returns a copy with changes to clamping are isolated", () => {
    [Fact]
    public void LinearCopyReturnsACopyWithChangesToClampingAreIsolated()
    {
        var x = D3.ScaleLinear().Clamp(true);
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

    // it("linear.copy() returns a copy with changes to the unknown value are isolated", () => {
    [Fact]
    public void LinearCopyReturnsACopyWithChangesToTheUnknownValueAreIsolated()
    {
        var x = D3.ScaleLinear();
        var y = x.Copy();
        x.Unknown(2);
        ScaleAssert.StrictEqual(2, x.Invoke(double.NaN));
        Assert.True(double.IsNaN(y.Invoke(double.NaN)));
        Assert.True(double.IsNaN(y.Unknown())); // undefined
        y.Unknown(3);
        ScaleAssert.StrictEqual(2, x.Invoke(double.NaN));
        ScaleAssert.StrictEqual(3, y.Invoke(double.NaN));
        ScaleAssert.StrictEqual(2, x.Unknown());
    }
}
