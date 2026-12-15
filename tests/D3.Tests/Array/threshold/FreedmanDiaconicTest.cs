// Port of d3-array/test/threshold/freedmanDiaconic-test.js
namespace D3Net.Tests;

public class ThresholdFreedmanDiaconicTest
{
    // it("thresholdFreedmanDiaconis(values, min, max) returns the expected result")
    [Fact]
    public void ThresholdFreedmanDiaconisValuesMinMaxReturnsTheExpectedResult()
    {
        ArrayAssert.StrictEqual(2, D3.ThresholdFreedmanDiaconis(new double[] { 4, 3, 2, 1, double.NaN }, 1, 4));
    }

    // it("thresholdFreedmanDiaconis(values, min, max) handles values with zero deviation")
    [Fact]
    public void ThresholdFreedmanDiaconisValuesMinMaxHandlesValuesWithZeroDeviation()
    {
        ArrayAssert.StrictEqual(1, D3.ThresholdFreedmanDiaconis(new double[] { 1, 1, 1, 1 }, 1, 4));
    }

    // it("thresholdFreedmanDiaconis(values, min, max) handles single-value arrays")
    [Fact]
    public void ThresholdFreedmanDiaconisValuesMinMaxHandlesSingleValueArrays()
    {
        ArrayAssert.StrictEqual(1, D3.ThresholdFreedmanDiaconis(new double[] { 1 }, 1, 4));
    }

    // it("thresholdFreedmanDiaconis(values, min, max) handles empty arrays")
    [Fact]
    public void ThresholdFreedmanDiaconisValuesMinMaxHandlesEmptyArrays()
    {
        ArrayAssert.StrictEqual(1, D3.ThresholdFreedmanDiaconis(System.Array.Empty<double>(), 1, 4));
    }
}
