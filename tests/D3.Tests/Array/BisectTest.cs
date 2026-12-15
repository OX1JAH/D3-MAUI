// Port of d3-array/test/bisect-test.js
namespace D3Net.Tests;

public class BisectTest
{
    // it("bisect is an alias for bisectRight")
    [Fact]
    public void BisectIsAnAliasForBisectRight()
    {
        // JS: assert.strictEqual(bisect, bisectRight). C# methods are not values; D3.Bisect is declared as a direct
        // alias of D3.BisectRight, so check they agree on the same inputs.
        var numbers = new double[] { 1, 2, 2, 3 };
        foreach (var x in new double[] { 0, 1, 1.5, 2, 2.5, 3, 4, double.NaN })
            Assert.Equal(D3.BisectRight(numbers, x), D3.Bisect(numbers, x));
    }

    // it("bisectLeft(array, value) returns the index of an exact match")
    [Fact]
    public void BisectLeftArrayValueReturnsTheIndexOfAnExactMatch()
    {
        var numbers = new double[] { 1, 2, 3 };
        Assert.Equal(0, D3.BisectLeft(numbers, 1));
        Assert.Equal(1, D3.BisectLeft(numbers, 2));
        Assert.Equal(2, D3.BisectLeft(numbers, 3));
    }

    // it("bisectLeft(array, value) returns the index of the first match")
    [Fact]
    public void BisectLeftArrayValueReturnsTheIndexOfTheFirstMatch()
    {
        var numbers = new double[] { 1, 2, 2, 3 };
        Assert.Equal(0, D3.BisectLeft(numbers, 1));
        Assert.Equal(1, D3.BisectLeft(numbers, 2));
        Assert.Equal(3, D3.BisectLeft(numbers, 3));
    }

    // it("bisectLeft(empty, value) returns zero")
    [Fact]
    public void BisectLeftEmptyValueReturnsZero()
    {
        Assert.Equal(0, D3.BisectLeft([], 1));
    }

    // it("bisectLeft(array, value) returns the insertion point of a non-exact match")
    [Fact]
    public void BisectLeftArrayValueReturnsTheInsertionPointOfANonExactMatch()
    {
        var numbers = new double[] { 1, 2, 3 };
        Assert.Equal(0, D3.BisectLeft(numbers, 0.5));
        Assert.Equal(1, D3.BisectLeft(numbers, 1.5));
        Assert.Equal(2, D3.BisectLeft(numbers, 2.5));
        Assert.Equal(3, D3.BisectLeft(numbers, 3.5));
    }

    // it("bisectLeft(array, value) has undefined behavior if the search value is unorderable")
    [Fact]
    public void BisectLeftArrayValueHasUndefinedBehaviorIfTheSearchValueIsUnorderable()
    {
        var numbers = new double[] { 1, 2, 3 };
        D3.BisectLeft(new object?[] { 1.0, 2.0, 3.0 }, new ValueOfObject(double.NaN)); // new Date(NaN): who knows what this will return!
        D3.BisectLeft(new double?[] { 1, 2, 3 }, null); // undefined
        D3.BisectLeft(numbers, double.NaN);
    }

    // it("bisectLeft(array, value, lo) observes the specified lower bound")
    [Fact]
    public void BisectLeftArrayValueLoObservesTheSpecifiedLowerBound()
    {
        var numbers = new double[] { 1, 2, 3, 4, 5 };
        Assert.Equal(2, D3.BisectLeft(numbers, 0, 2));
        Assert.Equal(2, D3.BisectLeft(numbers, 1, 2));
        Assert.Equal(2, D3.BisectLeft(numbers, 2, 2));
        Assert.Equal(2, D3.BisectLeft(numbers, 3, 2));
        Assert.Equal(3, D3.BisectLeft(numbers, 4, 2));
        Assert.Equal(4, D3.BisectLeft(numbers, 5, 2));
        Assert.Equal(5, D3.BisectLeft(numbers, 6, 2));
    }

