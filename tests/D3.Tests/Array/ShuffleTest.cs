// Port of d3-array/test/shuffle-test.js
namespace D3Net.Tests;

#if HAS_RANDOM
// Needs d3-random's randomLcg. Assumed future API (guess, check against the Random module's report):
// D3.RandomLcg(double seed) returning a Func<double> in [0, 1).
public class ShuffleTest
{
    // it("shuffle(array) shuffles the array in-place")
    [Fact]
    public void ShuffleArrayShufflesTheArrayInPlace()
    {
        var numbers = new double[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };
        var shuffle = D3.Shuffler(D3.RandomLcg(0.9051667019185816));
        Assert.Same(numbers, shuffle.Invoke(numbers));
        Assert.Contains(D3.Pairs(numbers), p => p.Item1 > p.Item2); // shuffled
    }

    // it("shuffler(random)(array) shuffles the array in-place")
    [Fact]
    public void ShufflerRandomArrayShufflesTheArrayInPlace()
    {
        var numbers = new double[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };
        var shuffle = D3.Shuffler(D3.RandomLcg(0.9051667019185816));
        Assert.Same(numbers, shuffle.Invoke(numbers));
        ArrayAssert.DeepStrictEqual(new double[] { 7, 4, 5, 3, 9, 0, 6, 1, 2, 8 }, numbers);
    }

    // it("shuffler(random)(array, start) shuffles the subset array[start:] in-place")
    [Fact]
    public void ShufflerRandomArrayStartShufflesTheSubsetArrayStartInPlace()
    {
        var numbers = new double[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };
        var shuffle = D3.Shuffler(D3.RandomLcg(0.9051667019185816));
        Assert.Same(numbers, shuffle.Invoke(numbers, 4));
        ArrayAssert.DeepStrictEqual(new double[] { 0, 1, 2, 3, 8, 7, 6, 4, 5, 9 }, numbers);
    }

    // it("shuffler(random)(array, start, end) shuffles the subset array[start:end] in-place")
    [Fact]
    public void ShufflerRandomArrayStartEndShufflesTheSubsetArrayStartEndInPlace()
    {
        var numbers = new double[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };
        var shuffle = D3.Shuffler(D3.RandomLcg(0.9051667019185816));
        Assert.Same(numbers, shuffle.Invoke(numbers, 3, 8));
        ArrayAssert.DeepStrictEqual(new double[] { 0, 1, 2, 5, 6, 3, 4, 7, 8, 9 }, numbers);
    }
}
#endif
