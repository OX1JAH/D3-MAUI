// Port of d3-interpolate/test/numberArray-test.js
using static D3Net.Tests.InterpolateAsserts;

namespace D3Net.Tests;

// Float64Array → double[], Float32Array → float[], Uint8Array → byte[], Uint16Array → ushort[]. JS plain arrays of
// numbers passed as b are double[] here (b's array type is kept, as JS keeps b.slice()'s type).
public class InterpolateNumberArrayTest
{
    // it("interpolateNumberArray(a, b) interpolates defined elements in a and b")
    [Fact]
    public void InterpolateNumberArrayInterpolatesDefinedElementsInAAndB()
    {
        DeepStrictEqual(new double[] { 3, 18 }, D3.InterpolateNumberArray(new double[] { 2, 12 }, new double[] { 4, 24 })(0.5));
    }

    // it("interpolateNumberArray(a, b) ignores elements in a that are not in b")
    [Fact]
    public void InterpolateNumberArrayIgnoresElementsInAThatAreNotInB()
    {
        DeepStrictEqual(new double[] { 3, 18 }, D3.InterpolateNumberArray(new double[] { 2, 12, 12 }, new double[] { 4, 24 })(0.5));
    }

    // it("interpolateNumberArray(a, b) uses constant elements in b that are not in a")
    [Fact]
    public void InterpolateNumberArrayUsesConstantElementsInBThatAreNotInA()
    {
        DeepStrictEqual(new double[] { 3, 18, 12 }, D3.InterpolateNumberArray(new double[] { 2, 12 }, new double[] { 4, 24, 12 })(0.5));
    }

    // it("interpolateNumberArray(a, b) treats undefined as an empty array")
    [Fact]
    public void InterpolateNumberArrayTreatsUndefinedAsAnEmptyArray()
    {
        DeepStrictEqual(new double[] { 2, 12 }, D3.InterpolateNumberArray(null, new double[] { 2, 12 })(0.5));
        DeepStrictEqual(new double[] { }, D3.InterpolateNumberArray<double>(new double[] { 2, 12 }, null)(0.5));
        DeepStrictEqual(new double[] { }, D3.InterpolateNumberArray<double>(null, null)(0.5));
    }

    // it("interpolateNumberArray(a, b) uses b’s array type")
    [Fact]
    public void InterpolateNumberArrayUsesBsArrayType()
    {
        Assert.IsType<double[]>(D3.InterpolateNumberArray(new double[] { 2, 12 }, new double[] { 4, 24, 12 })(0.5));
        Assert.IsType<float[]>(D3.InterpolateNumberArray(new double[] { 2, 12 }, new float[] { 4, 24, 12 })(0.5));
        Assert.IsType<byte[]>(D3.InterpolateNumberArray(new double[] { 2, 12 }, new byte[] { 4, 24, 12 })(0.5));
        Assert.IsType<ushort[]>(D3.InterpolateNumberArray(new double[] { 2, 12 }, new ushort[] { 4, 24, 12 })(0.5));
    }

    // it("interpolateNumberArray(a, b) works with unsigned data")
    [Fact]
    public void InterpolateNumberArrayWorksWithUnsignedData()
    {
        DeepStrictEqual(new byte[] { 128, 6 }, D3.InterpolateNumberArray(new byte[] { 1, 12 }, new byte[] { 255, 0 })(0.5));
    }

    // it("interpolateNumberArray(a, b) gives exact ends")
    [Fact]
    public void InterpolateNumberArrayGivesExactEnds()
    {
        var i = D3.InterpolateNumberArray(new double[] { 2e42 }, new double[] { 355 });
        DeepStrictEqual(new double[] { 2e42 }, i(0));
        DeepStrictEqual(new double[] { 355 }, i(1));
    }
}
