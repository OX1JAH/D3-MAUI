// Port of d3-random/test/normal-test.js
using static D3Net.Tests.RandomAsserts;

namespace D3Net.Tests;

public class RandomNormalTest
{
    // it("randomNormal() returns random numbers with a mean of zero")
    [Fact]
    public void RandomNormalReturnsRandomNumbersWithAMeanOfZero()
    {
        var r = D3.RandomNormal.Source(D3.RandomLcg(0.3193923539476107));
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke())), 0, 0.05);
    }

    // it("randomNormal() returns random numbers with a standard deviation of one")
    [Fact]
    public void RandomNormalReturnsRandomNumbersWithAStandardDeviationOfOne()
    {
        var r = D3.RandomNormal.Source(D3.RandomLcg(0.5618016004747401));
        AssertInDelta(D3.Deviation(D3.Range(10000).MapEach(r.Invoke())), 1, 0.05);
    }

    // it("randomNormal(mu) returns random numbers with the specified mean")
    [Fact]
    public void RandomNormalMuReturnsRandomNumbersWithTheSpecifiedMean()
    {
        var r = D3.RandomNormal.Source(D3.RandomLcg(0.22864660166790118));
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(42))), 42, 0.05);
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(-2))), -2, 0.05);
    }

    // it("randomNormal(mu) returns random numbers with a standard deviation of 1")
    [Fact]
    public void RandomNormalMuReturnsRandomNumbersWithAStandardDeviationOf1()
    {
        var r = D3.RandomNormal.Source(D3.RandomLcg(0.1274290504810609));
        AssertInDelta(D3.Deviation(D3.Range(10000).MapEach(r.Invoke(42))), 1, 0.05);
        AssertInDelta(D3.Deviation(D3.Range(10000).MapEach(r.Invoke(-2))), 1, 0.05);
    }

    // it("randomNormal(mu, sigma) returns random numbers with the specified mean and standard deviation")
    [Fact]
    public void RandomNormalMuSigmaReturnsRandomNumbersWithTheSpecifiedMeanAndStandardDeviation()
    {
        var r = D3.RandomNormal.Source(D3.RandomLcg(0.49113635631389463));
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(42, 2))), 42, 0.05);
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(-2, 2))), -2, 0.05);
        AssertInDelta(D3.Deviation(D3.Range(10000).MapEach(r.Invoke(42, 2))), 2, 0.05);
        AssertInDelta(D3.Deviation(D3.Range(10000).MapEach(r.Invoke(-2, 2))), 2, 0.05);
    }
}
