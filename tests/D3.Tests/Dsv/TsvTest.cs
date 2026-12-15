// Port of d3-dsv/test/tsv-test.js
using static D3Net.Tests.DsvAssert;

namespace D3Net.Tests;

public class DsvTsvTest
{
    // it("tsvParse(string) returns the expected objects")
    [Fact]
    public void TsvParseStringReturnsTheExpectedObjects()
    {
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", "1"), ("b", "2"), ("c", "3")) }, "a", "b", "c"), D3.TsvParse("a\tb\tc\n1\t2\t3\n"));
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("Hello", "42"), ("World", "\"fish\"")) }, "Hello", "World"), D3.TsvParse(File.ReadAllText(TestPaths.Data("Dsv", "data", "sample.tsv"))));
    }

    // it("tsvParse(string) does not strip whitespace")
    [Fact]
    public void TsvParseStringDoesNotStripWhitespace()
    {
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", " 1"), ("b", " 2"), ("c", "3")) }, "a", "b", "c"), D3.TsvParse("a\tb\tc\n 1\t 2\t3\n"));
    }

    // it("tsvParse(string) parses quoted values")
    [Fact]
    public void TsvParseStringParsesQuotedValues()
    {
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", "1"), ("b", "2"), ("c", "3")) }, "a", "b", "c"), D3.TsvParse("a\tb\tc\n\"1\"\t2\t3"));
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", "1"), ("b", "2"), ("c", "3")) }, "a", "b", "c"), D3.TsvParse("a\tb\tc\n\"1\"\t2\t3\n"));
    }

    // it("tsvParse(string) parses quoted values with quotes")
    [Fact]
    public void TsvParseStringParsesQuotedValuesWithQuotes()
    {
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", "\"hello\"")) }, "a"), D3.TsvParse("a\n\"\"\"hello\"\"\""));
    }

    // it("tsvParse(string) parses quoted values with newlines")
    [Fact]
    public void TsvParseStringParsesQuotedValuesWithNewlines()
    {
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", "new\nline")) }, "a"), D3.TsvParse("a\n\"new\nline\""));
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", "new\rline")) }, "a"), D3.TsvParse("a\n\"new\rline\""));
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", "new\r\nline")) }, "a"), D3.TsvParse("a\n\"new\r\nline\""));
    }

    // it("tsvParse(string) observes Unix, Mac and DOS newlines")
    [Fact]
    public void TsvParseStringObservesUnixMacAndDOSNewlines()
    {
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", "1"), ("b", "2"), ("c", "3")), O(("a", "4"), ("b", "5"), ("c", "6")), O(("a", "7"), ("b", "8"), ("c", "9")) }, "a", "b", "c"), D3.TsvParse("a\tb\tc\n1\t2\t3\n4\t5\t\"6\"\n7\t8\t9"));
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", "1"), ("b", "2"), ("c", "3")), O(("a", "4"), ("b", "5"), ("c", "6")), O(("a", "7"), ("b", "8"), ("c", "9")) }, "a", "b", "c"), D3.TsvParse("a\tb\tc\r1\t2\t3\r4\t5\t\"6\"\r7\t8\t9"));
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", "1"), ("b", "2"), ("c", "3")), O(("a", "4"), ("b", "5"), ("c", "6")), O(("a", "7"), ("b", "8"), ("c", "9")) }, "a", "b", "c"), D3.TsvParse("a\tb\tc\r\n1\t2\t3\r\n4\t5\t\"6\"\r\n7\t8\t9"));
    }

    // it("tsvParse(string, row) returns the expected converted objects")
    [Fact]
    public void TsvParseStringRowReturnsTheExpectedConvertedObjects()
    {
        // JS: function row(d) { d.Hello = -d.Hello; return d; }
        DsvObject row(DsvRow d) { var o = new DsvObject(d); o["Hello"] = -Js.ToNumber(d["Hello"]); return o; }
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("Hello", -42), ("World", "\"fish\"")) }, "Hello", "World"), D3.TsvParse(File.ReadAllText(TestPaths.Data("Dsv", "data", "sample.tsv")), row));
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", "1"), ("b", "2"), ("c", "3")) }, "a", "b", "c"), D3.TsvParse("a\tb\tc\n1\t2\t3\n", d => d));
    }

    // it("tsvParse(string, row) skips rows if row returns null or undefined")
    [Fact]
    public void TsvParseStringRowSkipsRowsIfRowReturnsNullOrUndefined()
    {
        // JS: function row(d, i) { return [d, null, undefined, false][i]; }
        object? row(DsvRow d, int i) => new object?[] { d, null, null /* undefined */, false }[i];
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("field", "42")), false }, "field"), D3.TsvParse("field\n42\n\n\n\n", row));
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", "2"), ("b", "3"), ("c", "4")) }, "a", "b", "c"), D3.TsvParse("a\tb\tc\n1\t2\t3\n2\t3\t4", d => (Js.ToInt32(Js.ToNumber(d["a"])) & 1) != 0 ? null : d));
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", "2"), ("b", "3"), ("c", "4")) }, "a", "b", "c"), D3.TsvParse("a\tb\tc\n1\t2\t3\n2\t3\t4", d => (Js.ToInt32(Js.ToNumber(d["a"])) & 1) != 0 ? null /* undefined */ : d));
    }

    // it("tsvParse(string, row) invokes row(d, i) for each row d, in order")
    [Fact]
    public void TsvParseStringRowInvokesRowDIForEachRowDInOrder()
    {
        var rows = new List<object?>();
        // JS: tsvParse("a\n1\n2\n3\n4", function(d, i) { rows.push({d: d, i: i}); });
        D3.TsvParse("a\n1\n2\n3\n4", (d, i) => { rows.Add(O(("d", d), ("i", i))); return (object?)null; });
        DsvAssert.DeepStrictEqual(new object?[] { O(("d", O(("a", "1"))), ("i", 0)), O(("d", O(("a", "2"))), ("i", 1)), O(("d", O(("a", "3"))), ("i", 2)), O(("d", O(("a", "4"))), ("i", 3)) }, rows);
    }

    // it("tsvParse(string) accepts numbers as names")
    [Fact]
    public void TsvParseStringAcceptsNumbersAsNames()
    {
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("11", "a"), ("22", "b"), ("33", "0")) }, "11", "22", "33"), D3.TsvParse("11\t22\t33\n\"a\"\tb\t0"));
    }

    // it("tsvParseRows(string) returns the expected array of array of string")
    [Fact]
    public void TsvParseRowsStringReturnsTheExpectedArrayOfArrayOfString()
    {
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "a", "b", "c" } }, D3.TsvParseRows("a\tb\tc\n"));
    }

    // it("tsvParseRows(string) parses quoted values")
    [Fact]
    public void TsvParseRowsStringParsesQuotedValues()
    {
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "1", "2", "3" } }, D3.TsvParseRows("\"1\"\t2\t3\n"));
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "hello" } }, D3.TsvParseRows("\"hello\""));
    }

    // it("tsvParseRows(string) parses quoted values with quotes")
    [Fact]
    public void TsvParseRowsStringParsesQuotedValuesWithQuotes()
    {
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "\"hello\"" } }, D3.TsvParseRows("\"\"\"hello\"\"\""));
    }

    // it("tsvParseRows(string) parses quoted values with newlines")
    [Fact]
    public void TsvParseRowsStringParsesQuotedValuesWithNewlines()
    {
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "new\nline" } }, D3.TsvParseRows("\"new\nline\""));
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "new\rline" } }, D3.TsvParseRows("\"new\rline\""));
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "new\r\nline" } }, D3.TsvParseRows("\"new\r\nline\""));
    }

    // it("tsvParseRows(string) parses Unix, Mac and DOS newlines")
    [Fact]
    public void TsvParseRowsStringParsesUnixMacAndDOSNewlines()
    {
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "a", "b", "c" }, new object?[] { "1", "2", "3" }, new object?[] { "4", "5", "6" }, new object?[] { "7", "8", "9" } }, D3.TsvParseRows("a\tb\tc\n1\t2\t3\n4\t5\t\"6\"\n7\t8\t9"));
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "a", "b", "c" }, new object?[] { "1", "2", "3" }, new object?[] { "4", "5", "6" }, new object?[] { "7", "8", "9" } }, D3.TsvParseRows("a\tb\tc\r1\t2\t3\r4\t5\t\"6\"\r7\t8\t9"));
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "a", "b", "c" }, new object?[] { "1", "2", "3" }, new object?[] { "4", "5", "6" }, new object?[] { "7", "8", "9" } }, D3.TsvParseRows("a\tb\tc\r\n1\t2\t3\r\n4\t5\t\"6\"\r\n7\t8\t9"));
    }

    // it("tsvParseRows(string, row) returns the expected converted array of array of string")
    [Fact]
    public void TsvParseRowsStringRowReturnsTheExpectedConvertedArrayOfArrayOfString()
    {
        // JS: function row(d, i) { if (i) d[0] = -d[0]; return d; }
        object?[] row(List<string> d, int i) { var r = d.Cast<object?>().ToArray(); if (i != 0) r[0] = -Js.ToNumber(d[0]); return r; }
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "Hello", "World" }, new object?[] { -42, "\"fish\"" } }, D3.TsvParseRows(File.ReadAllText(TestPaths.Data("Dsv", "data", "sample.tsv")), row));
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "a", "b", "c" }, new object?[] { "1", "2", "3" } }, D3.TsvParseRows("a\tb\tc\n1\t2\t3\n", d => d));
    }

    // it("tsvParseRows(string, row) skips rows if row returns null or undefined")
    [Fact]
    public void TsvParseRowsStringRowSkipsRowsIfRowReturnsNullOrUndefined()
    {
        // JS: function row(d, i) { return [d, null, undefined, false][i]; }
        object? row(List<string> d, int i) => new object?[] { d, null, null /* undefined */, false }[i];
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "field" }, false }, D3.TsvParseRows("field\n42\n\n\n", row));
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "a", "b", "c" }, new object?[] { "2", "3", "4" } }, D3.TsvParseRows("a\tb\tc\n1\t2\t3\n2\t3\t4", (d, i) => (i & 1) != 0 ? null : d));
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "a", "b", "c" }, new object?[] { "2", "3", "4" } }, D3.TsvParseRows("a\tb\tc\n1\t2\t3\n2\t3\t4", (d, i) => (i & 1) != 0 ? null /* undefined */ : d));
    }

    // it("tsvParseRows(string, row) invokes row(d, i) for each row d, in order")
    [Fact]
    public void TsvParseRowsStringRowInvokesRowDIForEachRowDInOrder()
    {
        var rows = new List<object?>();
        // JS: tsvParseRows("a\n1\n2\n3\n4", function(d, i) { rows.push({d: d, i: i}); });
        D3.TsvParseRows("a\n1\n2\n3\n4", (d, i) => { rows.Add(O(("d", d), ("i", i))); return (object?)null; });
        DsvAssert.DeepStrictEqual(new object?[] { O(("d", new object?[] { "a" }), ("i", 0)), O(("d", new object?[] { "1" }), ("i", 1)), O(("d", new object?[] { "2" }), ("i", 2)), O(("d", new object?[] { "3" }), ("i", 3)), O(("d", new object?[] { "4" }), ("i", 4)) }, rows);
    }

    // it("tsvFormat(array) takes an array of objects as input")
    [Fact]
    public void TsvFormatArrayTakesAnArrayOfObjectsAsInput()
    {
        DsvAssert.DeepStrictEqual("a\tb\tc\n1\t2\t3", D3.TsvFormat(new DsvObject[] { O(("a", 1), ("b", 2), ("c", 3)) }));
    }

    // it("tsvFormat(array) escapes field names and values containing delimiters")
    [Fact]
    public void TsvFormatArrayEscapesFieldNamesAndValuesContainingDelimiters()
    {
        DsvAssert.DeepStrictEqual("\"foo\tbar\"\ntrue", D3.TsvFormat(new DsvObject[] { O(("foo\tbar", true)) }));
        DsvAssert.DeepStrictEqual("field\n\"foo\tbar\"", D3.TsvFormat(new DsvObject[] { O(("field", "foo\tbar")) }));
    }

    // it("tsvFormat(array) computes the union of all fields")
    [Fact]
    public void TsvFormatArrayComputesTheUnionOfAllFields()
    {
        DsvAssert.DeepStrictEqual("a\tb\tc\n1\t\t\n1\t2\t\n1\t2\t3\n\t1\t2\n\t\t1", D3.TsvFormat(new DsvObject[] { O(("a", 1)), O(("a", 1), ("b", 2)), O(("a", 1), ("b", 2), ("c", 3)), O(("b", 1), ("c", 2)), O(("c", 1)) }));
    }

    // it("tsvFormat(array) orders fields by first-seen")
    [Fact]
    public void TsvFormatArrayOrdersFieldsByFirstSeen()
    {
        DsvAssert.DeepStrictEqual("a\tb\tc\n1\t2\t\n\t4\t3\n1\t2\t5", D3.TsvFormat(new DsvObject[] { O(("a", 1), ("b", 2)), O(("c", 3), ("b", 4)), O(("c", 5), ("a", 1), ("b", 2)) }));
    }

    // it("tsvFormat(array, columns) observes the specified array of column names")
    [Fact]
    public void TsvFormatArrayColumnsObservesTheSpecifiedArrayOfColumnNames()
    {
        DsvAssert.DeepStrictEqual("c\tb\ta\n3\t2\t1", D3.TsvFormat(new DsvObject[] { O(("a", 1), ("b", 2), ("c", 3)) }, new object?[] { "c", "b", "a" }));
        DsvAssert.DeepStrictEqual("c\ta\n3\t1", D3.TsvFormat(new DsvObject[] { O(("a", 1), ("b", 2), ("c", 3)) }, new object?[] { "c", "a" }));
        DsvAssert.DeepStrictEqual("\n", D3.TsvFormat(new DsvObject[] { O(("a", 1), ("b", 2), ("c", 3)) }, new object?[] {  }));
        DsvAssert.DeepStrictEqual("d\n", D3.TsvFormat(new DsvObject[] { O(("a", 1), ("b", 2), ("c", 3)) }, new object?[] { "d" }));
    }

    // it("tsvFormatRows(array) takes an array of array of string as input")
    [Fact]
    public void TsvFormatRowsArrayTakesAnArrayOfArrayOfStringAsInput()
    {
        DsvAssert.DeepStrictEqual("a\tb\tc\n1\t2\t3", D3.TsvFormatRows(new object?[][] { new object?[] { "a", "b", "c" }, new object?[] { "1", "2", "3" } }));
    }

    // it("tsvFormatRows(array) separates lines using Unix newline")
    [Fact]
    public void TsvFormatRowsArraySeparatesLinesUsingUnixNewline()
    {
        DsvAssert.DeepStrictEqual("\n", D3.TsvFormatRows(new object?[][] { new object?[] {  }, new object?[] {  } }));
    }

    // it("tsvFormatRows(array) does not strip whitespace")
    [Fact]
    public void TsvFormatRowsArrayDoesNotStripWhitespace()
    {
        DsvAssert.DeepStrictEqual("a \t b\tc\n1\t2\t3 ", D3.TsvFormatRows(new object?[][] { new object?[] { "a ", " b", "c" }, new object?[] { "1", "2", "3 " } }));
    }

    // it("tsvFormatRows(array) does not quote simple values")
    [Fact]
    public void TsvFormatRowsArrayDoesNotQuoteSimpleValues()
    {
        DsvAssert.DeepStrictEqual("a\n1", D3.TsvFormatRows(new object?[][] { new object?[] { "a" }, new object?[] { 1 } }));
    }

    // it("tsvFormatRows(array) escapes double quotes")
    [Fact]
    public void TsvFormatRowsArrayEscapesDoubleQuotes()
    {
        DsvAssert.DeepStrictEqual("\"\"\"fish\"\"\"", D3.TsvFormatRows(new object?[][] { new object?[] { "\"fish\"" } }));
    }

    // it("tsvFormatRows(array) escapes Unix newlines")
    [Fact]
    public void TsvFormatRowsArrayEscapesUnixNewlines()
    {
        DsvAssert.DeepStrictEqual("\"new\nline\"", D3.TsvFormatRows(new object?[][] { new object?[] { "new\nline" } }));
    }

    // it("tsvFormatRows(array) escapes Windows newlines")
    [Fact]
    public void TsvFormatRowsArrayEscapesWindowsNewlines()
    {
        DsvAssert.DeepStrictEqual("\"new\rline\"", D3.TsvFormatRows(new object?[][] { new object?[] { "new\rline" } }));
    }

    // it("tsvFormatRows(array) escapes values containing delimiters")
    [Fact]
    public void TsvFormatRowsArrayEscapesValuesContainingDelimiters()
    {
        DsvAssert.DeepStrictEqual("\"oxford\ttab\"", D3.TsvFormatRows(new object?[][] { new object?[] { "oxford\ttab" } }));
    }

    // it("tsvFormatRow(array) takes a single array of string as input")
    [Fact]
    public void TsvFormatRowArrayTakesASingleArrayOfStringAsInput()
    {
        DsvAssert.DeepStrictEqual("a\tb\tc", D3.TsvFormatRow(new object?[] { "a", "b", "c" }));
    }
}
