// Port of d3-random/test/logistic-test.js
using static D3Net.Tests.RandomAsserts;
using static D3Net.Tests.RandomStatistics;

namespace D3Net.Tests;

public class RandomLogisticTest
{
    private static double Dvariance(double a, double b) => Js.Pow(Math.PI * b, 2) / 3;

    // it("randomLogistic(a, b) returns random numbers with a mean of a")
    [Fact]
    public void RandomLogisticABReturnsRandomNumbersWithAMeanOfA()
    {
        var r = D3.RandomLogistic.Source(D3.RandomLcg(0.8792712826844997));
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke())), 0, 0.05);
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(5))), 5, 0.05);
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(0, 4))), 0, 0.1);
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(1, 3))), 1, 0.1);
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(3, 1))), 3, 0.05);
    }

    // it("randomLogistic(a, b) returns random numbers with a variance of (b * pi)^2 / 3")
    [Fact]
    public void RandomLogisticABReturnsRandomNumbersWithAVarianceOfBPiSquaredOver3()
    {
        var r = D3.RandomLogistic.Source(D3.RandomLcg(0.5768515852192524));
        AssertInDelta(D3.Variance(D3.Range(10000).MapEach(r.Invoke())), Dvariance(0, 1), 0.2);
        AssertInDelta(D3.Variance(D3.Range(10000).MapEach(r.Invoke(5))), Dvariance(5, 1), 0.2);
        AssertInDelta(D3.Variance(D3.Range(10000).MapEach(r.Invoke(0, 4))), Dvariance(0, 4), 2);
        AssertInDelta(D3.Variance(D3.Range(10000).MapEach(r.Invoke(1, 3))), Dvariance(1, 3), 2);
        AssertInDelta(D3.Variance(D3.Range(10000).MapEach(r.Invoke(3, 1))), Dvariance(3, 1), 2);
    }

    // it("randomLogistic(a, b) returns random numbers with a skewness of zero")
    [Fact]
    public void RandomLogisticABReturnsRandomNumbersWithASkewnessOfZero()
    {
        var r = D3.RandomLogistic.Source(D3.RandomLcg(0.8835033777589203));
        AssertInDelta(Skewness(D3.Range(10000).MapEach(r.Invoke())), 0, 0.1);
        AssertInDelta(Skewness(D3.Range(10000).MapEach(r.Invoke(5))), 0, 0.1);
        AssertInDelta(Skewness(D3.Range(10000).MapEach(r.Invoke(0, 4))), 0, 0.1);
        AssertInDelta(Skewness(D3.Range(10000).MapEach(r.Invoke(1, 3))), 0, 0.1);
        AssertInDelta(Skewness(D3.Range(10000).MapEach(r.Invoke(3, 1))), 0, 0.1);
    }

    // it("randomLogistic(a, b) returns random numbers with an excess kurtosis of 1.2")
    [Fact]
    public void RandomLogisticABReturnsRandomNumbersWithAnExcessKurtosisOf1Point2()
    {
        var r = D3.RandomLogistic.Source(D3.RandomLcg(0.8738996292947383));
        AssertInDelta(Kurtosis(D3.Range(10000).MapEach(r.Invoke())), 1.2, 0.6);
        AssertInDelta(Kurtosis(D3.Range(10000).MapEach(r.Invoke(5))), 1.2, 0.6);
        AssertInDelta(Kurtosis(D3.Range(10000).MapEach(r.Invoke(0, 4))), 1.2, 0.6);
        AssertInDelta(Kurtosis(D3.Range(10000).MapEach(r.Invoke(1, 3))), 1.2, 0.6);
        AssertInDelta(Kurtosis(D3.Range(10000).MapEach(r.Invoke(3, 1))), 1.2, 0.6);
    }
}
