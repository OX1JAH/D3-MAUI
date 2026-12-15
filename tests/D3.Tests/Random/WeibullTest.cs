// Port of d3-random/test/weibull-test.js
using static D3Net.Tests.RandomAsserts;

namespace D3Net.Tests;

public class RandomWeibullTest
{
    // it("randomWeibull() returns random numbers with the specified mean")
    [Fact]
    public void RandomWeibullReturnsRandomNumbersWithTheSpecifiedMean()
    {
        var r = D3.RandomWeibull.Source(D3.RandomLcg(0.28845828610535373));
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(9))), 0.947, 0.1);
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(3))), 0.893, 0.1);
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(1))), 1, 0.1);
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(0.3))), 9.260, 1);
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(0))), 0.577, 0.1);
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(-3))), 1.354, 0.1);
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(-9))), 1.078, 0.1);
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(4, 1, 2))), 2.813, 0.2);
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(-4, 1, 2))), 3.451, 0.2);
    }

    // it("randomWeibull() returns random numbers with the specified deviation")
    [Fact]
    public void RandomWeibullReturnsRandomNumbersWithTheSpecifiedDeviation()
    {
        var r = D3.RandomWeibull.Source(D3.RandomLcg(0.6675582430306972));
        AssertInDelta(D3.Deviation(D3.Range(10000).MapEach(r.Invoke(9))), 0.126, 0.02);
        AssertInDelta(D3.Deviation(D3.Range(10000).MapEach(r.Invoke(3))), 0.324, 0.06);
        AssertInDelta(D3.Deviation(D3.Range(10000).MapEach(r.Invoke(1))), 1, 0.2);
        Assert.True(D3.Deviation(D3.Range(10000).MapEach(r.Invoke(0.3))) > 30);
        AssertInDelta(D3.Deviation(D3.Range(10000).MapEach(r.Invoke(0))), 1.282, 0.05);
        AssertInDelta(D3.Deviation(D3.Range(10000).MapEach(r.Invoke(-3))), 0.919, 0.4);
        AssertInDelta(D3.Deviation(D3.Range(10000).MapEach(r.Invoke(-9))), 0.169, 0.02);
        AssertInDelta(D3.Deviation(D3.Range(10000).MapEach(r.Invoke(4, 1, 2))), 0.509, 0.1);
        AssertInDelta(D3.Deviation(D3.Range(10000).MapEach(r.Invoke(-4, 1, 2))), 1.0408, 0.1);
    }
}
