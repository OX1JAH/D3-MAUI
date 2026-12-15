// Port of d3-array/test/bisector-test.js
namespace D3Net.Tests;

public class BisectorTest
{
    private sealed record Box(object? Value);

    private static Box[] Boxes(params object?[] values) => values.Select(v => new Box(v)).ToArray();

    private static object? Unbox(Box box) => box.Value;

    private static double AscendingBox(Box a, Box b) => D3.Ascending(a.Value, b.Value);

    private static double AscendingBoxValue(Box a, object? value) => D3.Ascending(a.Value, value);

    // it("bisector(comparator).left(array, value) returns the index of an exact match")
    [Fact]
    public void BisectorComparatorLeftArrayValueReturnsTheIndexOfAnExactMatch()
    {
        var boxes = Boxes(1, 2, 3);
        var bisectLeft = D3.Bisector<Box, Box>(AscendingBox); // .left
        Assert.Equal(0, bisectLeft.Left(boxes, new Box(1)));
        Assert.Equal(1, bisectLeft.Left(boxes, new Box(2)));
        Assert.Equal(2, bisectLeft.Left(boxes, new Box(3)));
    }

    // it("bisector(comparator).left(array, value) returns the index of the first match")
    [Fact]
    public void BisectorComparatorLeftArrayValueReturnsTheIndexOfTheFirstMatch()
    {
        var boxes = Boxes(1, 2, 2, 3);
        var bisectLeft = D3.Bisector<Box, Box>(AscendingBox); // .left
        Assert.Equal(0, bisectLeft.Left(boxes, new Box(1)));
        Assert.Equal(1, bisectLeft.Left(boxes, new Box(2)));
        Assert.Equal(3, bisectLeft.Left(boxes, new Box(3)));
    }

    // it("bisector(comparator).left(empty, value) returns zero")
    [Fact]
    public void BisectorComparatorLeftEmptyValueReturnsZero()
    {
        // JS `() => { throw }` has length 0, so d3 treats it as an accessor; it must never be called.
        Assert.Equal(0, D3.Bisector<double, double>(d => throw new InvalidOperationException()).Left(System.Array.Empty<double>(), 1));
    }

    // it("bisector(comparator).left(array, value) returns the insertion point of a non-exact match")
    [Fact]
    public void BisectorComparatorLeftArrayValueReturnsTheInsertionPointOfANonExactMatch()
    {
        var boxes = Boxes(1, 2, 3);
        var bisectLeft = D3.Bisector<Box, Box>(AscendingBox); // .left
        Assert.Equal(0, bisectLeft.Left(boxes, new Box(0.5)));
        Assert.Equal(1, bisectLeft.Left(boxes, new Box(1.5)));
        Assert.Equal(2, bisectLeft.Left(boxes, new Box(2.5)));
        Assert.Equal(3, bisectLeft.Left(boxes, new Box(3.5)));
    }

    // it("bisector(comparator).left(array, value) has undefined behavior if the search value is unorderable")
    [Fact]
    public void BisectorComparatorLeftArrayValueHasUndefinedBehaviorIfTheSearchValueIsUnorderable()
    {
        var boxes = Boxes(1, 2, 3);
        var bisectLeft = D3.Bisector<Box, Box>(AscendingBox); // .left
        bisectLeft.Left(boxes, new Box(new ValueOfObject(double.NaN) /* new Date(NaN) */)); // who knows what this will return!
        bisectLeft.Left(boxes, new Box(null /* undefined */));
        bisectLeft.Left(boxes, new Box(double.NaN));
    }

