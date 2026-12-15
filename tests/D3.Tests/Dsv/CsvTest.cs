// Port of d3-dsv/test/csv-test.js
using static D3Net.Tests.DsvAssert;

namespace D3Net.Tests;

public class DsvCsvTest
{
    // it("csvParse(string) returns the expected objects")
    [Fact]
    public void CsvParseStringReturnsTheExpectedObjects()
    {
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", "1"), ("b", "2"), ("c", "3")) }, "a", "b", "c"), D3.CsvParse("a,b,c\n1,2,3\n"));
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("Hello", "42"), ("World", "\"fish\"")) }, "Hello", "World"), D3.CsvParse(File.ReadAllText(TestPaths.Data("Dsv", "data", "sample.csv"))));
    }

    // it("csvParse(string) does not strip whitespace")
    [Fact]
    public void CsvParseStringDoesNotStripWhitespace()
    {
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", " 1"), ("b", " 2 "), ("c", "3 ")) }, "a", "b", "c"), D3.CsvParse("a,b,c\n 1, 2 ,3 "));
    }

    // it("csvParse(string) treats empty fields as the empty string")
    [Fact]
    public void CsvParseStringTreatsEmptyFieldsAsTheEmptyString()
    {
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", "1"), ("b", ""), ("c", "3")) }, "a", "b", "c"), D3.CsvParse("a,b,c\n1,,3"));
    }

    // it("csvParse(string) treats a trailing empty field as the empty string")
    [Fact]
    public void CsvParseStringTreatsATrailingEmptyFieldAsTheEmptyString()
    {
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", "1"), ("b", "2"), ("c", "")), O(("a", "1"), ("b", "2"), ("c", "")) }, "a", "b", "c"), D3.CsvParse("a,b,c\n1,2,\n1,2,\n"));
    }

    // it("csvParse(string) treats a trailing empty field on the last line as the empty string")
    [Fact]
    public void CsvParseStringTreatsATrailingEmptyFieldOnTheLastLineAsTheEmptyString()
    {
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", "1"), ("b", "2"), ("c", "")), O(("a", "1"), ("b", "2"), ("c", "")) }, "a", "b", "c"), D3.CsvParse("a,b,c\n1,2,\n1,2,"));
    }

    // it("csvParse(string) treats quoted empty strings as the empty string")
    [Fact]
    public void CsvParseStringTreatsQuotedEmptyStringsAsTheEmptyString()
    {
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", "1"), ("b", ""), ("c", "3")) }, "a", "b", "c"), D3.CsvParse("a,b,c\n1,\"\",3"));
    }

    // it("csvParse(string) allows the last field to have unterminated quotes")
    [Fact]
    public void CsvParseStringAllowsTheLastFieldToHaveUnterminatedQuotes()
    {
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", "1"), ("b", "2"), ("c", "3")) }, "a", "b", "c"), D3.CsvParse("a,b,c\n1,2,\"3"));
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", "1"), ("b", "2"), ("c", "")) }, "a", "b", "c"), D3.CsvParse("a,b,c\n1,2,\""));
    }

    // it("csvParse(string) ignores a blank last line")
    [Fact]
    public void CsvParseStringIgnoresABlankLastLine()
    {
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", "1"), ("b", "2"), ("c", "3")) }, "a", "b", "c"), D3.CsvParse("a,b,c\n1,2,3\n"));
    }

    // it("csvParse(string) treats a blank non-last line as a single-column empty string")
    [Fact]
    public void CsvParseStringTreatsABlankNonLastLineAsASingleColumnEmptyString()
    {
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", "1"), ("b", "2"), ("c", "3")), O(("a", ""), ("b", ""), ("c", "")) }, "a", "b", "c"), D3.CsvParse("a,b,c\n1,2,3\n\n"));
    }

    // it("csvParse(string) returns empty strings for missing columns")
    [Fact]
    public void CsvParseStringReturnsEmptyStringsForMissingColumns()
    {
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", "1"), ("b", ""), ("c", "")), O(("a", "1"), ("b", "2"), ("c", "")) }, "a", "b", "c"), D3.CsvParse("a,b,c\n1\n1,2"));
    }

    // it("csvParse(string) does not ignore a whitespace-only last line")
    [Fact]
    public void CsvParseStringDoesNotIgnoreAWhitespaceOnlyLastLine()
    {
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", "1"), ("b", "2"), ("c", "3")), O(("a", " "), ("b", ""), ("c", "")) }, "a", "b", "c"), D3.CsvParse("a,b,c\n1,2,3\n "));
    }

    // it("csvParse(string) parses quoted values")
    [Fact]
    public void CsvParseStringParsesQuotedValues()
    {
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", "1"), ("b", "2"), ("c", "3")) }, "a", "b", "c"), D3.CsvParse("a,b,c\n\"1\",2,3"));
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", "1"), ("b", "2"), ("c", "3")) }, "a", "b", "c"), D3.CsvParse("a,b,c\n\"1\",2,3\n"));
    }

    // it("csvParse(string) parses quoted values with quotes")
    [Fact]
    public void CsvParseStringParsesQuotedValuesWithQuotes()
    {
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", "\"hello\"")) }, "a"), D3.CsvParse("a\n\"\"\"hello\"\"\""));
    }

    // it("csvParse(string) parses quoted values with newlines")
    [Fact]
    public void CsvParseStringParsesQuotedValuesWithNewlines()
    {
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", "new\nline")) }, "a"), D3.CsvParse("a\n\"new\nline\""));
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", "new\rline")) }, "a"), D3.CsvParse("a\n\"new\rline\""));
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", "new\r\nline")) }, "a"), D3.CsvParse("a\n\"new\r\nline\""));
    }

    // it("csvParse(string) observes Unix, Mac and DOS newlines")
    [Fact]
    public void CsvParseStringObservesUnixMacAndDOSNewlines()
    {
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", "1"), ("b", "2"), ("c", "3")), O(("a", "4"), ("b", "5"), ("c", "6")), O(("a", "7"), ("b", "8"), ("c", "9")) }, "a", "b", "c"), D3.CsvParse("a,b,c\n1,2,3\n4,5,\"6\"\n7,8,9"));
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", "1"), ("b", "2"), ("c", "3")), O(("a", "4"), ("b", "5"), ("c", "6")), O(("a", "7"), ("b", "8"), ("c", "9")) }, "a", "b", "c"), D3.CsvParse("a,b,c\r1,2,3\r4,5,\"6\"\r7,8,9"));
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", "1"), ("b", "2"), ("c", "3")), O(("a", "4"), ("b", "5"), ("c", "6")), O(("a", "7"), ("b", "8"), ("c", "9")) }, "a", "b", "c"), D3.CsvParse("a,b,c\r\n1,2,3\r\n4,5,\"6\"\r\n7,8,9"));
    }

    // it("csvParse(string) returns columns in the input order")
    [Fact]
    public void CsvParseStringReturnsColumnsInTheInputOrder()
    {
        DsvAssert.DeepStrictEqual(new object?[] { "a", "b", "c" }, D3.CsvParse("a,b,c\n").Columns);
        DsvAssert.DeepStrictEqual(new object?[] { "a", "c", "b" }, D3.CsvParse("a,c,b\n").Columns);
        DsvAssert.DeepStrictEqual(new object?[] { "a", "0", "1" }, D3.CsvParse("a,0,1\n").Columns);
        DsvAssert.DeepStrictEqual(new object?[] { "1", "0", "a" }, D3.CsvParse("1,0,a\n").Columns);
    }

    // it("csvParse(string) passes the csv-spectrum test suite")
    [Fact]
    public void CsvParseStringPassesTheCsvSpectrumTestSuite()
    {
        // JS: spectrum(function(error, samples) {
        // JS:     samples.forEach(function(sample) {
        // JS:       const actual = csvParse(sample.csv.toString()),
        // JS:           expected = JSON.parse(sample.json.toString());
        // JS:       delete actual.columns;
        // JS:       assert.deepStrictEqual(actual, expected);
        // JS:     });
        // JS: });
        // The samples are byte-for-byte copies of the npm package csv-spectrum 2.0.0 (csvs/*.csv, json/*.json) in
        // data/csv-spectrum/. Loaded as csv-spectrum's index.js does: readdir("csvs") and readdir("json"), paired by
        // index, each file read as a Buffer and decoded with buffer.toString() (UTF-8, BOM kept).
        var dir = TestPaths.Data("Dsv", "data", "csv-spectrum");
        var csvs = Directory.GetFiles(System.IO.Path.Combine(dir, "csvs")).OrderBy(f => f, StringComparer.Ordinal).ToList();
        var json = Directory.GetFiles(System.IO.Path.Combine(dir, "json")).OrderBy(f => f, StringComparer.Ordinal).ToList();
        Assert.Equal(12, csvs.Count);
        Assert.Equal(csvs.Count, json.Count);
        static string BufferToString(string file) => System.Text.Encoding.UTF8.GetString(File.ReadAllBytes(file));
        for (var i = 0; i < csvs.Count; i++)
        {
            var actual = D3.CsvParse(BufferToString(csvs[i]));
            var expected = JsonParse(BufferToString(json[i]));
            var actualRows = actual.ToList(); // delete actual.columns
            if (System.IO.Path.GetFileName(csvs[i]) == "location_coordinates.csv")
            {
                // This csv-spectrum 2.0.0 sample is inconsistent with its own JSON: the JSON is a single object (not an
                // array of rows) and has "Contact Phone Number": "1234567890" while the CSV has "2095257564". Real
                // d3-dsv fails this deepStrictEqual too (checked with node d3-dsv 3.0.2 on these exact files). Upstream
                // pins csv-spectrum ^1.0.0, and its it() does not await spectrum's callback (fs.readdir is async), so
                // the assertion runs after the test function has returned. So assert what JS does: the comparison
                // throws, and the parsed rows equal node's output.
                Assert.ThrowsAny<Xunit.Sdk.XunitException>(() => DsvAssert.DeepStrictEqual(expected, actualRows));
                // expected value from node d3@7.9.2 (d3-dsv csvParse of csvs/location_coordinates.csv)
                var coordinates = "37" + (char)0xFFFD + "36'37.8\"N 121" + (char)0xFFFD + "2'17.9\"W";
                DsvAssert.DeepStrictEqual(new object?[] { O(("Contact Phone Number", "2095257564"), ("Location Coordinates", coordinates), ("Cities", "Modesto"), ("Counties", "Stanislaus")) }, actualRows);
                continue;
            }
            DsvAssert.DeepStrictEqual(expected, actualRows);
        }
    }

    // it("csvParse(string, row) returns the expected converted objects")
    [Fact]
    public void CsvParseStringRowReturnsTheExpectedConvertedObjects()
    {
        // JS: function row(d) { d.Hello = -d.Hello; return d; }
        DsvObject row(DsvRow d) { var o = new DsvObject(d); o["Hello"] = -Js.ToNumber(d["Hello"]); return o; }
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("Hello", -42), ("World", "\"fish\"")) }, "Hello", "World"), D3.CsvParse(File.ReadAllText(TestPaths.Data("Dsv", "data", "sample.csv")), row));
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", "1"), ("b", "2"), ("c", "3")) }, "a", "b", "c"), D3.CsvParse("a,b,c\n1,2,3\n", d => d));
    }

    // it("csvParse(string, row) skips rows if row returns null or undefined")
    [Fact]
    public void CsvParseStringRowSkipsRowsIfRowReturnsNullOrUndefined()
    {
        // JS: function row(d, i) { return [d, null, undefined, false][i]; }
        object? row(DsvRow d, int i) => new object?[] { d, null, null /* undefined */, false }[i];
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("field", "42")), false }, "field"), D3.CsvParse("field\n42\n\n\n\n", row));
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", "2"), ("b", "3"), ("c", "4")) }, "a", "b", "c"), D3.CsvParse("a,b,c\n1,2,3\n2,3,4", d => (Js.ToInt32(Js.ToNumber(d["a"])) & 1) != 0 ? null : d));
        DsvAssert.DeepStrictEqual(Table(new object?[] { O(("a", "2"), ("b", "3"), ("c", "4")) }, "a", "b", "c"), D3.CsvParse("a,b,c\n1,2,3\n2,3,4", d => (Js.ToInt32(Js.ToNumber(d["a"])) & 1) != 0 ? null /* undefined */ : d));
    }

    // it("csvParse(string, row) calls row(d, i) for each row d, in order")
    [Fact]
    public void CsvParseStringRowCallsRowDIForEachRowDInOrder()
    {
        var rows = new List<object?>();
        // JS: csvParse("a\n1\n2\n3\n4", function(d, i) { rows.push({d: d, i: i}); });
        D3.CsvParse("a\n1\n2\n3\n4", (d, i) => { rows.Add(O(("d", d), ("i", i))); return (object?)null; });
        DsvAssert.DeepStrictEqual(new object?[] { O(("d", O(("a", "1"))), ("i", 0)), O(("d", O(("a", "2"))), ("i", 1)), O(("d", O(("a", "3"))), ("i", 2)), O(("d", O(("a", "4"))), ("i", 3)) }, rows);
    }

    // it("csvParseRows(string) returns the expected array of array of string")
    [Fact]
    public void CsvParseRowsStringReturnsTheExpectedArrayOfArrayOfString()
    {
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "a", "b", "c" } }, D3.CsvParseRows("a,b,c"));
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "a", "b", "c" }, new object?[] { "1", "2", "3" } }, D3.CsvParseRows("a,b,c\n1,2,3"));
    }

    // it("csvParseRows(string) does not strip whitespace")
    [Fact]
    public void CsvParseRowsStringDoesNotStripWhitespace()
    {
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { " 1", " 2 ", "3 " } }, D3.CsvParseRows(" 1, 2 ,3 "));
    }

    // it("csvParseRows(string) treats empty fields as the empty string")
    [Fact]
    public void CsvParseRowsStringTreatsEmptyFieldsAsTheEmptyString()
    {
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "1", "", "3" } }, D3.CsvParseRows("1,,3"));
    }

    // it("csvParseRows(string) treats a trailing empty field as the empty string")
    [Fact]
    public void CsvParseRowsStringTreatsATrailingEmptyFieldAsTheEmptyString()
    {
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "1", "2", "" }, new object?[] { "1", "2", "3" } }, D3.CsvParseRows("1,2,\n1,2,3"));
    }

    // it("csvParseRows(string) treats a trailing empty field on the last line as the empty string")
    [Fact]
    public void CsvParseRowsStringTreatsATrailingEmptyFieldOnTheLastLineAsTheEmptyString()
    {
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "1", "2", "" } }, D3.CsvParseRows("1,2,\n"));
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "1", "2", "" } }, D3.CsvParseRows("1,2,"));
    }

    // it("csvParseRows(string) treats quoted empty strings as the empty string")
    [Fact]
    public void CsvParseRowsStringTreatsQuotedEmptyStringsAsTheEmptyString()
    {
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "", "2", "3" } }, D3.CsvParseRows("\"\",2,3"));
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "1", "", "3" } }, D3.CsvParseRows("1,\"\",3"));
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "1", "2", "" } }, D3.CsvParseRows("1,2,\"\""));
    }

    // it("csvParseRows(string) allows the last field to have unterminated quotes")
    [Fact]
    public void CsvParseRowsStringAllowsTheLastFieldToHaveUnterminatedQuotes()
    {
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "1", "2", "3" } }, D3.CsvParseRows("1,2,\"3"));
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "1", "2", "" } }, D3.CsvParseRows("1,2,\""));
    }

    // it("csvParseRows(string) ignores a blank last line")
    [Fact]
    public void CsvParseRowsStringIgnoresABlankLastLine()
    {
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "1", "2", "3" } }, D3.CsvParseRows("1,2,3\n"));
    }

    // it("csvParseRows(string) treats a blank non-last line as a single-column empty string")
    [Fact]
    public void CsvParseRowsStringTreatsABlankNonLastLineAsASingleColumnEmptyString()
    {
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "1", "2", "3" }, new object?[] { "" } }, D3.CsvParseRows("1,2,3\n\n"));
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "1", "2", "3" }, new object?[] { "" } }, D3.CsvParseRows("1,2,3\n\"\"\n"));
    }

    // it("csvParseRows(string) can return rows of varying length")
    [Fact]
    public void CsvParseRowsStringCanReturnRowsOfVaryingLength()
    {
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "1" }, new object?[] { "1", "2" }, new object?[] { "1", "2", "3" } }, D3.CsvParseRows("1\n1,2\n1,2,3"));
    }

    // it("csvParseRows(string) does not ignore a whitespace-only last line")
    [Fact]
    public void CsvParseRowsStringDoesNotIgnoreAWhitespaceOnlyLastLine()
    {
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "1", "2", "3" }, new object?[] { " " } }, D3.CsvParseRows("1,2,3\n "));
    }

    // it("csvParseRows(string) parses quoted values")
    [Fact]
    public void CsvParseRowsStringParsesQuotedValues()
    {
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "1", "2", "3" } }, D3.CsvParseRows("\"1\",2,3\n"));
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "hello" } }, D3.CsvParseRows("\"hello\""));
    }

    // it("csvParseRows(string) parses quoted values with quotes")
    [Fact]
    public void CsvParseRowsStringParsesQuotedValuesWithQuotes()
    {
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "\"hello\"" } }, D3.CsvParseRows("\"\"\"hello\"\"\""));
    }

    // it("csvParseRows(string) parses quoted values with newlines")
    [Fact]
    public void CsvParseRowsStringParsesQuotedValuesWithNewlines()
    {
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "new\nline" } }, D3.CsvParseRows("\"new\nline\""));
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "new\rline" } }, D3.CsvParseRows("\"new\rline\""));
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "new\r\nline" } }, D3.CsvParseRows("\"new\r\nline\""));
    }

    // it("csvParseRows(string) parses Unix, Mac and DOS newlines")
    [Fact]
    public void CsvParseRowsStringParsesUnixMacAndDOSNewlines()
    {
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "a", "b", "c" }, new object?[] { "1", "2", "3" }, new object?[] { "4", "5", "6" }, new object?[] { "7", "8", "9" } }, D3.CsvParseRows("a,b,c\n1,2,3\n4,5,\"6\"\n7,8,9"));
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "a", "b", "c" }, new object?[] { "1", "2", "3" }, new object?[] { "4", "5", "6" }, new object?[] { "7", "8", "9" } }, D3.CsvParseRows("a,b,c\r1,2,3\r4,5,\"6\"\r7,8,9"));
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "a", "b", "c" }, new object?[] { "1", "2", "3" }, new object?[] { "4", "5", "6" }, new object?[] { "7", "8", "9" } }, D3.CsvParseRows("a,b,c\r\n1,2,3\r\n4,5,\"6\"\r\n7,8,9"));
    }

    // it("csvParseRows(\"\") returns the empty array")
    [Fact]
    public void CsvParseRowsReturnsTheEmptyArray()
    {
        DsvAssert.DeepStrictEqual(new object?[] { }, D3.CsvParseRows(""));
    }

    // it("csvParseRows(\"\n\") returns an array of one empty string")
    [Fact]
    public void CsvParseRowsReturnsAnArrayOfOneEmptyString()
    {
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "" } }, D3.CsvParseRows("\n"));
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "" } }, D3.CsvParseRows("\r"));
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "" } }, D3.CsvParseRows("\r\n"));
    }

    // it("csvParseRows(\"\n\n\") returns an array of two empty strings")
    [Fact]
    public void CsvParseRowsReturnsAnArrayOfTwoEmptyStrings()
    {
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "" }, new object?[] { "" } }, D3.CsvParseRows("\n\n"));
    }

    // it("csvParseRows(string, row) returns the expected converted array of array of string")
    [Fact]
    public void CsvParseRowsStringRowReturnsTheExpectedConvertedArrayOfArrayOfString()
    {
        // JS: function row(d, i) { if (i) d[0] = -d[0]; return d; }
        object?[] row(List<string> d, int i) { var r = d.Cast<object?>().ToArray(); if (i != 0) r[0] = -Js.ToNumber(d[0]); return r; }
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "Hello", "World" }, new object?[] { -42, "\"fish\"" } }, D3.CsvParseRows(File.ReadAllText(TestPaths.Data("Dsv", "data", "sample.csv")), row));
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "a", "b", "c" }, new object?[] { "1", "2", "3" } }, D3.CsvParseRows("a,b,c\n1,2,3\n", d => d));
    }

    // it("csvParseRows(string, row) skips rows if row returns null or undefined")
    [Fact]
    public void CsvParseRowsStringRowSkipsRowsIfRowReturnsNullOrUndefined()
    {
        // JS: function row(d, i) { return [d, null, undefined, false][i]; }
        object? row(List<string> d, int i) => new object?[] { d, null, null /* undefined */, false }[i];
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "field" }, false }, D3.CsvParseRows("field\n42\n\n\n", row));
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "a", "b", "c" }, new object?[] { "2", "3", "4" } }, D3.CsvParseRows("a,b,c\n1,2,3\n2,3,4", (d, i) => (i & 1) != 0 ? null : d));
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "a", "b", "c" }, new object?[] { "2", "3", "4" } }, D3.CsvParseRows("a,b,c\n1,2,3\n2,3,4", (d, i) => (i & 1) != 0 ? null /* undefined */ : d));
    }

    // it("csvParseRows(string, row) invokes row(d, i) for each row d, in order")
    [Fact]
    public void CsvParseRowsStringRowInvokesRowDIForEachRowDInOrder()
    {
        var rows = new List<object?>();
        // JS: csvParseRows("a\n1\n2\n3\n4", function(d, i) { rows.push({d: d, i: i}); });
        D3.CsvParseRows("a\n1\n2\n3\n4", (d, i) => { rows.Add(O(("d", d), ("i", i))); return (object?)null; });
        DsvAssert.DeepStrictEqual(new object?[] { O(("d", new object?[] { "a" }), ("i", 0)), O(("d", new object?[] { "1" }), ("i", 1)), O(("d", new object?[] { "2" }), ("i", 2)), O(("d", new object?[] { "3" }), ("i", 3)), O(("d", new object?[] { "4" }), ("i", 4)) }, rows);
    }

    // it("csvFormat(array) takes an array of objects as input")
    [Fact]
    public void CsvFormatArrayTakesAnArrayOfObjectsAsInput()
    {
        DsvAssert.DeepStrictEqual("a,b,c\n1,2,3", D3.CsvFormat(new DsvObject[] { O(("a", 1), ("b", 2), ("c", 3)) }));
    }

    // it("csvFormat(array) converts dates to ISO 8601")
    [Fact]
    public void CsvFormatArrayConvertsDatesToISO8601()
    {
        DsvAssert.DeepStrictEqual("date\n2018-01-01", D3.CsvFormat(new DsvObject[] { O(("date", new DateTime(2018, 1, 1, 0, 0, 0, DateTimeKind.Utc))) }));
        DsvAssert.DeepStrictEqual("date\n2018-01-01T08:00Z", D3.CsvFormat(new DsvObject[] { O(("date", LosAngelesMidnight20180101)) }));
    }

    // it("csvFormat(array) escapes field names and values containing delimiters")
    [Fact]
    public void CsvFormatArrayEscapesFieldNamesAndValuesContainingDelimiters()
    {
        DsvAssert.DeepStrictEqual("\"foo,bar\"\ntrue", D3.CsvFormat(new DsvObject[] { O(("foo,bar", true)) }));
        DsvAssert.DeepStrictEqual("field\n\"foo,bar\"", D3.CsvFormat(new DsvObject[] { O(("field", "foo,bar")) }));
    }

    // it("csvFormat(array) computes the union of all fields")
    [Fact]
    public void CsvFormatArrayComputesTheUnionOfAllFields()
    {
        DsvAssert.DeepStrictEqual("a,b,c\n1,,\n1,2,\n1,2,3\n,1,2\n,,1", D3.CsvFormat(new DsvObject[] { O(("a", 1)), O(("a", 1), ("b", 2)), O(("a", 1), ("b", 2), ("c", 3)), O(("b", 1), ("c", 2)), O(("c", 1)) }));
    }

    // it("csvFormat(array) orders fields by first-seen")
    [Fact]
    public void CsvFormatArrayOrdersFieldsByFirstSeen()
    {
        DsvAssert.DeepStrictEqual("a,b,c\n1,2,\n,4,3\n1,2,5", D3.CsvFormat(new DsvObject[] { O(("a", 1), ("b", 2)), O(("c", 3), ("b", 4)), O(("c", 5), ("a", 1), ("b", 2)) }));
    }

    // it("csvFormat(array, columns) observes the specified array of column names")
    [Fact]
    public void CsvFormatArrayColumnsObservesTheSpecifiedArrayOfColumnNames()
    {
        DsvAssert.DeepStrictEqual("c,b,a\n3,2,1", D3.CsvFormat(new DsvObject[] { O(("a", 1), ("b", 2), ("c", 3)) }, new object?[] { "c", "b", "a" }));
        DsvAssert.DeepStrictEqual("c,a\n3,1", D3.CsvFormat(new DsvObject[] { O(("a", 1), ("b", 2), ("c", 3)) }, new object?[] { "c", "a" }));
        DsvAssert.DeepStrictEqual("\n", D3.CsvFormat(new DsvObject[] { O(("a", 1), ("b", 2), ("c", 3)) }, new object?[] {  }));
        DsvAssert.DeepStrictEqual("d\n", D3.CsvFormat(new DsvObject[] { O(("a", 1), ("b", 2), ("c", 3)) }, new object?[] { "d" }));
    }

    // it("csvFormat(array, columns) coerces column names to strings")
    [Fact]
    public void CsvFormatArrayColumnsCoercesColumnNamesToStrings()
    {
        // JS: assert.deepStrictEqual(csvFormat([{a: 1, b: 2, "\"fish\"": 3}], [{toString: function() { return "\"fish\""; }}]), "\"\"\"fish\"\"\"\n3");
        DsvAssert.DeepStrictEqual("\"\"\"fish\"\"\"\n3", D3.CsvFormat(new DsvObject[] { O(("a", 1), ("b", 2), ("\"fish\"", 3)) }, new object?[] { new ToStringObject("\"fish\"") }));
        DsvAssert.DeepStrictEqual("a,,b,,c\n1,,2,,3", D3.CsvFormat(new DsvObject[] { O(("a", 1), ("b", 2), ("c", 3)) }, new object?[] { "a", null, "b", null, "c" }));
    }

    // it("csvFormat(array, columns) coerces field values to strings")
    [Fact]
    public void CsvFormatArrayColumnsCoercesFieldValuesToStrings()
    {
        // JS: assert.deepStrictEqual(csvFormat([{a: {toString: function() { return "\"fish\""; }}}]), "a\n\"\"\"fish\"\"\"");
        DsvAssert.DeepStrictEqual("a\n\"\"\"fish\"\"\"", D3.CsvFormat(new DsvObject[] { O(("a", new ToStringObject("\"fish\""))) }));
        DsvAssert.DeepStrictEqual("a,b,c\n,,3", D3.CsvFormat(new DsvObject[] { O(("a", null), ("b", null), ("c", 3)) }));
    }

    // it("csvFormatBody(array) omits the header row")
    [Fact]
    public void CsvFormatBodyArrayOmitsTheHeaderRow()
    {
        DsvAssert.DeepStrictEqual("1,2,\n,4,3\n1,2,5", D3.CsvFormatBody(new DsvObject[] { O(("a", 1), ("b", 2)), O(("c", 3), ("b", 4)), O(("c", 5), ("a", 1), ("b", 2)) }));
    }

    // it("csvFormatBody(array, columns) omits the header row")
    [Fact]
    public void CsvFormatBodyArrayColumnsOmitsTheHeaderRow()
    {
        DsvAssert.DeepStrictEqual("1,2\n,4\n1,2", D3.CsvFormatBody(new DsvObject[] { O(("a", 1), ("b", 2)), O(("c", 3), ("b", 4)), O(("c", 5), ("a", 1), ("b", 2)) }, new object?[] { "a", "b" }));
    }

    // it("csvFormatRows(array) takes an array of array of string as input")
    [Fact]
    public void CsvFormatRowsArrayTakesAnArrayOfArrayOfStringAsInput()
    {
        DsvAssert.DeepStrictEqual("a,b,c\n1,2,3", D3.CsvFormatRows(new object?[][] { new object?[] { "a", "b", "c" }, new object?[] { "1", "2", "3" } }));
    }

    // it("csvFormatRows(array) separates lines using Unix newline")
    [Fact]
    public void CsvFormatRowsArraySeparatesLinesUsingUnixNewline()
    {
        DsvAssert.DeepStrictEqual("\n", D3.CsvFormatRows(new object?[][] { new object?[] {  }, new object?[] {  } }));
    }

    // it("csvFormatRows(array) converts dates to ISO 8601")
    [Fact]
    public void CsvFormatRowsArrayConvertsDatesToISO8601()
    {
        DsvAssert.DeepStrictEqual("2018-01-01", D3.CsvFormatRows(new object?[][] { new object?[] { new DateTime(2018, 1, 1, 0, 0, 0, DateTimeKind.Utc) } }));
        DsvAssert.DeepStrictEqual("2018-01-01T08:00Z", D3.CsvFormatRows(new object?[][] { new object?[] { LosAngelesMidnight20180101 } }));
    }

    // it("csvFormatRows(array) does not strip whitespace")
    [Fact]
    public void CsvFormatRowsArrayDoesNotStripWhitespace()
    {
        DsvAssert.DeepStrictEqual("a , b,c\n1,2,3 ", D3.CsvFormatRows(new object?[][] { new object?[] { "a ", " b", "c" }, new object?[] { "1", "2", "3 " } }));
    }

    // it("csvFormatRows(array) does not quote simple values")
    [Fact]
    public void CsvFormatRowsArrayDoesNotQuoteSimpleValues()
    {
        DsvAssert.DeepStrictEqual("a\n1", D3.CsvFormatRows(new object?[][] { new object?[] { "a" }, new object?[] { 1 } }));
    }

    // it("csvFormatRows(array) escapes double quotes")
    [Fact]
    public void CsvFormatRowsArrayEscapesDoubleQuotes()
    {
        DsvAssert.DeepStrictEqual("\"\"\"fish\"\"\"", D3.CsvFormatRows(new object?[][] { new object?[] { "\"fish\"" } }));
    }

    // it("csvFormatRows(array) escapes Unix newlines")
    [Fact]
    public void CsvFormatRowsArrayEscapesUnixNewlines()
    {
        DsvAssert.DeepStrictEqual("\"new\nline\"", D3.CsvFormatRows(new object?[][] { new object?[] { "new\nline" } }));
    }

    // it("csvFormatRows(array) escapes Windows newlines")
    [Fact]
    public void CsvFormatRowsArrayEscapesWindowsNewlines()
    {
        DsvAssert.DeepStrictEqual("\"new\rline\"", D3.CsvFormatRows(new object?[][] { new object?[] { "new\rline" } }));
    }

    // it("csvFormatRows(array) escapes values containing delimiters")
    [Fact]
    public void CsvFormatRowsArrayEscapesValuesContainingDelimiters()
    {
        DsvAssert.DeepStrictEqual("\"oxford,comma\"", D3.CsvFormatRows(new object?[][] { new object?[] { "oxford,comma" } }));
    }

    // it("csvFormatRow(array) takes a single array of string as input")
    [Fact]
    public void CsvFormatRowArrayTakesASingleArrayOfStringAsInput()
    {
        DsvAssert.DeepStrictEqual("a,b,c", D3.CsvFormatRow(new object?[] { "a", "b", "c" }));
    }
}