    // it("bisectLeft(array, value, lo, hi) observes the specified bounds")
    [Fact]
    public void BisectLeftArrayValueLoHiObservesTheSpecifiedBounds()
    {
        var numbers = new double[] { 1, 2, 3, 4, 5 };
        Assert.Equal(2, D3.BisectLeft(numbers, 0, 2, 3));
        Assert.Equal(2, D3.BisectLeft(numbers, 1, 2, 3));
        Assert.Equal(2, D3.BisectLeft(numbers, 2, 2, 3));
        Assert.Equal(2, D3.BisectLeft(numbers, 3, 2, 3));
        Assert.Equal(3, D3.BisectLeft(numbers, 4, 2, 3));
        Assert.Equal(3, D3.BisectLeft(numbers, 5, 2, 3));
        Assert.Equal(3, D3.BisectLeft(numbers, 6, 2, 3));
    }

    // it("bisectLeft(array, value) handles large sparse d3")
    [Fact]
    public void BisectLeftArrayValueHandlesLargeSparseD3()
    {
        var numbers = new SparseList<double>();
        var i = 1 << 30;
        numbers[i++] = 1;
        numbers[i++] = 2;
        numbers[i++] = 3;
        numbers[i++] = 4;
        numbers[i++] = 5;
        Assert.Equal(i - 5, D3.BisectLeft(numbers, 0, i - 5, i));
        Assert.Equal(i - 5, D3.BisectLeft(numbers, 1, i - 5, i));
        Assert.Equal(i - 4, D3.BisectLeft(numbers, 2, i - 5, i));
        Assert.Equal(i - 3, D3.BisectLeft(numbers, 3, i - 5, i));
        Assert.Equal(i - 2, D3.BisectLeft(numbers, 4, i - 5, i));
        Assert.Equal(i - 1, D3.BisectLeft(numbers, 5, i - 5, i));
        Assert.Equal(i - 0, D3.BisectLeft(numbers, 6, i - 5, i));
    }

    // it("bisectRight(array, value) returns the index after an exact match")
    [Fact]
    public void BisectRightArrayValueReturnsTheIndexAfterAnExactMatch()
    {
        var numbers = new double[] { 1, 2, 3 };
        Assert.Equal(1, D3.BisectRight(numbers, 1));
        Assert.Equal(2, D3.BisectRight(numbers, 2));
        Assert.Equal(3, D3.BisectRight(numbers, 3));
    }

    // it("bisectRight(array, value) returns the index after the last match")
    [Fact]
    public void BisectRightArrayValueReturnsTheIndexAfterTheLastMatch()
    {
        var numbers = new double[] { 1, 2, 2, 3 };
        Assert.Equal(1, D3.BisectRight(numbers, 1));
        Assert.Equal(3, D3.BisectRight(numbers, 2));
        Assert.Equal(4, D3.BisectRight(numbers, 3));
    }

    // it("bisectRight(empty, value) returns zero")
    [Fact]
    public void BisectRightEmptyValueReturnsZero()
    {
        Assert.Equal(0, D3.BisectRight([], 1));
    }

    // it("bisectRight(array, value) returns the insertion point of a non-exact match")
    [Fact]
    public void BisectRightArrayValueReturnsTheInsertionPointOfANonExactMatch()
    {
        var numbers = new double[] { 1, 2, 3 };
        Assert.Equal(0, D3.BisectRight(numbers, 0.5));
        Assert.Equal(1, D3.BisectRight(numbers, 1.5));
        Assert.Equal(2, D3.BisectRight(numbers, 2.5));
        Assert.Equal(3, D3.BisectRight(numbers, 3.5));
    }

    // it("bisectRight(array, value, lo) observes the specified lower bound")
    [Fact]
    public void BisectRightArrayValueLoObservesTheSpecifiedLowerBound()
    {
        var numbers = new double[] { 1, 2, 3, 4, 5 };
        Assert.Equal(2, D3.BisectRight(numbers, 0, 2));
        Assert.Equal(2, D3.BisectRight(numbers, 1, 2));
        Assert.Equal(2, D3.BisectRight(numbers, 2, 2));
        Assert.Equal(3, D3.BisectRight(numbers, 3, 2));
        Assert.Equal(4, D3.BisectRight(numbers, 4, 2));
        Assert.Equal(5, D3.BisectRight(numbers, 5, 2));
        Assert.Equal(5, D3.BisectRight(numbers, 6, 2));
    }

