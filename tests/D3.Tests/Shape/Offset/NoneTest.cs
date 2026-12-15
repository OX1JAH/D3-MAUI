// Port of d3-shape/test/offset/none-test.js
namespace D3Net.Tests;

public class ShapeOffsetNoneTest
{
    // it("stackOffsetNone(series, order) stacks upon the first layer’s existing positions")
    [Fact]
    public void stackOffsetNone_series_order_stacks_upon_the_first_layer_s_existing_positions()
    {
        var series = ShapeAssert.Series([
          [[1, 2], [2, 4], [3, 4]],
          [[0, 3], [0, 4], [0, 2]],
          [[0, 5], [0, 2], [0, 4]]
        ]);
        D3.StackOffsetNone(series, D3.StackOrderNone(series));
        ShapeAssert.DeepEqual([
          [[1,  2], [2,  4], [3,  4]],
          [[2,  5], [4,  8], [4,  6]],
          [[5, 10], [8, 10], [6, 10]]
        ], ShapeAssert.ToArrays(series));
    }

    // it("stackOffsetNone(series, order) treats NaN as zero")
    [Fact]
    public void stackOffsetNone_series_order_treats_NaN_as_zero()
    {
        var series = ShapeAssert.Series([
          [[0, 1], [0,   2], [0, 1]],
          [[0, 3], [0, double.NaN], [0, 2]],
          [[0, 5], [0,   2], [0, 4]]
        ]);
        D3.StackOffsetNone(series, D3.StackOrderNone(series));
        Assert.True(double.IsNaN(series[1][1][1]));
        // (JS replaces the double.NaN with double.NaN before deepStrictEqual; ShapeAssert.DeepEqual compares with Object.is, so double.NaN equals double.NaN)
        ShapeAssert.DeepEqual([
          [[0, 1], [0,     2], [0, 1]],
          [[1, 4], [2, double.NaN], [1, 3]],
          [[4, 9], [2,     4], [3, 7]]
        ], ShapeAssert.ToArrays(series));
    }

    // it("stackOffsetNone(series, order) observes the specified order")
    [Fact]
    public void stackOffsetNone_series_order_observes_the_specified_order()
    {
        var series = ShapeAssert.Series([
          [[0, 1], [0, 2], [0, 1]],
          [[0, 3], [0, 4], [0, 2]],
          [[0, 5], [0, 2], [0, 4]]
        ]);
        D3.StackOffsetNone(series, D3.StackOrderReverse(series));
        ShapeAssert.DeepEqual([
          [[8, 9], [6, 8], [6, 7]],
          [[5, 8], [2, 6], [4, 6]],
          [[0, 5], [0, 2], [0, 4]]
        ], ShapeAssert.ToArrays(series));
    }
}
