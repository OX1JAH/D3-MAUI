// Port of d3-array/test/cross-test.js
namespace D3Net.Tests;

public class CrossTest
{
    private static IEnumerable<T> Generate<T>(params T[] values)
    {
        foreach (var value in values) yield return value;
    }

    // it("cross() returns an empty array")
    [Fact]
    public void CrossReturnsAnEmptyArray()
    {
        ArrayAssert.DeepStrictEqual(System.Array.Empty<object>(), D3.Cross<object?>());
    }

    // it("cross([]) returns an empty array")
    [Fact]
    public void CrossEmptyReturnsAnEmptyArray()
    {
        ArrayAssert.DeepStrictEqual(System.Array.Empty<object>(), D3.Cross(System.Array.Empty<double>()));
    }

    // it("cross([1, 2], []) returns an empty array")
    [Fact]
    public void Cross12EmptyReturnsAnEmptyArray()
    {
        ArrayAssert.DeepStrictEqual(System.Array.Empty<object>(), D3.Cross(new double[] { 1, 2 }, System.Array.Empty<double>()));
    }

    // it("cross({length: weird}) returns an empty array")
    [Fact(Skip = "JS-only: array-like objects with a non-integer length ({length: NaN}, {length: 0.5}, {length: -1}, {length: undefined}) have no C# equivalent; C# collections always have a valid Count.")]
    public void CrossLengthWeirdReturnsAnEmptyArray()
    {
        // assert.deepStrictEqual(cross({length: NaN}), []);
        // assert.deepStrictEqual(cross({length: 0.5}), []);
        // assert.deepStrictEqual(cross({length: -1}), []);
        // assert.deepStrictEqual(cross({length: undefined}), []);
    }

    // it("cross(...strings) returns the expected result")
    [Fact]
    public void CrossStringsReturnsTheExpectedResult()
    {
        ArrayAssert.DeepStrictEqual(
            new[] { "fb", "fa", "fr", "ob", "oa", "or", "ob", "oa", "or" },
            D3.Cross("foo", "bar", (a, b) => string.Concat(a, b)));
    }

    // it("cross(a) returns the expected result")
    [Fact]
    public void CrossAReturnsTheExpectedResult()
    {
        ArrayAssert.DeepStrictEqual(new[] { new[] { 1.0 }, new[] { 2.0 } }, D3.Cross(new double[] { 1, 2 }));
    }

    // it("cross(a, b) returns Cartesian product a×b")
    [Fact]
    public void CrossABReturnsCartesianProductAxB()
    {
        ArrayAssert.DeepStrictEqual(
            new[] { (1.0, "x"), (1.0, "y"), (2.0, "x"), (2.0, "y") },
            D3.Cross(new double[] { 1, 2 }, new[] { "x", "y" }));
    }

    // it("cross(a, b, c) returns Cartesian product a×b×c")
    [Fact]
    public void CrossABCReturnsCartesianProductAxBxC()
    {
        ArrayAssert.DeepStrictEqual(
            new[]
            {
                new[] { 1.0, 3, 5 },
                new[] { 1.0, 3, 6 },
                new[] { 1.0, 3, 7 },
                new[] { 1.0, 4, 5 },
                new[] { 1.0, 4, 6 },
                new[] { 1.0, 4, 7 },
                new[] { 2.0, 3, 5 },
                new[] { 2.0, 3, 6 },
                new[] { 2.0, 3, 7 },
                new[] { 2.0, 4, 5 },
                new[] { 2.0, 4, 6 },
                new[] { 2.0, 4, 7 }
            },
            D3.Cross(new double[] { 1, 2 }, new double[] { 3, 4 }, new double[] { 5, 6, 7 }));
    }

    // it("cross(a, b, f) invokes the specified function for each pair")
    [Fact]
    public void CrossABFInvokesTheSpecifiedFunctionForEachPair()
    {
        ArrayAssert.DeepStrictEqual(
            new[] { "1x", "1y", "2x", "2y" },
            D3.Cross(new double[] { 1, 2 }, new[] { "x", "y" }, (a, b) => Js.NumberToString(a) + b));
    }

    // it("cross(a, b, c, f) invokes the specified function for each triple")
    [Fact]
    public void CrossABCFInvokesTheSpecifiedFunctionForEachTriple()
    {
        ArrayAssert.DeepStrictEqual(
            new double[] { 9, 10, 11, 10, 11, 12, 10, 11, 12, 11, 12, 13 },
            D3.Cross(new double[] { 1, 2 }, new double[] { 3, 4 }, new double[] { 5, 6, 7 }, (a, b, c) => a + b + c));
    }

    // it("cross(a, b) returns Cartesian product a×b of generators")
    [Fact]
    public void CrossABReturnsCartesianProductAxBOfGenerators()
    {
        ArrayAssert.DeepStrictEqual(
            new[] { (1.0, "x"), (1.0, "y"), (2.0, "x"), (2.0, "y") },
            D3.Cross(Generate(1.0, 2.0), Generate("x", "y")));
    }
}
