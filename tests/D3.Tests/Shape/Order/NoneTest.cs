// Port of d3-shape/test/order/none-test.js
namespace D3Net.Tests;

public class ShapeOrderNoneTest
{
    // it("stackOrderNone(series) returns [0, 1, … series.length - 1]")
    [Fact]
    public void stackOrderNone_series_returns_0_1_etc_series_length_1()
    {
        Assert.Equal([0, 1, 2, 3], D3.StackOrderNone(new SeriesPoint[4][]));
    }
}
