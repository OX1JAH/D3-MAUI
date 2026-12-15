// Port of d3-array/test/quickselect-test.js
namespace D3Net.Tests;

public class QuickselectTest
{
    // it("quickselect(array, k) does nothing if k is not a number")
    [Fact]
    public void QuickselectArrayKDoesNothingIfKIsNotANumber()
    {
        var array = new double[] { 3, 1, 2 };
        Assert.Same(array, D3.Quickselect(array, double.NaN)); // quickselect(array): k is undefined
        ArrayAssert.DeepStrictEqual(new double[] { 3, 1, 2 }, array);
        Assert.Same(array, D3.Quickselect(array, double.NaN));
        ArrayAssert.DeepStrictEqual(new double[] { 3, 1, 2 }, array);
        Assert.Same(array, D3.Quickselect(array, Js.ToNumber("no")));
        ArrayAssert.DeepStrictEqual(new double[] { 3, 1, 2 }, array);
        Assert.Same(array, D3.Quickselect(array, double.NaN)); // undefined
        ArrayAssert.DeepStrictEqual(new double[] { 3, 1, 2 }, array);
        Assert.Same(array, D3.Quickselect(array, Js.ToNumber((object?)null))); // null is coerced to zero
        ArrayAssert.DeepStrictEqual(new double[] { 1, 2, 3 }, array);
    }

    // it("quickselect(array, k) does nothing if k is less than left")
    [Fact]
    public void QuickselectArrayKDoesNothingIfKIsLessThanLeft()
    {
        var array = new double[] { 3, 1, 2 };
        Assert.Same(array, D3.Quickselect(array, -1));
        ArrayAssert.DeepStrictEqual(new double[] { 3, 1, 2 }, array);
        Assert.Same(array, D3.Quickselect(array, -0.5));
        ArrayAssert.DeepStrictEqual(new double[] { 3, 1, 2 }, array);
    }

    // it("quickselect(array, k) does nothing if k is greater than right")
    [Fact]
    public void QuickselectArrayKDoesNothingIfKIsGreaterThanRight()
    {
        var array = new double[] { 3, 1, 2 };
        Assert.Same(array, D3.Quickselect(array, 3));
        ArrayAssert.DeepStrictEqual(new double[] { 3, 1, 2 }, array);
        Assert.Same(array, D3.Quickselect(array, 3.4));
        ArrayAssert.DeepStrictEqual(new double[] { 3, 1, 2 }, array);
    }

    // it("quickselect(array, k) implicitly floors k, left, and right")
    [Fact]
    public void QuickselectArrayKImplicitlyFloorsKLeftAndRight()
    {
        ArrayAssert.DeepStrictEqual(new double[] { 1, 2, 3 }, D3.Quickselect(new double[] { 3, 1, 2 }, 0.5));
        ArrayAssert.DeepStrictEqual(new double[] { 3, 1, 2, 4, 5 }, D3.Quickselect(new double[] { 3, 1, 2, 5, 4 }, 4.1));
        ArrayAssert.DeepStrictEqual(new double[] { 1, 2, 3 }, D3.Quickselect(new double[] { 3, 1, 2 }, 0, 0.5));
        ArrayAssert.DeepStrictEqual(new double[] { 1, 2, 3 }, D3.Quickselect(new double[] { 3, 1, 2 }, 0, 0, 2.5));
    }
}
