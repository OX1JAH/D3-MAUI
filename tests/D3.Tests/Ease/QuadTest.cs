// Port of d3-ease/test/quad-test.js
namespace D3Net.Tests;

public class EaseQuadTest
{
    // it("easeQuad is an alias for easeQuadInOut")
    [Fact]
    public void EaseQuadIsAnAliasForEaseQuadInOut()
    {
        Assert.Same(D3.EaseQuadInOut, D3.EaseQuad);
    }

    // it("easeQuadIn(t) returns the expected results")
    [Fact]
    public void EaseQuadInTReturnsTheExpectedResults()
    {
        Assert.Equal(0.00, D3.EaseQuadIn(0.0));
        EaseAsserts.AssertInDelta(D3.EaseQuadIn(0.1), 0.01);
        EaseAsserts.AssertInDelta(D3.EaseQuadIn(0.2), 0.04);
        EaseAsserts.AssertInDelta(D3.EaseQuadIn(0.3), 0.09);
        EaseAsserts.AssertInDelta(D3.EaseQuadIn(0.4), 0.16);
        EaseAsserts.AssertInDelta(D3.EaseQuadIn(0.5), 0.25);
        EaseAsserts.AssertInDelta(D3.EaseQuadIn(0.6), 0.36);
        EaseAsserts.AssertInDelta(D3.EaseQuadIn(0.7), 0.49);
        EaseAsserts.AssertInDelta(D3.EaseQuadIn(0.8), 0.64);
        EaseAsserts.AssertInDelta(D3.EaseQuadIn(0.9), 0.81);
        Assert.Equal(1.00, D3.EaseQuadIn(1.0));
    }

    // it("easeQuadIn(t) coerces t to a number")
    [Fact]
    public void EaseQuadInTCoercesTToANumber()
    {
        // JS passes strings / {valueOf} objects; the closest typed C# equivalent converts them with
        // JS ToNumber semantics (string) or an implicit conversion to double (valueOf) at the call site.
        Assert.Equal(D3.EaseQuadIn(0.9), D3.EaseQuadIn(EaseTestHelpers.Num(".9")));
        Assert.Equal(D3.EaseQuadIn(0.9), D3.EaseQuadIn(new EaseValueOf(0.9)));
    }

    // it("easeQuadOut(t) returns the expected results")
    [Fact]
    public void EaseQuadOutTReturnsTheExpectedResults()
    {
        Func<double, double> quadOut = EaseGeneric.Out(D3.EaseQuadIn);
        EaseAsserts.AssertInDelta(D3.EaseQuadOut(0.0), quadOut(0.0));
        EaseAsserts.AssertInDelta(D3.EaseQuadOut(0.1), quadOut(0.1));
        EaseAsserts.AssertInDelta(D3.EaseQuadOut(0.2), quadOut(0.2));
        EaseAsserts.AssertInDelta(D3.EaseQuadOut(0.3), quadOut(0.3));
        EaseAsserts.AssertInDelta(D3.EaseQuadOut(0.4), quadOut(0.4));
        EaseAsserts.AssertInDelta(D3.EaseQuadOut(0.5), quadOut(0.5));
        EaseAsserts.AssertInDelta(D3.EaseQuadOut(0.6), quadOut(0.6));
        EaseAsserts.AssertInDelta(D3.EaseQuadOut(0.7), quadOut(0.7));
        EaseAsserts.AssertInDelta(D3.EaseQuadOut(0.8), quadOut(0.8));
        EaseAsserts.AssertInDelta(D3.EaseQuadOut(0.9), quadOut(0.9));
        EaseAsserts.AssertInDelta(D3.EaseQuadOut(1.0), quadOut(1.0));
    }

    // it("easeQuadOut(t) coerces t to a number")
    [Fact]
    public void EaseQuadOutTCoercesTToANumber()
    {
        // JS passes strings / {valueOf} objects; the closest typed C# equivalent converts them with
        // JS ToNumber semantics (string) or an implicit conversion to double (valueOf) at the call site.
        Assert.Equal(D3.EaseQuadOut(0.9), D3.EaseQuadOut(EaseTestHelpers.Num(".9")));
        Assert.Equal(D3.EaseQuadOut(0.9), D3.EaseQuadOut(new EaseValueOf(0.9)));
    }

    // it("easeQuadInOut(t) returns the expected results")
    [Fact]
    public void EaseQuadInOutTReturnsTheExpectedResults()
    {
        Func<double, double> quadInOut = EaseGeneric.InOut(D3.EaseQuadIn);
        EaseAsserts.AssertInDelta(D3.EaseQuadInOut(0.0), quadInOut(0.0));
        EaseAsserts.AssertInDelta(D3.EaseQuadInOut(0.1), quadInOut(0.1));
        EaseAsserts.AssertInDelta(D3.EaseQuadInOut(0.2), quadInOut(0.2));
        EaseAsserts.AssertInDelta(D3.EaseQuadInOut(0.3), quadInOut(0.3));
        EaseAsserts.AssertInDelta(D3.EaseQuadInOut(0.4), quadInOut(0.4));
        EaseAsserts.AssertInDelta(D3.EaseQuadInOut(0.5), quadInOut(0.5));
        EaseAsserts.AssertInDelta(D3.EaseQuadInOut(0.6), quadInOut(0.6));
        EaseAsserts.AssertInDelta(D3.EaseQuadInOut(0.7), quadInOut(0.7));
        EaseAsserts.AssertInDelta(D3.EaseQuadInOut(0.8), quadInOut(0.8));
        EaseAsserts.AssertInDelta(D3.EaseQuadInOut(0.9), quadInOut(0.9));
        EaseAsserts.AssertInDelta(D3.EaseQuadInOut(1.0), quadInOut(1.0));
    }

    // it("easeQuadInOut(t) coerces t to a number")
    [Fact]
    public void EaseQuadInOutTCoercesTToANumber()
    {
        // JS passes strings / {valueOf} objects; the closest typed C# equivalent converts them with
        // JS ToNumber semantics (string) or an implicit conversion to double (valueOf) at the call site.
        Assert.Equal(D3.EaseQuadInOut(0.9), D3.EaseQuadInOut(EaseTestHelpers.Num(".9")));
        Assert.Equal(D3.EaseQuadInOut(0.9), D3.EaseQuadInOut(new EaseValueOf(0.9)));
    }
}
