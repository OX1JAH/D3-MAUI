// Port of d3-random/test/gamma-test.js
using static D3Net.Tests.RandomAsserts;
using static D3Net.Tests.RandomStatistics;

namespace D3Net.Tests;

public class RandomGammaTest
{
    // it("randomGamma(k) returns random numbers with a mean of k")
    [Fact]
    public void RandomGammaKReturnsRandomNumbersWithAMeanOfK()
    {
        var r = D3.RandomGamma.Source(D3.RandomLcg(0.8177609532536807));
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(0.1))), 0.1, 0.01);
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(0.5))), 0.5, 0.05);
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(1))), 1, 0.05);
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(2))), 2, 0.05);
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(10))), 10, 0.05);
    }

    // it("randomGamma(k) returns random numbers with a variance of k")
    [Fact]
    public void RandomGammaKReturnsRandomNumbersWithAVarianceOfK()
    {
        var r = D3.RandomGamma.Source(D3.RandomLcg(0.6494198931625885));
        AssertInDelta(D3.Variance(D3.Range(10000).MapEach(r.Invoke(0.1))), 0.1, 0.005);
        AssertInDelta(D3.Variance(D3.Range(10000).MapEach(r.Invoke(0.5))), 0.5, 0.05);
        AssertInDelta(D3.Variance(D3.Range(10000).MapEach(r.Invoke(1))), 1, 0.05);
        AssertInDelta(D3.Variance(D3.Range(10000).MapEach(r.Invoke(2))), 2, 0.1);
        AssertInDelta(D3.Variance(D3.Range(10000).MapEach(r.Invoke(10))), 10, 0.5);
    }

    // it("randomGamma(k) returns random numbers with a skewness of 2 / sqrt(k)")
    [Fact]
    public void RandomGammaKReturnsRandomNumbersWithASkewnessOf2OverSqrtK()
    {
        var r = D3.RandomGamma.Source(D3.RandomLcg(0.02223371708142996));
        AssertInDelta(Skewness(D3.Range(10000).MapEach(r.Invoke(0.1))), Math.Sqrt(40), 1);
        AssertInDelta(Skewness(D3.Range(10000).MapEach(r.Invoke(0.5))), Math.Sqrt(8), 0.25);
        AssertInDelta(Skewness(D3.Range(10000).MapEach(r.Invoke(1))), 2, 0.1);
        AssertInDelta(Skewness(D3.Range(10000).MapEach(r.Invoke(2))), Math.Sqrt(2), 0.1);
        AssertInDelta(Skewness(D3.Range(10000).MapEach(r.Invoke(10))), Math.Sqrt(0.4), 0.05);
    }

    // it("randomGamma(k) returns random numbers with an excess kurtosis of 6 / k")
    [Fact]
    public void RandomGammaKReturnsRandomNumbersWithAnExcessKurtosisOf6OverK()
    {
        var r = D3.RandomGamma.Source(D3.RandomLcg(0.19568718910927974));
        AssertInDelta(Kurtosis(D3.Range(10000).MapEach(r.Invoke(0.1))), 60, 15);
        AssertInDelta(Kurtosis(D3.Range(10000).MapEach(r.Invoke(0.5))), 12, 3);
        AssertInDelta(Kurtosis(D3.Range(10000).MapEach(r.Invoke(1))), 6, 1.5);
        AssertInDelta(Kurtosis(D3.Range(10000).MapEach(r.Invoke(2))), 3, 1);
        AssertInDelta(Kurtosis(D3.Range(10000).MapEach(r.Invoke(10))), 0.6, 0.2);
    }

    // it("randomGamma(k, theta) returns random numbers with a mean of k * theta and a variance of k * theta^2")
    [Fact]
    public void RandomGammaKThetaReturnsRandomNumbersWithAMeanOfKThetaAndAVarianceOfKThetaSquared()
    {
        var r = D3.RandomGamma.Source(D3.RandomLcg(0.9608725416165995));
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(1, 2))), 2, 0.05);
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(2, 4))), 8, 0.2);
        AssertInDelta(D3.Deviation(D3.Range(10000).MapEach(r.Invoke(1, 2))), 2, 0.1);
        AssertInDelta(D3.Deviation(D3.Range(10000).MapEach(r.Invoke(2, 4))), Math.Sqrt(2) * 4, 0.1);
    }
}
