// Port of d3-array/test/threshold/scott-test.js
namespace D3Net.Tests;

public class ThresholdScottTest
{
    // it("thresholdScott(values, min, max) returns the expected result")
    [Fact]
    public void ThresholdScottValuesMinMaxReturnsTheExpectedResult()
    {
        ArrayAssert.StrictEqual(2, D3.ThresholdScott(new double[] { 4, 3, 2, 1, double.NaN }, 1, 4));
    }

    // it("thresholdScott(values, min, max) handles values with zero deviation")
    [Fact]
    public void ThresholdScottValuesMinMaxHandlesValuesWithZeroDeviation()
    {
        ArrayAssert.StrictEqual(1, D3.ThresholdScott(new double[] { 1, 1, 1, 1 }, 1, 4));
    }

    // it("thresholdScott(values, min, max) handles single-value arrays")
    [Fact]
    public void ThresholdScottValuesMinMaxHandlesSingleValueArrays()
    {
        ArrayAssert.StrictEqual(1, D3.ThresholdScott(new double[] { 1 }, 1, 4));
    }

    // it("thresholdScott(values, min, max) handles empty arrays")
    [Fact]
    public void ThresholdScottValuesMinMaxHandlesEmptyArrays()
    {
        ArrayAssert.StrictEqual(1, D3.ThresholdScott(System.Array.Empty<double>(), 1, 4));
    }
}
