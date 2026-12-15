// Port of d3-random/test/int-test.js
using static D3Net.Tests.RandomAsserts;

namespace D3Net.Tests;

public class RandomIntTest
{
    // it("randomInt(max) returns random integers with a mean of (max - 1) / 2")
    [Fact]
    public void RandomIntMaxReturnsRandomIntegersWithAMeanOfMaxMinus1Over2()
    {
        var r = D3.RandomInt.Source(D3.RandomLcg(0.7350864698209636));
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(3))), 1.0, 0.05);
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(21))), 10.0, 0.5);
    }

    // it("randomInt(max) returns random integers in the range [0, max - 1]")
    [Fact]
    public void RandomIntMaxReturnsRandomIntegersInTheRange0ToMaxMinus1()
    {
        var r = D3.RandomInt.Source(D3.RandomLcg(0.17809137433591848));
        Assert.Equal(new double?[] { 0, 2 }, D3.Extent(D3.Range(10000).MapEach(r.Invoke(3))));
        Assert.Equal(new double?[] { 0, 20 }, D3.Extent(D3.Range(10000).MapEach(r.Invoke(21))));
    }

    // it("randomInt(min, max) returns random integers with a mean of (min + max - 1) / 2")
    [Fact]
    public void RandomIntMinMaxReturnsRandomIntegersWithAMeanOfMinPlusMaxMinus1Over2()
    {
        var r = D3.RandomInt.Source(D3.RandomLcg(0.46394764422984647));
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(10, 43))), 26, 0.5);
    }

    // it("randomInt(min, max) returns random integers in the range [min, max - 1]")
    [Fact]
    public void RandomIntMinMaxReturnsRandomIntegersInTheRangeMinToMaxMinus1()
    {
        var r = D3.RandomInt.Source(D3.RandomLcg(0.9598431138570096));
        Assert.Equal(new double?[] { 10, 41 }, D3.Extent(D3.Range(10000).MapEach(r.Invoke(10, 42))));
    }
}