    // it("bisectRight(array, value, lo, hi) observes the specified bounds")
    [Fact]
    public void BisectRightArrayValueLoHiObservesTheSpecifiedBounds()
    {
        var numbers = new double[] { 1, 2, 3, 4, 5 };
        Assert.Equal(2, D3.BisectRight(numbers, 0, 2, 3));
        Assert.Equal(2, D3.BisectRight(numbers, 1, 2, 3));
        Assert.Equal(2, D3.BisectRight(numbers, 2, 2, 3));
        Assert.Equal(3, D3.BisectRight(numbers, 3, 2, 3));
        Assert.Equal(3, D3.BisectRight(numbers, 4, 2, 3));
        Assert.Equal(3, D3.BisectRight(numbers, 5, 2, 3));
        Assert.Equal(3, D3.BisectRight(numbers, 6, 2, 3));
    }

    // it("bisectRight(array, value) handles large sparse d3")
    [Fact]
    public void BisectRightArrayValueHandlesLargeSparseD3()
    {
        var numbers = new SparseList<double>();
        var i = 1 << 30;
        numbers[i++] = 1;
        numbers[i++] = 2;
        numbers[i++] = 3;
        numbers[i++] = 4;
        numbers[i++] = 5;
        Assert.Equal(i - 5, D3.BisectRight(numbers, 0, i - 5, i));
        Assert.Equal(i - 4, D3.BisectRight(numbers, 1, i - 5, i));
        Assert.Equal(i - 3, D3.BisectRight(numbers, 2, i - 5, i));
        Assert.Equal(i - 2, D3.BisectRight(numbers, 3, i - 5, i));
        Assert.Equal(i - 1, D3.BisectRight(numbers, 4, i - 5, i));
        Assert.Equal(i - 0, D3.BisectRight(numbers, 5, i - 5, i));
        Assert.Equal(i - 0, D3.BisectRight(numbers, 6, i - 5, i));
    }

    // it("bisectLeft(array, value, lo, hi) keeps non-comparable values to the right")
    [Fact]
    public void BisectLeftArrayValueLoHiKeepsNonComparableValuesToTheRight()
    {
        var values = new double?[] { 1, 2, null, null, double.NaN }; // null and undefined are both C# null
        Assert.Equal(0, D3.BisectLeft(values, 1));
        Assert.Equal(1, D3.BisectLeft(values, 2));
        Assert.Equal(5, D3.BisectLeft(values, null));
        Assert.Equal(5, D3.BisectLeft(values, (double?)null)); // undefined
        Assert.Equal(5, D3.BisectLeft(values, double.NaN));
    }

    // it("bisectLeft(array, value, lo, hi) keeps comparable values to the left")
    [Fact]
    public void BisectLeftArrayValueLoHiKeepsComparableValuesToTheLeft()
    {
        var values = new double?[] { null, null, double.NaN };
        Assert.Equal(0, D3.BisectLeft(values, 1));
        Assert.Equal(0, D3.BisectLeft(values, 2));
    }

    // it("bisectRight(array, value, lo, hi) keeps non-comparable values to the right")
    [Fact]
    public void BisectRightArrayValueLoHiKeepsNonComparableValuesToTheRight()
    {
        var values = new double?[] { 1, 2, null, null };
        Assert.Equal(1, D3.BisectRight(values, 1));
        Assert.Equal(2, D3.BisectRight(values, 2));
        Assert.Equal(4, D3.BisectRight(values, null));
        Assert.Equal(4, D3.BisectRight(values, (double?)null)); // undefined
        Assert.Equal(4, D3.BisectRight(values, double.NaN));
    }
}
