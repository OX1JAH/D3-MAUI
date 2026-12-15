// Port of d3-random/test/exponential-test.js
using static D3Net.Tests.RandomAsserts;

namespace D3Net.Tests;

public class RandomExponentialTest
{
    // it("randomExponential(lambda) returns random exponentially distributed numbers with a mean of 1/lambda.")
    [Fact]
    public void RandomExponentialLambdaReturnsRandomExponentiallyDistributedNumbersWithAMeanOf1OverLambda()
    {
        var r = D3.RandomExponential.Source(D3.RandomLcg(0.42));
        const double period = 20;
        const double lambda = 1 / period; // average rate (e.g. 1 per 20 minutes)
        var times = D3.Range(10000).MapEach(r.Invoke(lambda));

        AssertInDelta(D3.Mean(times), period, period * 0.05);

        // Test cumulative distribution in intervals of 10.
        foreach (var elapsed in D3.Range(10, 100, 10))
        {
            var within = times.Where(t => t <= elapsed).ToArray();
            var expected = 1 - Js.Exp(-elapsed * lambda);
            AssertInDelta((double)within.Length / times.Length, expected, expected * 0.02);
        }
    }
}
