// Port of d3-shape/test/offset/expand-test.js
namespace D3Net.Tests;

public class ShapeOffsetExpandTest
{
    // it("stackOffsetExpand(series, order) expands to fill [0, 1]")
    [Fact]
    public void stackOffsetExpand_series_order_expands_to_fill_0_1()
    {
        var series = ShapeAssert.Series([
          [[0, 1], [0, 2], [0, 1]],
          [[0, 3], [0, 4], [0, 2]],
          [[0, 5], [0, 2], [0, 4]]
        ]);
        D3.StackOffsetExpand(series, D3.StackOrderNone(series));
        ShapeAssert.DeepEqual([
          [[0.0 / 9, 1.0 / 9], [0.0 / 8, 2.0 / 8], [0.0 / 7, 1.0 / 7]],
          [[1.0 / 9, 4.0 / 9], [2.0 / 8, 6.0 / 8], [1.0 / 7, 3.0 / 7]],
          [[4.0 / 9, 9.0 / 9], [6.0 / 8, 8.0 / 8], [3.0 / 7, 7.0 / 7]]
        ], ShapeAssert.ToArrays(series));
    }

    // it("stackOffsetExpand(series, order) treats NaN as zero")
    [Fact]
    public void stackOffsetExpand_series_order_treats_NaN_as_zero()
    {
        var series = ShapeAssert.Series([
          [[0, 1], [0,   2], [0, 1]],
          [[0, 3], [0, double.NaN], [0, 2]],
          [[0, 5], [0,   2], [0, 4]]
        ]);
        D3.StackOffsetExpand(series, D3.StackOrderNone(series));
        Assert.True(double.IsNaN(series[1][1][1]));
        // (JS replaces the double.NaN with double.NaN before deepStrictEqual; ShapeAssert.DeepEqual compares with Object.is, so double.NaN equals double.NaN)
        ShapeAssert.DeepEqual([
          [[0.0 / 9, 1.0 / 9], [0.0 / 4, 2.0 / 4], [0.0 / 7, 1.0 / 7]],
          [[1.0 / 9, 4.0 / 9], [2.0 / 4, double.NaN], [1.0 / 7, 3.0 / 7]],
          [[4.0 / 9, 9.0 / 9], [2.0 / 4, 4.0 / 4], [3.0 / 7, 7.0 / 7]]
        ], ShapeAssert.ToArrays(series));
    }

    // it("stackOffsetExpand(series, order) observes the specified order")
    [Fact]
    public void stackOffsetExpand_series_order_observes_the_specified_order()
    {
        var series = ShapeAssert.Series([
          [[0, 1], [0, 2], [0, 1]],
          [[0, 3], [0, 4], [0, 2]],
          [[0, 5], [0, 2], [0, 4]]
        ]);
        D3.StackOffsetExpand(series, D3.StackOrderReverse(series));
        ShapeAssert.DeepEqual([
          [[8.0 / 9, 9.0 / 9], [6.0 / 8, 8.0 / 8], [6.0 / 7, 7.0 / 7]],
          [[5.0 / 9, 8.0 / 9], [2.0 / 8, 6.0 / 8], [4.0 / 7, 6.0 / 7]],
          [[0.0 / 9, 5.0 / 9], [0.0 / 8, 2.0 / 8], [0.0 / 7, 4.0 / 7]]
        ], ShapeAssert.ToArrays(series));
    }
}
