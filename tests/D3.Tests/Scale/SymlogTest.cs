// Port of d3-scale/test/symlog-test.js
namespace D3Net.Tests;

// JS scaleSymlog() is untyped; here a numeric scale is D3.ScaleSymlog() (double → double), a scale with string
// range values is D3.ScaleSymlog<string>(), and a scale mixing range types is D3.ScaleSymlog<object?>(). JS objects
// are Dictionary<string, object?>, JS arrays object?[].
public class ScaleSymlogTest
{
    private static Dictionary<string, object?> O(string key, object? value) => new() { [key] = value };

    // it("scaleSymlog() has the expected defaults", () => {
    [Fact]
    public void ScaleSymlogHasTheExpectedDefaults()
    {
        var s = D3.ScaleSymlog();
        ScaleAssert.DeepEqual([0, 1], s.Domain());
        ScaleAssert.DeepEqual([0, 1], s.Range());
        Assert.False(s.Clamp());
        ScaleAssert.StrictEqual(1, s.Constant());
    }

    // it("symlog(x) maps a domain value x to a range value y", () => {
    [Fact]
    public void SymlogXMapsADomainValueXToARangeValueY()
    {
        var s = D3.ScaleSymlog().Domain([-100, 100]);
        ScaleAssert.StrictEqual(0, s.Invoke(-100));
        ScaleAssert.StrictEqual(1, s.Invoke(100));
        ScaleAssert.StrictEqual(0.5, s.Invoke(0));
    }

    // it("symlog.invert(y) maps a range value y to a domain value x", () => {
    [Fact]
    public void SymlogInvertYMapsARangeValueYToADomainValueX()
    {
        var s = D3.ScaleSymlog().Domain([-100, 100]);
        ScaleAssert.InDelta(s.Invert(1), 100);
    }

    // it("symlog.invert(y) coerces range values to numbers", () => {
    [Fact]
    public void SymlogInvertYCoercesRangeValuesToNumbers()
    {
        var s = D3.ScaleSymlog<string>().Range(["-3", "3"]);
        ScaleAssert.StrictEqual(1, s.Invert(3));
    }

    // it("symlog.invert(y) returns NaN if the range is not coercible to number", () => {
    [Fact]
    public void SymlogInvertYReturnsNaNIfTheRangeIsNotCoercibleToNumber()
    {
        Assert.True(double.IsNaN(D3.ScaleSymlog<string>().Range(["#000", "#fff"]).Invert("#999")));
        Assert.True(double.IsNaN(D3.ScaleSymlog<object?>().Range([0.0, "#fff"]).Invert("#999")));
    }

    // it("symlog.constant(constant) sets the constant to the specified value", () => {
    [Fact]
    public void SymlogConstantConstantSetsTheConstantToTheSpecifiedValue()
    {
        var s = D3.ScaleSymlog().Constant(5);
        ScaleAssert.StrictEqual(5, s.Constant());
    }

    // it("symlog.constant(constant) changing the constant does not change the domain or range", () => {
    [Fact]
    public void SymlogConstantConstantChangingTheConstantDoesNotChangeTheDomainOrRange()
    {
        var s = D3.ScaleSymlog().Constant(2);
        ScaleAssert.DeepEqual([0, 1], s.Domain());
        ScaleAssert.DeepEqual([0, 1], s.Range());
    }

    // it("symlog.domain(domain) accepts an array of numbers", () => {
    [Fact]
    public void SymlogDomainDomainAcceptsAnArrayOfNumbers()
    {
        ScaleAssert.DeepEqual([], D3.ScaleSymlog().Domain(Array.Empty<double>()).Domain());
        ScaleAssert.DeepEqual([1, 0], D3.ScaleSymlog().Domain([1, 0]).Domain());
        ScaleAssert.DeepEqual([1, 2, 3], D3.ScaleSymlog().Domain([1, 2, 3]).Domain());
    }

    // it("symlog.domain(domain) coerces domain values to numbers", () => {
    [Fact]
    public void SymlogDomainDomainCoercesDomainValuesToNumbers()
    {
        ScaleAssert.DeepEqual([631152000000, 662688000000],
            D3.ScaleSymlog().Domain(new object?[] { TimeTestDate.UtcJs(1990, 0, 1), TimeTestDate.UtcJs(1991, 0, 1) }).Domain());
        ScaleAssert.DeepEqual([0, 1], D3.ScaleSymlog().Domain(new object?[] { "0.0", "1.0" }).Domain());
        ScaleAssert.DeepEqual([0, 1], D3.ScaleSymlog().Domain(new object?[] { new InterpolateValueOfObject(0.0), new InterpolateValueOfObject(1.0) }).Domain());
    }

    // it("symlog.domain(domain) makes a copy of domain values", () => {
    [Fact]
    public void SymlogDomainDomainMakesACopyOfDomainValues()
    {
        var d = new List<double> { 1, 2 };
        var s = D3.ScaleSymlog().Domain(d);
        ScaleAssert.DeepEqual([1, 2], s.Domain());
        d.Add(3);
        ScaleAssert.DeepEqual([1, 2], s.Domain());
        ScaleAssert.DeepEqual([1, 2, 3], d);
    }

    // it("symlog.domain() returns a copy of domain values", () => {
    [Fact]
    public void SymlogDomainReturnsACopyOfDomainValues()
    {
        var s = D3.ScaleSymlog();
        var d = s.Domain();
        ScaleAssert.DeepEqual([0, 1], d);
        d[0] = 3; // a C# array cannot grow (d.push(3)); mutate the returned copy instead
        ScaleAssert.DeepEqual([0, 1], s.Domain());
    }

