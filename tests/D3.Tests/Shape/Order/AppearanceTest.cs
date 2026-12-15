// Port of d3-shape/test/order/appearance-test.js
namespace D3Net.Tests;

public class ShapeOrderAppearanceTest
{
    // it("stackOrderAppearance(series) returns an order by appearance")
    [Fact]
    public void stackOrderAppearance_series_returns_an_order_by_appearance()
    {
        Assert.Equal([1, 2, 0], D3.StackOrderAppearance(ShapeAssert.Series([
          [[0, 0], [0, 0], [0, 1]],
          [[0, 3], [0, 2], [0, 0]],
          [[0, 0], [0, 4], [0, 0]]
        ])));
    }

    // it("stackOrderAppearance(series) treats NaN values as zero")
    [Fact]
    public void stackOrderAppearance_series_treats_NaN_values_as_zero()
    {
        Assert.Equal([1, 2, 0], D3.StackOrderAppearance(ShapeAssert.Series([
          [[0, double.NaN], [0, double.NaN], [0, 1]],
          [[0, 3], [0, 2], [0, double.NaN]],
          [[0, double.NaN], [0, 4], [0, double.NaN]]
        ])));
    }
}
