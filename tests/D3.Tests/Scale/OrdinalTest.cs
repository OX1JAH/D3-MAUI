// Port of d3-scale/test/ordinal-test.js
using static D3Net.Tests.TimeTestDate;

namespace D3Net.Tests;

public class ScaleOrdinalTest
{
    // JS undefined (an empty range or an explicit undefined unknown) is null for an object? scale.
    private static void StrictEqual(object? expected, object? actual) => Assert.Equal(expected, actual);

    private static void DeepStrictEqual(object?[] expected, IEnumerable<object?> actual) => Assert.Equal(expected, actual);

    // it("scaleOrdinal() has the expected defaults")
    [Fact]
    public void ScaleOrdinalHasTheExpectedDefaults()
    {
        var s = D3.ScaleOrdinal();
        DeepStrictEqual([], s.Domain());
        DeepStrictEqual([], s.Range());
        StrictEqual(null, s.Invoke(0));
        Assert.True(s.Unknown().IsImplicit);
        Assert.True(s.Unknown().Equals(D3.ScaleImplicit));
        DeepStrictEqual([0], s.Domain());
    }

    // it("ordinal(x) maps a unique name x in the domain to the corresponding value y in the range")
    [Fact]
    public void OrdinalXMapsAUniqueNameXInTheDomainToTheCorrespondingValueYInTheRange()
    {
        var s = D3.ScaleOrdinal().Domain([0, 1]).Range(["foo", "bar"]).Unknown((object?)null);
        StrictEqual("foo", s.Invoke(0));
        StrictEqual("bar", s.Invoke(1));
        s.Range(["a", "b", "c"]);
        StrictEqual("a", s.Invoke(0));
        StrictEqual(null, s.Invoke("0"));
        StrictEqual(null, s.Invoke(new object?[] { 0 }));
        StrictEqual("b", s.Invoke(1));
        StrictEqual("b", s.Invoke(new InterpolateValueOfObject(1.0))); // new Number(1)
        StrictEqual(null, s.Invoke(2));
    }

    // it("ordinal(x) implicitly extends the domain when a range is explicitly specified")
    [Fact]
    public void OrdinalXImplicitlyExtendsTheDomainWhenARangeIsExplicitlySpecified()
    {
        var s = D3.ScaleOrdinal().Range(["foo", "bar"]);
        DeepStrictEqual([], s.Domain());
        StrictEqual("foo", s.Invoke(0));
        DeepStrictEqual([0], s.Domain());
        StrictEqual("bar", s.Invoke(1));
        DeepStrictEqual([0, 1], s.Domain());
        StrictEqual("foo", s.Invoke(0));
        DeepStrictEqual([0, 1], s.Domain());
    }

    // it("ordinal.domain(x) makes a copy of the domain")
    [Fact]
    public void OrdinalDomainXMakesACopyOfTheDomain()
    {
        var domain = new List<object?> { "red", "green" };
        var s = D3.ScaleOrdinal().Domain(domain);
        domain.Add("blue");
        DeepStrictEqual(["red", "green"], s.Domain());
    }

    // it("ordinal.domain() returns a copy of the domain")
    [Fact]
    public void OrdinalDomainReturnsACopyOfTheDomain()
    {
        var s = D3.ScaleOrdinal().Domain(["red", "green"]);
        var domain = s.Domain();
        s.Invoke("blue");
        DeepStrictEqual(["red", "green"], domain);
    }

    // it("ordinal.domain() accepts an iterable")
    [Fact]
    public void OrdinalDomainAcceptsAnIterable()
    {
        var s = D3.ScaleOrdinal().Domain(new HashSet<object?> { "red", "green" });
        DeepStrictEqual(["red", "green"], s.Domain());
    }

    // it("ordinal.domain() replaces previous domain values")
    [Fact]
    public void OrdinalDomainReplacesPreviousDomainValues()
    {
        var s = D3.ScaleOrdinal().Range(["foo", "bar"]);
        StrictEqual("foo", s.Invoke(1));
        StrictEqual("bar", s.Invoke(0));
        DeepStrictEqual([1, 0], s.Domain());
        s.Domain(["0", "1"]);
        StrictEqual("foo", s.Invoke("0")); // it changed!
        StrictEqual("bar", s.Invoke("1"));
        DeepStrictEqual(["0", "1"], s.Domain());
    }

