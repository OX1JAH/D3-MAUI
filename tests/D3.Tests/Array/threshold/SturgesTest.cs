// Port of d3-array/test/threshold/sturges-test.js
namespace D3Net.Tests;

public class ThresholdSturgesTest
{
    // it("thresholdSturges(values, min, max) returns the expected result")
    [Fact]
    public void ThresholdSturgesValuesMinMaxReturnsTheExpectedResult()
    {
        ArrayAssert.StrictEqual(3, D3.ThresholdSturges(new double[] { 4, 3, 2, 1, double.NaN }, 1, 4));
        ArrayAssert.StrictEqual(1, D3.ThresholdSturges(new double[] { 1 }, 1, 4));
    }

    // it("thresholdSturges(values, min, max) handles empty arrays")
    [Fact]
    public void ThresholdSturgesValuesMinMaxHandlesEmptyArrays()
    {
        ArrayAssert.StrictEqual(1, D3.ThresholdSturges(System.Array.Empty<double>(), 1, 4));
    }
}
