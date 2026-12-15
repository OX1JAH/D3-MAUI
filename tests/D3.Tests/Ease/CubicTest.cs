// Port of d3-ease/test/cubic-test.js
namespace D3Net.Tests;

public class EaseCubicTest
{
    // it("easeCubic is an alias for easeCubicInOut")
    [Fact]
    public void EaseCubicIsAnAliasForEaseCubicInOut()
    {
        Assert.Same(D3.EaseCubicInOut, D3.EaseCubic);
    }

    // it("easeCubicIn(t) returns the expected results")
    [Fact]
    public void EaseCubicInTReturnsTheExpectedResults()
    {
        Assert.Equal(0.000, D3.EaseCubicIn(0.0));
        EaseAsserts.AssertInDelta(D3.EaseCubicIn(0.1), 0.001);
        EaseAsserts.AssertInDelta(D3.EaseCubicIn(0.2), 0.008);
        EaseAsserts.AssertInDelta(D3.EaseCubicIn(0.3), 0.027);
        EaseAsserts.AssertInDelta(D3.EaseCubicIn(0.4), 0.064);
        EaseAsserts.AssertInDelta(D3.EaseCubicIn(0.5), 0.125);
        EaseAsserts.AssertInDelta(D3.EaseCubicIn(0.6), 0.216);
        EaseAsserts.AssertInDelta(D3.EaseCubicIn(0.7), 0.343);
        EaseAsserts.AssertInDelta(D3.EaseCubicIn(0.8), 0.512);
        EaseAsserts.AssertInDelta(D3.EaseCubicIn(0.9), 0.729);
        Assert.Equal(1.000, D3.EaseCubicIn(1.0));
    }

    // it("easeCubicIn(t) coerces t to a number")
    [Fact]
    public void EaseCubicInTCoercesTToANumber()
    {
        // JS passes strings / {valueOf} objects; the closest typed C# equivalent converts them with
        // JS ToNumber semantics (string) or an implicit conversion to double (valueOf) at the call site.
        Assert.Equal(D3.EaseCubicIn(0.9), D3.EaseCubicIn(EaseTestHelpers.Num(".9")));
        Assert.Equal(D3.EaseCubicIn(0.9), D3.EaseCubicIn(new EaseValueOf(0.9)));
    }

    // it("easeCubicOut(t) returns the expected results")
    [Fact]
    public void EaseCubicOutTReturnsTheExpectedResults()
    {
        Func<double, double> cubicOut = EaseGeneric.Out(D3.EaseCubicIn);
        Assert.Equal(cubicOut(0.0), D3.EaseCubicOut(0.0));
        EaseAsserts.AssertInDelta(D3.EaseCubicOut(0.1), cubicOut(0.1));
        EaseAsserts.AssertInDelta(D3.EaseCubicOut(0.2), cubicOut(0.2));
        EaseAsserts.AssertInDelta(D3.EaseCubicOut(0.3), cubicOut(0.3));
        EaseAsserts.AssertInDelta(D3.EaseCubicOut(0.4), cubicOut(0.4));
        EaseAsserts.AssertInDelta(D3.EaseCubicOut(0.5), cubicOut(0.5));
        EaseAsserts.AssertInDelta(D3.EaseCubicOut(0.6), cubicOut(0.6));
        EaseAsserts.AssertInDelta(D3.EaseCubicOut(0.7), cubicOut(0.7));
        EaseAsserts.AssertInDelta(D3.EaseCubicOut(0.8), cubicOut(0.8));
        EaseAsserts.AssertInDelta(D3.EaseCubicOut(0.9), cubicOut(0.9));
        Assert.Equal(cubicOut(1.0), D3.EaseCubicOut(1.0));
    }

    // it("easeCubicOut(t) coerces t to a number")
    [Fact]
    public void EaseCubicOutTCoercesTToANumber()
    {
        // JS passes strings / {valueOf} objects; the closest typed C# equivalent converts them with
        // JS ToNumber semantics (string) or an implicit conversion to double (valueOf) at the call site.
        Assert.Equal(D3.EaseCubicOut(0.9), D3.EaseCubicOut(EaseTestHelpers.Num(".9")));
        Assert.Equal(D3.EaseCubicOut(0.9), D3.EaseCubicOut(new EaseValueOf(0.9)));
    }

    // it("easeCubicInOut(t) returns the expected results")
    [Fact]
    public void EaseCubicInOutTReturnsTheExpectedResults()
    {
        Func<double, double> cubicInOut = EaseGeneric.InOut(D3.EaseCubicIn);
        Assert.Equal(cubicInOut(0.0), D3.EaseCubicInOut(0.0));
        EaseAsserts.AssertInDelta(D3.EaseCubicInOut(0.1), cubicInOut(0.1));
        EaseAsserts.AssertInDelta(D3.EaseCubicInOut(0.2), cubicInOut(0.2));
        EaseAsserts.AssertInDelta(D3.EaseCubicInOut(0.3), cubicInOut(0.3));
        EaseAsserts.AssertInDelta(D3.EaseCubicInOut(0.4), cubicInOut(0.4));
        EaseAsserts.AssertInDelta(D3.EaseCubicInOut(0.5), cubicInOut(0.5));
        EaseAsserts.AssertInDelta(D3.EaseCubicInOut(0.6), cubicInOut(0.6));
        EaseAsserts.AssertInDelta(D3.EaseCubicInOut(0.7), cubicInOut(0.7));
        EaseAsserts.AssertInDelta(D3.EaseCubicInOut(0.8), cubicInOut(0.8));
        EaseAsserts.AssertInDelta(D3.EaseCubicInOut(0.9), cubicInOut(0.9));
        Assert.Equal(cubicInOut(1.0), D3.EaseCubicInOut(1.0));
    }

    // it("easeCubicInOut(t) coerces t to a number")
    [Fact]
    public void EaseCubicInOutTCoercesTToANumber()
    {
        // JS passes strings / {valueOf} objects; the closest typed C# equivalent converts them with
        // JS ToNumber semantics (string) or an implicit conversion to double (valueOf) at the call site.
        Assert.Equal(D3.EaseCubicInOut(0.9), D3.EaseCubicInOut(EaseTestHelpers.Num(".9")));
        Assert.Equal(D3.EaseCubicInOut(0.9), D3.EaseCubicInOut(new EaseValueOf(0.9)));
    }
}
