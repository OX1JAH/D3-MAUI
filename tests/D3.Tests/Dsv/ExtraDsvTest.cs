// Extra tests for d3-dsv (not in upstream). Expected values from node d3@7.9.2 (generator: .work/Dsv/gen-extra.mjs).
using System.Text;
using static D3Net.Tests.DsvAssert;

namespace D3Net.Tests;

public class ExtraDsvTest
{
    private static readonly string Bom = ((char)0xFEFF).ToString();

    // JSON.stringify(rows.map(r => Object.entries(r))): the rows' properties in JS enumeration order.
    private static string Entries(IEnumerable<DsvRow> rows)
    {
        var sb = new StringBuilder("[");
        bool firstRow = true;
        foreach (var row in rows)
        {
            if (!firstRow) sb.Append(',');
            firstRow = false;
            sb.Append('[');
            bool first = true;
            foreach (var (k, v) in row)
            {
                if (!first) sb.Append(',');
                first = false;
                sb.Append('[').Append(Quote(k)).Append(',').Append(Quote(v)).Append(']');
            }
            sb.Append(']');
        }
        return sb.Append(']').ToString();

        static string Quote(string s)
        {
            var q = new StringBuilder("\"");
            foreach (char c in s)
            {
                switch (c)
                {
                    case '"': q.Append("\\\""); break;
                    case '\\': q.Append("\\\\"); break;
                    case '\n': q.Append("\\n"); break;
                    case '\r': q.Append("\\r"); break;
                    case '\t': q.Append("\\t"); break;
                    case '\b': q.Append("\\b"); break;
                    case '\f': q.Append("\\f"); break;
                    default:
                        if (c < 0x20) q.Append("\\u").Append(((int)c).ToString("x4", System.Globalization.CultureInfo.InvariantCulture));
                        else q.Append(c);
                        break;
                }
            }
            return q.Append('"').ToString();
        }
    }

    // autoType date parsing with an explicit offset or date-only (UTC) — expected values from node d3@7.9.2 (+new Date(s); NaN = Invalid Date)
    public static readonly TheoryData<string, double> UtcDates = new()
    {
        { "2018-01", 1514764800000 },
        { "2018-01-01", 1514764800000 },
        { "2018T00:00Z", 1514764800000 },
        { "2018-02-30", 1519948800000 },
        { "2019-02-29", 1551398400000 },
        { "2020-02-29", 1582934400000 },
        { "2018-04-31", 1525132800000 },
        { "2018T24:00Z", 1514851200000 },
        { "2018-12-31T24:00:00.000Z", 1546300800000 },
        { "2018T12:00:59.999Z", 1514808059999 },
        { "2018T00:00+23:59", 1514678460000 },
        { "2018-01-01T00:00-23:59", 1514851140000 },
        { "+002018-01-01", 1514764800000 },
        { "+002018-06-15T12:34:56.789+05:30", 1529046296789 },
        { "-000001-01-01", -62198755200000 },
        { "0001-01-01", -62135596800000 },
        { "9999-12-31T23:59:59.999Z", 253402300799999 },
        { "0099-06-01", -59029948800000 },
        { "1600-02-29", -11670998400000 },
        { "1900-02-29", -2203891200000 },
        { "2018-13", double.NaN },
        { "2018-00", double.NaN },
        { "2018-01-32", double.NaN },
        { "2018-01-00", double.NaN },
        { "2018T24:01Z", double.NaN },
        { "2018T23:60Z", double.NaN },
        { "2018T12:00:60Z", double.NaN },
        { "2018T00:00+24:00", double.NaN },
        { "2018T00:00+12:60", double.NaN },
        { "+000000-01-01", -62167219200000 },
        { "2018T24:00:00.001Z", double.NaN },
    };

