// Port of d3-ease/test/poly-test.js
namespace D3Net.Tests;

public class EasePolyTest
{
    // it("easePoly is an alias for easePolyInOut")
    [Fact]
    public void EasePolyIsAnAliasForEasePolyInOut()
    {
        Assert.Same(D3.EasePolyInOut, D3.EasePoly);
    }

    // it("easePolyIn(t) returns the expected results")
    [Fact]
    public void EasePolyInTReturnsTheExpectedResults()
    {
        Assert.Equal(0.000, D3.EasePolyIn.Invoke(0.0));
        EaseAsserts.AssertInDelta(D3.EasePolyIn.Invoke(0.1), 0.001);
        EaseAsserts.AssertInDelta(D3.EasePolyIn.Invoke(0.2), 0.008);
        EaseAsserts.AssertInDelta(D3.EasePolyIn.Invoke(0.3), 0.027);
        EaseAsserts.AssertInDelta(D3.EasePolyIn.Invoke(0.4), 0.064);
        EaseAsserts.AssertInDelta(D3.EasePolyIn.Invoke(0.5), 0.125);
        EaseAsserts.AssertInDelta(D3.EasePolyIn.Invoke(0.6), 0.216);
        EaseAsserts.AssertInDelta(D3.EasePolyIn.Invoke(0.7), 0.343);
        EaseAsserts.AssertInDelta(D3.EasePolyIn.Invoke(0.8), 0.512);
        EaseAsserts.AssertInDelta(D3.EasePolyIn.Invoke(0.9), 0.729);
        Assert.Equal(1.000, D3.EasePolyIn.Invoke(1.0));
    }

    // it("easePolyIn(t) coerces t to a number")
    [Fact]
    public void EasePolyInTCoercesTToANumber()
    {
        // JS passes strings / {valueOf} objects; the closest typed C# equivalent converts them with
        // JS ToNumber semantics (string) or an implicit conversion to double (valueOf) at the call site.
        Assert.Equal(D3.EasePolyIn.Invoke(0.9), D3.EasePolyIn.Invoke(EaseTestHelpers.Num(".9")));
        Assert.Equal(D3.EasePolyIn.Invoke(0.9), D3.EasePolyIn.Invoke(new EaseValueOf(0.9)));
    }

    // it("easePolyIn(t) is the same as polyIn.exponent(3)(t)")
    [Fact]
    public void EasePolyInTIsTheSameAsPolyInExponent3T()
    {
        Assert.Equal(D3.EasePolyIn.Exponent(3).Invoke(0.1), D3.EasePolyIn.Invoke(0.1));
        Assert.Equal(D3.EasePolyIn.Exponent(3).Invoke(0.2), D3.EasePolyIn.Invoke(0.2));
        Assert.Equal(D3.EasePolyIn.Exponent(3).Invoke(0.3), D3.EasePolyIn.Invoke(0.3));
    }

    // it("easePolyIn.exponent(e)(t) coerces t and e to numbers")
    [Fact]
    public void EasePolyInExponentETCoercesTAndEToNumbers()
    {
        // JS passes strings / {valueOf} objects; the closest typed C# equivalent converts them with
        // JS ToNumber semantics (string) or an implicit conversion to double (valueOf) at the call site.
        Assert.Equal(D3.EasePolyIn.Exponent(1.3).Invoke(0.9), D3.EasePolyIn.Exponent(EaseTestHelpers.Num("1.3")).Invoke(EaseTestHelpers.Num(".9")));
        Assert.Equal(D3.EasePolyIn.Exponent(1.3).Invoke(0.9), D3.EasePolyIn.Exponent(new EaseValueOf(1.3)).Invoke(new EaseValueOf(0.9)));
    }

