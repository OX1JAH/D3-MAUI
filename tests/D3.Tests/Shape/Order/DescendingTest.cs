// Port of d3-shape/test/order/descending-test.js
namespace D3Net.Tests;

public class ShapeOrderDescendingTest
{
    // it("stackOrderDescending(series) returns an order by sum")
    [Fact]
    public void stackOrderDescending_series_returns_an_order_by_sum()
    {
        Assert.Equal([1, 0, 2], D3.StackOrderDescending(ShapeAssert.Series([
          [[0, 1], [0, 2], [0, 3]],
          [[0, 2], [0, 3], [0, 4]],
          [[0, 0], [0, 1], [0, 2]]
        ])));
    }

    // it("stackOrderDescending(series) treats NaN values as zero")
    [Fact]
    public void stackOrderDescending_series_treats_NaN_values_as_zero()
    {
        Assert.Equal([1, 0, 2], D3.StackOrderDescending(ShapeAssert.Series([
          [[0, 1], [0, 2], [0, 3], [0, double.NaN]],
          [[0, 2], [0, 3], [0, 4], [0, double.NaN]],
          [[0, 0], [0, 1], [0, 2], [0, double.NaN]]
        ])));
    }
}
