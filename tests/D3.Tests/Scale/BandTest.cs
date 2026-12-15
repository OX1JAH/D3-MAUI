// Port of d3-scale/test/band-test.js
namespace D3Net.Tests;

public class ScaleBandTest
{
// it("scaleBand() has the expected defaults")
    [Fact]
    public void ScaleBandHasTheExpectedDefaults()
    {
        var s = D3.ScaleBand();
        Assert.Equal((object?[])[], s.Domain());
        Assert.Equal((double[])[0, 1], s.Range());
        Assert.Equal(1, s.Bandwidth());
        Assert.Equal(1, s.Step());
        Assert.False(s.Round());
        Assert.Equal(0, s.PaddingInner());
        Assert.Equal(0, s.PaddingOuter());
        Assert.Equal(0.5, s.Align());
    }

    // it("band(value) computes discrete bands in a continuous range")
    [Fact]
    public void BandValueComputesDiscreteBandsInAContinuousRange()
    {
        var s = D3.ScaleBand([0, 960]);
        Assert.Null(s.Invoke("foo"));
        s.Domain(["foo", "bar"]);
        Assert.Equal(0, s.Invoke("foo"));
        Assert.Equal(480, s.Invoke("bar"));
        s.Domain(["a", "b", "c"]).Range([0, 120]);
        Assert.Equal((double?[])[0, 40, 80], s.Domain().Select(s.Invoke).ToArray());
        Assert.Equal(40, s.Bandwidth());
        s.Padding(0.2);
        Assert.Equal((double?[])[7.5, 45, 82.5], s.Domain().Select(s.Invoke).ToArray());
        Assert.Equal(30, s.Bandwidth());
    }

    // it("band(value) returns undefined for values outside the domain")
    [Fact]
    public void BandValueReturnsUndefinedForValuesOutsideTheDomain()
    {
        var s = D3.ScaleBand(["a", "b", "c"], [0, 1]);
        Assert.Null(s.Invoke("d"));
        Assert.Null(s.Invoke("e"));
        Assert.Null(s.Invoke("f"));
    }

    // it("band(value) does not implicitly add values to the domain")
    [Fact]
    public void BandValueDoesNotImplicitlyAddValuesToTheDomain()
    {
        var s = D3.ScaleBand(["a", "b", "c"], [0, 1]);
        s.Invoke("d");
        s.Invoke("e");
        Assert.Equal((object?[])["a", "b", "c"], s.Domain());
    }

    // it("band.step() returns the distance between the starts of adjacent bands")
    [Fact]
    public void BandStepReturnsTheDistanceBetweenTheStartsOfAdjacentBands()
    {
        var s = D3.ScaleBand([0, 960]);
        Assert.Equal(960, s.Domain(["foo"]).Step());
        Assert.Equal(480, s.Domain(["foo", "bar"]).Step());
        Assert.Equal(320, s.Domain(["foo", "bar", "baz"]).Step());
        s.Padding(0.5);
        Assert.Equal(640, s.Domain(["foo"]).Step());
        Assert.Equal(384, s.Domain(["foo", "bar"]).Step());
    }

    // it("band.bandwidth() returns the width of the band")
    [Fact]
    public void BandBandwidthReturnsTheWidthOfTheBand()
    {
        var s = D3.ScaleBand([0, 960]);
        Assert.Equal(960, s.Domain([]).Bandwidth());
        Assert.Equal(960, s.Domain(["foo"]).Bandwidth());
        Assert.Equal(480, s.Domain(["foo", "bar"]).Bandwidth());
        Assert.Equal(320, s.Domain(["foo", "bar", "baz"]).Bandwidth());
        s.Padding(0.5);
        Assert.Equal(480, s.Domain([]).Bandwidth());
        Assert.Equal(320, s.Domain(["foo"]).Bandwidth());
        Assert.Equal(192, s.Domain(["foo", "bar"]).Bandwidth());
    }