    // it("easePolyIn.exponent(2.5)(t) returns the expected results")
    [Fact]
    public void EasePolyInExponent25TReturnsTheExpectedResults()
    {
        Assert.Equal(0.000000, D3.EasePolyIn.Exponent(2.5).Invoke(0.0));
        EaseAsserts.AssertInDelta(D3.EasePolyIn.Exponent(2.5).Invoke(0.1), 0.003162);
        EaseAsserts.AssertInDelta(D3.EasePolyIn.Exponent(2.5).Invoke(0.2), 0.017889);
        EaseAsserts.AssertInDelta(D3.EasePolyIn.Exponent(2.5).Invoke(0.3), 0.049295);
        EaseAsserts.AssertInDelta(D3.EasePolyIn.Exponent(2.5).Invoke(0.4), 0.101193);
        EaseAsserts.AssertInDelta(D3.EasePolyIn.Exponent(2.5).Invoke(0.5), 0.176777);
        EaseAsserts.AssertInDelta(D3.EasePolyIn.Exponent(2.5).Invoke(0.6), 0.278855);
        EaseAsserts.AssertInDelta(D3.EasePolyIn.Exponent(2.5).Invoke(0.7), 0.409963);
        EaseAsserts.AssertInDelta(D3.EasePolyIn.Exponent(2.5).Invoke(0.8), 0.572433);
        EaseAsserts.AssertInDelta(D3.EasePolyIn.Exponent(2.5).Invoke(0.9), 0.768433);
        Assert.Equal(1.000000, D3.EasePolyIn.Exponent(2.5).Invoke(1.0));
    }

    // it("easePolyOut.exponent(e)(t) coerces t and e to numbers")
    [Fact]
    public void EasePolyOutExponentETCoercesTAndEToNumbers()
    {
        // JS passes strings / {valueOf} objects; the closest typed C# equivalent converts them with
        // JS ToNumber semantics (string) or an implicit conversion to double (valueOf) at the call site.
        Assert.Equal(D3.EasePolyOut.Exponent(1.3).Invoke(0.9), D3.EasePolyOut.Exponent(EaseTestHelpers.Num("1.3")).Invoke(EaseTestHelpers.Num(".9")));
        Assert.Equal(D3.EasePolyOut.Exponent(1.3).Invoke(0.9), D3.EasePolyOut.Exponent(new EaseValueOf(1.3)).Invoke(new EaseValueOf(0.9)));
    }

    // it("easePolyOut(t) is the same as polyOut.exponent(3)(t)")
    [Fact]
    public void EasePolyOutTIsTheSameAsPolyOutExponent3T()
    {
        Assert.Equal(D3.EasePolyOut.Exponent(3).Invoke(0.1), D3.EasePolyOut.Invoke(0.1));
        Assert.Equal(D3.EasePolyOut.Exponent(3).Invoke(0.2), D3.EasePolyOut.Invoke(0.2));
        Assert.Equal(D3.EasePolyOut.Exponent(3).Invoke(0.3), D3.EasePolyOut.Invoke(0.3));
    }

    // it("easePolyOut(t, null) is the same as polyOut.exponent(3)(t)")
    [Fact]
    public void EasePolyOutTNullIsTheSameAsPolyOutExponent3T()
    {
        // C# has no extra (ignored) arguments; the JS extra null/undefined argument is dropped.
        Assert.Equal(D3.EasePolyOut.Exponent(3).Invoke(0.1), D3.EasePolyOut.Invoke(0.1));
        Assert.Equal(D3.EasePolyOut.Exponent(3).Invoke(0.2), D3.EasePolyOut.Invoke(0.2));
        Assert.Equal(D3.EasePolyOut.Exponent(3).Invoke(0.3), D3.EasePolyOut.Invoke(0.3));
    }

    // it("easePolyOut(t, undefined) is the same as polyOut.exponent(3)(t)")
    [Fact]
    public void EasePolyOutTUndefinedIsTheSameAsPolyOutExponent3T()
    {
        // C# has no extra (ignored) arguments; the JS extra null/undefined argument is dropped.
        Assert.Equal(D3.EasePolyOut.Exponent(3).Invoke(0.1), D3.EasePolyOut.Invoke(0.1));
        Assert.Equal(D3.EasePolyOut.Exponent(3).Invoke(0.2), D3.EasePolyOut.Invoke(0.2));
        Assert.Equal(D3.EasePolyOut.Exponent(3).Invoke(0.3), D3.EasePolyOut.Invoke(0.3));
    }

