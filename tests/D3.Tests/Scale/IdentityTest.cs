// Port of d3-scale/test/identity-test.js
namespace D3Net.Tests;

// ScaleIdentity is numeric: its domain/range coerce to numbers (JS +x) and its outputs are doubles, so the JS
// typeof … === "number" checks hold by construction; the values are still compared.
public class ScaleIdentityTest
{
    // new Set([...]): an iterable that is not an array.
    private static IEnumerable<double> Set(params double[] values)
    {
        foreach (var v in values.Distinct()) yield return v;
    }

    // it("scaleIdentity() has the expected defaults", () => {
    [Fact]
    public void ScaleIdentityHasTheExpectedDefaults()
    {
        var s = D3.ScaleIdentity();
        ScaleAssert.DeepEqual([0, 1], s.Domain());
        ScaleAssert.DeepEqual([0, 1], s.Range());
    }

    // it("scaleIdentity(range) sets the domain and range", () => {
    [Fact]
    public void ScaleIdentityRangeSetsTheDomainAndRange()
    {
        var s = D3.ScaleIdentity([1, 2]);
        ScaleAssert.DeepEqual([1, 2], s.Domain());
        ScaleAssert.DeepEqual([1, 2], s.Range());
    }

    // it("identity(x) is the identity function", () => {
    [Fact]
    public void IdentityXIsTheIdentityFunction()
    {
        var s = D3.ScaleIdentity().Domain([1, 2]);
        ScaleAssert.StrictEqual(0.5, s.Invoke(0.5));
        ScaleAssert.StrictEqual(1, s.Invoke(1));
        ScaleAssert.StrictEqual(1.5, s.Invoke(1.5));
        ScaleAssert.StrictEqual(2, s.Invoke(2));
        ScaleAssert.StrictEqual(2.5, s.Invoke(2.5));
    }

    // it("identity(x) coerces input to a number", () => {
    [Fact]
    public void IdentityXCoercesInputToANumber()
    {
        var s = D3.ScaleIdentity().Domain([1, 2]);
        ScaleAssert.StrictEqual(2, s.Invoke("2"));
    }

    // it("identity(undefined) returns unknown", () => {
    [Fact]
    public void IdentityUndefinedReturnsUnknown()
    {
        var s = D3.ScaleIdentity().Unknown(-1);
        ScaleAssert.StrictEqual(-1, s.Invoke((object?)null)); // undefined
        ScaleAssert.StrictEqual(-1, s.Invoke(null));          // null
        ScaleAssert.StrictEqual(-1, s.Invoke(double.NaN));
        ScaleAssert.StrictEqual(-1, s.Invoke("N/A"));
        ScaleAssert.StrictEqual(0.4, s.Invoke(0.4));
    }

    // it("identity.invert(y) is the identity function", () => {
    [Fact]
    public void IdentityInvertYIsTheIdentityFunction()
    {
        var s = D3.ScaleIdentity().Domain([1, 2]);
        ScaleAssert.StrictEqual(0.5, s.Invert(0.5));
        ScaleAssert.StrictEqual(1, s.Invert(1));
        ScaleAssert.StrictEqual(1.5, s.Invert(1.5));
        ScaleAssert.StrictEqual(2, s.Invert(2));
        ScaleAssert.StrictEqual(2.5, s.Invert(2.5));
    }

    // it("identity.invert(y) coerces range value to numbers", () => {
    [Fact]
    public void IdentityInvertYCoercesRangeValueToNumbers()
    {
        var s = D3.ScaleIdentity().Range(new object?[] { "0", "2" });
        ScaleAssert.StrictEqual(1, s.Invert("1"));
        s.Range(new object?[] { TimeTestDate.LocalJs(1990, 0, 1), TimeTestDate.LocalJs(1991, 0, 1) });
        ScaleAssert.StrictEqual(TimeTestDate.LocalJs(1990, 6, 2, 13).GetTime(), s.Invert((object?)TimeTestDate.LocalJs(1990, 6, 2, 13)));
        s.Range(new object?[] { "#000", "#fff" });
        Assert.True(double.IsNaN(s.Invert("#999")));
    }

    // it("identity.invert(y) coerces input to a number", () => {
    [Fact]
    public void IdentityInvertYCoercesInputToANumber()
    {
        var s = D3.ScaleIdentity().Domain([1, 2]);
        ScaleAssert.StrictEqual(2, s.Invert("2"));
    }

