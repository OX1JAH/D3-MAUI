// Port of d3-ease/test/elastic-test.js
namespace D3Net.Tests;

public class EaseElasticTest
{
    // it("easeElastic is an alias for easeElasticOut")
    [Fact]
    public void EaseElasticIsAnAliasForEaseElasticOut()
    {
        Assert.Same(D3.EaseElasticOut, D3.EaseElastic);
    }

    // it("easeElasticIn(t) returns the expected results")
    [Fact]
    public void EaseElasticInTReturnsTheExpectedResults()
    {
        Assert.Equal(0.000000, Math.Abs(D3.EaseElasticIn.Invoke(0.0)));
        EaseAsserts.AssertInDelta(D3.EaseElasticIn.Invoke(0.1), 0.000978);
        EaseAsserts.AssertInDelta(D3.EaseElasticIn.Invoke(0.2), -0.001466);
        EaseAsserts.AssertInDelta(D3.EaseElasticIn.Invoke(0.3), -0.003421);
        EaseAsserts.AssertInDelta(D3.EaseElasticIn.Invoke(0.4), 0.014663);
        EaseAsserts.AssertInDelta(D3.EaseElasticIn.Invoke(0.5), -0.015152);
        EaseAsserts.AssertInDelta(D3.EaseElasticIn.Invoke(0.6), -0.030792);
        EaseAsserts.AssertInDelta(D3.EaseElasticIn.Invoke(0.7), 0.124145);
        EaseAsserts.AssertInDelta(D3.EaseElasticIn.Invoke(0.8), -0.124633);
        EaseAsserts.AssertInDelta(D3.EaseElasticIn.Invoke(0.9), -0.249756);
        Assert.Equal(1.000000, D3.EaseElasticIn.Invoke(1.0));
    }

    // it("easeElasticIn(t) coerces t to a number")
    [Fact]
    public void EaseElasticInTCoercesTToANumber()
    {
        // JS passes strings / {valueOf} objects; the closest typed C# equivalent converts them with
        // JS ToNumber semantics (string) or an implicit conversion to double (valueOf) at the call site.
        Assert.Equal(D3.EaseElasticIn.Invoke(0.9), D3.EaseElasticIn.Invoke(EaseTestHelpers.Num(".9")));
        Assert.Equal(D3.EaseElasticIn.Invoke(0.9), D3.EaseElasticIn.Invoke(new EaseValueOf(0.9)));
    }

    // it("easeElasticIn(t) is the same as elasticIn.amplitude(1).period(0.3)(t)")
    [Fact]
    public void EaseElasticInTIsTheSameAsElasticInAmplitude1Period03T()
    {
        Assert.Equal(D3.EaseElasticIn.Amplitude(1).Period(0.3).Invoke(0.1), D3.EaseElasticIn.Invoke(0.1));
        Assert.Equal(D3.EaseElasticIn.Amplitude(1).Period(0.3).Invoke(0.2), D3.EaseElasticIn.Invoke(0.2));
        Assert.Equal(D3.EaseElasticIn.Amplitude(1).Period(0.3).Invoke(0.3), D3.EaseElasticIn.Invoke(0.3));
    }

    // it("easeElasticIn.amplitude(a)(t) is the same as elasticIn(t) if a <= 1")
    [Fact]
    public void EaseElasticInAmplitudeATIsTheSameAsElasticInTIfA1()
    {
        Assert.Equal(D3.EaseElasticIn.Invoke(0.1), D3.EaseElasticIn.Amplitude(-1.0).Invoke(0.1));
        Assert.Equal(D3.EaseElasticIn.Invoke(0.2), D3.EaseElasticIn.Amplitude(+0.4).Invoke(0.2));
        Assert.Equal(D3.EaseElasticIn.Invoke(0.3), D3.EaseElasticIn.Amplitude(+0.8).Invoke(0.3));
    }

    // it("easeElasticIn.amplitude(a).period(p)(t) coerces t, a and p to numbers")
    [Fact]
    public void EaseElasticInAmplitudeAPeriodPTCoercesTAAndPToNumbers()
    {
        // JS passes strings / {valueOf} objects; the closest typed C# equivalent converts them with
        // JS ToNumber semantics (string) or an implicit conversion to double (valueOf) at the call site.
        Assert.Equal(D3.EaseElasticIn.Amplitude(1.3).Period(0.2).Invoke(.9), D3.EaseElasticIn.Amplitude(EaseTestHelpers.Num("1.3")).Period(EaseTestHelpers.Num("0.2")).Invoke(EaseTestHelpers.Num(".9")));
        Assert.Equal(D3.EaseElasticIn.Amplitude(1.3).Period(0.2).Invoke(.9), D3.EaseElasticIn.Amplitude(new EaseValueOf(1.3)).Period(new EaseValueOf(0.2)).Invoke(new EaseValueOf(.9)));
    }