    // it("bisector(comparator).left(array, value, lo) observes the specified lower bound")
    [Fact]
    public void BisectorComparatorLeftArrayValueLoObservesTheSpecifiedLowerBound()
    {
        var boxes = Boxes(1, 2, 3, 4, 5);
        var bisectLeft = D3.Bisector<Box, Box>(AscendingBox); // .left
        Assert.Equal(2, bisectLeft.Left(boxes, new Box(0), 2));
        Assert.Equal(2, bisectLeft.Left(boxes, new Box(1), 2));
        Assert.Equal(2, bisectLeft.Left(boxes, new Box(2), 2));
        Assert.Equal(2, bisectLeft.Left(boxes, new Box(3), 2));
        Assert.Equal(3, bisectLeft.Left(boxes, new Box(4), 2));
        Assert.Equal(4, bisectLeft.Left(boxes, new Box(5), 2));
        Assert.Equal(5, bisectLeft.Left(boxes, new Box(6), 2));
    }

    // it("bisector(comparator).left(array, value, lo, hi) observes the specified bounds")
    [Fact]
    public void BisectorComparatorLeftArrayValueLoHiObservesTheSpecifiedBounds()
    {
        var boxes = Boxes(1, 2, 3, 4, 5);
        var bisectLeft = D3.Bisector<Box, Box>(AscendingBox); // .left
        Assert.Equal(2, bisectLeft.Left(boxes, new Box(0), 2, 3));
        Assert.Equal(2, bisectLeft.Left(boxes, new Box(1), 2, 3));
        Assert.Equal(2, bisectLeft.Left(boxes, new Box(2), 2, 3));
        Assert.Equal(2, bisectLeft.Left(boxes, new Box(3), 2, 3));
        Assert.Equal(3, bisectLeft.Left(boxes, new Box(4), 2, 3));
        Assert.Equal(3, bisectLeft.Left(boxes, new Box(5), 2, 3));
        Assert.Equal(3, bisectLeft.Left(boxes, new Box(6), 2, 3));
    }

    // it("bisector(comparator).left(array, value) handles large sparse d3")
    [Fact]
    public void BisectorComparatorLeftArrayValueHandlesLargeSparseD3()
    {
        var boxes = new SparseList<Box>();
        var bisectLeft = D3.Bisector<Box, Box>(AscendingBox); // .left
        var i = 1 << 30;
        boxes[i++] = new Box(1);
        boxes[i++] = new Box(2);
        boxes[i++] = new Box(3);
        boxes[i++] = new Box(4);
        boxes[i++] = new Box(5);
        Assert.Equal(i - 5, bisectLeft.Left(boxes, new Box(0), i - 5, i));
        Assert.Equal(i - 5, bisectLeft.Left(boxes, new Box(1), i - 5, i));
        Assert.Equal(i - 4, bisectLeft.Left(boxes, new Box(2), i - 5, i));
        Assert.Equal(i - 3, bisectLeft.Left(boxes, new Box(3), i - 5, i));
        Assert.Equal(i - 2, bisectLeft.Left(boxes, new Box(4), i - 5, i));
        Assert.Equal(i - 1, bisectLeft.Left(boxes, new Box(5), i - 5, i));
        Assert.Equal(i - 0, bisectLeft.Left(boxes, new Box(6), i - 5, i));
    }

    // it("bisector(comparator).right(array, value) returns the index after an exact match")
    [Fact]
    public void BisectorComparatorRightArrayValueReturnsTheIndexAfterAnExactMatch()
    {
        var boxes = Boxes(1, 2, 3);
        var bisectRight = D3.Bisector<Box, Box>(AscendingBox); // .right
        Assert.Equal(1, bisectRight.Right(boxes, new Box(1)));
        Assert.Equal(2, bisectRight.Right(boxes, new Box(2)));
        Assert.Equal(3, bisectRight.Right(boxes, new Box(3)));
    }

    // it("bisector(comparator).right(array, value) returns the index after the last match")
    [Fact]
    public void BisectorComparatorRightArrayValueReturnsTheIndexAfterTheLastMatch()
    {
        var boxes = Boxes(1, 2, 2, 3);
        var bisectRight = D3.Bisector<Box, Box>(AscendingBox); // .right
        Assert.Equal(1, bisectRight.Right(boxes, new Box(1)));
        Assert.Equal(3, bisectRight.Right(boxes, new Box(2)));
        Assert.Equal(4, bisectRight.Right(boxes, new Box(3)));
    }

