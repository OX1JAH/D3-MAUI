// Port of d3-array/test/reverse-test.js
namespace D3Net.Tests;

public class ReverseTest
{
    private static IEnumerable<double> Generate(params double[] values)
    {
        foreach (var v in values) yield return v;
    }

    // it("reverse(values) returns a reversed copy")
    [Fact]
    public void ReverseValuesReturnsAReversedCopy()
    {
        var input = new double[] { 1, 3, 2, 5, 4 };
        ArrayAssert.DeepStrictEqual(new double[] { 4, 5, 2, 3, 1 }, D3.Reverse(input));
        ArrayAssert.DeepStrictEqual(new double[] { 1, 3, 2, 5, 4 }, input); // does not mutate
    }

    // it("reverse(values) returns an array")
    [Fact]
    public void ReverseValuesReturnsAnArray()
    {
        Assert.IsType<List<byte>>(D3.Reverse(new byte[] { 1, 2 }));
    }

    // it("reverse(values) accepts an iterable")
    [Fact]
    public void ReverseValuesAcceptsAnIterable()
    {
        ArrayAssert.DeepStrictEqual(new double[] { 3, 2, 1 }, D3.Reverse(new InternSet<double>(new double[] { 1, 2, 3, 2, 1 })));
        ArrayAssert.DeepStrictEqual(new double[] { 4, 5, 2, 3, 1 }, D3.Reverse(Generate(1, 3, 2, 5, 4)));
        ArrayAssert.DeepStrictEqual(new double[] { 4, 5, 2, 3, 1 }, D3.Reverse(new byte[] { 1, 3, 2, 5, 4 }));
    }

    // it("reverse(values) enforces that values is iterable")
    [Fact]
    public void ReverseValuesEnforcesThatValuesIsIterable()
    {
        Assert.ThrowsAny<ArgumentException>(() => D3.Reverse((IEnumerable<object>)null!));
    }

    // it("reverse(values) does not skip sparse elements")
    [Fact]
    public void ReverseValuesDoesNotSkipSparseElements()
    {
        ArrayAssert.DeepStrictEqual(new double?[] { null, 2, 1, null }, D3.Reverse(new double?[] { null, 1, 2, null }));
    }
}
