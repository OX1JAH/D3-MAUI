// Port of d3-interpolate/test/array-test.js
using System.Collections;
using static D3Net.Tests.InterpolateAsserts;

namespace D3Net.Tests;

public class InterpolateArrayTest
{
    // it("interpolateArray(a, b) interpolates defined elements in a and b")
    [Fact]
    public void InterpolateArrayInterpolatesDefinedElementsInAAndB()
    {
        DeepStrictEqual(new object[] { 3.0, 18.0 }, D3.InterpolateArray(new object[] { 2.0, 12.0 }, new object[] { 4.0, 24.0 })(0.5));
    }

    // it("interpolateArray(a, b) interpolates nested objects and arrays")
    [Fact]
    public void InterpolateArrayInterpolatesNestedObjectsAndArrays()
    {
        DeepStrictEqual(new object[] { new object[] { 3.0, 18.0 } },
            D3.InterpolateArray(new object[] { new object[] { 2.0, 12.0 } }, new object[] { new object[] { 4.0, 24.0 } })(0.5));
        DeepStrictEqual(new object[] { new Dictionary<string, object?> { ["foo"] = new object[] { 3.0, 18.0 } } },
            D3.InterpolateArray(
                new object[] { new Dictionary<string, object?> { ["foo"] = new object[] { 2.0, 12.0 } } },
                new object[] { new Dictionary<string, object?> { ["foo"] = new object[] { 4.0, 24.0 } } })(0.5));
    }

    // it("interpolateArray(a, b) ignores elements in a that are not in b")
    [Fact]
    public void InterpolateArrayIgnoresElementsInAThatAreNotInB()
    {
        DeepStrictEqual(new object[] { 3.0, 18.0 }, D3.InterpolateArray(new object[] { 2.0, 12.0, 12.0 }, new object[] { 4.0, 24.0 })(0.5));
    }

    // it("interpolateArray(a, b) uses constant elements in b that are not in a")
    [Fact]
    public void InterpolateArrayUsesConstantElementsInBThatAreNotInA()
    {
        DeepStrictEqual(new object[] { 3.0, 18.0, 12.0 }, D3.InterpolateArray(new object[] { 2.0, 12.0 }, new object[] { 4.0, 24.0, 12.0 })(0.5));
    }

    // it("interpolateArray(a, b) treats undefined as an empty array")
    [Fact]
    public void InterpolateArrayTreatsUndefinedAsAnEmptyArray()
    {
        DeepStrictEqual(new object[] { 2.0, 12.0 }, D3.InterpolateArray(null, new object[] { 2.0, 12.0 })(0.5));
        DeepStrictEqual(new object[] { }, D3.InterpolateArray(new object[] { 2.0, 12.0 }, (IList?)null)(0.5));
        DeepStrictEqual(new object[] { }, D3.InterpolateArray(null, (IList?)null)(0.5));
    }

    // it("interpolateArray(a, b) interpolates array-like objects")
    [Fact]
    public void InterpolateArrayInterpolatesArrayLikeObjects()
    {
        var array = new double[2]; // new Float64Array(2)
        var args = new ArrayList { 2.0, 12.0 }; // (function() { return arguments; })(2, 12): a non-array list
        array[0] = 2;
        array[1] = 12;
        DeepStrictEqual(new object[] { 3.0, 18.0 }, D3.InterpolateArray(array, new object[] { 4.0, 24.0 })(0.5));
        DeepStrictEqual(new object[] { 3.0, 18.0 }, D3.InterpolateArray(args, new object[] { 4.0, 24.0 })(0.5));
    }

    // it("interpolateArray(a, b) gives exact ends for t=0 and t=1")
    [Fact]
    public void InterpolateArrayGivesExactEndsForT0AndT1()
    {
        object[] a = [2e+42], b = [335.0];
        DeepStrictEqual(b, D3.InterpolateArray(a, b)(1));
        DeepStrictEqual(a, D3.InterpolateArray(a, b)(0));
    }
}