    // it("bisector(comparator).right(empty, value) returns zero")
    [Fact]
    public void BisectorComparatorRightEmptyValueReturnsZero()
    {
        // JS `() => { throw }` has length 0, so d3 treats it as an accessor; it must never be called.
        Assert.Equal(0, D3.Bisector<double, double>(d => throw new InvalidOperationException()).Right(System.Array.Empty<double>(), 1));
    }

    // it("bisector(comparator).right(array, value) returns the insertion point of a non-exact match")
    [Fact]
    public void BisectorComparatorRightArrayValueReturnsTheInsertionPointOfANonExactMatch()
    {
        var boxes = Boxes(1, 2, 3);
        var bisectRight = D3.Bisector<Box, Box>(AscendingBox); // .right
        Assert.Equal(0, bisectRight.Right(boxes, new Box(0.5)));
        Assert.Equal(1, bisectRight.Right(boxes, new Box(1.5)));
        Assert.Equal(2, bisectRight.Right(boxes, new Box(2.5)));
        Assert.Equal(3, bisectRight.Right(boxes, new Box(3.5)));
    }

    // it("bisector(comparator).right(array, value, lo) observes the specified lower bound")
    [Fact]
    public void BisectorComparatorRightArrayValueLoObservesTheSpecifiedLowerBound()
    {
        var boxes = Boxes(1, 2, 3, 4, 5);
        var bisectRight = D3.Bisector<Box, Box>(AscendingBox); // .right
        Assert.Equal(2, bisectRight.Right(boxes, new Box(0), 2));
        Assert.Equal(2, bisectRight.Right(boxes, new Box(1), 2));
        Assert.Equal(2, bisectRight.Right(boxes, new Box(2), 2));
        Assert.Equal(3, bisectRight.Right(boxes, new Box(3), 2));
        Assert.Equal(4, bisectRight.Right(boxes, new Box(4), 2));
        Assert.Equal(5, bisectRight.Right(boxes, new Box(5), 2));
        Assert.Equal(5, bisectRight.Right(boxes, new Box(6), 2));
    }

    // it("bisector(comparator).right(array, value, lo, hi) observes the specified bounds")
    [Fact]
    public void BisectorComparatorRightArrayValueLoHiObservesTheSpecifiedBounds()
    {
        var boxes = Boxes(1, 2, 3, 4, 5);
        var bisectRight = D3.Bisector<Box, Box>(AscendingBox); // .right
        Assert.Equal(2, bisectRight.Right(boxes, new Box(0), 2, 3));
        Assert.Equal(2, bisectRight.Right(boxes, new Box(1), 2, 3));
        Assert.Equal(2, bisectRight.Right(boxes, new Box(2), 2, 3));
        Assert.Equal(3, bisectRight.Right(boxes, new Box(3), 2, 3));
        Assert.Equal(3, bisectRight.Right(boxes, new Box(4), 2, 3));
        Assert.Equal(3, bisectRight.Right(boxes, new Box(5), 2, 3));
        Assert.Equal(3, bisectRight.Right(boxes, new Box(6), 2, 3));
    }

    // it("bisector(comparator).right(array, value) handles large sparse d3")
    [Fact]
    public void BisectorComparatorRightArrayValueHandlesLargeSparseD3()
    {
        var boxes = new SparseList<Box>();
        var bisectRight = D3.Bisector<Box, Box>(AscendingBox); // .right
        var i = 1 << 30;
        boxes[i++] = new Box(1);
        boxes[i++] = new Box(2);
        boxes[i++] = new Box(3);
        boxes[i++] = new Box(4);
        boxes[i++] = new Box(5);
        Assert.Equal(i - 5, bisectRight.Right(boxes, new Box(0), i - 5, i));
        Assert.Equal(i - 4, bisectRight.Right(boxes, new Box(1), i - 5, i));
        Assert.Equal(i - 3, bisectRight.Right(boxes, new Box(2), i - 5, i));
        Assert.Equal(i - 2, bisectRight.Right(boxes, new Box(3), i - 5, i));
        Assert.Equal(i - 1, bisectRight.Right(boxes, new Box(4), i - 5, i));
        Assert.Equal(i - 0, bisectRight.Right(boxes, new Box(5), i - 5, i));
        Assert.Equal(i - 0, bisectRight.Right(boxes, new Box(6), i - 5, i));
    }

