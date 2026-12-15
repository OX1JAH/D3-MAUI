// Port of d3-array/test/permute-test.js
namespace D3Net.Tests;

public class PermuteTest
{
    // it("permute(…) permutes according to the specified index")
    [Fact]
    public void PermutePermutesAccordingToTheSpecifiedIndex()
    {
        ArrayAssert.DeepStrictEqual(new double[] { 5, 4, 3 }, D3.Permute(new double[] { 3, 4, 5 }, new[] { 2, 1, 0 }));
        ArrayAssert.DeepStrictEqual(new double[] { 5, 3, 4 }, D3.Permute(new double[] { 3, 4, 5 }, new[] { 2, 0, 1 }));
        ArrayAssert.DeepStrictEqual(new double[] { 3, 4, 5 }, D3.Permute(new double[] { 3, 4, 5 }, new[] { 0, 1, 2 }));
    }

    // it("permute(…) does not modify the input array")
    [Fact]
    public void PermuteDoesNotModifyTheInputArray()
    {
        var input = new double[] { 3, 4, 5 };
        D3.Permute(input, new[] { 2, 1, 0 });
        ArrayAssert.DeepStrictEqual(new double[] { 3, 4, 5 }, input);
    }

    // it("permute(…) can duplicate input values")
    [Fact]
    public void PermuteCanDuplicateInputValues()
    {
        ArrayAssert.DeepStrictEqual(new double[] { 3, 4, 3 }, D3.Permute(new double[] { 3, 4, 5 }, new[] { 0, 1, 0 }));
        ArrayAssert.DeepStrictEqual(new double[] { 5, 5, 5 }, D3.Permute(new double[] { 3, 4, 5 }, new[] { 2, 2, 2 }));
        ArrayAssert.DeepStrictEqual(new double[] { 3, 4, 4 }, D3.Permute(new double[] { 3, 4, 5 }, new[] { 0, 1, 1 }));
    }

    // it("permute(…) can return more elements")
    [Fact]
    public void PermuteCanReturnMoreElements()
    {
        ArrayAssert.DeepStrictEqual(new double[] { 3, 3, 4, 5 }, D3.Permute(new double[] { 3, 4, 5 }, new[] { 0, 0, 1, 2 }));
        ArrayAssert.DeepStrictEqual(new double[] { 3, 4, 4, 4 }, D3.Permute(new double[] { 3, 4, 5 }, new[] { 0, 1, 1, 1 }));
    }

    // it("permute(…) can return fewer elements")
    [Fact]
    public void PermuteCanReturnFewerElements()
    {
        ArrayAssert.DeepStrictEqual(new double[] { 3 }, D3.Permute(new double[] { 3, 4, 5 }, new[] { 0 }));
        ArrayAssert.DeepStrictEqual(new double[] { 4, 5 }, D3.Permute(new double[] { 3, 4, 5 }, new[] { 1, 2 }));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Permute(new double[] { 3, 4, 5 }, System.Array.Empty<int>()));
    }

    // it("permute(…) can return undefined elements")
    [Fact]
    public void PermuteCanReturnUndefinedElements()
    {
        // A value-type source yields default (0) for a missing index; use a nullable source so that JS undefined is null.
        var source = new double?[] { 3, 4, 5 };
        ArrayAssert.DeepStrictEqual(new double?[] { null }, D3.Permute(source, new[] { 10 }));
        ArrayAssert.DeepStrictEqual(new double?[] { null }, D3.Permute(source, new[] { -1 }));
        ArrayAssert.DeepStrictEqual(new double?[] { 3, null }, D3.Permute(source, new[] { 0, -1 }));
    }

    // it("permute(…) can take an object as the source")
    [Fact]
    public void PermuteCanTakeAnObjectAsTheSource()
    {
        var source = new InternMap<string, double>(new[] { ("foo", 1.0), ("bar", 2.0) });
        ArrayAssert.DeepStrictEqual(new double[] { 2, 1 }, D3.Permute(source, new[] { "bar", "foo" }));
    }

    // it("permute(…) can take a typed array as the source")
    [Fact]
    public void PermuteCanTakeATypedArrayAsTheSource()
    {
        ArrayAssert.DeepStrictEqual(new double[] { 1, 1, 2, 1 }, D3.Permute(new float[] { 1, 2 }, new[] { 0, 0, 1, 0 }));
        Assert.IsType<List<float>>(D3.Permute(new float[] { 1, 2 }, new[] { 0 }));
    }

    // it("permute(…) can take an iterable as the keys")
    [Fact]
    public void PermuteCanTakeAnIterableAsTheKeys()
    {
        var source = new InternMap<string, double>(new[] { ("foo", 1.0), ("bar", 2.0) });
        ArrayAssert.DeepStrictEqual(new double[] { 2, 1 }, D3.Permute(source, new InternSet<string>(new[] { "bar", "foo" })));
    }
}
