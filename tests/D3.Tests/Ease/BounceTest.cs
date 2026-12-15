// Port of d3-ease/test/bounce-test.js
namespace D3Net.Tests;

public class EaseBounceTest
{
    // it("easeBounce is an alias for easeBounceOut")
    [Fact]
    public void EaseBounceIsAnAliasForEaseBounceOut()
    {
        Assert.Same(D3.EaseBounceOut, D3.EaseBounce);
    }

    // it("easeBounceIn(t) returns the expected results")
    [Fact]
    public void EaseBounceInTReturnsTheExpectedResults()
    {
        Assert.Equal(0.000000, D3.EaseBounceIn(0.0));
        EaseAsserts.AssertInDelta(D3.EaseBounceIn(0.1), 0.011875);
        EaseAsserts.AssertInDelta(D3.EaseBounceIn(0.2), 0.060000);
        EaseAsserts.AssertInDelta(D3.EaseBounceIn(0.3), 0.069375);
        EaseAsserts.AssertInDelta(D3.EaseBounceIn(0.4), 0.227500);
        EaseAsserts.AssertInDelta(D3.EaseBounceIn(0.5), 0.234375);
        EaseAsserts.AssertInDelta(D3.EaseBounceIn(0.6), 0.090000);
        EaseAsserts.AssertInDelta(D3.EaseBounceIn(0.7), 0.319375);
        EaseAsserts.AssertInDelta(D3.EaseBounceIn(0.8), 0.697500);
        EaseAsserts.AssertInDelta(D3.EaseBounceIn(0.9), 0.924375);
        Assert.Equal(1.000000, D3.EaseBounceIn(1.0));
    }

    // it("easeBounceIn(t) coerces t to a number")
    [Fact]
    public void EaseBounceInTCoercesTToANumber()
    {
        // JS passes strings / {valueOf} objects; the closest typed C# equivalent converts them with
        // JS ToNumber semantics (string) or an implicit conversion to double (valueOf) at the call site.
        Assert.Equal(D3.EaseBounceIn(0.9), D3.EaseBounceIn(EaseTestHelpers.Num(".9")));
        Assert.Equal(D3.EaseBounceIn(0.9), D3.EaseBounceIn(new EaseValueOf(0.9)));
    }

    // it("easeBounceOut(t) returns the expected results")
    [Fact]
    public void EaseBounceOutTReturnsTheExpectedResults()
    {
        Func<double, double> bounceOut = EaseGeneric.Out(D3.EaseBounceIn);
        Assert.Equal(bounceOut(0.0), D3.EaseBounceOut(0.0));
        EaseAsserts.AssertInDelta(D3.EaseBounceOut(0.1), bounceOut(0.1));
        EaseAsserts.AssertInDelta(D3.EaseBounceOut(0.2), bounceOut(0.2));
        EaseAsserts.AssertInDelta(D3.EaseBounceOut(0.3), bounceOut(0.3));
        EaseAsserts.AssertInDelta(D3.EaseBounceOut(0.4), bounceOut(0.4));
        EaseAsserts.AssertInDelta(D3.EaseBounceOut(0.5), bounceOut(0.5));
        EaseAsserts.AssertInDelta(D3.EaseBounceOut(0.6), bounceOut(0.6));
        EaseAsserts.AssertInDelta(D3.EaseBounceOut(0.7), bounceOut(0.7));
        EaseAsserts.AssertInDelta(D3.EaseBounceOut(0.8), bounceOut(0.8));
        EaseAsserts.AssertInDelta(D3.EaseBounceOut(0.9), bounceOut(0.9));
        Assert.Equal(bounceOut(1.0), D3.EaseBounceOut(1.0));
    }

    // it("easeBounceOut(t) coerces t to a number")
    [Fact]
    public void EaseBounceOutTCoercesTToANumber()
    {
        // JS passes strings / {valueOf} objects; the closest typed C# equivalent converts them with
        // JS ToNumber semantics (string) or an implicit conversion to double (valueOf) at the call site.
        Assert.Equal(D3.EaseBounceOut(0.9), D3.EaseBounceOut(EaseTestHelpers.Num(".9")));
        Assert.Equal(D3.EaseBounceOut(0.9), D3.EaseBounceOut(new EaseValueOf(0.9)));
    }

    // it("easeBounceInOut(t) returns the expected results")
    [Fact]
    public void EaseBounceInOutTReturnsTheExpectedResults()
    {
        Func<double, double> bounceInOut = EaseGeneric.InOut(D3.EaseBounceIn);
        Assert.Equal(bounceInOut(0.0), D3.EaseBounceInOut(0.0));
        EaseAsserts.AssertInDelta(D3.EaseBounceInOut(0.1), bounceInOut(0.1));
        EaseAsserts.AssertInDelta(D3.EaseBounceInOut(0.2), bounceInOut(0.2));
        EaseAsserts.AssertInDelta(D3.EaseBounceInOut(0.3), bounceInOut(0.3));
        EaseAsserts.AssertInDelta(D3.EaseBounceInOut(0.4), bounceInOut(0.4));
        EaseAsserts.AssertInDelta(D3.EaseBounceInOut(0.5), bounceInOut(0.5));
        EaseAsserts.AssertInDelta(D3.EaseBounceInOut(0.6), bounceInOut(0.6));
        EaseAsserts.AssertInDelta(D3.EaseBounceInOut(0.7), bounceInOut(0.7));
        EaseAsserts.AssertInDelta(D3.EaseBounceInOut(0.8), bounceInOut(0.8));
        EaseAsserts.AssertInDelta(D3.EaseBounceInOut(0.9), bounceInOut(0.9));
        Assert.Equal(bounceInOut(1.0), D3.EaseBounceInOut(1.0));
    }

    // it("easeBounceInOut(t) coerces t to a number")
    [Fact]
    public void EaseBounceInOutTCoercesTToANumber()
    {
        // JS passes strings / {valueOf} objects; the closest typed C# equivalent converts them with
        // JS ToNumber semantics (string) or an implicit conversion to double (valueOf) at the call site.
        Assert.Equal(D3.EaseBounceInOut(0.9), D3.EaseBounceInOut(EaseTestHelpers.Num(".9")));
        Assert.Equal(D3.EaseBounceInOut(0.9), D3.EaseBounceInOut(new EaseValueOf(0.9)));
    }
}