    // it("band.domain([]) computes reasonable band and step values")
    [Fact]
    public void BandDomainComputesReasonableBandAndStepValues()
    {
        var s = D3.ScaleBand([0, 960]).Domain([]);
        Assert.Equal(960, s.Step());
        Assert.Equal(960, s.Bandwidth());
        s.Padding(0.5);
        Assert.Equal(960, s.Step());
        Assert.Equal(480, s.Bandwidth());
        s.Padding(1);
        Assert.Equal(960, s.Step());
        Assert.Equal(0, s.Bandwidth());
    }

    // it("band.domain([value]) computes a reasonable singleton band, even with padding")
    [Fact]
    public void BandDomainValueComputesAReasonableSingletonBandEvenWithPadding()
    {
        var s = D3.ScaleBand([0, 960]).Domain(["foo"]);
        Assert.Equal(0, s.Invoke("foo"));
        Assert.Equal(960, s.Step());
        Assert.Equal(960, s.Bandwidth());
        s.Padding(0.5);
        Assert.Equal(320, s.Invoke("foo"));
        Assert.Equal(640, s.Step());
        Assert.Equal(320, s.Bandwidth());
        s.Padding(1);
        Assert.Equal(480, s.Invoke("foo"));
        Assert.Equal(480, s.Step());
        Assert.Equal(0, s.Bandwidth());
    }

    // it("band.domain(values) recomputes the bands")
    [Fact]
    public void BandDomainValuesRecomputesTheBands()
    {
        var s = D3.ScaleBand().Domain(["a", "b", "c"]).RangeRound([0, 100]);
        Assert.Equal((double?[])[1, 34, 67], s.Domain().Select(s.Invoke).ToArray());
        Assert.Equal(33, s.Bandwidth());
        s.Domain(["a", "b", "c", "d"]);
        Assert.Equal((double?[])[0, 25, 50, 75], s.Domain().Select(s.Invoke).ToArray());
        Assert.Equal(25, s.Bandwidth());
    }

    // it("band.domain(domain) accepts an iterable")
    [Fact]
    public void BandDomainDomainAcceptsAnIterable()
    {
        Assert.Equal((object?[])["a", "b", "c"], D3.ScaleBand().Domain(new HashSet<object?> { "a", "b", "c" }).Domain());
    }

    // it("band.domain(values) makes a copy of the specified domain values")
    [Fact]
    public void BandDomainValuesMakesACopyOfTheSpecifiedDomainValues()
    {
        var domain = new List<object?> { "red", "green" };
        var s = D3.ScaleBand().Domain(domain);
        domain.Add("blue");
        Assert.Equal((object?[])["red", "green"], s.Domain());
    }

    // it("band.domain() returns a copy of the domain")
    [Fact]
    public void BandDomainReturnsACopyOfTheDomain()
    {
        var s = D3.ScaleBand().Domain(["red", "green"]);
        var domain = s.Domain().ToList();
        Assert.Equal((object?[])["red", "green"], domain);
        domain.Add("blue");
        Assert.Equal((object?[])["red", "green"], s.Domain());
    }

    // it("band.range(values) can be descending")
    [Fact]
    public void BandRangeValuesCanBeDescending()
    {
        var s = D3.ScaleBand().Domain(["a", "b", "c"]).Range([120, 0]);
        Assert.Equal((double?[])[80, 40, 0], s.Domain().Select(s.Invoke).ToArray());
        Assert.Equal(40, s.Bandwidth());
        s.Padding(0.2);
        Assert.Equal((double?[])[82.5, 45, 7.5], s.Domain().Select(s.Invoke).ToArray());
        Assert.Equal(30, s.Bandwidth());
    }

    // it("band.range(values) makes a copy of the specified range values")
    [Fact]
    public void BandRangeValuesMakesACopyOfTheSpecifiedRangeValues()
    {
        var range = new List<object?> { 1, 2 };
        var s = D3.ScaleBand().Range(range);
        range.Add("blue");
        Assert.Equal((double[])[1, 2], s.Range());
    }

