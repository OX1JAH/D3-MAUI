// Port of d3-random/test/bates-test.js
using static D3Net.Tests.RandomAsserts;
using static D3Net.Tests.RandomStatistics;

namespace D3Net.Tests;

public class RandomBatesTest
{
    // it("randomBates(n) returns random numbers with a mean of one-half")
    [Fact]
    public void RandomBatesNReturnsRandomNumbersWithAMeanOfOneHalf()
    {
        var r = D3.RandomBates.Source(D3.RandomLcg(0.6351090615932817));
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(1))), 0.5, 0.05);
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(10))), 0.5, 0.05);
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(1.5))), 0.5, 0.05);
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(4.2))), 0.5, 0.05);
    }

    // it("randomBates(n) returns random numbers with a variance of 1 / (12 * n)")
    [Fact]
    public void RandomBatesNReturnsRandomNumbersWithAVarianceOf1Over12N()
    {
        var r = D3.RandomBates.Source(D3.RandomLcg(0.1284832084868286));
        AssertInDelta(D3.Variance(D3.Range(10000).MapEach(r.Invoke(1))), 1.0 / 12, 0.05);
        AssertInDelta(D3.Variance(D3.Range(10000).MapEach(r.Invoke(10))), 1.0 / 120, 0.05);
        AssertInDelta(D3.Variance(D3.Range(10000).MapEach(r.Invoke(1.5))), 1 / 18.0, 0.05);
        AssertInDelta(D3.Variance(D3.Range(10000).MapEach(r.Invoke(4.2))), 1 / 50.4, 0.05);
    }

    // it("randomBates(n) returns random numbers with a skewness of 0")
    [Fact]
    public void RandomBatesNReturnsRandomNumbersWithASkewnessOf0()
    {
        var r = D3.RandomBates.Source(D3.RandomLcg(0.051567609139606674));
        AssertInDelta(Skewness(D3.Range(10000).MapEach(r.Invoke(1))), 0, 0.05);
        AssertInDelta(Skewness(D3.Range(10000).MapEach(r.Invoke(10))), 0, 0.05);
        AssertInDelta(Skewness(D3.Range(10000).MapEach(r.Invoke(1.5))), 0, 0.05);
        AssertInDelta(Skewness(D3.Range(10000).MapEach(r.Invoke(4.2))), 0, 0.05);
    }

    // it("randomBates(n) returns random numbers with a kurtosis of -6 / (5 * n)")
    [Fact]
    public void RandomBatesNReturnsRandomNumbersWithAKurtosisOfMinus6Over5N()
    {
        var r = D3.RandomBates.Source(D3.RandomLcg(0.696913354780724));
        AssertInDelta(Kurtosis(D3.Range(10000).MapEach(r.Invoke(1))), -6.0 / 5, 0.05);
        AssertInDelta(Kurtosis(D3.Range(10000).MapEach(r.Invoke(10))), -6.0 / 50, 0.1);
        AssertInDelta(Kurtosis(D3.Range(10000).MapEach(r.Invoke(1.5))), -6 / 7.5, 0.05);
        AssertInDelta(Kurtosis(D3.Range(10000).MapEach(r.Invoke(4.2))), -6.0 / 21, 0.05);
    }

    // it("randomBates(0) is equivalent to randomUniform()")
    [Fact]
    public void RandomBates0IsEquivalentToRandomUniform()
    {
        var r = D3.RandomBates.Source(D3.RandomLcg(0.7717596603725383));
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(0))), 0.5, 0.05);
        AssertInDelta(D3.Variance(D3.Range(10000).MapEach(r.Invoke(0))), 1.0 / 12, 0.05);
        AssertInDelta(Skewness(D3.Range(10000).MapEach(r.Invoke(0))), 0, 0.05);
        AssertInDelta(Kurtosis(D3.Range(10000).MapEach(r.Invoke(0))), -6.0 / 5, 0.05);
    }
}
