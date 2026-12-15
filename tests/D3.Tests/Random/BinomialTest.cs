// Port of d3-random/test/binomial-test.js
using static D3Net.Tests.RandomAsserts;
using static D3Net.Tests.RandomStatistics;

namespace D3Net.Tests;

public class RandomBinomialTest
{
    private static double Dmean(double n, double p) => n * p;

    private static double Dvariance(double n, double p) => n * p * (1 - p);

    private static double Skew(double n, double p) => (1 - 2 * p) / Math.Sqrt(Dvariance(n, p));

    private static double Kurt(double n, double p) => (6 * Js.Pow(p, 2) - 6 * p + 1) / (Dvariance(n, p));

    // it("randomBinomial(n, p) returns random binomial distributed numbers with a mean of n * p")
    [Fact]
    public void RandomBinomialNPReturnsRandomBinomialDistributedNumbersWithAMeanOfNTimesP()
    {
        var r = D3.RandomBinomial.Source(D3.RandomLcg(0.3994478770613372));
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(100, 1))), Dmean(100, 1), Dvariance(100, 1));
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(100, 0.5))), Dmean(100, 0.5), Dvariance(100, 0.5));
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(100, 0.25))), Dmean(100, 0.25), Dvariance(100, 0.25));
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(100, 0))), Dmean(100, 0), Dvariance(100, 0));
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(0, 0))), Dmean(0, 0), Dvariance(0, 0));
    }

    // it("randomBinomial(n, p) returns random binomial distributed numbers with a variance of n * p * (1 - p)")
    [Fact]
    public void RandomBinomialNPReturnsRandomBinomialDistributedNumbersWithAVarianceOfNTimesPTimes1MinusP()
    {
        var r = D3.RandomBinomial.Source(D3.RandomLcg(0.7214876234380256));
        AssertInDelta(D3.Variance(D3.Range(10000).MapEach(r.Invoke(100, 1))), Dvariance(100, 1), 0);
        AssertInDelta(D3.Variance(D3.Range(10000).MapEach(r.Invoke(100, 0.5))), Dvariance(100, 0.5), 0.5);
        AssertInDelta(D3.Variance(D3.Range(10000).MapEach(r.Invoke(100, 0.25))), Dvariance(100, 0.25), 1);
        AssertInDelta(D3.Variance(D3.Range(10000).MapEach(r.Invoke(100, 0))), Dvariance(100, 0), 0);
        AssertInDelta(D3.Variance(D3.Range(10000).MapEach(r.Invoke(0, 0))), Dvariance(0, 0), 0);
    }

    // it("randomBinomial(n, p) returns random binomial distributed numbers with a skewness of (1 - 2 * p) / sqrt(n * p * (1 - p))")
    [Fact]
    public void RandomBinomialNPReturnsRandomBinomialDistributedNumbersWithASkewnessOf1Minus2POverSqrtNTimesPTimes1MinusP()
    {
        var r = D3.RandomBinomial.Source(D3.RandomLcg(0.0646181509291679));
        AssertInDelta(Skewness(D3.Range(10000).MapEach(r.Invoke(100, 0.05))), Skew(100, 0.05), 0.05);
        AssertInDelta(Skewness(D3.Range(10000).MapEach(r.Invoke(100, 0.10))), Skew(100, 0.10), 0.05);
        AssertInDelta(Skewness(D3.Range(10000).MapEach(r.Invoke(100, 0.15))), Skew(100, 0.15), 0.05);
        AssertInDelta(Skewness(D3.Range(10000).MapEach(r.Invoke(100, 0.20))), Skew(100, 0.20), 0.05);
        AssertInDelta(Skewness(D3.Range(10000).MapEach(r.Invoke(100, 0.25))), Skew(100, 0.25), 0.05);
        AssertInDelta(Skewness(D3.Range(10000).MapEach(r.Invoke(100, 0.30))), Skew(100, 0.30), 0.05);
        AssertInDelta(Skewness(D3.Range(10000).MapEach(r.Invoke(100, 0.35))), Skew(100, 0.35), 0.05);
        AssertInDelta(Skewness(D3.Range(10000).MapEach(r.Invoke(100, 0.40))), Skew(100, 0.40), 0.05);
        AssertInDelta(Skewness(D3.Range(10000).MapEach(r.Invoke(100, 0.45))), Skew(100, 0.45), 0.05);
    }

    // it("randomBinomial(n, p) returns random binomial distributed numbers with a kurtosis excess of (6 * p^2 - 6 * p - 1) / (n * p * (1 - p))")
    [Fact]
    public void RandomBinomialNPReturnsRandomBinomialDistributedNumbersWithAKurtosisExcessOf6P2Minus6PMinus1OverNTimesPTimes1MinusP()
    {
        var r = D3.RandomBinomial.Source(D3.RandomLcg(0.6451552018202751));
        AssertInDelta(Kurtosis(D3.Range(10000).MapEach(r.Invoke(100, 0.05))), Kurt(100, 0.05), 0.2);
        AssertInDelta(Kurtosis(D3.Range(10000).MapEach(r.Invoke(100, 0.10))), Kurt(100, 0.10), 0.1);
        AssertInDelta(Kurtosis(D3.Range(10000).MapEach(r.Invoke(100, 0.15))), Kurt(100, 0.15), 0.1);
        AssertInDelta(Kurtosis(D3.Range(10000).MapEach(r.Invoke(100, 0.20))), Kurt(100, 0.20), 0.1);
        AssertInDelta(Kurtosis(D3.Range(10000).MapEach(r.Invoke(100, 0.25))), Kurt(100, 0.25), 0.1);
        AssertInDelta(Kurtosis(D3.Range(10000).MapEach(r.Invoke(100, 0.30))), Kurt(100, 0.30), 0.1);
        AssertInDelta(Kurtosis(D3.Range(10000).MapEach(r.Invoke(100, 0.35))), Kurt(100, 0.35), 0.1);
        AssertInDelta(Kurtosis(D3.Range(10000).MapEach(r.Invoke(100, 0.40))), Kurt(100, 0.40), 0.1);
        AssertInDelta(Kurtosis(D3.Range(10000).MapEach(r.Invoke(100, 0.45))), Kurt(100, 0.45), 0.05);
    }
}
