// Port of d3-random/test/geometric-test.js
using static D3Net.Tests.RandomAsserts;
using static D3Net.Tests.RandomStatistics;

namespace D3Net.Tests;

public class RandomGeometricTest
{
    private static double Dmean(double p) => 1 / p;

    private static double Dvariance(double p) => (1 - p) / Js.Pow(p, 2);

    private static double Skew(double p) => (2 - p) / Math.Sqrt(1 - p);

    private static double Kurt(double p) => (Js.Pow(p, 2) - 6 * p + 6) / (1 - p);

    // it("randomGeometric(p) returns random geometrically distributed numbers with a mean of 1 / p.")
    [Fact]
    public void RandomGeometricPReturnsRandomGeometricallyDistributedNumbersWithAMeanOf1OverP()
    {
        var r = D3.RandomGeometric.Source(D3.RandomLcg(0.7687729138471455));
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(1))), Dmean(1), Dvariance(1));
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(0.5))), Dmean(0.5), Dvariance(0.5));
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(0.25))), Dmean(0.25), Dvariance(0.25));
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(0.125))), Dmean(0.125), Dvariance(0.125));
    }

    // it("randomGeometric(p) returns random geometrically distributed numbers with a dvariance of (1 - p) / p^2.")
    [Fact]
    public void RandomGeometricPReturnsRandomGeometricallyDistributedNumbersWithADvarianceOf1MinusPOverPSquared()
    {
        var r = D3.RandomGeometric.Source(D3.RandomLcg(0.7194220774328326));
        AssertInDelta(D3.Variance(D3.Range(10000).MapEach(r.Invoke(1))), Dvariance(1), Dvariance(1) * 0.05);
        AssertInDelta(D3.Variance(D3.Range(10000).MapEach(r.Invoke(0.5))), Dvariance(0.5), Dvariance(0.5) * 0.05);
        AssertInDelta(D3.Variance(D3.Range(10000).MapEach(r.Invoke(0.25))), Dvariance(0.25), Dvariance(0.25) * 0.05);
        AssertInDelta(D3.Variance(D3.Range(10000).MapEach(r.Invoke(0.125))), Dvariance(0.125), Dvariance(0.125) * 0.05);
    }

    // it("randomGeometric(p) returns random geometrically distributed numbers with a skewness of (2 - p) / sqrt(1 - p).")
    [Fact]
    public void RandomGeometricPReturnsRandomGeometricallyDistributedNumbersWithASkewnessOf2MinusPOverSqrt1MinusP()
    {
        var r = D3.RandomGeometric.Source(D3.RandomLcg(0.016030992648006448));
        AssertInDelta(Skewness(D3.Range(10000).MapEach(r.Invoke(0.5))), Skew(0.5), 0.05 * Skew(0.5));
        AssertInDelta(Skewness(D3.Range(10000).MapEach(r.Invoke(0.25))), Skew(0.25), 0.05 * Skew(0.25));
        AssertInDelta(Skewness(D3.Range(10000).MapEach(r.Invoke(0.125))), Skew(0.125), 0.1 * Skew(0.125));
    }

    // it("randomGeometric(p) returns random geometrically distributed numbers with a kurtosis excess of (p^2 - 6 * p + 6) / (1 - p).")
    [Fact]
    public void RandomGeometricPReturnsRandomGeometricallyDistributedNumbersWithAKurtosisExcessOfP2Minus6PPlus6Over1MinusP()
    {
        var r = D3.RandomGeometric.Source(D3.RandomLcg(0.4039802168183795));
        AssertInDelta(Kurtosis(D3.Range(20000).MapEach(r.Invoke(0.5))), Kurt(0.5), 0.2 * Kurt(0.5));
        AssertInDelta(Kurtosis(D3.Range(20000).MapEach(r.Invoke(0.25))), Kurt(0.25), 0.3 * Kurt(0.25));
        AssertInDelta(Kurtosis(D3.Range(20000).MapEach(r.Invoke(0.125))), Kurt(0.125), 0.3 * Kurt(0.125));
    }
}
