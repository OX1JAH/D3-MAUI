// Port of d3-interpolate/test/object-test.js
using static D3Net.Tests.InterpolateAsserts;

namespace D3Net.Tests;

// JS objects are Dictionary<string, object?> here.
public class InterpolateObjectTest
{
    private static Dictionary<string, object?> O(params (string k, object? v)[] props) =>
        props.ToDictionary(p => p.k, p => p.v);

    // it("interpolateObject(a, b) interpolates defined properties in a and b")
    [Fact]
    public void InterpolateObjectInterpolatesDefinedPropertiesInAAndB()
    {
        DeepStrictEqual(O(("a", 3.0), ("b", 18.0)), D3.InterpolateObject(O(("a", 2.0), ("b", 12.0)), O(("a", 4.0), ("b", 24.0)))(0.5));
    }

    // it("interpolateObject(a, b) interpolates inherited properties in a and b")
    // JS: function a(a) { this.a = a; } a.prototype.b = 12; — for…in and `in` see the inherited b, so new a(2) behaves
    // as {a: 2, b: 12}. C# has no prototypes; the instances are written with the inherited property flattened in.
    [Fact]
    public void InterpolateObjectInterpolatesInheritedPropertiesInAAndB()
    {
        static Dictionary<string, object?> A(double a) => O(("a", a), ("b", 12.0));
        DeepStrictEqual(O(("a", 3.0), ("b", 12.0)), D3.InterpolateObject(A(2), O(("a", 4.0), ("b", 12.0)))(0.5));
        DeepStrictEqual(O(("a", 3.0), ("b", 12.0)), D3.InterpolateObject(O(("a", 2.0), ("b", 12.0)), A(4))(0.5));
        DeepStrictEqual(O(("a", 3.0), ("b", 12.0)), D3.InterpolateObject(A(4), A(2))(0.5));
    }

    // it("interpolateObject(a, b) interpolates color properties as rgb")
    [Fact]
    public void InterpolateObjectInterpolatesColorPropertiesAsRgb()
    {
        DeepStrictEqual(O(("background", "rgb(128, 64, 0)")), D3.InterpolateObject(O(("background", "red")), O(("background", "green")))(0.5));
        DeepStrictEqual(O(("fill", "rgb(128, 64, 0)")), D3.InterpolateObject(O(("fill", "red")), O(("fill", "green")))(0.5));
        DeepStrictEqual(O(("stroke", "rgb(128, 64, 0)")), D3.InterpolateObject(O(("stroke", "red")), O(("stroke", "green")))(0.5));
        DeepStrictEqual(O(("color", "rgb(128, 64, 0)")), D3.InterpolateObject(O(("color", "red")), O(("color", "green")))(0.5));
    }

    // it("interpolateObject(a, b) interpolates nested objects and arrays")
    [Fact]
    public void InterpolateObjectInterpolatesNestedObjectsAndArrays()
    {
        DeepStrictEqual(O(("foo", new object[] { 3.0, 18.0 })),
            D3.InterpolateObject(O(("foo", new object[] { 2.0, 12.0 })), O(("foo", new object[] { 4.0, 24.0 })))(0.5));
        DeepStrictEqual(O(("foo", O(("bar", new object[] { 3.0, 18.0 })))),
            D3.InterpolateObject(O(("foo", O(("bar", new object[] { 2.0, 12.0 })))), O(("foo", O(("bar", new object[] { 4.0, 24.0 })))))(0.5));
    }

    // it("interpolateObject(a, b) ignores properties in a that are not in b")
    [Fact]
    public void InterpolateObjectIgnoresPropertiesInAThatAreNotInB()
    {
        DeepStrictEqual(O(("foo", 3.0)), D3.InterpolateObject(O(("foo", 2.0), ("bar", 12.0)), O(("foo", 4.0)))(0.5));
    }

    // it("interpolateObject(a, b) uses constant properties in b that are not in a")
    [Fact]
    public void InterpolateObjectUsesConstantPropertiesInBThatAreNotInA()
    {
        DeepStrictEqual(O(("foo", 3.0), ("bar", 12.0)), D3.InterpolateObject(O(("foo", 2.0)), O(("foo", 4.0), ("bar", 12.0)))(0.5));
    }

    // it("interpolateObject(a, b) treats undefined as an empty object")
    [Fact]
    public void InterpolateObjectTreatsUndefinedAsAnEmptyObject()
    {
        DeepStrictEqual(O(("foo", 2.0)), D3.InterpolateObject(double.NaN, O(("foo", 2.0)))(0.5));
        DeepStrictEqual(O(), D3.InterpolateObject(O(("foo", 2.0)), null)(0.5));
        DeepStrictEqual(O(("foo", 2.0)), D3.InterpolateObject(null, O(("foo", 2.0)))(0.5));
        DeepStrictEqual(O(), D3.InterpolateObject(O(("foo", 2.0)), (object?)null)(0.5));
        DeepStrictEqual(O(("foo", 2.0)), D3.InterpolateObject((object?)null, O(("foo", 2.0)))(0.5));
        DeepStrictEqual(O(), D3.InterpolateObject(null, double.NaN)(0.5));
    }

    // it("interpolateObject(a, b) interpolates objects without prototype")
    [Fact]
    public void InterpolateObjectInterpolatesObjectsWithoutPrototype()
    {
        DeepStrictEqual(O(("foo", 1.0)), D3.InterpolateObject(O(("foo", 0.0)), O(("foo", 2.0)))(0.5));
    }
}
