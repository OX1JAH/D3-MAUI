// Port of d3-random/test/beta-test.js
using static D3Net.Tests.RandomAsserts;

namespace D3Net.Tests;

public class RandomBetaTest
{
    private static double Dmean(double alpha, double beta) => alpha / (alpha + beta);

    private static double Dvariance(double alpha, double beta) => (alpha * beta) / Js.Pow(alpha + beta, 2) / (alpha + beta + 1);

    // it("randomBeta(alpha, beta) returns random numbers with a mean of alpha / (alpha + beta)")
    [Fact]
    public void RandomBetaAlphaBetaReturnsRandomNumbersWithAMeanOfAlphaOverAlphaPlusBeta()
    {
        var r = D3.RandomBeta.Source(D3.RandomLcg(0.8275880644751501));
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(1, 1))), Dmean(1, 1), 0.05);
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(1, 2))), Dmean(1, 2), 0.05);
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(2, 1))), Dmean(2, 1), 0.05);
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(3, 4))), Dmean(3, 4), 0.05);
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(0.5, 0.5))), Dmean(0.5, 0.5), 0.05);
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(2.7, 0.3))), Dmean(2.7, 0.3), 0.05);
    }

    // it("randomBeta(alpha, beta) returns random numbers with a variance of (alpha * beta) / (alpha + beta)^2 / (alpha + beta + 1)")
    [Fact]
    public void RandomBetaAlphaBetaReturnsRandomNumbersWithAVarianceOfAlphaBetaOverAlphaPlusBetaSquaredOverAlphaPlusBetaPlus1()
    {
        var r = D3.RandomBeta.Source(D3.RandomLcg(0.8272345925494458));
        AssertInDelta(D3.Variance(D3.Range(10000).MapEach(r.Invoke(1, 1))), Dvariance(1, 1), 0.05);
        AssertInDelta(D3.Variance(D3.Range(10000).MapEach(r.Invoke(1, 2))), Dvariance(1, 2), 0.05);
        AssertInDelta(D3.Variance(D3.Range(10000).MapEach(r.Invoke(2, 1))), Dvariance(2, 1), 0.05);
        AssertInDelta(D3.Variance(D3.Range(10000).MapEach(r.Invoke(3, 4))), Dvariance(3, 4), 0.05);
        AssertInDelta(D3.Variance(D3.Range(10000).MapEach(r.Invoke(0.5, 0.5))), Dvariance(0.5, 0.5), 0.05);
        AssertInDelta(D3.Variance(D3.Range(10000).MapEach(r.Invoke(2.7, 0.3))), Dvariance(2.7, 0.3), 0.05);
    }
}
