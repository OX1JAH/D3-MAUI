// Port of d3-dsv/test/dsv-test.js
using static D3Net.Tests.DsvAssert;

namespace D3Net.Tests;

public class DsvDsvTest
{
    private static readonly Dsv Psv = D3.DsvFormat("|");

    // it("dsv(\"|\").parse(string) returns the expected objects")
    [Fact]
    public void DsvParseStringReturnsTheExpectedObjects()
    {
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", "1"), ("b", "2"), ("c", "3")) }, "a", "b", "c"), Psv.Parse("a|b|c\n1|2|3\n"));
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("Hello", "42"), ("World", "\"fish\"")) }, "Hello", "World"), Psv.Parse(File.ReadAllText(TestPaths.Data("Dsv", "data", "sample.psv"))));
    }

    // it("dsv(\"|\").parse(string) does not strip whitespace")
    [Fact]
    public void DsvParseStringDoesNotStripWhitespace()
    {
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", " 1"), ("b", " 2"), ("c", "3")) }, "a", "b", "c"), Psv.Parse("a|b|c\n 1| 2|3\n"));
    }

    // it("dsv(\"|\").parse(string) parses quoted values")
    [Fact]
    public void DsvParseStringParsesQuotedValues()
    {
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", "1"), ("b", "2"), ("c", "3")) }, "a", "b", "c"), Psv.Parse("a|b|c\n\"1\"|2|3"));
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", "1"), ("b", "2"), ("c", "3")) }, "a", "b", "c"), Psv.Parse("a|b|c\n\"1\"|2|3\n"));
    }

    // it("dsv(\"|\").parse(string) parses quoted values with quotes")
    [Fact]
    public void DsvParseStringParsesQuotedValuesWithQuotes()
    {
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", "\"hello\"")) }, "a"), Psv.Parse("a\n\"\"\"hello\"\"\""));
    }

    // it("dsv(\"|\").parse(string) parses quoted values with newlines")
    [Fact]
    public void DsvParseStringParsesQuotedValuesWithNewlines()
    {
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", "new\nline")) }, "a"), Psv.Parse("a\n\"new\nline\""));
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", "new\rline")) }, "a"), Psv.Parse("a\n\"new\rline\""));
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", "new\r\nline")) }, "a"), Psv.Parse("a\n\"new\r\nline\""));
    }

    // it("dsv(\"|\").parse(string) observes Unix, Mac and DOS newlines")
    [Fact]
    public void DsvParseStringObservesUnixMacAndDOSNewlines()
    {
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", "1"), ("b", "2"), ("c", "3")), O(("a", "4"), ("b", "5"), ("c", "6")), O(("a", "7"), ("b", "8"), ("c", "9")) }, "a", "b", "c"), Psv.Parse("a|b|c\n1|2|3\n4|5|\"6\"\n7|8|9"));
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", "1"), ("b", "2"), ("c", "3")), O(("a", "4"), ("b", "5"), ("c", "6")), O(("a", "7"), ("b", "8"), ("c", "9")) }, "a", "b", "c"), Psv.Parse("a|b|c\r1|2|3\r4|5|\"6\"\r7|8|9"));
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", "1"), ("b", "2"), ("c", "3")), O(("a", "4"), ("b", "5"), ("c", "6")), O(("a", "7"), ("b", "8"), ("c", "9")) }, "a", "b", "c"), Psv.Parse("a|b|c\r\n1|2|3\r\n4|5|\"6\"\r\n7|8|9"));
    }

    // it("dsv(\"|\").parse(string, row) returns the expected converted objects")
    [Fact]
    public void DsvParseStringRowReturnsTheExpectedConvertedObjects()
    {
        // JS: function row(d) { d.Hello = -d.Hello; return d; }
        DsvObject row(DsvRow d) { var o = new DsvObject(d); o["Hello"] = -Js.ToNumber(d["Hello"]); return o; }
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("Hello", -42), ("World", "\"fish\"")) }, "Hello", "World"), Psv.Parse(File.ReadAllText(TestPaths.Data("Dsv", "data", "sample.psv")), row));
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", "1"), ("b", "2"), ("c", "3")) }, "a", "b", "c"), Psv.Parse("a|b|c\n1|2|3\n", d => d));
    }

    // it("dsv(\"|\").parse(string, row) skips rows if row returns null or undefined")
    [Fact]
    public void DsvParseStringRowSkipsRowsIfRowReturnsNullOrUndefined()
    {
        // JS: function row(d, i) { return [d, null, undefined, false][i]; }
        object? row(DsvRow d, int i) => new object?[] { d, null, null /* undefined */, false }[i];
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("field", "42")), false }, "field"), Psv.Parse("field\n42\n\n\n\n", row));
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", "2"), ("b", "3"), ("c", "4")) }, "a", "b", "c"), Psv.Parse("a|b|c\n1|2|3\n2|3|4", d => (Js.ToInt32(Js.ToNumber(d["a"])) & 1) != 0 ? null : d));
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", "2"), ("b", "3"), ("c", "4")) }, "a", "b", "c"), Psv.Parse("a|b|c\n1|2|3\n2|3|4", d => (Js.ToInt32(Js.ToNumber(d["a"])) & 1) != 0 ? null /* undefined */ : d));
    }

    // it("dsv(\"|\").parse(string, row) invokes row(d, i, columns) for each row d, in order")
    [Fact]
    public void DsvParseStringRowInvokesRowDIColumnsForEachRowDInOrder()
    {
        var rows = new List<object?>();
        // JS: psv.parse("a\n1\n2\n3\n4", function(d, i, columns) { rows.push({d: d, i: i, columns: columns}); });
        Psv.Parse("a\n1\n2\n3\n4", (d, i, columns) => { rows.Add(O(("d", d), ("i", i), ("columns", columns))); return (object?)null; });
        DsvAssert.DeepStrictEqual(new object?[] { O(("d", O(("a", "1"))), ("i", 0), ("columns", new object?[] { "a" })), O(("d", O(("a", "2"))), ("i", 1), ("columns", new object?[] { "a" })), O(("d", O(("a", "3"))), ("i", 2), ("columns", new object?[] { "a" })), O(("d", O(("a", "4"))), ("i", 3), ("columns", new object?[] { "a" })) }, rows);
    }

    // it("dsv(\"|\").parseRows(string) returns the expected array of array of string")
    [Fact]
    public void DsvParseRowsStringReturnsTheExpectedArrayOfArrayOfString()
    {
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "a", "b", "c" } }, Psv.ParseRows("a|b|c\n"));
    }

    // it("dsv(\"|\").parseRows(string) parses quoted values")
    [Fact]
    public void DsvParseRowsStringParsesQuotedValues()
    {
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "1", "2", "3" } }, Psv.ParseRows("\"1\"|2|3\n"));
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "hello" } }, Psv.ParseRows("\"hello\""));
    }

    // it("dsv(\"|\").parseRows(string) parses quoted values with quotes")
    [Fact]
    public void DsvParseRowsStringParsesQuotedValuesWithQuotes()
    {
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "\"hello\"" } }, Psv.ParseRows("\"\"\"hello\"\"\""));
    }

    // it("dsv(\"|\").parseRows(string) parses quoted values with newlines")
    [Fact]
    public void DsvParseRowsStringParsesQuotedValuesWithNewlines()
    {
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "new\nline" } }, Psv.ParseRows("\"new\nline\""));
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "new\rline" } }, Psv.ParseRows("\"new\rline\""));
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "new\r\nline" } }, Psv.ParseRows("\"new\r\nline\""));
    }

    // it("dsv(\"|\").parseRows(string) parses Unix, Mac and DOS newlines")
    [Fact]
    public void DsvParseRowsStringParsesUnixMacAndDOSNewlines()
    {
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "a", "b", "c" }, new object?[] { "1", "2", "3" }, new object?[] { "4", "5", "6" }, new object?[] { "7", "8", "9" } }, Psv.ParseRows("a|b|c\n1|2|3\n4|5|\"6\"\n7|8|9"));
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "a", "b", "c" }, new object?[] { "1", "2", "3" }, new object?[] { "4", "5", "6" }, new object?[] { "7", "8", "9" } }, Psv.ParseRows("a|b|c\r1|2|3\r4|5|\"6\"\r7|8|9"));
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "a", "b", "c" }, new object?[] { "1", "2", "3" }, new object?[] { "4", "5", "6" }, new object?[] { "7", "8", "9" } }, Psv.ParseRows("a|b|c\r\n1|2|3\r\n4|5|\"6\"\r\n7|8|9"));
    }

    // it("dsv(\"|\").parseRows(string, row) returns the expected converted array of array of string")
    [Fact]
    public void DsvParseRowsStringRowReturnsTheExpectedConvertedArrayOfArrayOfString()
    {
        // JS: function row(d, i) { if (i) d[0] = -d[0]; return d; }
        object?[] row(List<string> d, int i) { var r = d.Cast<object?>().ToArray(); if (i != 0) r[0] = -Js.ToNumber(d[0]); return r; }
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "Hello", "World" }, new object?[] { -42, "\"fish\"" } }, Psv.ParseRows(File.ReadAllText(TestPaths.Data("Dsv", "data", "sample.psv")), row));
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "a", "b", "c" }, new object?[] { "1", "2", "3" } }, Psv.ParseRows("a|b|c\n1|2|3\n", d => d));
    }

    // it("dsv(\"|\").parseRows(string, row) skips rows if row returns null or undefined")
    [Fact]
    public void DsvParseRowsStringRowSkipsRowsIfRowReturnsNullOrUndefined()
    {
        // JS: function row(d, i) { return [d, null, undefined, false][i]; }
        object? row(List<string> d, int i) => new object?[] { d, null, null /* undefined */, false }[i];
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "field" }, false }, Psv.ParseRows("field\n42\n\n\n", row));
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "a", "b", "c" }, new object?[] { "2", "3", "4" } }, Psv.ParseRows("a|b|c\n1|2|3\n2|3|4", (d, i) => (i & 1) != 0 ? null : d));
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "a", "b", "c" }, new object?[] { "2", "3", "4" } }, Psv.ParseRows("a|b|c\n1|2|3\n2|3|4", (d, i) => (i & 1) != 0 ? null /* undefined */ : d));
    }

    // it("dsv(\"|\").parseRows(string, row) invokes row(d, i) for each row d, in order")
    [Fact]
    public void DsvParseRowsStringRowInvokesRowDIForEachRowDInOrder()
    {
        var rows = new List<object?>();
        // JS: psv.parseRows("a\n1\n2\n3\n4", function(d, i) { rows.push({d: d, i: i}); });
        Psv.ParseRows("a\n1\n2\n3\n4", (d, i) => { rows.Add(O(("d", d), ("i", i))); return (object?)null; });
        DsvAssert.DeepStrictEqual(new object?[] { O(("d", new object?[] { "a" }), ("i", 0)), O(("d", new object?[] { "1" }), ("i", 1)), O(("d", new object?[] { "2" }), ("i", 2)), O(("d", new object?[] { "3" }), ("i", 3)), O(("d", new object?[] { "4" }), ("i", 4)) }, rows);
    }

    // it("dsv(\"|\").format(array) takes an array of objects as input")
    [Fact]
    public void DsvFormatArrayTakesAnArrayOfObjectsAsInput()
    {
        DsvAssert.DeepStrictEqual("a|b|c\n1|2|3", Psv.Format(new DsvObject[] { O(("a", 1), ("b", 2), ("c", 3)) }));
    }

    // it("dsv(\"|\").format(array) escapes field names and values containing delimiters")
    [Fact]
    public void DsvFormatArrayEscapesFieldNamesAndValuesContainingDelimiters()
    {
        DsvAssert.DeepStrictEqual("\"foo|bar\"\ntrue", Psv.Format(new DsvObject[] { O(("foo|bar", true)) }));
        DsvAssert.DeepStrictEqual("field\n\"foo|bar\"", Psv.Format(new DsvObject[] { O(("field", "foo|bar")) }));
    }

    // it("dsv(\"|\").format(array) computes the union of all fields")
    [Fact]
    public void DsvFormatArrayComputesTheUnionOfAllFields()
    {
        DsvAssert.DeepStrictEqual("a|b|c\n1||\n1|2|\n1|2|3\n|1|2\n||1", Psv.Format(new DsvObject[] { O(("a", 1)), O(("a", 1), ("b", 2)), O(("a", 1), ("b", 2), ("c", 3)), O(("b", 1), ("c", 2)), O(("c", 1)) }));
    }

    // it("dsv(\"|\").format(array) orders fields by first-seen")
    [Fact]
    public void DsvFormatArrayOrdersFieldsByFirstSeen()
    {
        DsvAssert.DeepStrictEqual("a|b|c\n1|2|\n|4|3\n1|2|5", Psv.Format(new DsvObject[] { O(("a", 1), ("b", 2)), O(("c", 3), ("b", 4)), O(("c", 5), ("a", 1), ("b", 2)) }));
    }

    // it("dsv(\"|\").format(array, columns) observes the specified array of column names")
    [Fact]
    public void DsvFormatArrayColumnsObservesTheSpecifiedArrayOfColumnNames()
    {
        DsvAssert.DeepStrictEqual("c|b|a\n3|2|1", Psv.Format(new DsvObject[] { O(("a", 1), ("b", 2), ("c", 3)) }, new object?[] { "c", "b", "a" }));
        DsvAssert.DeepStrictEqual("c|a\n3|1", Psv.Format(new DsvObject[] { O(("a", 1), ("b", 2), ("c", 3)) }, new object?[] { "c", "a" }));
        DsvAssert.DeepStrictEqual("\n", Psv.Format(new DsvObject[] { O(("a", 1), ("b", 2), ("c", 3)) }, new object?[] {  }));
        DsvAssert.DeepStrictEqual("d\n", Psv.Format(new DsvObject[] { O(("a", 1), ("b", 2), ("c", 3)) }, new object?[] { "d" }));
    }

    // it("dsv(\"|\").formatRows(array) takes an array of array of string as input")
    [Fact]
    public void DsvFormatRowsArrayTakesAnArrayOfArrayOfStringAsInput()
    {
        DsvAssert.DeepStrictEqual("a|b|c\n1|2|3", Psv.FormatRows(new object?[][] { new object?[] { "a", "b", "c" }, new object?[] { "1", "2", "3" } }));
    }

    // it("dsv(\"|\").formatRows(array) separates lines using Unix newline")
    [Fact]
    public void DsvFormatRowsArraySeparatesLinesUsingUnixNewline()
    {
        DsvAssert.DeepStrictEqual("\n", Psv.FormatRows(new object?[][] { new object?[] {  }, new object?[] {  } }));
    }

    // it("dsv(\"|\").formatRows(array) does not strip whitespace")
    [Fact]
    public void DsvFormatRowsArrayDoesNotStripWhitespace()
    {
        DsvAssert.DeepStrictEqual("a | b|c\n1|2|3 ", Psv.FormatRows(new object?[][] { new object?[] { "a ", " b", "c" }, new object?[] { "1", "2", "3 " } }));
    }

    // it("dsv(\"|\").formatRows(array) does not quote simple values")
    [Fact]
    public void DsvFormatRowsArrayDoesNotQuoteSimpleValues()
    {
        DsvAssert.DeepStrictEqual("a\n1", Psv.FormatRows(new object?[][] { new object?[] { "a" }, new object?[] { 1 } }));
    }

    // it("dsv(\"|\").formatRows(array) escapes double quotes")
    [Fact]
    public void DsvFormatRowsArrayEscapesDoubleQuotes()
    {
        DsvAssert.DeepStrictEqual("\"\"\"fish\"\"\"", Psv.FormatRows(new object?[][] { new object?[] { "\"fish\"" } }));
    }

    // it("dsv(\"|\").formatRows(array) escapes Unix newlines")
    [Fact]
    public void DsvFormatRowsArrayEscapesUnixNewlines()
    {
        DsvAssert.DeepStrictEqual("\"new\nline\"", Psv.FormatRows(new object?[][] { new object?[] { "new\nline" } }));
    }

    // it("dsv(\"|\").formatRows(array) escapes Windows newlines")
    [Fact]
    public void DsvFormatRowsArrayEscapesWindowsNewlines()
    {
        DsvAssert.DeepStrictEqual("\"new\rline\"", Psv.FormatRows(new object?[][] { new object?[] { "new\rline" } }));
    }

    // it("dsv(\"|\").formatRows(array) escapes values containing delimiters")
    [Fact]
    public void DsvFormatRowsArrayEscapesValuesContainingDelimiters()
    {
        DsvAssert.DeepStrictEqual("\"oxford|tab\"", Psv.FormatRows(new object?[][] { new object?[] { "oxford|tab" } }));
    }

    // it("dsv(\"|\").formatRow(array) takes a single array of string as input")
    [Fact]
    public void DsvFormatRowArrayTakesASingleArrayOfStringAsInput()
    {
        DsvAssert.DeepStrictEqual("a|b|c", Psv.FormatRow(new object?[] { "a", "b", "c" }));
    }
}
