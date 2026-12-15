// Port of d3-shape/test/order/ascending-test.js
namespace D3Net.Tests;

public class ShapeOrderAscendingTest
{
    // it("stackOrderAscending(series) returns an order by sum")
    [Fact]
    public void stackOrderAscending_series_returns_an_order_by_sum()
    {
        Assert.Equal([2, 0, 1], D3.StackOrderAscending(ShapeAssert.Series([
          [[0, 1], [0, 2], [0, 3]],
          [[0, 2], [0, 3], [0, 4]],
          [[0, 0], [0, 1], [0, 2]]
        ])));
    }

    // it("stackOrderAscending(series) treats NaN values as zero")
    [Fact]
    public void stackOrderAscending_series_treats_NaN_values_as_zero()
    {
        Assert.Equal([2, 0, 1], D3.StackOrderAscending(ShapeAssert.Series([
          [[0, 1], [0, 2], [0, double.NaN], [0, 3]],
          [[0, 2], [0, 3], [0, double.NaN], [0, 4]],
          [[0, 0], [0, 1], [0, double.NaN], [0, 2]]
        ])));
    }
}