    // it("symlog.range(range) does not coerce range to numbers", () => {
    [Fact]
    public void SymlogRangeRangeDoesNotCoerceRangeToNumbers()
    {
        var s = D3.ScaleSymlog<string>().Range(["0px", "2px"]);
        Assert.Equal(["0px", "2px"], s.Range());
        Assert.Equal("2px", s.Invoke(1));
    }

    // it("symlog.range(range) can accept range values as arrays or objects", () => {
    [Fact]
    public void SymlogRangeRangeCanAcceptRangeValuesAsArraysOrObjects()
    {
        ArrayAssert.DeepStrictEqual(O("color", "rgb(0, 0, 255)"),
            D3.ScaleSymlog<object?>().Range([O("color", "red"), O("color", "blue")]).Invoke(1));
        ArrayAssert.DeepStrictEqual(new object?[] { "rgb(255, 0, 0)" },
            D3.ScaleSymlog<object?>().Range([new object?[] { "red" }, new object?[] { "blue" }]).Invoke(0));
    }

    // it("symlog.range(range) makes a copy of range values", () => {
    [Fact]
    public void SymlogRangeRangeMakesACopyOfRangeValues()
    {
        var r = new List<double> { 1, 2 };
        var s = D3.ScaleSymlog().Range(r);
        ScaleAssert.DeepEqual([1, 2], s.Range());
        r.Add(3);
        ScaleAssert.DeepEqual([1, 2], s.Range());
        ScaleAssert.DeepEqual([1, 2, 3], r);
    }

    // it("symlog.range() returns a copy of range values", () => {
    [Fact]
    public void SymlogRangeReturnsACopyOfRangeValues()
    {
        var s = D3.ScaleSymlog();
        var r = s.Range();
        ScaleAssert.DeepEqual([0, 1], r);
        r[0] = 3; // a C# array cannot grow (r.push(3)); mutate the returned copy instead
        ScaleAssert.DeepEqual([0, 1], s.Range());
    }

    // it("symlog.clamp() is false by default", () => {
    [Fact]
    public void SymlogClampIsFalseByDefault()
    {
        Assert.False(D3.ScaleSymlog().Clamp());
        ScaleAssert.StrictEqual(30, D3.ScaleSymlog().Range([10, 20]).Invoke(3));
        ScaleAssert.StrictEqual(0, D3.ScaleSymlog().Range([10, 20]).Invoke(-1));
        ScaleAssert.StrictEqual(3, D3.ScaleSymlog().Range([10, 20]).Invert(30));
        ScaleAssert.StrictEqual(-1, D3.ScaleSymlog().Range([10, 20]).Invert(0));
    }

    // it("symlog.clamp(true) restricts output values to the range", () => {
    [Fact]
    public void SymlogClampTrueRestrictsOutputValuesToTheRange()
    {
        ScaleAssert.StrictEqual(20, D3.ScaleSymlog().Clamp(true).Range([10, 20]).Invoke(2));
        ScaleAssert.StrictEqual(10, D3.ScaleSymlog().Clamp(true).Range([10, 20]).Invoke(-1));
    }

    // it("symlog.clamp(true) restricts input values to the domain", () => {
    [Fact]
    public void SymlogClampTrueRestrictsInputValuesToTheDomain()
    {
        ScaleAssert.StrictEqual(1, D3.ScaleSymlog().Clamp(true).Range([10, 20]).Invert(30));
        ScaleAssert.StrictEqual(0, D3.ScaleSymlog().Clamp(true).Range([10, 20]).Invert(0));
    }

    // it("symlog.clamp(clamp) coerces the specified clamp value to a boolean", () => {
    // Clamp(object?) coerces with JS truthiness, as the JS does (Cleanup 4; Clamp(bool) is the typed form).
    [Fact]
    public void SymlogClampClampCoercesTheSpecifiedClampValueToABoolean()
    {
        Assert.True(D3.ScaleSymlog().Clamp("true").Clamp());
        Assert.True(D3.ScaleSymlog().Clamp(1).Clamp());
        Assert.False(D3.ScaleSymlog().Clamp("").Clamp());
        Assert.False(D3.ScaleSymlog().Clamp(0).Clamp());
    }

    // it("symlog.copy() returns a copy with changes to the domain are isolated", () => {
    [Fact]
    public void SymlogCopyReturnsACopyWithChangesToTheDomainAreIsolated()
    {
        var x = D3.ScaleSymlog();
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

    // it("symlog.copy() returns a copy with changes to the range are isolated", () => {
    [Fact]
    public void SymlogCopyReturnsACopyWithChangesToTheRangeAreIsolated()
    {
        var x = D3.ScaleSymlog();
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

    // it("symlog.copy() returns a copy with changes to clamping are isolated", () => {
    [Fact]
    public void SymlogCopyReturnsACopyWithChangesToClampingAreIsolated()
    {
        var x = D3.ScaleSymlog().Clamp(true);
        var y = x.Copy();
        x.Clamp(false);
        ScaleAssert.StrictEqual(2, x.Invoke(3));
        ScaleAssert.StrictEqual(1, y.Invoke(2));
        Assert.True(y.Clamp());
        y.Clamp(false);
        ScaleAssert.StrictEqual(2, x.Invoke(3));
        ScaleAssert.StrictEqual(2, y.Invoke(3));
        Assert.False(x.Clamp());
    }

    // it("symlog().clamp(true).invert(x) cannot return a value outside the domain", () => {
    [Fact]
    public void SymlogClampTrueInvertXCannotReturnAValueOutsideTheDomain()
    {
        var x = D3.ScaleSymlog().Domain([1, 20]).Clamp(true);
        ScaleAssert.StrictEqual(1, x.Invert(0));
        ScaleAssert.StrictEqual(20, x.Invert(1));
    }
}
