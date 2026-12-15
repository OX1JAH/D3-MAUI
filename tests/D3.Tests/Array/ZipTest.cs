// Port of d3-array/test/zip-test.js
namespace D3Net.Tests;

public class ZipTest
{
    // it("zip() and zip([]) return an empty array")
    [Fact]
    public void ZipAndZipEmptyReturnAnEmptyArray()
    {
        ArrayAssert.DeepStrictEqual(System.Array.Empty<object>(), D3.Zip<double>());
        ArrayAssert.DeepStrictEqual(System.Array.Empty<object>(), D3.Zip(System.Array.Empty<double>()));
    }

    // it("zip([a, b, …]) returns [[a], [b], …]")
    [Fact]
    public void ZipSingleArrayReturnsSingletons()
    {
        ArrayAssert.DeepStrictEqual(new[] { new[] { 1.0 }, new[] { 2.0 }, new[] { 3.0 }, new[] { 4.0 }, new[] { 5.0 } },
            D3.Zip(new double[] { 1, 2, 3, 4, 5 }));
    }

    // it("zip([a1, b1, …], [a2, b2, …]) returns [[a1, a2], [b1, b2], …]")
    [Fact]
    public void ZipTwoArraysReturnsPairs()
    {
        ArrayAssert.DeepStrictEqual(new[] { new double[] { 1, 3 }, new double[] { 2, 4 } },
            D3.Zip(new double[] { 1, 2 }, new double[] { 3, 4 }));
        ArrayAssert.DeepStrictEqual(new[] { new double[] { 1, 2 }, new double[] { 2, 4 }, new double[] { 3, 6 }, new double[] { 4, 8 }, new double[] { 5, 10 } },
            D3.Zip(new double[] { 1, 2, 3, 4, 5 }, new double[] { 2, 4, 6, 8, 10 }));
    }

    // it("zip([a1, b1, …], [a2, b2, …], [a3, b3, …]) returns [[a1, a2, a3], [b1, b2, b3], …]")
    [Fact]
    public void ZipThreeArraysReturnsTriples()
    {
        ArrayAssert.DeepStrictEqual(new[] { new double[] { 1, 4, 7 }, new double[] { 2, 5, 8 }, new double[] { 3, 6, 9 } },
            D3.Zip(new double[] { 1, 2, 3 }, new double[] { 4, 5, 6 }, new double[] { 7, 8, 9 }));
    }

    // it("zip(…) ignores extra elements given an irregular matrix")
    [Fact]
    public void ZipIgnoresExtraElementsGivenAnIrregularMatrix()
    {
        ArrayAssert.DeepStrictEqual(new[] { new double[] { 1, 3, 5 }, new double[] { 2, 4, 6 } },
            D3.Zip(new double[] { 1, 2 }, new double[] { 3, 4 }, new double[] { 5, 6, 7 }));
    }
}
