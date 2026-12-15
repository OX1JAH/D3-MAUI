// Port of d3-ease/test/back-test.js
namespace D3Net.Tests;

public class EaseBackTest
{
    // it("easeBack is an alias for easeBackInOut")
    [Fact]
    public void EaseBackIsAnAliasForEaseBackInOut()
    {
        Assert.Same(D3.EaseBackInOut, D3.EaseBack);
    }

    // it("easeBackIn(t) returns the expected results")
    [Fact]
    public void EaseBackInTReturnsTheExpectedResults()
    {
        Assert.Equal(0.000000, Math.Abs(D3.EaseBackIn.Invoke(0.0)));
        EaseAsserts.AssertInDelta(D3.EaseBackIn.Invoke(0.1), -0.014314);
        EaseAsserts.AssertInDelta(D3.EaseBackIn.Invoke(0.2), -0.046451);
        EaseAsserts.AssertInDelta(D3.EaseBackIn.Invoke(0.3), -0.080200);
        EaseAsserts.AssertInDelta(D3.EaseBackIn.Invoke(0.4), -0.099352);
        EaseAsserts.AssertInDelta(D3.EaseBackIn.Invoke(0.5), -0.087698);
        EaseAsserts.AssertInDelta(D3.EaseBackIn.Invoke(0.6), -0.029028);
        EaseAsserts.AssertInDelta(D3.EaseBackIn.Invoke(0.7), +0.092868);
        EaseAsserts.AssertInDelta(D3.EaseBackIn.Invoke(0.8), +0.294198);
        EaseAsserts.AssertInDelta(D3.EaseBackIn.Invoke(0.9), +0.591172);
        Assert.Equal(+1.000000, D3.EaseBackIn.Invoke(1.0));
    }

    // it("easeBackIn(t) coerces t to a number")
    [Fact]
    public void EaseBackInTCoercesTToANumber()
    {
        // JS passes strings / {valueOf} objects; the closest typed C# equivalent converts them with
        // JS ToNumber semantics (string) or an implicit conversion to double (valueOf) at the call site.
        Assert.Equal(D3.EaseBackIn.Invoke(0.9), D3.EaseBackIn.Invoke(EaseTestHelpers.Num(".9")));
        Assert.Equal(D3.EaseBackIn.Invoke(0.9), D3.EaseBackIn.Invoke(new EaseValueOf(0.9)));
    }

    // it("easeBackOut(t) returns the expected results")
    [Fact]
    public void EaseBackOutTReturnsTheExpectedResults()
    {
        Func<double, double> backOut = EaseGeneric.Out(D3.EaseBackIn);
        Assert.Equal(backOut(0.0), D3.EaseBackOut.Invoke(0.0));
        EaseAsserts.AssertInDelta(D3.EaseBackOut.Invoke(0.1), backOut(0.1));
        EaseAsserts.AssertInDelta(D3.EaseBackOut.Invoke(0.2), backOut(0.2));
        EaseAsserts.AssertInDelta(D3.EaseBackOut.Invoke(0.3), backOut(0.3));
        EaseAsserts.AssertInDelta(D3.EaseBackOut.Invoke(0.4), backOut(0.4));
        EaseAsserts.AssertInDelta(D3.EaseBackOut.Invoke(0.5), backOut(0.5));
        EaseAsserts.AssertInDelta(D3.EaseBackOut.Invoke(0.6), backOut(0.6));
        EaseAsserts.AssertInDelta(D3.EaseBackOut.Invoke(0.7), backOut(0.7));
        EaseAsserts.AssertInDelta(D3.EaseBackOut.Invoke(0.8), backOut(0.8));
        EaseAsserts.AssertInDelta(D3.EaseBackOut.Invoke(0.9), backOut(0.9));
        Assert.Equal(backOut(1.0), D3.EaseBackOut.Invoke(1.0));
    }

    // it("easeBackOut(t) coerces t to a number")
    [Fact]
    public void EaseBackOutTCoercesTToANumber()
    {
        // JS passes strings / {valueOf} objects; the closest typed C# equivalent converts them with
        // JS ToNumber semantics (string) or an implicit conversion to double (valueOf) at the call site.
        Assert.Equal(D3.EaseBackOut.Invoke(0.9), D3.EaseBackOut.Invoke(EaseTestHelpers.Num(".9")));
        Assert.Equal(D3.EaseBackOut.Invoke(0.9), D3.EaseBackOut.Invoke(new EaseValueOf(0.9)));
    }

    // it("easeBackInOut(t) returns the expected results")
    [Fact]
    public void EaseBackInOutTReturnsTheExpectedResults()
    {
        Func<double, double> backInOut = EaseGeneric.InOut(D3.EaseBackIn);
        Assert.Equal(backInOut(0.0), D3.EaseBackInOut.Invoke(0.0));
        EaseAsserts.AssertInDelta(D3.EaseBackInOut.Invoke(0.1), backInOut(0.1));
        EaseAsserts.AssertInDelta(D3.EaseBackInOut.Invoke(0.2), backInOut(0.2));
        EaseAsserts.AssertInDelta(D3.EaseBackInOut.Invoke(0.3), backInOut(0.3));
        EaseAsserts.AssertInDelta(D3.EaseBackInOut.Invoke(0.4), backInOut(0.4));
        EaseAsserts.AssertInDelta(D3.EaseBackInOut.Invoke(0.5), backInOut(0.5));
        EaseAsserts.AssertInDelta(D3.EaseBackInOut.Invoke(0.6), backInOut(0.6));
        EaseAsserts.AssertInDelta(D3.EaseBackInOut.Invoke(0.7), backInOut(0.7));
        EaseAsserts.AssertInDelta(D3.EaseBackInOut.Invoke(0.8), backInOut(0.8));
        EaseAsserts.AssertInDelta(D3.EaseBackInOut.Invoke(0.9), backInOut(0.9));
        Assert.Equal(backInOut(1.0), D3.EaseBackInOut.Invoke(1.0));
    }

    // it("easeBackInOut(t) coerces t to a number")
    [Fact]
    public void EaseBackInOutTCoercesTToANumber()
    {
        // JS passes strings / {valueOf} objects; the closest typed C# equivalent converts them with
        // JS ToNumber semantics (string) or an implicit conversion to double (valueOf) at the call site.
        Assert.Equal(D3.EaseBackInOut.Invoke(0.9), D3.EaseBackInOut.Invoke(EaseTestHelpers.Num(".9")));
        Assert.Equal(D3.EaseBackInOut.Invoke(0.9), D3.EaseBackInOut.Invoke(new EaseValueOf(0.9)));
    }
}