    // local date-times, from node d3@7.9.2 run with TZ=America/Chicago
    public static readonly TheoryData<string, double> ChicagoDates = new()
    {
        { "2018-01-01T00:00", 1514786400000 },
        { "2018T24:00", 1514872800000 },
        { "2021-03-14T02:30", 1615710600000 },
        { "2021-11-07T01:30", 1636266600000 },
        { "2021-11-07T00:59:59.999", 1636264799999 },
        { "2021-11-07T02:00", 1636272000000 },
        { "1970-01-01T00:00", 21600000 },
        { "2038-07-01T12:00", 2161616400000 },
        { "2100-07-01T12:00", 4118144400000 },
    };

    // csvFormatValue / tsvFormatValue — expected values from node d3@7.9.2
    [Fact]
    public void FormatValueMatchesJs()
    {
        Assert.Equal("2018-01-01", D3.CsvFormatValue(new DateTime(2018, 1, 1, 0, 0, 0, DateTimeKind.Utc)));
        Assert.Equal("2018-01-01", D3.TsvFormatValue(new DateTime(2018, 1, 1, 0, 0, 0, DateTimeKind.Utc)));
        Assert.Equal("2018-01-01T12:00Z", D3.CsvFormatValue(new DateTime(2018, 1, 1, 12, 0, 0, DateTimeKind.Utc)));
        Assert.Equal("2018-01-01T12:00Z", D3.TsvFormatValue(new DateTime(2018, 1, 1, 12, 0, 0, DateTimeKind.Utc)));
        Assert.Equal("2018-01-01T00:01Z", D3.CsvFormatValue(new DateTime(2018, 1, 1, 0, 1, 0, DateTimeKind.Utc)));
        Assert.Equal("2018-01-01T00:01Z", D3.TsvFormatValue(new DateTime(2018, 1, 1, 0, 1, 0, DateTimeKind.Utc)));
        Assert.Equal("2018-01-01T00:00:07Z", D3.CsvFormatValue(new DateTime(2018, 1, 1, 0, 0, 7, DateTimeKind.Utc)));
        Assert.Equal("2018-01-01T00:00:07Z", D3.TsvFormatValue(new DateTime(2018, 1, 1, 0, 0, 7, DateTimeKind.Utc)));
        Assert.Equal("2018-01-01T00:00:00.005Z", D3.CsvFormatValue(new DateTime(2018, 1, 1, 0, 0, 0, 5, DateTimeKind.Utc)));
        Assert.Equal("2018-01-01T00:00:00.005Z", D3.TsvFormatValue(new DateTime(2018, 1, 1, 0, 0, 0, 5, DateTimeKind.Utc)));
        Assert.Equal("0099-03-04T05:06:07.089Z", D3.CsvFormatValue(new DateTime(99, 3, 4, 5, 6, 7, 89, DateTimeKind.Utc)));
        Assert.Equal("0099-03-04T05:06:07.089Z", D3.TsvFormatValue(new DateTime(99, 3, 4, 5, 6, 7, 89, DateTimeKind.Utc)));
        Assert.Equal("0001-01-01", D3.CsvFormatValue(new DateTime(1, 1, 1, 0, 0, 0, DateTimeKind.Utc)));
        Assert.Equal("0001-01-01", D3.TsvFormatValue(new DateTime(1, 1, 1, 0, 0, 0, DateTimeKind.Utc)));
        Assert.Equal("9999-12-31T23:59:59.999Z", D3.CsvFormatValue(new DateTime(9999, 12, 31, 23, 59, 59, 999, DateTimeKind.Utc)));
        Assert.Equal("9999-12-31T23:59:59.999Z", D3.TsvFormatValue(new DateTime(9999, 12, 31, 23, 59, 59, 999, DateTimeKind.Utc)));
        Assert.Equal("2018-05-31T18:30Z", D3.CsvFormatValue(new DateTimeOffset(2018, 6, 1, 0, 0, 0, TimeSpan.FromHours(5.5))));
        Assert.Equal("2018-05-31T18:30Z", D3.TsvFormatValue(new DateTimeOffset(2018, 6, 1, 0, 0, 0, TimeSpan.FromHours(5.5))));
        Assert.Equal("NaN", D3.CsvFormatValue(double.NaN));
        Assert.Equal("NaN", D3.TsvFormatValue(double.NaN));
        Assert.Equal("0", D3.CsvFormatValue(-0.0));
        Assert.Equal("0", D3.TsvFormatValue(-0.0));
        Assert.Equal("1e+21", D3.CsvFormatValue(1e21));
        Assert.Equal("1e+21", D3.TsvFormatValue(1e21));
        Assert.Equal("0.30000000000000004", D3.CsvFormatValue(0.1 + 0.2));
        Assert.Equal("0.30000000000000004", D3.TsvFormatValue(0.1 + 0.2));
        Assert.Equal("true", D3.CsvFormatValue(true));
        Assert.Equal("true", D3.TsvFormatValue(true));
        Assert.Equal("false", D3.CsvFormatValue(false));
        Assert.Equal("false", D3.TsvFormatValue(false));
        Assert.Equal("", D3.CsvFormatValue(""));
        Assert.Equal("", D3.TsvFormatValue(""));
        Assert.Equal("", D3.CsvFormatValue(null));
        Assert.Equal("", D3.TsvFormatValue(null));
        Assert.Equal("\"a\"\"b\"", D3.CsvFormatValue("a\"b"));
        Assert.Equal("\"a\"\"b\"", D3.TsvFormatValue("a\"b"));
        Assert.Equal("\"a,b\"", D3.CsvFormatValue("a,b"));
        Assert.Equal("a,b", D3.TsvFormatValue("a,b"));
        Assert.Equal("a\tb", D3.CsvFormatValue("a\tb"));
        Assert.Equal("\"a\tb\"", D3.TsvFormatValue("a\tb"));
        Assert.Equal("\"a\nb\"", D3.CsvFormatValue("a\nb"));
        Assert.Equal("\"a\nb\"", D3.TsvFormatValue("a\nb"));
        Assert.Equal("\"a\rb\"", D3.CsvFormatValue("a\rb"));
        Assert.Equal("\"a\rb\"", D3.TsvFormatValue("a\rb"));
        Assert.Equal(" lead", D3.CsvFormatValue(" lead"));
        Assert.Equal(" lead", D3.TsvFormatValue(" lead"));
        Assert.Equal("\"1,x,y,\"", D3.CsvFormatValue(new object?[] { 1, "x,y", null }));
        Assert.Equal("1,x,y,", D3.TsvFormatValue(new object?[] { 1, "x,y", null }));
    }