    // it("band.range() returns a copy of the range")
    [Fact]
    public void BandRangeReturnsACopyOfTheRange()
    {
        var s = D3.ScaleBand().Range([1, 2]);
        var range = s.Range().Cast<object?>().ToList();
        Assert.Equal((object?[])[1.0, 2.0], range);
        range.Add("blue");
        Assert.Equal((double[])[1, 2], s.Range());
    }

    // it("band.range(values) accepts an iterable")
    [Fact]
    public void BandRangeValuesAcceptsAnIterable()
    {
        var s = D3.ScaleBand().Range(new HashSet<double> { 1, 2 });
        Assert.Equal((double[])[1, 2], s.Range());
    }

    // it("band.rangeRound(values) accepts an iterable")
    [Fact]
    public void BandRangeRoundValuesAcceptsAnIterable()
    {
        var s = D3.ScaleBand().RangeRound(new HashSet<double> { 1, 2 });
        Assert.Equal((double[])[1, 2], s.Range());
    }

    // it("band.range(values) coerces values to numbers")
    [Fact]
    public void BandRangeValuesCoercesValuesToNumbers()
    {
        var s = D3.ScaleBand().Range(["1.0", "2.0"]);
        Assert.Equal((double[])[1, 2], s.Range());
    }

    // it("band.rangeRound(values) coerces values to numbers")
    [Fact]
    public void BandRangeRoundValuesCoercesValuesToNumbers()
    {
        var s = D3.ScaleBand().RangeRound(["1.0", "2.0"]);
        Assert.Equal((double[])[1, 2], s.Range());
    }

    // it("band.paddingInner(p) specifies the inner padding p")
    [Fact]
    public void BandPaddingInnerPSpecifiesTheInnerPaddingP()
    {
        var s = D3.ScaleBand().Domain(["a", "b", "c"]).Range([120, 0]).PaddingInner(0.1).Round(true);
        Assert.Equal((double?[])[83, 42, 1], s.Domain().Select(s.Invoke).ToArray());
        Assert.Equal(37, s.Bandwidth());
        s.PaddingInner(0.2);
        Assert.Equal((double?[])[85, 43, 1], s.Domain().Select(s.Invoke).ToArray());
        Assert.Equal(34, s.Bandwidth());
    }

    // it("band.paddingInner(p) coerces p to a number <= 1")
    [Fact]
    public void BandPaddingInnerPCoercesPToANumber1()
    {
        var s = D3.ScaleBand();
        Assert.Equal(1, s.PaddingInner(Js.ToNumber("1.0")).PaddingInner());
        Assert.Equal(-1, s.PaddingInner(Js.ToNumber("-1.0")).PaddingInner());
        Assert.Equal(1, s.PaddingInner(Js.ToNumber("2.0")).PaddingInner());
        Assert.True(double.IsNaN(s.PaddingInner(double.NaN).PaddingInner()));
    }

    // it("band.paddingOuter(p) specifies the outer padding p")
    [Fact]
    public void BandPaddingOuterPSpecifiesTheOuterPaddingP()
    {
        var s = D3.ScaleBand().Domain(["a", "b", "c"]).Range([120, 0]).PaddingInner(0.2).PaddingOuter(0.1);
        Assert.Equal((double?[])[84, 44, 4], s.Domain().Select(s.Invoke).ToArray());
        Assert.Equal(32, s.Bandwidth());
        s.PaddingOuter(1);
        Assert.Equal((double?[])[75, 50, 25], s.Domain().Select(s.Invoke).ToArray());
        Assert.Equal(20, s.Bandwidth());
    }

