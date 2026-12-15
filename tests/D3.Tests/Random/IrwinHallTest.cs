// Port of d3-random/test/irwinHall-test.js
using static D3Net.Tests.RandomAsserts;
using static D3Net.Tests.RandomStatistics;

namespace D3Net.Tests;

public class RandomIrwinHallTest
{
    // it("randomIrwinHall(n) returns random numbers with a mean of n / 2")
    [Fact]
    public void RandomIrwinHallNReturnsRandomNumbersWithAMeanOfNOver2()
    {
        var r = D3.RandomIrwinHall.Source(D3.RandomLcg(0.028699383123896194));
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(1))), 1.0 / 2, 0.05);
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(10))), 10.0 / 2, 0.05);
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(1.5))), 1.5 / 2, 0.05);
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(4.2))), 4.2 / 2, 0.05);
    }

    // it("randomIrwinHall(n) returns random numbers with a variance of n / 12")
    [Fact]
    public void RandomIrwinHallNReturnsRandomNumbersWithAVarianceOfNOver12()
    {
        var r = D3.RandomIrwinHall.Source(D3.RandomLcg(0.1515471143624345));
        AssertInDelta(D3.Variance(D3.Range(10000).MapEach(r.Invoke(1))), 1.0 / 12, 0.05);
        AssertInDelta(D3.Variance(D3.Range(10000).MapEach(r.Invoke(10))), 10.0 / 12, 0.05);
        AssertInDelta(D3.Variance(D3.Range(10000).MapEach(r.Invoke(1.5))), 1.5 / 12, 0.05);
        AssertInDelta(D3.Variance(D3.Range(10000).MapEach(r.Invoke(4.2))), 4.2 / 12, 0.05);
    }

    // it("randomIrwinHall(n) returns random numbers with a skewness of 0")
    [Fact]
    public void RandomIrwinHallNReturnsRandomNumbersWithASkewnessOf0()
    {
        var r = D3.RandomIrwinHall.Source(D3.RandomLcg(0.47334122849782845));
        AssertInDelta(Skewness(D3.Range(10000).MapEach(r.Invoke(1))), 0, 0.05);
        AssertInDelta(Skewness(D3.Range(10000).MapEach(r.Invoke(10))), 0, 0.05);
        AssertInDelta(Skewness(D3.Range(10000).MapEach(r.Invoke(1.5))), 0, 0.05);
        AssertInDelta(Skewness(D3.Range(10000).MapEach(r.Invoke(4.2))), 0, 0.05);
    }

    // it("randomIrwinHall(n) returns random numbers with a kurtosis of -6 / (5 * n)")
    [Fact]
    public void RandomIrwinHallNReturnsRandomNumbersWithAKurtosisOfMinus6Over5N()
    {
        var r = D3.RandomIrwinHall.Source(D3.RandomLcg(0.8217913599574529));
        AssertInDelta(Kurtosis(D3.Range(10000).MapEach(r.Invoke(1))), -6.0 / 5, 0.1);
        AssertInDelta(Kurtosis(D3.Range(10000).MapEach(r.Invoke(10))), -6.0 / 50, 0.1);
        AssertInDelta(Kurtosis(D3.Range(10000).MapEach(r.Invoke(1.5))), -6 / 7.5, 0.05);
        AssertInDelta(Kurtosis(D3.Range(10000).MapEach(r.Invoke(4.2))), -6.0 / 21, 0.05);
    }
}