    // it("easeElasticIn.amplitude(1.3)(t) returns the expected results")
    [Fact]
    public void EaseElasticInAmplitude13TReturnsTheExpectedResults()
    {
        Assert.Equal(0.000000, D3.EaseElasticIn.Amplitude(1.3).Invoke(0.0));
        EaseAsserts.AssertInDelta(D3.EaseElasticIn.Amplitude(1.3).Invoke(0.1), 0.000978);
        EaseAsserts.AssertInDelta(D3.EaseElasticIn.Amplitude(1.3).Invoke(0.2), -0.003576);
        EaseAsserts.AssertInDelta(D3.EaseElasticIn.Amplitude(1.3).Invoke(0.3), 0.001501);
        EaseAsserts.AssertInDelta(D3.EaseElasticIn.Amplitude(1.3).Invoke(0.4), 0.014663);
        EaseAsserts.AssertInDelta(D3.EaseElasticIn.Amplitude(1.3).Invoke(0.5), -0.036951);
        EaseAsserts.AssertInDelta(D3.EaseElasticIn.Amplitude(1.3).Invoke(0.6), 0.013510);
        EaseAsserts.AssertInDelta(D3.EaseElasticIn.Amplitude(1.3).Invoke(0.7), 0.124145);
        EaseAsserts.AssertInDelta(D3.EaseElasticIn.Amplitude(1.3).Invoke(0.8), -0.303950);
        EaseAsserts.AssertInDelta(D3.EaseElasticIn.Amplitude(1.3).Invoke(0.9), 0.109580);
        Assert.Equal(1.000000, D3.EaseElasticIn.Amplitude(1.3).Invoke(1.0));
    }

    // it("easeElasticIn.amplitude(1.5).period(1)(t) returns the expected results")
    [Fact]
    public void EaseElasticInAmplitude15Period1TReturnsTheExpectedResults()
    {
        Assert.Equal(0.000000, D3.EaseElasticIn.Amplitude(1.5).Period(1).Invoke(0.0));
        EaseAsserts.AssertInDelta(D3.EaseElasticIn.Amplitude(1.5).Period(1).Invoke(0.1), 0.000148);
        EaseAsserts.AssertInDelta(D3.EaseElasticIn.Amplitude(1.5).Period(1).Invoke(0.2), -0.002212);
        EaseAsserts.AssertInDelta(D3.EaseElasticIn.Amplitude(1.5).Period(1).Invoke(0.3), -0.009390);
        EaseAsserts.AssertInDelta(D3.EaseElasticIn.Amplitude(1.5).Period(1).Invoke(0.4), -0.021498);
        EaseAsserts.AssertInDelta(D3.EaseElasticIn.Amplitude(1.5).Period(1).Invoke(0.5), -0.030303);
        EaseAsserts.AssertInDelta(D3.EaseElasticIn.Amplitude(1.5).Period(1).Invoke(0.6), -0.009352);
        EaseAsserts.AssertInDelta(D3.EaseElasticIn.Amplitude(1.5).Period(1).Invoke(0.7), 0.093642);
        EaseAsserts.AssertInDelta(D3.EaseElasticIn.Amplitude(1.5).Period(1).Invoke(0.8), 0.342077);
        EaseAsserts.AssertInDelta(D3.EaseElasticIn.Amplitude(1.5).Period(1).Invoke(0.9), 0.732374);
        Assert.Equal(1.000000, D3.EaseElasticIn.Amplitude(1.5).Period(1).Invoke(1.0));
    }