    // it("ordinal.domain() uniqueness is based on primitive coercion")
    [Fact]
    public void OrdinalDomainUniquenessIsBasedOnPrimitiveCoercion()
    {
        var s = D3.ScaleOrdinal().Domain(["foo"]).Range([42, 43, 44]);
        StrictEqual(42, s.Invoke(new InterpolateValueOfObject("foo"))); // new String("foo")
        StrictEqual(42, s.Invoke(new InterpolateValueOfObject("foo"))); // {valueOf: function() { return "foo"; }}
        StrictEqual(43, s.Invoke(new InterpolateValueOfObject("bar"))); // {valueOf: function() { return "bar"; }}
    }

    // it("ordinal.domain() does not coerce domain values to strings")
    [Fact]
    public void OrdinalDomainDoesNotCoerceDomainValuesToStrings()
    {
        var s = D3.ScaleOrdinal().Domain([0, 1]);
        DeepStrictEqual([0, 1], s.Domain());
        Assert.IsType<int>(s.Domain()[0]); // typeof === "number"
        Assert.IsType<int>(s.Domain()[1]); // typeof === "number"
    }

    // it("ordinal.domain() does not barf on object built-ins")
    [Fact]
    public void OrdinalDomainDoesNotBarfOnObjectBuiltIns()
    {
        var s = D3.ScaleOrdinal().Domain(["__proto__", "hasOwnProperty"]).Range([42, 43]);
        StrictEqual(42, s.Invoke("__proto__"));
        StrictEqual(43, s.Invoke("hasOwnProperty"));
        DeepStrictEqual(["__proto__", "hasOwnProperty"], s.Domain());
    }

    // it("ordinal() accepts dates")
    [Fact]
    public void OrdinalAcceptsDates()
    {
        var s = D3.ScaleOrdinal();
        s.Invoke(Local(1970, 2, 1));
        s.Invoke(Local(2001, 4, 13));
        s.Invoke(Local(1970, 2, 1));
        s.Invoke(Local(2001, 4, 13));
        DeepStrictEqual([Local(1970, 2, 1), Local(2001, 4, 13)], s.Domain());
    }

    // it("ordinal.domain() accepts dates")
    [Fact]
    public void OrdinalDomainAcceptsDates()
    {
        var s = D3.ScaleOrdinal().Domain([
            Local(1970, 2, 1),
            Local(2001, 4, 13),
            Local(1970, 2, 1),
            Local(2001, 4, 13)
        ]);
        s.Invoke(Local(1970, 2, 1));
        s.Invoke(Local(1999, 11, 31));
        DeepStrictEqual([Local(1970, 2, 1), Local(2001, 4, 13), Local(1999, 11, 31)], s.Domain());
    }

    // it("ordinal.domain() does not barf on object built-ins")
    // (this it appears twice in the upstream file)
    [Fact]
    public void OrdinalDomainDoesNotBarfOnObjectBuiltIns2()
    {
        var s = D3.ScaleOrdinal().Domain(["__proto__", "hasOwnProperty"]).Range([42, 43]);
        StrictEqual(42, s.Invoke("__proto__"));
        StrictEqual(43, s.Invoke("hasOwnProperty"));
        DeepStrictEqual(["__proto__", "hasOwnProperty"], s.Domain());
    }

    // it("ordinal.domain() is ordered by appearance")
    [Fact]
    public void OrdinalDomainIsOrderedByAppearance()
    {
        var s = D3.ScaleOrdinal();
        s.Invoke("foo");
        s.Invoke("bar");
        s.Invoke("baz");
        DeepStrictEqual(["foo", "bar", "baz"], s.Domain());
        s.Domain(["baz", "bar"]);
        s.Invoke("foo");
        DeepStrictEqual(["baz", "bar", "foo"], s.Domain());
        s.Domain(["baz", "foo"]);
        DeepStrictEqual(["baz", "foo"], s.Domain());
        s.Domain([]);
        s.Invoke("foo");
        s.Invoke("bar");
        DeepStrictEqual(["foo", "bar"], s.Domain());
    }

    // it("ordinal.range(x) makes a copy of the range")
    [Fact]
    public void OrdinalRangeXMakesACopyOfTheRange()
    {
        var range = new List<object?> { "red", "green" };
        var s = D3.ScaleOrdinal().Range(range);
        range.Add("blue");
        DeepStrictEqual(["red", "green"], s.Range());
    }

    // it("ordinal.range() accepts an iterable")
    [Fact]
    public void OrdinalRangeAcceptsAnIterable()
    {
        var s = D3.ScaleOrdinal().Range(new HashSet<object?> { "red", "green" });
        DeepStrictEqual(["red", "green"], s.Range());
    }