    // it("easePolyOut.exponent(2.5)(t) returns the expected results")
    [Fact]
    public void EasePolyOutExponent25TReturnsTheExpectedResults()
    {
        Func<double, double> polyOut = EaseGeneric.Out(D3.EasePolyIn.Exponent(2.5));
        Assert.Equal(polyOut(0.0), D3.EasePolyOut.Exponent(2.5).Invoke(0.0));
        EaseAsserts.AssertInDelta(D3.EasePolyOut.Exponent(2.5).Invoke(0.1), polyOut(0.1));
        EaseAsserts.AssertInDelta(D3.EasePolyOut.Exponent(2.5).Invoke(0.2), polyOut(0.2));
        EaseAsserts.AssertInDelta(D3.EasePolyOut.Exponent(2.5).Invoke(0.3), polyOut(0.3));
        EaseAsserts.AssertInDelta(D3.EasePolyOut.Exponent(2.5).Invoke(0.4), polyOut(0.4));
        EaseAsserts.AssertInDelta(D3.EasePolyOut.Exponent(2.5).Invoke(0.5), polyOut(0.5));
        EaseAsserts.AssertInDelta(D3.EasePolyOut.Exponent(2.5).Invoke(0.6), polyOut(0.6));
        EaseAsserts.AssertInDelta(D3.EasePolyOut.Exponent(2.5).Invoke(0.7), polyOut(0.7));
        EaseAsserts.AssertInDelta(D3.EasePolyOut.Exponent(2.5).Invoke(0.8), polyOut(0.8));
        EaseAsserts.AssertInDelta(D3.EasePolyOut.Exponent(2.5).Invoke(0.9), polyOut(0.9));
        Assert.Equal(polyOut(1.0), D3.EasePolyOut.Exponent(2.5).Invoke(1.0));
    }

    // it("easePolyInOut.exponent(e)(t) coerces t and e to numbers")
    [Fact]
    public void EasePolyInOutExponentETCoercesTAndEToNumbers()
    {
        // JS passes strings / {valueOf} objects; the closest typed C# equivalent converts them with
        // JS ToNumber semantics (string) or an implicit conversion to double (valueOf) at the call site.
        Assert.Equal(D3.EasePolyInOut.Exponent(1.3).Invoke(0.9), D3.EasePolyInOut.Exponent(EaseTestHelpers.Num("1.3")).Invoke(EaseTestHelpers.Num(".9")));
        Assert.Equal(D3.EasePolyInOut.Exponent(1.3).Invoke(0.9), D3.EasePolyInOut.Exponent(new EaseValueOf(1.3)).Invoke(new EaseValueOf(0.9)));
    }

    // it("easePolyInOut(t) is the same as polyInOut.exponent(3)(t)")
    [Fact]
    public void EasePolyInOutTIsTheSameAsPolyInOutExponent3T()
    {
        Assert.Equal(D3.EasePolyInOut.Exponent(3).Invoke(0.1), D3.EasePolyInOut.Invoke(0.1));
        Assert.Equal(D3.EasePolyInOut.Exponent(3).Invoke(0.2), D3.EasePolyInOut.Invoke(0.2));
        Assert.Equal(D3.EasePolyInOut.Exponent(3).Invoke(0.3), D3.EasePolyInOut.Invoke(0.3));
    }

    // it("easePolyInOut.exponent(2.5)(t) returns the expected results")
    [Fact]
    public void EasePolyInOutExponent25TReturnsTheExpectedResults()
    {
        Func<double, double> polyInOut = EaseGeneric.InOut(D3.EasePolyIn.Exponent(2.5));
        EaseAsserts.AssertInDelta(D3.EasePolyInOut.Exponent(2.5).Invoke(0.0), polyInOut(0.0));
        EaseAsserts.AssertInDelta(D3.EasePolyInOut.Exponent(2.5).Invoke(0.1), polyInOut(0.1));
        EaseAsserts.AssertInDelta(D3.EasePolyInOut.Exponent(2.5).Invoke(0.2), polyInOut(0.2));
        EaseAsserts.AssertInDelta(D3.EasePolyInOut.Exponent(2.5).Invoke(0.3), polyInOut(0.3));
        EaseAsserts.AssertInDelta(D3.EasePolyInOut.Exponent(2.5).Invoke(0.4), polyInOut(0.4));
        EaseAsserts.AssertInDelta(D3.EasePolyInOut.Exponent(2.5).Invoke(0.5), polyInOut(0.5));
        EaseAsserts.AssertInDelta(D3.EasePolyInOut.Exponent(2.5).Invoke(0.6), polyInOut(0.6));
        EaseAsserts.AssertInDelta(D3.EasePolyInOut.Exponent(2.5).Invoke(0.7), polyInOut(0.7));
        EaseAsserts.AssertInDelta(D3.EasePolyInOut.Exponent(2.5).Invoke(0.8), polyInOut(0.8));
        EaseAsserts.AssertInDelta(D3.EasePolyInOut.Exponent(2.5).Invoke(0.9), polyInOut(0.9));
        EaseAsserts.AssertInDelta(D3.EasePolyInOut.Exponent(2.5).Invoke(1.0), polyInOut(1.0));
    }
}