    // it("identity.domain() is an alias for range()", () => {
    // JS also asserts s.domain === s.range (the same function object); C# methods have no identity, so only the
    // observable aliasing is checked.
    [Fact]
    public void IdentityDomainIsAnAliasForRange()
    {
        var s = D3.ScaleIdentity();
        ScaleAssert.DeepEqual(s.Range(), s.Domain());
        s.Domain([-10, 0, 100]);
        ScaleAssert.DeepEqual([-10, 0, 100], s.Range());
        s.Range([-10, 0, 100]);
        ScaleAssert.DeepEqual([-10, 0, 100], s.Domain());
    }

    // it("identity.domain() defaults to [0, 1]", () => {
    [Fact]
    public void IdentityDomainDefaultsTo01()
    {
        var s = D3.ScaleIdentity();
        ScaleAssert.DeepEqual([0, 1], s.Domain());
        ScaleAssert.DeepEqual([0, 1], s.Range());
        ScaleAssert.StrictEqual(0.5, s.Invoke(0.5));
    }

    // it("identity.domain() coerces values to numbers", () => {
    [Fact]
    public void IdentityDomainCoercesValuesToNumbers()
    {
        var s = D3.ScaleIdentity().Domain(new object?[] { TimeTestDate.LocalJs(1990, 0, 1), TimeTestDate.LocalJs(1991, 0, 1) });
        ScaleAssert.StrictEqual(TimeTestDate.LocalJs(1990, 0, 1).GetTime(), s.Domain()[0]);
        ScaleAssert.StrictEqual(TimeTestDate.LocalJs(1991, 0, 1).GetTime(), s.Domain()[1]);
        ScaleAssert.StrictEqual(TimeTestDate.LocalJs(1989, 9, 20).GetTime(), s.Invoke((object?)TimeTestDate.LocalJs(1989, 9, 20)));
        s.Domain(new object?[] { "0", "1" });
        ScaleAssert.DeepEqual([0, 1], s.Domain());
        ScaleAssert.StrictEqual(0.5, s.Invoke(0.5));
        s.Domain(new object?[] { new InterpolateValueOfObject(0.0), new InterpolateValueOfObject(1.0) });
        ScaleAssert.DeepEqual([0, 1], s.Domain());
        ScaleAssert.StrictEqual(0.5, s.Invoke(0.5));
        s.Range(new object?[] { TimeTestDate.LocalJs(1990, 0, 1), TimeTestDate.LocalJs(1991, 0, 1) });
        ScaleAssert.StrictEqual(TimeTestDate.LocalJs(1990, 0, 1).GetTime(), s.Range()[0]);
        ScaleAssert.StrictEqual(TimeTestDate.LocalJs(1991, 0, 1).GetTime(), s.Range()[1]);
        ScaleAssert.StrictEqual(TimeTestDate.LocalJs(1989, 9, 20).GetTime(), s.Invoke((object?)TimeTestDate.LocalJs(1989, 9, 20)));
        s.Range(new object?[] { "0", "1" });
        ScaleAssert.DeepEqual([0, 1], s.Range());
        ScaleAssert.StrictEqual(0.5, s.Invoke(0.5));
        s.Range(new object?[] { new InterpolateValueOfObject(0.0), new InterpolateValueOfObject(1.0) });
        ScaleAssert.DeepEqual([0, 1], s.Range());
        ScaleAssert.StrictEqual(0.5, s.Invoke(0.5));
    }

    // it("identity.domain() accepts an iterable", () => {
    [Fact]
    public void IdentityDomainAcceptsAnIterable()
    {
        var s = D3.ScaleIdentity().Domain(Set(1, 2));
        ScaleAssert.DeepEqual([1, 2], s.Domain());
        ScaleAssert.DeepEqual([1, 2], s.Range());
    }

    // it("identity.domain() can specify a polyidentity domain and range", () => {
    [Fact]
    public void IdentityDomainCanSpecifyAPolyidentityDomainAndRange()
    {
        var s = D3.ScaleIdentity().Domain([-10, 0, 100]);
        ScaleAssert.DeepEqual([-10, 0, 100], s.Domain());
        ScaleAssert.StrictEqual(-5, s.Invoke(-5));
        ScaleAssert.StrictEqual(50, s.Invoke(50));
        ScaleAssert.StrictEqual(75, s.Invoke(75));
        s.Range([-10, 0, 100]);
        ScaleAssert.DeepEqual([-10, 0, 100], s.Range());
        ScaleAssert.StrictEqual(-5, s.Invoke(-5));
        ScaleAssert.StrictEqual(50, s.Invoke(50));
        ScaleAssert.StrictEqual(75, s.Invoke(75));
    }