    // it("ordinal.range() returns a copy of the range")
    [Fact]
    public void OrdinalRangeReturnsACopyOfTheRange()
    {
        var s = D3.ScaleOrdinal().Range(["red", "green"]);
        var range = s.Range().ToList();
        DeepStrictEqual(["red", "green"], range);
        range.Add("blue");
        DeepStrictEqual(["red", "green"], s.Range());
    }

    // it("ordinal.range(values) does not discard implicit domain associations")
    [Fact]
    public void OrdinalRangeValuesDoesNotDiscardImplicitDomainAssociations()
    {
        var s = D3.ScaleOrdinal();
        StrictEqual(null, s.Invoke(0));
        StrictEqual(null, s.Invoke(1));
        s.Range(["foo", "bar"]);
        StrictEqual("bar", s.Invoke(1));
        StrictEqual("foo", s.Invoke(0));
    }

    // it("ordinal(value) recycles values when exhausted")
    [Fact]
    public void OrdinalValueRecyclesValuesWhenExhausted()
    {
        var s = D3.ScaleOrdinal().Range(["a", "b", "c"]);
        StrictEqual("a", s.Invoke(0));
        StrictEqual("b", s.Invoke(1));
        StrictEqual("c", s.Invoke(2));
        StrictEqual("a", s.Invoke(3));
        StrictEqual("b", s.Invoke(4));
        StrictEqual("c", s.Invoke(5));
        StrictEqual("c", s.Invoke(2));
        StrictEqual("b", s.Invoke(1));
        StrictEqual("a", s.Invoke(0));
    }

    // it("ordinal.unknown(x) sets the output value for unknown inputs")
    [Fact]
    public void OrdinalUnknownXSetsTheOutputValueForUnknownInputs()
    {
        var s = D3.ScaleOrdinal().Domain(["foo", "bar"]).Unknown("gray").Range(["red", "blue"]);
        StrictEqual("red", s.Invoke("foo"));
        StrictEqual("blue", s.Invoke("bar"));
        StrictEqual("gray", s.Invoke("baz"));
        StrictEqual("gray", s.Invoke("quux"));
    }

    // it("ordinal.unknown(x) prevents implicit domain extension if x is not implicit")
    [Fact]
    public void OrdinalUnknownXPreventsImplicitDomainExtensionIfXIsNotImplicit()
    {
        var s = D3.ScaleOrdinal().Domain(["foo", "bar"]).Unknown((object?)null).Range(["red", "blue"]);
        StrictEqual(null, s.Invoke("baz"));
        DeepStrictEqual(["foo", "bar"], s.Domain());
    }

    // it("ordinal.copy() copies all fields")
    [Fact]
    public void OrdinalCopyCopiesAllFields()
    {
        var s1 = D3.ScaleOrdinal().Domain([1, 2]).Range(["red", "green"]).Unknown("gray");
        var s2 = s1.Copy();
        Assert.Equal(s1.Domain(), s2.Domain());
        Assert.Equal(s1.Range(), s2.Range());
        Assert.Equal(s1.Unknown(), s2.Unknown());
    }

    // it("ordinal.copy() changes to the domain are isolated")
    [Fact]
    public void OrdinalCopyChangesToTheDomainAreIsolated()
    {
        var s1 = D3.ScaleOrdinal().Range(["foo", "bar"]);
        var s2 = s1.Copy();
        s1.Domain([1, 2]);
        DeepStrictEqual([], s2.Domain());
        StrictEqual("foo", s1.Invoke(1));
        StrictEqual("foo", s2.Invoke(1));
        s2.Domain([2, 3]);
        StrictEqual("bar", s1.Invoke(2));
        StrictEqual("foo", s2.Invoke(2));
        DeepStrictEqual([1, 2], s1.Domain());
        DeepStrictEqual([2, 3], s2.Domain());
    }

    // it("ordinal.copy() changes to the range are isolated")
    [Fact]
    public void OrdinalCopyChangesToTheRangeAreIsolated()
    {
        var s1 = D3.ScaleOrdinal().Range(["foo", "bar"]);
        var s2 = s1.Copy();
        s1.Range(["bar", "foo"]);
        StrictEqual("bar", s1.Invoke(1));
        StrictEqual("foo", s2.Invoke(1));
        DeepStrictEqual(["foo", "bar"], s2.Range());
        s2.Range(["foo", "baz"]);
        StrictEqual("foo", s1.Invoke(2));
        StrictEqual("baz", s2.Invoke(2));
        DeepStrictEqual(["bar", "foo"], s1.Range());
        DeepStrictEqual(["foo", "baz"], s2.Range());
    }
}