    // it("easeElasticOut(t) returns the expected results")
    [Fact]
    public void EaseElasticOutTReturnsTheExpectedResults()
    {
        Func<double, double> elasticOut = EaseGeneric.Out(D3.EaseElasticIn);
        Assert.Equal(elasticOut(0.0), D3.EaseElasticOut.Invoke(0.0));
        EaseAsserts.AssertInDelta(D3.EaseElasticOut.Invoke(0.1), elasticOut(0.1));
        EaseAsserts.AssertInDelta(D3.EaseElasticOut.Invoke(0.2), elasticOut(0.2));
        EaseAsserts.AssertInDelta(D3.EaseElasticOut.Invoke(0.3), elasticOut(0.3));
        EaseAsserts.AssertInDelta(D3.EaseElasticOut.Invoke(0.4), elasticOut(0.4));
        EaseAsserts.AssertInDelta(D3.EaseElasticOut.Invoke(0.5), elasticOut(0.5));
        EaseAsserts.AssertInDelta(D3.EaseElasticOut.Invoke(0.6), elasticOut(0.6));
        EaseAsserts.AssertInDelta(D3.EaseElasticOut.Invoke(0.7), elasticOut(0.7));
        EaseAsserts.AssertInDelta(D3.EaseElasticOut.Invoke(0.8), elasticOut(0.8));
        EaseAsserts.AssertInDelta(D3.EaseElasticOut.Invoke(0.9), elasticOut(0.9));
        Assert.Equal(elasticOut(1.0), D3.EaseElasticOut.Invoke(1.0));
    }

    // it("easeElasticOut.amplitude(a).period(p)(t) coerces t, a and p to numbers")
    [Fact]
    public void EaseElasticOutAmplitudeAPeriodPTCoercesTAAndPToNumbers()
    {
        // JS passes strings / {valueOf} objects; the closest typed C# equivalent converts them with
        // JS ToNumber semantics (string) or an implicit conversion to double (valueOf) at the call site.
        Assert.Equal(D3.EaseElasticOut.Amplitude(1.3).Period(0.2).Invoke(.9), D3.EaseElasticOut.Amplitude(EaseTestHelpers.Num("1.3")).Period(EaseTestHelpers.Num("0.2")).Invoke(EaseTestHelpers.Num(".9")));
        Assert.Equal(D3.EaseElasticOut.Amplitude(1.3).Period(0.2).Invoke(.9), D3.EaseElasticOut.Amplitude(new EaseValueOf(1.3)).Period(new EaseValueOf(0.2)).Invoke(new EaseValueOf(.9)));
    }

    // it("easeElasticInOut(t) returns the expected results")
    [Fact]
    public void EaseElasticInOutTReturnsTheExpectedResults()
    {
        Func<double, double> elasticInOut = EaseGeneric.InOut(D3.EaseElasticIn);
        Assert.Equal(elasticInOut(0.0), D3.EaseElasticInOut.Invoke(0.0));
        EaseAsserts.AssertInDelta(D3.EaseElasticInOut.Invoke(0.1), elasticInOut(0.1));
        EaseAsserts.AssertInDelta(D3.EaseElasticInOut.Invoke(0.2), elasticInOut(0.2));
        EaseAsserts.AssertInDelta(D3.EaseElasticInOut.Invoke(0.3), elasticInOut(0.3));
        EaseAsserts.AssertInDelta(D3.EaseElasticInOut.Invoke(0.4), elasticInOut(0.4));
        EaseAsserts.AssertInDelta(D3.EaseElasticInOut.Invoke(0.5), elasticInOut(0.5));
        EaseAsserts.AssertInDelta(D3.EaseElasticInOut.Invoke(0.6), elasticInOut(0.6));
        EaseAsserts.AssertInDelta(D3.EaseElasticInOut.Invoke(0.7), elasticInOut(0.7));
        EaseAsserts.AssertInDelta(D3.EaseElasticInOut.Invoke(0.8), elasticInOut(0.8));
        EaseAsserts.AssertInDelta(D3.EaseElasticInOut.Invoke(0.9), elasticInOut(0.9));
        Assert.Equal(elasticInOut(1.0), D3.EaseElasticInOut.Invoke(1.0));
    }

    // it("easeElasticInOut.amplitude(a).period(p)(t) coerces t, a and p to numbers")
    [Fact]
    public void EaseElasticInOutAmplitudeAPeriodPTCoercesTAAndPToNumbers()
    {
        // JS passes strings / {valueOf} objects; the closest typed C# equivalent converts them with
        // JS ToNumber semantics (string) or an implicit conversion to double (valueOf) at the call site.
        Assert.Equal(D3.EaseElasticInOut.Amplitude(1.3).Period(0.2).Invoke(.9), D3.EaseElasticInOut.Amplitude(EaseTestHelpers.Num("1.3")).Period(EaseTestHelpers.Num("0.2")).Invoke(EaseTestHelpers.Num(".9")));
        Assert.Equal(D3.EaseElasticInOut.Amplitude(1.3).Period(0.2).Invoke(.9), D3.EaseElasticInOut.Amplitude(new EaseValueOf(1.3)).Period(new EaseValueOf(0.2)).Invoke(new EaseValueOf(.9)));
    }
}
