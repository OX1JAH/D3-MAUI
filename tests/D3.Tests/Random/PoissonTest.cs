// Port of d3-random/test/poisson-test.js
using static D3Net.Tests.RandomAsserts;
using static D3Net.Tests.RandomStatistics;

namespace D3Net.Tests;

// Ten times the default number of samples are taken for the lambda = 0.001 tests,
// since otherwise the very small expected number of non-zero samples would
// wildly influence summary statistics.
public class RandomPoissonTest
{
    // it("randomPoisson(lambda) returns random numbers with a mean of lambda")
    [Fact]
    public void RandomPoissonLambdaReturnsRandomNumbersWithAMeanOfLambda()
    {
        var r = D3.RandomPoisson.Source(D3.RandomLcg(0.48758044703454373));
        AssertInDelta(D3.Mean(D3.Range(100000).MapEach(r.Invoke(0.001))), 0.001, 0.0005);
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(0.1))), 0.1, 0.01);
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(0.5))), 0.5, 0.05);
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(1))), 1, 0.05);
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(2))), 2, 0.1);
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(10))), 10, 0.5);
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(1000))), 1000, 20);
    }

    // it("randomPoisson(lambda) returns random numbers with a variance of lambda")
    [Fact]
    public void RandomPoissonLambdaReturnsRandomNumbersWithAVarianceOfLambda()
    {
        var r = D3.RandomPoisson.Source(D3.RandomLcg(0.4777559867161436));
        AssertInDelta(D3.Variance(D3.Range(100000).MapEach(r.Invoke(0.001))), 0.001, 0.0005);
        AssertInDelta(D3.Variance(D3.Range(10000).MapEach(r.Invoke(0.1))), 0.1, 0.01);
        AssertInDelta(D3.Variance(D3.Range(10000).MapEach(r.Invoke(0.5))), 0.5, 0.05);
        AssertInDelta(D3.Variance(D3.Range(10000).MapEach(r.Invoke(1))), 1, 0.05);
        AssertInDelta(D3.Variance(D3.Range(10000).MapEach(r.Invoke(2))), 2, 0.1);
        AssertInDelta(D3.Variance(D3.Range(10000).MapEach(r.Invoke(10))), 10, 0.5);
        AssertInDelta(D3.Variance(D3.Range(10000).MapEach(r.Invoke(1000))), 1000, 20);
    }

    // it("randomPoisson(lambda) returns random numbers with a skewness of 1 / sqrt(lambda)")
    [Fact]
    public void RandomPoissonLambdaReturnsRandomNumbersWithASkewnessOf1OverSqrtLambda()
    {
        var r = D3.RandomPoisson.Source(D3.RandomLcg(0.09357670133206075));
        AssertInDelta(Skewness(D3.Range(100000).MapEach(r.Invoke(0.001))), 31.6, 5);
        AssertInDelta(Skewness(D3.Range(10000).MapEach(r.Invoke(0.1))), 3.16, 0.2);
        AssertInDelta(Skewness(D3.Range(10000).MapEach(r.Invoke(0.5))), 1.414, 0.1);
        AssertInDelta(Skewness(D3.Range(10000).MapEach(r.Invoke(1))), 1, 0.1);
        AssertInDelta(Skewness(D3.Range(10000).MapEach(r.Invoke(2))), 0.707, 0.05);
        AssertInDelta(Skewness(D3.Range(10000).MapEach(r.Invoke(10))), 0.316, 0.05);
        AssertInDelta(Skewness(D3.Range(10000).MapEach(r.Invoke(1000))), 0.0316, 0.05);
    }

    // it("randomPoisson(lambda) returns random numbers with a kurtosis excess of 1 / lambda")
    [Fact]
    public void RandomPoissonLambdaReturnsRandomNumbersWithAKurtosisExcessOf1OverLambda()
    {
        var r = D3.RandomPoisson.Source(D3.RandomLcg(0.3299530136090847));
        AssertInDelta(Kurtosis(D3.Range(100000).MapEach(r.Invoke(0.001))), 1000, 200);
        AssertInDelta(Kurtosis(D3.Range(10000).MapEach(r.Invoke(0.1))), 10, 2);
        AssertInDelta(Kurtosis(D3.Range(10000).MapEach(r.Invoke(0.5))), 2, 0.5);
        AssertInDelta(Kurtosis(D3.Range(10000).MapEach(r.Invoke(1))), 1, 0.5);
        AssertInDelta(Kurtosis(D3.Range(10000).MapEach(r.Invoke(2))), 0.5, 0.2);
        AssertInDelta(Kurtosis(D3.Range(10000).MapEach(r.Invoke(10))), 0.1, 0.1);
        AssertInDelta(Kurtosis(D3.Range(10000).MapEach(r.Invoke(1000))), 0.001, 0.1);
    }
}