    // csvParse edge cases, row keys in JS for…in order and csvFormat of the parsed rows — expected values from node d3@7.9.2
    [Fact]
    public void ParseEdgeCasesMatchJs()
    {
        // BOM is kept in the first column name
        {
            var rows = D3.CsvParse("" + Bom + "a,b\n1,2");
            Assert.Equal(new[] { "" + Bom + "a", "b" }, rows.Columns);
            Assert.Equal("[[[\"" + Bom + "a\",\"1\"],[\"b\",\"2\"]]]", Entries(rows));
            Assert.Equal("" + Bom + "a,b\n1,2", D3.CsvFormat(rows));
        }
        // array-index column names enumerate first
        {
            var rows = D3.CsvParse("b,1,a,0\nB,one,A,zero");
            Assert.Equal(new[] { "b", "1", "a", "0" }, rows.Columns);
            Assert.Equal("[[[\"0\",\"zero\"],[\"1\",\"one\"],[\"b\",\"B\"],[\"a\",\"A\"]]]", Entries(rows));
            Assert.Equal("0,1,b,a\nzero,one,B,A", D3.CsvFormat(rows));
        }
        // duplicate column names: last value wins
        {
            var rows = D3.CsvParse("a,a,b\n1,2,3");
            Assert.Equal(new[] { "a", "a", "b" }, rows.Columns);
            Assert.Equal("[[[\"a\",\"2\"],[\"b\",\"3\"]]]", Entries(rows));
            Assert.Equal("a,b\n2,3", D3.CsvFormat(rows));
        }
        // a __proto__ column produces no property
        {
            var rows = D3.CsvParse("__proto__,x\n1,2");
            Assert.Equal(new[] { "__proto__", "x" }, rows.Columns);
            Assert.Equal("[[[\"x\",\"2\"]]]", Entries(rows));
            Assert.Equal("x\n2", D3.CsvFormat(rows));
        }
        // text after a closing quote, unterminated quote
        {
            var rows = D3.CsvParse("a,b\n\"x\"y,2\n\"unterminated,3");
            Assert.Equal(new[] { "a", "b" }, rows.Columns);
            Assert.Equal("[[[\"a\",\"x\"],[\"b\",\"\"]],[[\"a\",\"unterminated,3\"],[\"b\",\"\"]]]", Entries(rows));
            Assert.Equal("a,b\nx,\n\"unterminated,3\",", D3.CsvFormat(rows));
        }
        // no delimiter in header
        {
            var rows = D3.CsvParse("a;b\n1;2");
            Assert.Equal(new[] { "a;b" }, rows.Columns);
            Assert.Equal("[[[\"a;b\",\"1;2\"]]]", Entries(rows));
            Assert.Equal("a;b\n1;2", D3.CsvFormat(rows));
        }
    }

