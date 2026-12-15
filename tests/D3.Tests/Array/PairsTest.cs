// Port of d3-array/test/pairs-test.js
namespace D3Net.Tests;

public class PairsTest
{
    private sealed class Obj;

    // it("pairs(array) returns the empty array if input array has fewer than two elements")
    [Fact]
    public void PairsArrayReturnsTheEmptyArrayIfInputArrayHasFewerThanTwoElements()
    {
        ArrayAssert.DeepStrictEqual(System.Array.Empty<object>(), D3.Pairs(System.Array.Empty<double>()));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<object>(), D3.Pairs(new double[] { 1 }));
    }

    // it("pairs(array) returns pairs of adjacent elements in the given array")
    [Fact]
    public void PairsArrayReturnsPairsOfAdjacentElementsInTheGivenArray()
    {
        Obj a = new(), b = new(), c = new(), d = new();
        ArrayAssert.DeepStrictEqual(new[] { (1.0, 2.0) }, D3.Pairs(new double[] { 1, 2 }));
        ArrayAssert.DeepStrictEqual(new[] { (1.0, 2.0), (2.0, 3.0) }, D3.Pairs(new double[] { 1, 2, 3 }));
        ArrayAssert.DeepStrictEqual(new[] { (a, b), (b, c), (c, d) }, D3.Pairs(new[] { a, b, c, d }));
    }

    // it("pairs(array, f) invokes the function f for each pair of adjacent elements")
    [Fact]
    public void PairsArrayFInvokesTheFunctionFForEachPairOfAdjacentElements()
    {
        ArrayAssert.DeepStrictEqual(new double[] { 2, 4 }, D3.Pairs(new double[] { 1, 3, 7 }, (a, b) => b - a));
    }

    // it("pairs(array) includes null or undefined elements in pairs")
    [Fact]
    public void PairsArrayIncludesNullOrUndefinedElementsInPairs()
    {
        ArrayAssert.DeepStrictEqual(new[] { ((double?)1, (double?)null), (null, 2) }, D3.Pairs(new double?[] { 1, null, 2 }));
        ArrayAssert.DeepStrictEqual(new[] { ((double?)1, (double?)2), (2, null) }, D3.Pairs(new double?[] { 1, 2, null }));
    }
}