    // it("bisector(comparator).left(array, value) supports an asymmetric (object, value) comparator")
    [Fact]
    public void BisectorComparatorLeftArrayValueSupportsAnAsymmetricObjectValueComparator()
    {
        var boxes = Boxes(1, 2, 3);
        var bisectLeft = D3.Bisector<Box, object?>(AscendingBoxValue); // .left
        Assert.Equal(0, bisectLeft.Left(boxes, 1));
        Assert.Equal(1, bisectLeft.Left(boxes, 2));
        Assert.Equal(2, bisectLeft.Left(boxes, 3));
    }

    // it.skip("bisector(comparator).left(array, value) keeps non-comparable values to the right")
    [Fact(Skip = "it.skip upstream: an asymmetric comparator cannot be used to test the search value for orderability")]
    public void BisectorComparatorLeftArrayValueKeepsNonComparableValuesToTheRight()
    {
        var boxes = Boxes(1, 2, null, null /* undefined */, double.NaN);
        var bisectLeft = D3.Bisector<Box, Box>(AscendingBox); // .left
        Assert.Equal(0, bisectLeft.Left(boxes, new Box(1)));
        Assert.Equal(1, bisectLeft.Left(boxes, new Box(2)));
        Assert.Equal(5, bisectLeft.Left(boxes, new Box(null)));
        Assert.Equal(5, bisectLeft.Left(boxes, new Box(null /* undefined */)));
        Assert.Equal(5, bisectLeft.Left(boxes, new Box(double.NaN)));
    }

    // it("bisector(accessor).left(array, value) keeps non-comparable values to the right")
    [Fact]
    public void BisectorAccessorLeftArrayValueKeepsNonComparableValuesToTheRight()
    {
        var boxes = Boxes(1, 2, null, null /* undefined */, double.NaN);
        var bisectLeft = D3.Bisector<Box, object?>(Unbox); // .left
        Assert.Equal(0, bisectLeft.Left(boxes, 1));
        Assert.Equal(1, bisectLeft.Left(boxes, 2));
        Assert.Equal(5, bisectLeft.Left(boxes, null));
        Assert.Equal(5, bisectLeft.Left(boxes, null /* undefined */));
        Assert.Equal(5, bisectLeft.Left(boxes, double.NaN));
    }

    // it("bisector(accessor).left(array, value) returns the index of an exact match")
    [Fact]
    public void BisectorAccessorLeftArrayValueReturnsTheIndexOfAnExactMatch()
    {
        var boxes = Boxes(1, 2, 3);
        var bisectLeft = D3.Bisector<Box, object?>(Unbox); // .left
        Assert.Equal(0, bisectLeft.Left(boxes, 1));
        Assert.Equal(1, bisectLeft.Left(boxes, 2));
        Assert.Equal(2, bisectLeft.Left(boxes, 3));
    }

    // it("bisector(accessor).left(array, value) returns the index of the first match")
    [Fact]
    public void BisectorAccessorLeftArrayValueReturnsTheIndexOfTheFirstMatch()
    {
        var boxes = Boxes(1, 2, 2, 3);
        var bisectLeft = D3.Bisector<Box, object?>(Unbox); // .left
        Assert.Equal(0, bisectLeft.Left(boxes, 1));
        Assert.Equal(1, bisectLeft.Left(boxes, 2));
        Assert.Equal(3, bisectLeft.Left(boxes, 3));
    }

