// Port of d3-ease/test/circle-test.js
namespace D3Net.Tests;

public class EaseCircleTest
{
    // it("easeCircle is an alias for easeCircleInOut")
    [Fact]
    public void EaseCircleIsAnAliasForEaseCircleInOut()
    {
        Assert.Same(D3.EaseCircleInOut, D3.EaseCircle);
    }

    // it("easeCircleIn(t) returns the expected results")
    [Fact]
    public void EaseCircleInTReturnsTheExpectedResults()
    {
        Assert.Equal(0.000000, D3.EaseCircleIn(0.0));
        EaseAsserts.AssertInDelta(D3.EaseCircleIn(0.1), 0.005013);
        EaseAsserts.AssertInDelta(D3.EaseCircleIn(0.2), 0.020204);
        EaseAsserts.AssertInDelta(D3.EaseCircleIn(0.3), 0.046061);
        EaseAsserts.AssertInDelta(D3.EaseCircleIn(0.4), 0.083485);
        EaseAsserts.AssertInDelta(D3.EaseCircleIn(0.5), 0.133975);
        EaseAsserts.AssertInDelta(D3.EaseCircleIn(0.6), 0.200000);
        EaseAsserts.AssertInDelta(D3.EaseCircleIn(0.7), 0.285857);
        EaseAsserts.AssertInDelta(D3.EaseCircleIn(0.8), 0.400000);
        EaseAsserts.AssertInDelta(D3.EaseCircleIn(0.9), 0.564110);
        Assert.Equal(1.000000, D3.EaseCircleIn(1.0));
    }

    // it("easeCircleIn(t) coerces t to a number")
    [Fact]
    public void EaseCircleInTCoercesTToANumber()
    {
        // JS passes strings / {valueOf} objects; the closest typed C# equivalent converts them with
        // JS ToNumber semantics (string) or an implicit conversion to double (valueOf) at the call site.
        Assert.Equal(D3.EaseCircleIn(0.9), D3.EaseCircleIn(EaseTestHelpers.Num(".9")));
        Assert.Equal(D3.EaseCircleIn(0.9), D3.EaseCircleIn(new EaseValueOf(0.9)));
    }

    // it("easeCircleOut(t) returns the expected results")
    [Fact]
    public void EaseCircleOutTReturnsTheExpectedResults()
    {
        Func<double, double> circleOut = EaseGeneric.Out(D3.EaseCircleIn);
        Assert.Equal(circleOut(0.0), D3.EaseCircleOut(0.0));
        EaseAsserts.AssertInDelta(D3.EaseCircleOut(0.1), circleOut(0.1));
        EaseAsserts.AssertInDelta(D3.EaseCircleOut(0.2), circleOut(0.2));
        EaseAsserts.AssertInDelta(D3.EaseCircleOut(0.3), circleOut(0.3));
        EaseAsserts.AssertInDelta(D3.EaseCircleOut(0.4), circleOut(0.4));
        EaseAsserts.AssertInDelta(D3.EaseCircleOut(0.5), circleOut(0.5));
        EaseAsserts.AssertInDelta(D3.EaseCircleOut(0.6), circleOut(0.6));
        EaseAsserts.AssertInDelta(D3.EaseCircleOut(0.7), circleOut(0.7));
        EaseAsserts.AssertInDelta(D3.EaseCircleOut(0.8), circleOut(0.8));
        EaseAsserts.AssertInDelta(D3.EaseCircleOut(0.9), circleOut(0.9));
        Assert.Equal(circleOut(1.0), D3.EaseCircleOut(1.0));
    }

    // it("easeCircleOut(t) coerces t to a number")
    [Fact]
    public void EaseCircleOutTCoercesTToANumber()
    {
        // JS passes strings / {valueOf} objects; the closest typed C# equivalent converts them with
        // JS ToNumber semantics (string) or an implicit conversion to double (valueOf) at the call site.
        Assert.Equal(D3.EaseCircleOut(0.9), D3.EaseCircleOut(EaseTestHelpers.Num(".9")));
        Assert.Equal(D3.EaseCircleOut(0.9), D3.EaseCircleOut(new EaseValueOf(0.9)));
    }

    // it("easeCircleInOut(t) returns the expected results")
    [Fact]
    public void EaseCircleInOutTReturnsTheExpectedResults()
    {
        Func<double, double> circleInOut = EaseGeneric.InOut(D3.EaseCircleIn);
        Assert.Equal(circleInOut(0.0), D3.EaseCircleInOut(0.0));
        EaseAsserts.AssertInDelta(D3.EaseCircleInOut(0.1), circleInOut(0.1));
        EaseAsserts.AssertInDelta(D3.EaseCircleInOut(0.2), circleInOut(0.2));
        EaseAsserts.AssertInDelta(D3.EaseCircleInOut(0.3), circleInOut(0.3));
        EaseAsserts.AssertInDelta(D3.EaseCircleInOut(0.4), circleInOut(0.4));
        EaseAsserts.AssertInDelta(D3.EaseCircleInOut(0.5), circleInOut(0.5));
        EaseAsserts.AssertInDelta(D3.EaseCircleInOut(0.6), circleInOut(0.6));
        EaseAsserts.AssertInDelta(D3.EaseCircleInOut(0.7), circleInOut(0.7));
        EaseAsserts.AssertInDelta(D3.EaseCircleInOut(0.8), circleInOut(0.8));
        EaseAsserts.AssertInDelta(D3.EaseCircleInOut(0.9), circleInOut(0.9));
        Assert.Equal(circleInOut(1.0), D3.EaseCircleInOut(1.0));
    }

    // it("easeCircleInOut(t) coerces t to a number")
    [Fact]
    public void EaseCircleInOutTCoercesTToANumber()
    {
        // JS passes strings / {valueOf} objects; the closest typed C# equivalent converts them with
        // JS ToNumber semantics (string) or an implicit conversion to double (valueOf) at the call site.
        Assert.Equal(D3.EaseCircleInOut(0.9), D3.EaseCircleInOut(EaseTestHelpers.Num(".9")));
        Assert.Equal(D3.EaseCircleInOut(0.9), D3.EaseCircleInOut(new EaseValueOf(0.9)));
    }
}
