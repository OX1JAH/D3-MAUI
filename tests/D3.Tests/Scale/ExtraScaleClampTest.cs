// Extra tests (no JS file): Clamp(object?) coerces a dynamically typed flag with JS truthiness on every scale that has
// clamp (Cleanup 4). Expected values from node d3@7.9.2:
//   scaleLinear().clamp("true"|""|0|null|undefined|"false"|NaN).clamp() → true false false false false true false
//   scaleRadial().clamp("x").clamp() → true; scaleSequential().clamp(1).clamp() → true; scaleDiverging().clamp("a").clamp() → true
namespace D3Net.Tests;

public class ScaleExtraClampTest
{
    // expected value from node d3@7.9.2
    [Fact]
    public void ClampCoercesDynamicValuesLikeJs()
    {
        Assert.True(D3.ScaleLinear().Clamp("true").Clamp());
        Assert.False(D3.ScaleLinear().Clamp("").Clamp());
        Assert.False(D3.ScaleLinear().Clamp(0).Clamp());
        Assert.False(D3.ScaleLinear().Clamp(null).Clamp());
        Assert.True(D3.ScaleLinear().Clamp("false").Clamp());
        Assert.False(D3.ScaleLinear().Clamp((object)double.NaN).Clamp());
        Assert.True(D3.ScaleLog().Clamp(2.5).Clamp());
        Assert.True(D3.ScaleTime().Clamp("yes").Clamp());
        Assert.True(D3.ScaleRadial().Clamp("x").Clamp());
        Assert.False(D3.ScaleRadial().Clamp(true).Clamp(0).Clamp());
        Assert.True(D3.ScaleSequential().Clamp(1).Clamp());
        Assert.True(D3.ScaleDiverging().Clamp("a").Clamp());
        Assert.False(D3.ScaleDiverging().Clamp(true).Clamp("").Clamp());
    }

    [Fact]
    public void ClampWithABoolStillBindsToTheTypedOverload()
    {
        var x = D3.ScaleLinear().Domain([0, 10]).Range([0, 1]).Clamp(true);
        Assert.Equal(1, x.Invoke(20));
        Assert.Equal(2, x.Clamp(false).Invoke(20));
    }
}