    // autoType of an ISO date with an explicit offset, or date-only: a UTC DateTime with the JS time value. JS
    // Invalid Dates and dates outside the DateTime range (years before 1 or after 9999) are left as strings
    // (documented deviation: DateTime cannot represent them).
    [Theory]
    [MemberData(nameof(UtcDates))]
    public void AutoTypeParsesDatesLikeV8(string text, double expected)
    {
        object? value = D3.AutoType(O(("foo", text)))["foo"];
        if (double.IsNaN(expected) || expected < -62135596800000 || expected > 253402300799999)
        {
            Assert.Equal(text, value);
        }
        else
        {
            var date = Assert.IsType<DateTime>(value);
            Assert.Equal(DateTimeKind.Utc, date.Kind);
            Assert.Equal(expected, Js.ToNumber(date));
        }
    }

    // autoType of local date-times (DST gap → offset before the transition, DST overlap → earlier occurrence,
    // see the LMT test below for times before 1883). The expected values are specific to America/Chicago, which is set
    // with JsDate.UseLocalTimeZone (Cleanup 2: before, this test only checked something on a machine in Chicago).
    [Theory]
    [MemberData(nameof(ChicagoDates))]
    public void AutoTypeParsesLocalDateTimesLikeV8InChicago(string text, double expected)
    {
        using var zone = JsDate.UseLocalTimeZone(TimeZoneInfo.FindSystemTimeZoneById("America/Chicago"));
        var date = Assert.IsType<DateTime>(D3.AutoType(O(("foo", text)))["foo"]);
        Assert.Equal(expected, Js.ToNumber(date));
    }

    // Local mean time (LMT, before 1883 in Chicago: UTC−5:50:36) — expected values from node d3@7.9.2, TZ=America/Chicago.
    public static readonly TheoryData<string, double> ChicagoLmtDates = new()
    {
        { "1883-01-01T00:00", -2745425364000 },
        { "1800-01-01T00:00", -5364641364000 },
        { "0099-06-01T00:00", -59029927764000 },
    };

    [Theory(Skip = "Known gap: .NET TimeZoneInfo only supports whole-minute offsets and truncates LMT −5:50:36 to −5:50, so local times before 1883 differ from V8 by 36 s (see reports/Dsv.md)")]
    [MemberData(nameof(ChicagoLmtDates))]
    public void AutoTypeParsesLocalMeanTimeLikeV8InChicago(string text, double expected)
    {
        using var zone = JsDate.UseLocalTimeZone(TimeZoneInfo.FindSystemTimeZoneById("America/Chicago"));
        var date = Assert.IsType<DateTime>(D3.AutoType(O(("foo", text)))["foo"]);
        Assert.Equal(expected, Js.ToNumber(date));
    }