    // it("identity.domain() does not affect the identity function", () => {
    [Fact]
    public void IdentityDomainDoesNotAffectTheIdentityFunction()
    {
        var s = D3.ScaleIdentity().Domain([double.PositiveInfinity, double.NaN]);
        ScaleAssert.StrictEqual(42, s.Invoke(42));
        ScaleAssert.StrictEqual(-42, s.Invert(-42));
    }

    // it("identity.ticks(count) generates ticks of varying degree", () => {
    [Fact]
    public void IdentityTicksCountGeneratesTicksOfVaryingDegree()
    {
        var s = D3.ScaleIdentity();
        string[] Map(double count) => s.Ticks(count).Select(t => s.TickFormat(count).Invoke(t)).ToArray();
        Assert.Equal(["0", "1"], Map(1));
        Assert.Equal(["0.0", "0.5", "1.0"], Map(2));
        Assert.Equal(["0.0", "0.2", "0.4", "0.6", "0.8", "1.0"], Map(5));
        Assert.Equal(["0.0", "0.1", "0.2", "0.3", "0.4", "0.5", "0.6", "0.7", "0.8", "0.9", "1.0"], Map(10));
        s.Domain([1, 0]);
        Assert.Equal(new[] { "0", "1" }.Reverse(), Map(1));
        Assert.Equal(new[] { "0.0", "0.5", "1.0" }.Reverse(), Map(2));
        Assert.Equal(new[] { "0.0", "0.2", "0.4", "0.6", "0.8", "1.0" }.Reverse(), Map(5));
        Assert.Equal(new[] { "0.0", "0.1", "0.2", "0.3", "0.4", "0.5", "0.6", "0.7", "0.8", "0.9", "1.0" }.Reverse(), Map(10));
    }

    // it("identity.tickFormat(count) formats ticks with the appropriate precision", () => {
    [Fact]
    public void IdentityTickFormatCountFormatsTicksWithTheAppropriatePrecision()
    {
        var s = D3.ScaleIdentity().Domain([0.123456789, 1.23456789]);
        Assert.Equal("1", s.TickFormat(1).Invoke(s.Ticks(1)[0]));
        Assert.Equal("0.5", s.TickFormat(2).Invoke(s.Ticks(2)[0]));
        Assert.Equal("0.2", s.TickFormat(4).Invoke(s.Ticks(4)[0]));
        Assert.Equal("0.2", s.TickFormat(8).Invoke(s.Ticks(8)[0]));
        Assert.Equal("0.15", s.TickFormat(16).Invoke(s.Ticks(16)[0]));
        Assert.Equal("0.15", s.TickFormat(32).Invoke(s.Ticks(32)[0]));
        Assert.Equal("0.14", s.TickFormat(64).Invoke(s.Ticks(64)[0]));
        Assert.Equal("0.13", s.TickFormat(128).Invoke(s.Ticks(128)[0]));
        Assert.Equal("0.125", s.TickFormat(256).Invoke(s.Ticks(256)[0]));
    }

    // it("identity.copy() isolates changes to the domain or range", () => {
    [Fact]
    public void IdentityCopyIsolatesChangesToTheDomainOrRange()
    {
        var s1 = D3.ScaleIdentity();
        var s2 = s1.Copy();
        var s3 = s1.Copy();
        s1.Domain([1, 2]);
        ScaleAssert.DeepEqual([0, 1], s2.Domain());
        s2.Domain([2, 3]);
        ScaleAssert.DeepEqual([1, 2], s1.Domain());
        ScaleAssert.DeepEqual([2, 3], s2.Domain());
        var s4 = s3.Copy();
        s3.Range([1, 2]);
        ScaleAssert.DeepEqual([0, 1], s4.Range());
        s4.Range([2, 3]);
        ScaleAssert.DeepEqual([1, 2], s3.Range());
        ScaleAssert.DeepEqual([2, 3], s4.Range());
    }
}
