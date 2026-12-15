// Port of d3-array/test/transpose-test.js
namespace D3Net.Tests;

public class TransposeTest
{
    // it("transpose([]) and transpose([[]]) return an empty array")
    [Fact]
    public void TransposeEmptyAndTransposeEmptyRowReturnAnEmptyArray()
    {
        ArrayAssert.DeepStrictEqual(System.Array.Empty<object>(), D3.Transpose(System.Array.Empty<double[]>()));
        ArrayAssert.DeepStrictEqual(System.Array.Empty<object>(), D3.Transpose(new[] { System.Array.Empty<double>() }));
    }

    // it("transpose([[a, b, …]]) returns [[a], [b], …]")
    [Fact]
    public void TransposeSingleRowReturnsColumns()
    {
        ArrayAssert.DeepStrictEqual(new[] { new[] { 1.0 }, new[] { 2.0 }, new[] { 3.0 }, new[] { 4.0 }, new[] { 5.0 } },
            D3.Transpose(new[] { new double[] { 1, 2, 3, 4, 5 } }));
    }

    // it("transpose([[a1, b1, …], [a2, b2, …]]) returns [[a1, a2], [b1, b2], …]")
    [Fact]
    public void TransposeTwoRowsReturnsPairs()
    {
        ArrayAssert.DeepStrictEqual(new[] { new double[] { 1, 3 }, new double[] { 2, 4 } },
            D3.Transpose(new[] { new double[] { 1, 2 }, new double[] { 3, 4 } }));
        ArrayAssert.DeepStrictEqual(new[] { new double[] { 1, 2 }, new double[] { 2, 4 }, new double[] { 3, 6 }, new double[] { 4, 8 }, new double[] { 5, 10 } },
            D3.Transpose(new[] { new double[] { 1, 2, 3, 4, 5 }, new double[] { 2, 4, 6, 8, 10 } }));
    }

    // it("transpose([[a1, b1, …], [a2, b2, …], [a3, b3, …]]) returns [[a1, a2, a3], [b1, b2, b3], …]")
    [Fact]
    public void TransposeThreeRowsReturnsTriples()
    {
        ArrayAssert.DeepStrictEqual(new[] { new double[] { 1, 4, 7 }, new double[] { 2, 5, 8 }, new double[] { 3, 6, 9 } },
            D3.Transpose(new[] { new double[] { 1, 2, 3 }, new double[] { 4, 5, 6 }, new double[] { 7, 8, 9 } }));
    }

    // it("transpose(…) ignores extra elements given an irregular matrix")
    [Fact]
    public void TransposeIgnoresExtraElementsGivenAnIrregularMatrix()
    {
        ArrayAssert.DeepStrictEqual(new[] { new double[] { 1, 3, 5 }, new double[] { 2, 4, 6 } },
            D3.Transpose(new[] { new double[] { 1, 2 }, new double[] { 3, 4 }, new double[] { 5, 6, 7 } }));
    }

    // it("transpose(…) returns a copy")
    [Fact]
    public void TransposeReturnsACopy()
    {
        var matrix = new[] { new double[] { 1, 2 }, new double[] { 3, 4 } };
        var t = D3.Transpose(matrix);
        matrix[0][0] = matrix[0][1] = matrix[1][0] = matrix[1][1] = 0;
        ArrayAssert.DeepStrictEqual(new[] { new double[] { 1, 3 }, new double[] { 2, 4 } }, t);
    }
}
