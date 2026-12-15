// Port of d3-random/test/logNormal-test.js
using static D3Net.Tests.RandomAsserts;

namespace D3Net.Tests;

public class RandomLogNormalTest
{
    // it("randomLogNormal() returns random numbers with a log-mean of zero")
    [Fact]
    public void RandomLogNormalReturnsRandomNumbersWithALogMeanOfZero()
    {
        var r = D3.RandomLogNormal.Source(D3.RandomLcg(0.9575554996277458));
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke()), Js.Log), 0, 0.05);
    }

    // it("randomLogNormal() returns random numbers with a log-standard deviation of one")
    [Fact]
    public void RandomLogNormalReturnsRandomNumbersWithALogStandardDeviationOfOne()
    {
        var r = D3.RandomLogNormal.Source(D3.RandomLcg(0.7369869597887295));
        AssertInDelta(D3.Deviation(D3.Range(10000).MapEach(r.Invoke()), Js.Log), 1, 0.05);
    }

    // it("randomLogNormal(mu) returns random numbers with the specified log-mean")
    [Fact]
    public void RandomLogNormalMuReturnsRandomNumbersWithTheSpecifiedLogMean()
    {
        var r = D3.RandomLogNormal.Source(D3.RandomLcg(0.2083455771760374));
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(42)), Js.Log), 42, 0.05);
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(-2)), Js.Log), -2, 0.05);
    }

    // it("randomLogNormal(mu) returns random numbers with a log-standard deviation of 1")
    [Fact]
    public void RandomLogNormalMuReturnsRandomNumbersWithALogStandardDeviationOf1()
    {
        var r = D3.RandomLogNormal.Source(D3.RandomLcg(0.7805370705171648));
        AssertInDelta(D3.Deviation(D3.Range(10000).MapEach(r.Invoke(42)), Js.Log), 1, 0.05);
        AssertInDelta(D3.Deviation(D3.Range(10000).MapEach(r.Invoke(-2)), Js.Log), 1, 0.05);
    }

    // it("randomLogNormal(mu, sigma) returns random numbers with the specified log-mean and log-standard deviation")
    [Fact]
    public void RandomLogNormalMuSigmaReturnsRandomNumbersWithTheSpecifiedLogMeanAndLogStandardDeviation()
    {
        var r = D3.RandomLogNormal.Source(D3.RandomLcg(0.5178163416754684));
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(42, 2)), Js.Log), 42, 0.05);
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(-2, 2)), Js.Log), -2, 0.05);
        AssertInDelta(D3.Deviation(D3.Range(10000).MapEach(r.Invoke(42, 2)), Js.Log), 2, 0.05);
        AssertInDelta(D3.Deviation(D3.Range(10000).MapEach(r.Invoke(-2, 2)), Js.Log), 2, 0.05);
    }
}
