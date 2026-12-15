// Port of d3-array/test/merge-test.js
namespace D3Net.Tests;

public class MergeTest
{
    private sealed class Obj;

    // it("merge(arrays) merges an array of arrays")
    [Fact]
    public void MergeArraysMergesAnArrayOfArrays()
    {
        Obj a = new(), b = new(), c = new(), d = new(), e = new(), f = new();
        ArrayAssert.DeepStrictEqual(new[] { a, b, c, d, e, f }, D3.Merge(new[] { new[] { a }, new[] { b, c }, new[] { d, e, f } }));
    }

    // it("merge(arrays) returns a new array when zero arrays are passed")
    [Fact]
    public void MergeArraysReturnsANewArrayWhenZeroArraysArePassed()
    {
        var input = new List<List<double>>();
        var output = D3.Merge(input);
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), output);
        input.Add([0.1]);
        ArrayAssert.DeepStrictEqual(new[] { new[] { 0.1 } }, input);
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), output);
    }

    // it("merge(arrays) returns a new array when one array is passed")
    [Fact]
    public void MergeArraysReturnsANewArrayWhenOneArrayIsPassed()
    {
        var input = new List<List<double>> { new() { 1, 2, 3 } };
        var output = D3.Merge(input);
        ArrayAssert.DeepStrictEqual(new double[] { 1, 2, 3 }, output);
        input.Add([4.1]);
        input[0].Add(3.1);
        ArrayAssert.DeepStrictEqual(new[] { new[] { 1, 2, 3, 3.1 }, new[] { 4.1 } }, input);
        ArrayAssert.DeepStrictEqual(new double[] { 1, 2, 3 }, output);
    }

    // it("merge(arrays) returns a new array when two or more arrays are passed")
    [Fact]
    public void MergeArraysReturnsANewArrayWhenTwoOrMoreArraysArePassed()
    {
        var input = new List<List<double>> { new() { 1, 2, 3 }, new() { 4, 5 }, new() { 6 } };
        var output = D3.Merge(input);
        ArrayAssert.DeepStrictEqual(new double[] { 1, 2, 3, 4, 5, 6 }, output);
        input.Add([7.1]);
        input[0].Add(3.1);
        input[1].Add(5.1);
        input[2].Add(6.1);
        ArrayAssert.DeepStrictEqual(new[] { new[] { 1, 2, 3, 3.1 }, new[] { 4, 5, 5.1 }, new[] { 6, 6.1 }, new[] { 7.1 } }, input);
        ArrayAssert.DeepStrictEqual(new double[] { 1, 2, 3, 4, 5, 6 }, output);
    }

    // it("merge(arrays) does not modify the input arrays")
    [Fact]
    public void MergeArraysDoesNotModifyTheInputArrays()
    {
        var input = new List<List<double>> { new() { 1, 2, 3 }, new() { 4, 5 }, new() { 6 } };
        D3.Merge(input);
        ArrayAssert.DeepStrictEqual(new[] { new double[] { 1, 2, 3 }, new double[] { 4, 5 }, new double[] { 6 } }, input);
    }
}
