// Port of d3-random/test/pareto-test.js
using static D3Net.Tests.RandomAsserts;

namespace D3Net.Tests;

public class RandomParetoTest
{
    private static double Ddeviation(double n) => Math.Sqrt(n / ((n - 1) * (n - 1) * (n - 2)));

    // it("randomPareto() returns randoms with specified mean")
    [Fact]
    public void RandomParetoReturnsRandomsWithSpecifiedMean()
    {
        var r = D3.RandomPareto.Source(D3.RandomLcg(0.6165632948194271));
        Assert.Equal(double.PositiveInfinity, D3.Mean(D3.Range(10000).MapEach(r.Invoke(0))));
        Assert.True(D3.Mean(D3.Range(10000).MapEach(r.Invoke(1))) > 8);
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(3))), 1.5, 0.4);
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(5))), 1.25, 0.1);
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(11))), 1.1, 0.1);
    }

    // it("randomPareto() returns randoms with specified deviation")
    [Fact]
    public void RandomParetoReturnsRandomsWithSpecifiedDeviation()
    {
        var r = D3.RandomPareto.Source(D3.RandomLcg(0.5733127851951378));
        Assert.True(double.IsNaN(D3.Deviation(D3.Range(10000).MapEach(r.Invoke(0))) ?? double.NaN)); // isNaN(undefined) is true too
        Assert.True(D3.Deviation(D3.Range(10000).MapEach(r.Invoke(1))) > 70);
        AssertInDelta(D3.Deviation(D3.Range(10000).MapEach(r.Invoke(3))), Ddeviation(3), 0.5);
        AssertInDelta(D3.Deviation(D3.Range(10000).MapEach(r.Invoke(5))), Ddeviation(5), 0.05);
        AssertInDelta(D3.Deviation(D3.Range(10000).MapEach(r.Invoke(11))), Ddeviation(11), 0.05);
    }

    // it("randomPareto(3) returns randoms with mean of 1.5 and deviation of 0.9")
    [Fact]
    public void RandomPareto3ReturnsRandomsWithMeanOf1Point5AndDeviationOf0Point9()
    {
        var r = D3.RandomPareto.Source(D3.RandomLcg(0.9341538627900958));
        AssertInDelta(D3.Deviation(D3.Range(10000).MapEach(r.Invoke(3))), 0.9, 0.2);
        AssertInDelta(D3.Mean(D3.Range(10000).MapEach(r.Invoke(3))), 1.5, 0.05);
    }
}
