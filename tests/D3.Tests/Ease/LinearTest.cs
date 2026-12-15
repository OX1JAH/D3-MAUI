// Port of d3-ease/test/linear-test.js
namespace D3Net.Tests;

public class EaseLinearTest
{
    // it("easeLinear(t) returns the expected results")
    [Fact]
    public void EaseLinearTReturnsTheExpectedResults()
    {
        Assert.Equal(0.0, D3.EaseLinear(0.0));
        EaseAsserts.AssertInDelta(D3.EaseLinear(0.1), 0.1);
        EaseAsserts.AssertInDelta(D3.EaseLinear(0.2), 0.2);
        EaseAsserts.AssertInDelta(D3.EaseLinear(0.3), 0.3);
        EaseAsserts.AssertInDelta(D3.EaseLinear(0.4), 0.4);
        EaseAsserts.AssertInDelta(D3.EaseLinear(0.5), 0.5);
        EaseAsserts.AssertInDelta(D3.EaseLinear(0.6), 0.6);
        EaseAsserts.AssertInDelta(D3.EaseLinear(0.7), 0.7);
        EaseAsserts.AssertInDelta(D3.EaseLinear(0.8), 0.8);
        EaseAsserts.AssertInDelta(D3.EaseLinear(0.9), 0.9);
        Assert.Equal(1.0, D3.EaseLinear(1.0));
    }

    // it("easeLinear(t) coerces t to a number")
    [Fact]
    public void EaseLinearTCoercesTToANumber()
    {
        // JS passes strings / {valueOf} objects; the closest typed C# equivalent converts them with
        // JS ToNumber semantics (string) or an implicit conversion to double (valueOf) at the call site.
        Assert.Equal(D3.EaseLinear(0.9), D3.EaseLinear(EaseTestHelpers.Num(".9")));
        Assert.Equal(D3.EaseLinear(0.9), D3.EaseLinear(new EaseValueOf(0.9)));
    }
}
