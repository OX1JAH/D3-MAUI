// Port of d3-random/test/uniform-test.js
using static D3Net.Tests.RandomAsserts;

namespace D3Net.Tests;

public class RandomUniformTest
{
    // it("randomUniform() returns random numbers with a mean of 0.5")
    [Fact]
    public void RandomUniformReturnsRandomNumbersWithAMeanOf0Point5()
    {
        var r = D3.RandomUniform.Source(D3.RandomLcg(0.5233099016390388));
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke())), 0.5, 0.05);
    }

    // it("randomUniform() returns random numbers within the range [0,1)")
    [Fact]
    public void RandomUniformReturnsRandomNumbersWithinTheRange0To1()
    {
        var r = D3.RandomUniform.Source(D3.RandomLcg(0.6458793845385908));
        Assert.True(D3.Min(D3.Range(10000).MapEach(r.Invoke())) >= 0);
        Assert.True(D3.Min(D3.Range(10000).MapEach(r.Invoke())) < 1);
    }

    // it("randomUniform(max) returns random numbers with a mean of max / 2")
    [Fact]
    public void RandomUniformMaxReturnsRandomNumbersWithAMeanOfMaxOver2()
    {
        var r = D3.RandomUniform.Source(D3.RandomLcg(0.678948531603278));
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(42))), 21, 0.5);
    }

    // it("randomUniform(max) returns random numbers within the range [0,max)")
    [Fact]
    public void RandomUniformMaxReturnsRandomNumbersWithinTheRange0ToMax()
    {
        var r = D3.RandomUniform.Source(D3.RandomLcg(0.48468185818988196));
        Assert.True(D3.Min(D3.Range(10000).MapEach(r.Invoke(42))) >= 0);
        Assert.True(D3.Min(D3.Range(10000).MapEach(r.Invoke(42))) < 42);
    }

    // it("randomUniform(min, max) returns random numbers with a mean of (min + max) / 2")
    [Fact]
    public void RandomUniformMinMaxReturnsRandomNumbersWithAMeanOfMinPlusMaxOver2()
    {
        var r = D3.RandomUniform.Source(D3.RandomLcg(0.23751000425183233));
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(10, 42))), 26, 0.5);
    }

    // it("randomUniform(min, max) returns random numbers within the range [min,max)")
    [Fact]
    public void RandomUniformMinMaxReturnsRandomNumbersWithinTheRangeMinToMax()
    {
        var r = D3.RandomUniform.Source(D3.RandomLcg(0.3607454145271254));
        Assert.True(D3.Min(D3.Range(10000).MapEach(r.Invoke(10, 42))) >= 10);
        Assert.True(D3.Min(D3.Range(10000).MapEach(r.Invoke(10, 42))) < 42);
    }
}