    // it("bisector(accessor).left(array, value) returns the insertion point of a non-exact match")
    [Fact]
    public void BisectorAccessorLeftArrayValueReturnsTheInsertionPointOfANonExactMatch()
    {
        var boxes = Boxes(1, 2, 3);
        var bisectLeft = D3.Bisector<Box, object?>(Unbox); // .left
        Assert.Equal(0, bisectLeft.Left(boxes, 0.5));
        Assert.Equal(1, bisectLeft.Left(boxes, 1.5));
        Assert.Equal(2, bisectLeft.Left(boxes, 2.5));
        Assert.Equal(3, bisectLeft.Left(boxes, 3.5));
    }

    // it("bisector(accessor).left(array, value) has undefined behavior if the search value is unorderable")
    [Fact]
    public void BisectorAccessorLeftArrayValueHasUndefinedBehaviorIfTheSearchValueIsUnorderable()
    {
        var boxes = Boxes(1, 2, 3);
        var bisectLeft = D3.Bisector<Box, object?>(Unbox); // .left
        bisectLeft.Left(boxes, new ValueOfObject(double.NaN) /* new Date(NaN) */); // who knows what this will return!
        bisectLeft.Left(boxes, null /* undefined */);
        bisectLeft.Left(boxes, double.NaN);
    }

    // it("bisector(accessor).left(array, value, lo) observes the specified lower bound")
    [Fact]
    public void BisectorAccessorLeftArrayValueLoObservesTheSpecifiedLowerBound()
    {
        var boxes = Boxes(1, 2, 3, 4, 5);
        var bisectLeft = D3.Bisector<Box, object?>(Unbox); // .left
        Assert.Equal(2, bisectLeft.Left(boxes, 0, 2));
        Assert.Equal(2, bisectLeft.Left(boxes, 1, 2));
        Assert.Equal(2, bisectLeft.Left(boxes, 2, 2));
        Assert.Equal(2, bisectLeft.Left(boxes, 3, 2));
        Assert.Equal(3, bisectLeft.Left(boxes, 4, 2));
        Assert.Equal(4, bisectLeft.Left(boxes, 5, 2));
        Assert.Equal(5, bisectLeft.Left(boxes, 6, 2));
    }

    // it("bisector(accessor).left(array, value, lo, hi) observes the specified bounds")
    [Fact]
    public void BisectorAccessorLeftArrayValueLoHiObservesTheSpecifiedBounds()
    {
        var boxes = Boxes(1, 2, 3, 4, 5);
        var bisectLeft = D3.Bisector<Box, object?>(Unbox); // .left
        Assert.Equal(2, bisectLeft.Left(boxes, 0, 2, 3));
        Assert.Equal(2, bisectLeft.Left(boxes, 1, 2, 3));
        Assert.Equal(2, bisectLeft.Left(boxes, 2, 2, 3));
        Assert.Equal(2, bisectLeft.Left(boxes, 3, 2, 3));
        Assert.Equal(3, bisectLeft.Left(boxes, 4, 2, 3));
        Assert.Equal(3, bisectLeft.Left(boxes, 5, 2, 3));
        Assert.Equal(3, bisectLeft.Left(boxes, 6, 2, 3));
    }

    // it("bisector(accessor).left(array, value) handles large sparse d3")
    [Fact]
    public void BisectorAccessorLeftArrayValueHandlesLargeSparseD3()
    {
        var boxes = new SparseList<Box>();
        var bisectLeft = D3.Bisector<Box, object?>(Unbox); // .left
        var i = 1 << 30;
        boxes[i++] = new Box(1);
        boxes[i++] = new Box(2);
        boxes[i++] = new Box(3);
        boxes[i++] = new Box(4);
        boxes[i++] = new Box(5);
        Assert.Equal(i - 5, bisectLeft.Left(boxes, 0, i - 5, i));
        Assert.Equal(i - 5, bisectLeft.Left(boxes, 1, i - 5, i));
        Assert.Equal(i - 4, bisectLeft.Left(boxes, 2, i - 5, i));
        Assert.Equal(i - 3, bisectLeft.Left(boxes, 3, i - 5, i));
        Assert.Equal(i - 2, bisectLeft.Left(boxes, 4, i - 5, i));
        Assert.Equal(i - 1, bisectLeft.Left(boxes, 5, i - 5, i));
        Assert.Equal(i - 0, bisectLeft.Left(boxes, 6, i - 5, i));
    }

