// Port of d3-dsv/test/autoType-test.js
using static D3Net.Tests.DsvAssert;

namespace D3Net.Tests;

public class DsvAutoTypeTest
{
    // JS new Date("…Z") / Date.UTC: a UTC DateTime.
    private static DateTime Utc(int y, int mo, int d, int h = 0, int mi = 0) => new(y, mo, d, h, mi, 0, DateTimeKind.Utc);

    // JS new Date("…") of a date-time without offset: local time.
    private static DateTime Local(int y, int mo, int d, int h = 0, int mi = 0) => new(y, mo, d, h, mi, 0, DateTimeKind.Local);

    // it("autoType(object) mutates in-place")
    [Fact]
    public void AutoTypeObjectMutatesInPlace()
    {
        var @object = O(("foo", "4.2"));
        Assert.Same(@object, D3.AutoType(@object));
        DsvAssert.DeepStrictEqual(O(("foo", 4.2)), @object);
    }

    // it("autoType(object) detects numbers")
    [Fact]
    public void AutoTypeObjectDetectsNumbers()
    {
        DsvAssert.DeepStrictEqual(O(("foo", 4.2)), D3.AutoType(O(("foo", "4.2"))));
        DsvAssert.DeepStrictEqual(O(("foo", 4.2)), D3.AutoType(O(("foo", "04.2"))));
        DsvAssert.DeepStrictEqual(O(("foo", -4.2)), D3.AutoType(O(("foo", "-4.2"))));
        DsvAssert.DeepStrictEqual(O(("foo", 10000)), D3.AutoType(O(("foo", "1e4"))));
    }

    // it("autoType(object) detects NaN")
    [Fact]
    public void AutoTypeObjectDetectsNaN()
    {
        Assert.True(D3.AutoType(O(("foo", "NaN")))["foo"] is double d && double.IsNaN(d));
    }

    // https://www.ecma-international.org/ecma-262/9.0/index.html#sec-date-time-string-format
    // When the time zone offset is absent, date-only forms are interpreted as a UTC time and date-time forms are interpreted as a local time.
    // YYYY is ambiguous with number, so the number takes priority.
    // it("autoType(object) detects dates")
    [Fact]
    public void AutoTypeObjectDetectsDates()
    {
        DsvAssert.DeepStrictEqual(O(("foo", Utc(2018, 1, 1))), D3.AutoType(O(("foo", "2018-01"))));
        DsvAssert.DeepStrictEqual(O(("foo", Utc(2018, 1, 1))), D3.AutoType(O(("foo", "2018-01-01"))));
    }

    // it("autoType(object) detects extended years")
    // JS: assert.deepStrictEqual(autoType({foo: "-010001-01-01T00:00:00Z"}), {foo: new Date("-010001-01-01T00:00:00Z")});
    // JS: assert.deepStrictEqual(autoType({foo: "+010001-01-01T00:00:00Z"}), {foo: new Date("+010001-01-01T00:00:00Z")});
    // Extended years inside the DateTime range (e.g. "+002018-01-01") are tested in ExtraDsvTest.
    [Fact(Skip = "JS-only: years -10001 and +10001 are outside the range of System.DateTime (0001–9999), which represents JS Date here; autoType leaves such values as strings (see reports/Dsv.md)")]
    public void AutoTypeObjectDetectsExtendedYears()
    {
    }