    // it("band.paddingOuter(p) coerces p to a number")
    [Fact]
    public void BandPaddingOuterPCoercesPToANumber()
    {
        var s = D3.ScaleBand();
        Assert.Equal(1, s.PaddingOuter(Js.ToNumber("1.0")).PaddingOuter());
        Assert.Equal(-1, s.PaddingOuter(Js.ToNumber("-1.0")).PaddingOuter());
        Assert.Equal(2, s.PaddingOuter(Js.ToNumber("2.0")).PaddingOuter());
        Assert.True(double.IsNaN(s.PaddingOuter(double.NaN).PaddingOuter()));
    }

    // it("band.rangeRound(values) is an alias for band.range(values).round(true)")
    [Fact]
    public void BandRangeRoundValuesIsAnAliasForBandRangeValuesRoundTrue()
    {
        var s = D3.ScaleBand().Domain(["a", "b", "c"]).RangeRound([0, 100]);
        Assert.Equal((double[])[0, 100], s.Range());
        Assert.True(s.Round());
    }

    // it("band.round(true) computes discrete rounded bands in a continuous range")
    [Fact]
    public void BandRoundTrueComputesDiscreteRoundedBandsInAContinuousRange()
    {
        var s = D3.ScaleBand().Domain(["a", "b", "c"]).Range([0, 100]).Round(true);
        Assert.Equal((double?[])[1, 34, 67], s.Domain().Select(s.Invoke).ToArray());
        Assert.Equal(33, s.Bandwidth());
        s.Padding(0.2);
        Assert.Equal((double?[])[7, 38, 69], s.Domain().Select(s.Invoke).ToArray());
        Assert.Equal(25, s.Bandwidth());
    }

    // it("band.copy() copies all fields")
    [Fact]
    public void BandCopyCopiesAllFields()
    {
        var s1 = D3.ScaleBand().Domain(["red", "green"]).Range([1, 2]).Round(true).PaddingInner(0.1).PaddingOuter(0.2);
        var s2 = s1.Copy();
        Assert.Equal(s1.Domain(), s2.Domain());
        Assert.Equal(s1.Range(), s2.Range());
        Assert.Equal(s1.Round(), s2.Round());
        Assert.Equal(s1.PaddingInner(), s2.PaddingInner());
        Assert.Equal(s1.PaddingOuter(), s2.PaddingOuter());
    }

    // it("band.copy() isolates changes to the domain")
    [Fact]
    public void BandCopyIsolatesChangesToTheDomain()
    {
        var s1 = D3.ScaleBand().Domain(["foo", "bar"]).Range([0, 2]);
        var s2 = s1.Copy();
        s1.Domain(["red", "blue"]);
        Assert.Equal((object?[])["foo", "bar"], s2.Domain());
        Assert.Equal((double?[])[0, 1], s1.Domain().Select(s1.Invoke).ToArray());
        Assert.Equal((double?[])[0, 1], s2.Domain().Select(s2.Invoke).ToArray());
        s2.Domain(["red", "blue"]);
        Assert.Equal((object?[])["red", "blue"], s1.Domain());
        Assert.Equal((double?[])[0, 1], s1.Domain().Select(s1.Invoke).ToArray());
        Assert.Equal((double?[])[0, 1], s2.Domain().Select(s2.Invoke).ToArray());
    }

    // it("band.copy() isolates changes to the range")
    [Fact]
    public void BandCopyIsolatesChangesToTheRange()
    {
        var s1 = D3.ScaleBand().Domain(["foo", "bar"]).Range([0, 2]);
        var s2 = s1.Copy();
        s1.Range([3, 5]);
        Assert.Equal((double[])[0, 2], s2.Range());
        Assert.Equal((double?[])[3, 4], s1.Domain().Select(s1.Invoke).ToArray());
        Assert.Equal((double?[])[0, 1], s2.Domain().Select(s2.Invoke).ToArray());
        s2.Range([5, 7]);
        Assert.Equal((double[])[3, 5], s1.Range());
        Assert.Equal((double?[])[3, 4], s1.Domain().Select(s1.Invoke).ToArray());
        Assert.Equal((double?[])[5, 6], s2.Domain().Select(s2.Invoke).ToArray());
    }
}