    // it("bisector(accessor).right(array, value) returns the index after an exact match")
    [Fact]
    public void BisectorAccessorRightArrayValueReturnsTheIndexAfterAnExactMatch()
    {
        var boxes = Boxes(1, 2, 3);
        var bisectRight = D3.Bisector<Box, object?>(Unbox); // .right
        Assert.Equal(1, bisectRight.Right(boxes, 1));
        Assert.Equal(2, bisectRight.Right(boxes, 2));
        Assert.Equal(3, bisectRight.Right(boxes, 3));
    }

    // it("bisector(accessor).right(array, value) returns the index after the last match")
    [Fact]
    public void BisectorAccessorRightArrayValueReturnsTheIndexAfterTheLastMatch()
    {
        var boxes = Boxes(1, 2, 2, 3);
        var bisectRight = D3.Bisector<Box, object?>(Unbox); // .right
        Assert.Equal(1, bisectRight.Right(boxes, 1));
        Assert.Equal(3, bisectRight.Right(boxes, 2));
        Assert.Equal(4, bisectRight.Right(boxes, 3));
    }

    // it("bisector(accessor).right(array, value) returns the insertion point of a non-exact match")
    [Fact]
    public void BisectorAccessorRightArrayValueReturnsTheInsertionPointOfANonExactMatch()
    {
        var boxes = Boxes(1, 2, 3);
        var bisectRight = D3.Bisector<Box, object?>(Unbox); // .right
        Assert.Equal(0, bisectRight.Right(boxes, 0.5));
        Assert.Equal(1, bisectRight.Right(boxes, 1.5));
        Assert.Equal(2, bisectRight.Right(boxes, 2.5));
        Assert.Equal(3, bisectRight.Right(boxes, 3.5));
    }

    // it("bisector(accessor).right(array, value, lo) observes the specified lower bound")
    [Fact]
    public void BisectorAccessorRightArrayValueLoObservesTheSpecifiedLowerBound()
    {
        var boxes = Boxes(1, 2, 3, 4, 5);
        var bisectRight = D3.Bisector<Box, object?>(Unbox); // .right
        Assert.Equal(2, bisectRight.Right(boxes, 0, 2));
        Assert.Equal(2, bisectRight.Right(boxes, 1, 2));
        Assert.Equal(2, bisectRight.Right(boxes, 2, 2));
        Assert.Equal(3, bisectRight.Right(boxes, 3, 2));
        Assert.Equal(4, bisectRight.Right(boxes, 4, 2));
        Assert.Equal(5, bisectRight.Right(boxes, 5, 2));
        Assert.Equal(5, bisectRight.Right(boxes, 6, 2));
    }

    // it("bisector(accessor).right(array, value, lo, hi) observes the specified bounds")
    [Fact]
    public void BisectorAccessorRightArrayValueLoHiObservesTheSpecifiedBounds()
    {
        var boxes = Boxes(1, 2, 3, 4, 5);
        var bisectRight = D3.Bisector<Box, object?>(Unbox); // .right
        Assert.Equal(2, bisectRight.Right(boxes, 0, 2, 3));
        Assert.Equal(2, bisectRight.Right(boxes, 1, 2, 3));
        Assert.Equal(2, bisectRight.Right(boxes, 2, 2, 3));
        Assert.Equal(3, bisectRight.Right(boxes, 3, 2, 3));
        Assert.Equal(3, bisectRight.Right(boxes, 4, 2, 3));
        Assert.Equal(3, bisectRight.Right(boxes, 5, 2, 3));
        Assert.Equal(3, bisectRight.Right(boxes, 6, 2, 3));
    }

