// Port of d3-shape/test/order/insideOut-test.js
namespace D3Net.Tests;

public class ShapeOrderInsideOutTest
{
    // it("stackOrderInsideOut(series) returns an order by appearance")
    [Fact]
    public void stackOrderInsideOut_series_returns_an_order_by_appearance()
    {
        Assert.Equal([2, 3, 6, 5, 4, 1, 0], D3.StackOrderInsideOut(ShapeAssert.Series([
          [[0, 0], [0, 0], [0, 0], [0, 0], [0, 0], [0, 0], [0, 1]],
          [[0, 0], [0, 0], [0, 0], [0, 0], [0, 0], [0, 2], [0, 0]],
          [[0, 0], [0, 0], [0, 0], [0, 0], [0, 3], [0, 0], [0, 0]],
          [[0, 0], [0, 0], [0, 0], [0, 4], [0, 0], [0, 0], [0, 0]],
          [[0, 0], [0, 0], [0, 5], [0, 0], [0, 0], [0, 0], [0, 0]],
          [[0, 0], [0, 6], [0, 0], [0, 0], [0, 0], [0, 0], [0, 0]],
          [[0, 7], [0, 0], [0, 0], [0, 0], [0, 0], [0, 0], [0, 0]]
        ])));
    }

    // it("stackOrderInsideOut(series) treats NaN values as zero")
    [Fact]
    public void stackOrderInsideOut_series_treats_NaN_values_as_zero()
    {
        Assert.Equal([2, 3, 6, 5, 4, 1, 0], D3.StackOrderInsideOut(ShapeAssert.Series([
          [[0, 0], [0, double.NaN], [0, 0], [0, 0], [0, 0], [0, 0], [0, 1]],
          [[0, 0], [0, 0], [0, double.NaN], [0, 0], [0, 0], [0, 2], [0, 0]],
          [[0, 0], [0, 0], [0, 0], [0, 0], [0, 3], [0, 0], [0, 0]],
          [[0, 0], [0, 0], [0, 0], [0, 4], [0, double.NaN], [0, 0], [0, 0]],
          [[0, 0], [0, 0], [0, 5], [0, 0], [0, 0], [0, double.NaN], [0, 0]],
          [[0, double.NaN], [0, 6], [0, 0], [0, double.NaN], [0, 0], [0, 0], [0, 0]],
          [[0, 7], [0, double.NaN], [0, 0], [0, 0], [0, 0], [0, 0], [0, 0]]
        ])));
    }
}
