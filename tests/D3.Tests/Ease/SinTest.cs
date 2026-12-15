// Port of d3-ease/test/sin-test.js
namespace D3Net.Tests;

public class EaseSinTest
{
    // it("easeSin is an alias for easeSinInOut")
    [Fact]
    public void EaseSinIsAnAliasForEaseSinInOut()
    {
        Assert.Same(D3.EaseSinInOut, D3.EaseSin);
    }

    // it("easeSinIn(t) returns the expected results")
    [Fact]
    public void EaseSinInTReturnsTheExpectedResults()
    {
        Assert.Equal(0.000000, D3.EaseSinIn(0.0));
        EaseAsserts.AssertInDelta(D3.EaseSinIn(0.1), 0.012312);
        EaseAsserts.AssertInDelta(D3.EaseSinIn(0.2), 0.048943);
        EaseAsserts.AssertInDelta(D3.EaseSinIn(0.3), 0.108993);
        EaseAsserts.AssertInDelta(D3.EaseSinIn(0.4), 0.190983);
        EaseAsserts.AssertInDelta(D3.EaseSinIn(0.5), 0.292893);
        EaseAsserts.AssertInDelta(D3.EaseSinIn(0.6), 0.412215);
        EaseAsserts.AssertInDelta(D3.EaseSinIn(0.7), 0.546010);
        EaseAsserts.AssertInDelta(D3.EaseSinIn(0.8), 0.690983);
        EaseAsserts.AssertInDelta(D3.EaseSinIn(0.9), 0.843566);
        Assert.Equal(1.000000, D3.EaseSinIn(1.0));
    }

    // it("easeSinIn(t) coerces t to a number")
    [Fact]
    public void EaseSinInTCoercesTToANumber()
    {
        // JS passes strings / {valueOf} objects; the closest typed C# equivalent converts them with
        // JS ToNumber semantics (string) or an implicit conversion to double (valueOf) at the call site.
        Assert.Equal(D3.EaseSinIn(0.9), D3.EaseSinIn(EaseTestHelpers.Num(".9")));
        Assert.Equal(D3.EaseSinIn(0.9), D3.EaseSinIn(new EaseValueOf(0.9)));
    }

    // it("easeSinOut(t) returns the expected results")
    [Fact]
    public void EaseSinOutTReturnsTheExpectedResults()
    {
        Func<double, double> sinOut = EaseGeneric.Out(D3.EaseSinIn);
        EaseAsserts.AssertInDelta(D3.EaseSinOut(0.0), sinOut(0.0));
        EaseAsserts.AssertInDelta(D3.EaseSinOut(0.1), sinOut(0.1));
        EaseAsserts.AssertInDelta(D3.EaseSinOut(0.2), sinOut(0.2));
        EaseAsserts.AssertInDelta(D3.EaseSinOut(0.3), sinOut(0.3));
        EaseAsserts.AssertInDelta(D3.EaseSinOut(0.4), sinOut(0.4));
        EaseAsserts.AssertInDelta(D3.EaseSinOut(0.5), sinOut(0.5));
        EaseAsserts.AssertInDelta(D3.EaseSinOut(0.6), sinOut(0.6));
        EaseAsserts.AssertInDelta(D3.EaseSinOut(0.7), sinOut(0.7));
        EaseAsserts.AssertInDelta(D3.EaseSinOut(0.8), sinOut(0.8));
        EaseAsserts.AssertInDelta(D3.EaseSinOut(0.9), sinOut(0.9));
        EaseAsserts.AssertInDelta(D3.EaseSinOut(1.0), sinOut(1.0));
    }

    // it("easeSinOut(t) coerces t to a number")
    [Fact]
    public void EaseSinOutTCoercesTToANumber()
    {
        // JS passes strings / {valueOf} objects; the closest typed C# equivalent converts them with
        // JS ToNumber semantics (string) or an implicit conversion to double (valueOf) at the call site.
        Assert.Equal(D3.EaseSinOut(0.9), D3.EaseSinOut(EaseTestHelpers.Num(".9")));
        Assert.Equal(D3.EaseSinOut(0.9), D3.EaseSinOut(new EaseValueOf(0.9)));
    }

    // it("easeSinInOut(t) returns the expected results")
    [Fact]
    public void EaseSinInOutTReturnsTheExpectedResults()
    {
        Func<double, double> sinInOut = EaseGeneric.InOut(D3.EaseSinIn);
        EaseAsserts.AssertInDelta(D3.EaseSinInOut(0.0), sinInOut(0.0));
        EaseAsserts.AssertInDelta(D3.EaseSinInOut(0.1), sinInOut(0.1));
        EaseAsserts.AssertInDelta(D3.EaseSinInOut(0.2), sinInOut(0.2));
        EaseAsserts.AssertInDelta(D3.EaseSinInOut(0.3), sinInOut(0.3));
        EaseAsserts.AssertInDelta(D3.EaseSinInOut(0.4), sinInOut(0.4));
        EaseAsserts.AssertInDelta(D3.EaseSinInOut(0.5), sinInOut(0.5));
        EaseAsserts.AssertInDelta(D3.EaseSinInOut(0.6), sinInOut(0.6));
        EaseAsserts.AssertInDelta(D3.EaseSinInOut(0.7), sinInOut(0.7));
        EaseAsserts.AssertInDelta(D3.EaseSinInOut(0.8), sinInOut(0.8));
        EaseAsserts.AssertInDelta(D3.EaseSinInOut(0.9), sinInOut(0.9));
        EaseAsserts.AssertInDelta(D3.EaseSinInOut(1.0), sinInOut(1.0));
    }

    // it("easeSinInOut(t) coerces t to a number")
    [Fact]
    public void EaseSinInOutTCoercesTToANumber()
    {
        // JS passes strings / {valueOf} objects; the closest typed C# equivalent converts them with
        // JS ToNumber semantics (string) or an implicit conversion to double (valueOf) at the call site.
        Assert.Equal(D3.EaseSinInOut(0.9), D3.EaseSinInOut(EaseTestHelpers.Num(".9")));
        Assert.Equal(D3.EaseSinInOut(0.9), D3.EaseSinInOut(new EaseValueOf(0.9)));
    }
}
