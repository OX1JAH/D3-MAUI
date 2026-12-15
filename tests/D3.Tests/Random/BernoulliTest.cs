// Port of d3-random/test/bernoulli-test.js
using static D3Net.Tests.RandomAsserts;
using static D3Net.Tests.RandomStatistics;

namespace D3Net.Tests;

public class RandomBernoulliTest
{
    private static double Dmean(double p) => p;

    private static double Dvariance(double p) => p * (1 - p);

    private static double Skew(double p) => (1 - 2 * p) / Math.Sqrt(Dvariance(p));

    private static double Kurt(double p) => (6 * Js.Pow(p, 2) - 6 * p + 1) / (Dvariance(p));

    // it("randomBernoulli(p) returns random bernoulli distributed numbers with a mean of p")
    [Fact]
    public void RandomBernoulliPReturnsRandomBernoulliDistributedNumbersWithAMeanOfP()
    {
        var r = D3.RandomBernoulli.Source(D3.RandomLcg(0.48444190806583465));
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(1))), Dmean(1), Dvariance(1));
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(0.5))), Dmean(0.5), Dvariance(0.5));
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(0.25))), Dmean(0.25), Dvariance(0.25));
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(0))), Dmean(0), Dvariance(0));
    }

    // it("randomBernoulli(p) returns random bernoulli distributed numbers with a variance of p * (1 - p)")
    [Fact]
    public void RandomBernoulliPReturnsRandomBernoulliDistributedNumbersWithAVarianceOfPTimes1MinusP()
    {
        var r = D3.RandomBernoulli.Source(D3.RandomLcg(0.9781605192898934));
        AssertInDelta(D3.Variance(D3.Range(10000).MapEach(r.Invoke(1))), Dvariance(1), 0);
        AssertInDelta(D3.Variance(D3.Range(10000).MapEach(r.Invoke(0.5))), Dvariance(0.5), 0.05);
        AssertInDelta(D3.Variance(D3.Range(10000).MapEach(r.Invoke(0.25))), Dvariance(0.25), 0.05);
        AssertInDelta(D3.Variance(D3.Range(10000).MapEach(r.Invoke(0))), Dvariance(0), 0);
    }

    // it("randomBernoulli(p) returns random bernoulli distributed numbers with a skewness of (1 - 2 * p) / sqrt(p * (1 - p)).")
    [Fact]
    public void RandomBernoulliPReturnsRandomBernoulliDistributedNumbersWithASkewnessOf1Minus2POverSqrtPTimes1MinusP()
    {
        var r = D3.RandomBernoulli.Source(D3.RandomLcg(0.9776249148208429));
        AssertInDelta(Skewness(D3.Range(10000).MapEach(r.Invoke(0.5))), Skew(0.5), 0.08);
        AssertInDelta(Skewness(D3.Range(10000).MapEach(r.Invoke(0.25))), Skew(0.25), 0.05);
    }

    // it("randomBernoulli(p) returns random bernoulli distributed numbers with a kurtosis excess of (6 * p^2 - 6 * p - 1) / (p * (1 - p)).")
    [Fact]
    public void RandomBernoulliPReturnsRandomBernoulliDistributedNumbersWithAKurtosisExcessOf6P2Minus6PMinus1OverPTimes1MinusP()
    {
        var r = D3.RandomBernoulli.Source(D3.RandomLcg(0.8260973119979638));
        AssertInDelta(Kurtosis(D3.Range(10000).MapEach(r.Invoke(0.05))), Kurt(0.05), Kurt(0.05) * 0.2);
        AssertInDelta(Kurtosis(D3.Range(10000).MapEach(r.Invoke(0.10))), Kurt(0.10), Kurt(0.10) * 0.2);
        AssertInDelta(Kurtosis(D3.Range(10000).MapEach(r.Invoke(0.15))), Kurt(0.15), Kurt(0.15) * 0.2);
        AssertInDelta(Kurtosis(D3.Range(50000).MapEach(r.Invoke(0.20))), Kurt(0.20), Kurt(0.20) * 0.4);
    }
}