    // it("bisector(accessor).right(array, value) handles large sparse d3")
    [Fact]
    public void BisectorAccessorRightArrayValueHandlesLargeSparseD3()
    {
        var boxes = new SparseList<Box>();
        var bisectRight = D3.Bisector<Box, object?>(Unbox); // .right
        var i = 1 << 30;
        boxes[i++] = new Box(1);
        boxes[i++] = new Box(2);
        boxes[i++] = new Box(3);
        boxes[i++] = new Box(4);
        boxes[i++] = new Box(5);
        Assert.Equal(i - 5, bisectRight.Right(boxes, 0, i - 5, i));
        Assert.Equal(i - 4, bisectRight.Right(boxes, 1, i - 5, i));
        Assert.Equal(i - 3, bisectRight.Right(boxes, 2, i - 5, i));
        Assert.Equal(i - 2, bisectRight.Right(boxes, 3, i - 5, i));
        Assert.Equal(i - 1, bisectRight.Right(boxes, 4, i - 5, i));
        Assert.Equal(i - 0, bisectRight.Right(boxes, 5, i - 5, i));
        Assert.Equal(i - 0, bisectRight.Right(boxes, 6, i - 5, i));
    }

    // it("bisector(accessor).center(array, value) returns the closest index")
    [Fact]
    public void BisectorAccessorCenterArrayValueReturnsTheClosestIndex()
    {
        var data = new double[] { 0, 1, 2, 3, 4 };
        var bisectCenter = D3.Bisector<double, double>(d => +d); // .center
        Assert.Equal(2, bisectCenter.Center(data, 2));
        Assert.Equal(2, bisectCenter.Center(data, 2.2));
        Assert.Equal(3, bisectCenter.Center(data, 2.6));
        Assert.Equal(3, bisectCenter.Center(data, 3));
        Assert.Equal(4, bisectCenter.Center(data, 4));
        Assert.Equal(4, bisectCenter.Center(data, 4.5));
    }

    // it("bisector(comparator).center(array, value) returns the closest index")
    [Fact]
    public void BisectorComparatorCenterArrayValueReturnsTheClosestIndex()
    {
        var data = new double[] { 0, 1, 2, 3, 4 };
        var bisectCenter = D3.Bisector<double, double>((d, x) => +d - x); // .center
        Assert.Equal(2, bisectCenter.Center(data, 2));
        Assert.Equal(2, bisectCenter.Center(data, 2.2));
        Assert.Equal(3, bisectCenter.Center(data, 2.6));
        Assert.Equal(3, bisectCenter.Center(data, 3));
    }

    // it("bisector(comparator).center(empty, value) returns zero")
    [Fact]
    public void BisectorComparatorCenterEmptyValueReturnsZero()
    {
        // JS `() => { throw }` has length 0, so d3 treats it as an accessor; it must never be called.
        Assert.Equal(0, D3.Bisector<double, double>(d => throw new InvalidOperationException()).Center(System.Array.Empty<double>(), 1));
    }

    // it("bisector(ascending).center(array, value) returns the left value")
    [Fact]
    public void BisectorAscendingCenterArrayValueReturnsTheLeftValue()
    {
        var data = new double[] { 0, 1, 2, 3, 4 };
        var bisectCenter = D3.Bisector<double, double>(D3.Ascending); // .center
        Assert.Equal(2, bisectCenter.Center(data, 2.0));
        Assert.Equal(3, bisectCenter.Center(data, 2.2));
        Assert.Equal(3, bisectCenter.Center(data, 2.6));
        Assert.Equal(3, bisectCenter.Center(data, 3.0));
    }

    // it("bisector(ordinalAccessor).center(array, value) returns the left value")
    [Fact]
    public void BisectorOrdinalAccessorCenterArrayValueReturnsTheLeftValue()
    {
        var data = new[] { "aa", "bb", "cc", "dd", "ee" };
        var bisectCenter = D3.Bisector<string, string>(d => d); // .center
        Assert.Equal(2, bisectCenter.Center(data, "cc"));
        Assert.Equal(3, bisectCenter.Center(data, "ce"));
        Assert.Equal(3, bisectCenter.Center(data, "cf"));
        Assert.Equal(3, bisectCenter.Center(data, "dd"));
    }
}
