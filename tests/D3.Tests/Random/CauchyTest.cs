// Port of d3-random/test/cauchy-test.js
using static D3Net.Tests.RandomAsserts;

namespace D3Net.Tests;

// Since the Cauchy distribution is "pathological" in that no integral moments exist,
// we simply test for the median, equivalent to the location parameter.
public class RandomCauchyTest
{
    // it("randomCauchy(a, b) returns random numbers with a median of a")
    [Fact]
    public void RandomCauchyABReturnsRandomNumbersWithAMedianOfA()
    {
        var r = D3.RandomCauchy.Source(D3.RandomLcg(0.42));
        AssertInDelta(D3.Median(D3.Range(10000).MapEach(r.Invoke())), 0, 0.05);
        AssertInDelta(D3.Median(D3.Range(10000).MapEach(r.Invoke(5))), 5, 0.05);
        AssertInDelta(D3.Median(D3.Range(10000).MapEach(r.Invoke(0, 4))), 0, 0.1);
        AssertInDelta(D3.Median(D3.Range(10000).MapEach(r.Invoke(1, 3))), 1, 0.1);
        AssertInDelta(D3.Median(D3.Range(10000).MapEach(r.Invoke(3, 1))), 3, 0.05);
    }
}