    // Documented deviation: V8 hands "-000000-…" (an invalid ISO year) to its legacy parser, which returns a date in
    // 2001 (node: new Date("-000000-01-01") → 2001-01-01 local). The port does not emulate V8's legacy parser and
    // leaves the value as a string.
    [Fact]
    public void AutoTypeLeavesNegativeYearZeroAsString()
    {
        Assert.Equal("-000000-01-01", D3.AutoType(O(("foo", "-000000-01-01")))["foo"]);
    }

    // autoType numbers: JS +value — expected values from node d3@7.9.2
    [Fact]
    public void AutoTypeNumbersMatchJs()
    {
        // node: d3.autoType({a:"0x1F",b:"Infinity",c:"-0",d:".5",e:"1e400",f:"0b11",g:" 12 ",h:"1_000",i:"2018"})
        // → {a:31,b:Infinity,c:-0,d:0.5,e:Infinity,f:3,g:12,h:"1_000",i:2018}
        var o = D3.AutoType(O(("a", "0x1F"), ("b", "Infinity"), ("c", "-0"), ("d", ".5"), ("e", "1e400"), ("f", "0b11"), ("g", " 12 "), ("h", "1_000"), ("i", "2018")));
        DsvAssert.DeepStrictEqual(O(("a", 31), ("b", double.PositiveInfinity), ("c", -0.0), ("d", 0.5), ("e", double.PositiveInfinity), ("f", 3), ("g", 12), ("h", "1_000"), ("i", 2018)), o);
    }

    // csvParse(text, autoType): the usual idiom; AutoType(DsvRow) returns a typed DsvObject.
    // node: d3.csvParse("a,b,c,d\n1,true,,2018-01-01\nx,false,NaN,", d3.autoType)
    [Fact]
    public void CsvParseWithAutoType()
    {
        var rows = D3.CsvParse("a,b,c,d\n1,true,,2018-01-01\nx,false,NaN,", D3.AutoType);
        Assert.Equal(new[] { "a", "b", "c", "d" }, rows.Columns);
        DsvAssert.DeepStrictEqual(Table(new object?[]
        {
            O(("a", 1), ("b", true), ("c", null), ("d", new DateTime(2018, 1, 1, 0, 0, 0, DateTimeKind.Utc))),
            O(("a", "x"), ("b", false), ("c", double.NaN), ("d", null)),
        }, "a", "b", "c", "d"), rows);
    }

    // The usage of the gated d3-array test (tests/D3.Tests/Array/BinTest.cs, #if HAS_DSV): rows indexed by column name.
    [Fact]
    public void RowsAreIndexableByColumnNameLikeArrayBinTest()
    {
        var rows = D3.CsvParse("name,height\nA,1.5\nB,\nC,2");
        var height = rows.Where(d => !string.IsNullOrEmpty(d["height"])).Select(d => Js.ToNumber(d["height"])).ToArray();
        Assert.Equal(new[] { 1.5, 2 }, height);
        Assert.Null(rows[0]["missing"]); // JS undefined
    }

    // dsvFormat with other delimiters — expected values from node d3@7.9.2
    // node: d3.dsvFormat(";").formatRows([["a;b","c,d"]]) → "\"a;b\";c,d"; d3.dsvFormat(";").parseRows("a;\"b;c\";d") → [["a","b;c","d"]]
    [Fact]
    public void OtherDelimiters()
    {
        var ssv = D3.DsvFormat(";");
        Assert.Equal("\"a;b\";c,d", ssv.FormatRows(new[] { new[] { "a;b", "c,d" } }));
        DsvAssert.DeepStrictEqual(new object?[] { new object?[] { "a", "b;c", "d" } }, ssv.ParseRows("a;\"b;c\";d"));
    }
}