    // it("autoType(object) detects date-times")
    [Fact]
    public void AutoTypeObjectDetectsDateTimes()
    {
        DsvAssert.DeepStrictEqual(O(("foo", Utc(2018, 1, 1))), D3.AutoType(O(("foo", "2018T00:00Z"))));
        DsvAssert.DeepStrictEqual(O(("foo", Utc(2017, 12, 31, 16))), D3.AutoType(O(("foo", "2018T00:00+08:00"))));
        DsvAssert.DeepStrictEqual(O(("foo", Local(2018, 1, 1, 12, 23))), D3.AutoType(O(("foo", "2018-01T12:23"))));
        DsvAssert.DeepStrictEqual(O(("foo", Utc(2018, 1, 1, 12, 23))), D3.AutoType(O(("foo", "2018-01T12:23Z"))));
        DsvAssert.DeepStrictEqual(O(("foo", Utc(2018, 1, 1, 12, 23))), D3.AutoType(O(("foo", "2018-01T12:23+00:00"))));
        DsvAssert.DeepStrictEqual(O(("foo", Local(2018, 1, 1))), D3.AutoType(O(("foo", "2018-01-01T00:00"))));
        DsvAssert.DeepStrictEqual(O(("foo", Utc(2018, 1, 1))), D3.AutoType(O(("foo", "2018-01-01T00:00+00:00"))));
        DsvAssert.DeepStrictEqual(O(("foo", Utc(2018, 1, 1))), D3.AutoType(O(("foo", "2018-01-01T00:00-00:00"))));
    }

    // it("autoType(object) detects booleans")
    [Fact]
    public void AutoTypeObjectDetectsBooleans()
    {
        DsvAssert.DeepStrictEqual(O(("foo", true)), D3.AutoType(O(("foo", "true"))));
        DsvAssert.DeepStrictEqual(O(("foo", false)), D3.AutoType(O(("foo", "false"))));
    }

    // it("autoType(object) detects null")
    [Fact]
    public void AutoTypeObjectDetectsNull()
    {
        DsvAssert.DeepStrictEqual(O(("foo", null)), D3.AutoType(O(("foo", ""))));
    }

    // it("autoType(object) detects strings")
    [Fact]
    public void AutoTypeObjectDetectsStrings()
    {
        foreach (var s in new[] { "yes", "no", "01/01/2018", "January 1, 2018", "1,431", "$1.00", "(1.00)", "Nan", "True", "False", "TRUE", "FALSE", "NAN", "nan", "NA", "na" })
        {
            DsvAssert.DeepStrictEqual(O(("foo", s)), D3.AutoType(O(("foo", s))));
        }
    }

    // it("autoType(object) ignores leading and trailing whitespace")
    [Fact]
    public void AutoTypeObjectIgnoresLeadingAndTrailingWhitespace()
    {
        DsvAssert.DeepStrictEqual(O(("foo", 4.2)), D3.AutoType(O(("foo", " 4.2 "))));
        DsvAssert.DeepStrictEqual(O(("foo", -4.2)), D3.AutoType(O(("foo", " -4.2 "))));
        DsvAssert.DeepStrictEqual(O(("foo", 10000)), D3.AutoType(O(("foo", " 1e4 "))));
        DsvAssert.DeepStrictEqual(O(("foo", Utc(2018, 1, 1))), D3.AutoType(O(("foo", " 2018-01 "))));
        DsvAssert.DeepStrictEqual(O(("foo", Utc(2018, 1, 1))), D3.AutoType(O(("foo", " 2018T00:00Z "))));
        Assert.True(D3.AutoType(O(("foo", " NaN ")))["foo"] is double d && double.IsNaN(d));
        DsvAssert.DeepStrictEqual(O(("foo", true)), D3.AutoType(O(("foo", " true "))));
        DsvAssert.DeepStrictEqual(O(("foo", null)), D3.AutoType(O(("foo", " "))));
    }

    // it("autoType(array) mutates in-place")
    [Fact]
    public void AutoTypeArrayMutatesInPlace()
    {
        var array = new object?[] { "4.2" };
        Assert.Same(array, D3.AutoType(array));
        DsvAssert.DeepStrictEqual(new object?[] { 4.2 }, array);
    }

    // it("autoType(array) can take an array")
    [Fact]
    public void AutoTypeArrayCanTakeAnArray()
    {
        DsvAssert.DeepStrictEqual(new object?[] { 4.2, Utc(2018, 1, 1) }, D3.AutoType(new object?[] { "4.2", " 2018-01 " }));
    }
}
