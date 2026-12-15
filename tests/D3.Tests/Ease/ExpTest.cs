// Port of d3-ease/test/exp-test.js
namespace D3Net.Tests;

public class EaseExpTest
{
    // it("easeExp is an alias for easeExpInOut")
    [Fact]
    public void EaseExpIsAnAliasForEaseExpInOut()
    {
        Assert.Same(D3.EaseExpInOut, D3.EaseExp);
    }

    // it("easeExpIn(t) returns the expected results")
    [Fact]
    public void EaseExpInTReturnsTheExpectedResults()
    {
        Assert.Equal(0.000000, D3.EaseExpIn(0.0));
        EaseAsserts.AssertInDelta(D3.EaseExpIn(0.1), 0.000978);
        EaseAsserts.AssertInDelta(D3.EaseExpIn(0.2), 0.002933);
        EaseAsserts.AssertInDelta(D3.EaseExpIn(0.3), 0.006843);
        EaseAsserts.AssertInDelta(D3.EaseExpIn(0.4), 0.014663);
        EaseAsserts.AssertInDelta(D3.EaseExpIn(0.5), 0.030303);
        EaseAsserts.AssertInDelta(D3.EaseExpIn(0.6), 0.061584);
        EaseAsserts.AssertInDelta(D3.EaseExpIn(0.7), 0.124145);
        EaseAsserts.AssertInDelta(D3.EaseExpIn(0.8), 0.249267);
        EaseAsserts.AssertInDelta(D3.EaseExpIn(0.9), 0.499511);
        Assert.Equal(1.000000, D3.EaseExpIn(1.0));
    }

    // it("easeExpIn(t) coerces t to a number")
    [Fact]
    public void EaseExpInTCoercesTToANumber()
    {
        // JS passes strings / {valueOf} objects; the closest typed C# equivalent converts them with
        // JS ToNumber semantics (string) or an implicit conversion to double (valueOf) at the call site.
        Assert.Equal(D3.EaseExpIn(0.9), D3.EaseExpIn(EaseTestHelpers.Num(".9")));
        Assert.Equal(D3.EaseExpIn(0.9), D3.EaseExpIn(new EaseValueOf(0.9)));
    }

    // it("easeExpOut(t) returns the expected results")
    [Fact]
    public void EaseExpOutTReturnsTheExpectedResults()
    {
        Func<double, double> expOut = EaseGeneric.Out(D3.EaseExpIn);
        EaseAsserts.AssertInDelta(D3.EaseExpOut(0.0), expOut(0.0));
        EaseAsserts.AssertInDelta(D3.EaseExpOut(0.1), expOut(0.1));
        EaseAsserts.AssertInDelta(D3.EaseExpOut(0.2), expOut(0.2));
        EaseAsserts.AssertInDelta(D3.EaseExpOut(0.3), expOut(0.3));
        EaseAsserts.AssertInDelta(D3.EaseExpOut(0.4), expOut(0.4));
        EaseAsserts.AssertInDelta(D3.EaseExpOut(0.5), expOut(0.5));
        EaseAsserts.AssertInDelta(D3.EaseExpOut(0.6), expOut(0.6));
        EaseAsserts.AssertInDelta(D3.EaseExpOut(0.7), expOut(0.7));
        EaseAsserts.AssertInDelta(D3.EaseExpOut(0.8), expOut(0.8));
        EaseAsserts.AssertInDelta(D3.EaseExpOut(0.9), expOut(0.9));
        EaseAsserts.AssertInDelta(D3.EaseExpOut(1.0), expOut(1.0));
    }

    // it("easeExpOut(t) coerces t to a number")
    [Fact]
    public void EaseExpOutTCoercesTToANumber()
    {
        // JS passes strings / {valueOf} objects; the closest typed C# equivalent converts them with
        // JS ToNumber semantics (string) or an implicit conversion to double (valueOf) at the call site.
        Assert.Equal(D3.EaseExpOut(0.9), D3.EaseExpOut(EaseTestHelpers.Num(".9")));
        Assert.Equal(D3.EaseExpOut(0.9), D3.EaseExpOut(new EaseValueOf(0.9)));
    }

    // it("easeExpInOut(t) returns the expected results")
    [Fact]
    public void EaseExpInOutTReturnsTheExpectedResults()
    {
        Func<double, double> expInOut = EaseGeneric.InOut(D3.EaseExpIn);
        Assert.Equal(expInOut(0.0), D3.EaseExpInOut(0.0));
        EaseAsserts.AssertInDelta(D3.EaseExpInOut(0.1), expInOut(0.1));
        EaseAsserts.AssertInDelta(D3.EaseExpInOut(0.2), expInOut(0.2));
        EaseAsserts.AssertInDelta(D3.EaseExpInOut(0.3), expInOut(0.3));
        EaseAsserts.AssertInDelta(D3.EaseExpInOut(0.4), expInOut(0.4));
        EaseAsserts.AssertInDelta(D3.EaseExpInOut(0.5), expInOut(0.5));
        EaseAsserts.AssertInDelta(D3.EaseExpInOut(0.6), expInOut(0.6));
        EaseAsserts.AssertInDelta(D3.EaseExpInOut(0.7), expInOut(0.7));
        EaseAsserts.AssertInDelta(D3.EaseExpInOut(0.8), expInOut(0.8));
        EaseAsserts.AssertInDelta(D3.EaseExpInOut(0.9), expInOut(0.9));
        Assert.Equal(expInOut(1.0), D3.EaseExpInOut(1.0));
    }

    // it("easeExpInOut(t) coerces t to a number")
    [Fact]
    public void EaseExpInOutTCoercesTToANumber()
    {
        // JS passes strings / {valueOf} objects; the closest typed C# equivalent converts them with
        // JS ToNumber semantics (string) or an implicit conversion to double (valueOf) at the call site.
        Assert.Equal(D3.EaseExpInOut(0.9), D3.EaseExpInOut(EaseTestHelpers.Num(".9")));
        Assert.Equal(D3.EaseExpInOut(0.9), D3.EaseExpInOut(new EaseValueOf(0.9)));
    }
}
