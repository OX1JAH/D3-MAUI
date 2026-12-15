// Port of d3-shape/test/order/reverse-test.js
namespace D3Net.Tests;

public class ShapeOrderReverseTest
{
    // it("stackOrderReverse(series) returns [series.length - 1, series.length - 2, … 0]")
    [Fact]
    public void stackOrderReverse_series_returns_series_length_1_series_length_2_etc_0()
    {
        Assert.Equal([3, 2, 1, 0], D3.StackOrderReverse(new SeriesPoint[4][]));
    }
}
