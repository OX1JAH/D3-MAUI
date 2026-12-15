// Extra tests (Cleanup 2): d3-dsv's date handling goes through Core's JsDate. JsDate values format exactly like
// DateTime/DateTimeOffset, and every local-time computation (autoType of local date-times, formatting of local
// wall-clock DateTimes) uses JsDate.LocalTimeZone rather than the machine's zone.
// expected value from node d3@7.9.2 (cd d3-main && TZ=<zone> node: d3.csvFormatValue(new Date(...)),
// d3.autoType({a: "..."}).a.getTime(), d3.csvFormat([...])).
using static D3Net.Tests.DsvAssert;

namespace D3Net.Tests;

public class DsvExtraDateTest
{
    private static TimeZoneInfo Zone(string id) => TimeZoneInfo.FindSystemTimeZoneById(id);

    [Fact]
    public void FormatValueFormatsJsDateLikeDateTime()
    {
        var instants = new[]
        {
            new DateTime(2018, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(2018, 1, 1, 12, 0, 0, DateTimeKind.Utc),
            new DateTime(2018, 1, 1, 0, 0, 7, DateTimeKind.Utc),
            new DateTime(2018, 1, 1, 0, 0, 0, 5, DateTimeKind.Utc),
            new DateTime(99, 3, 4, 5, 6, 7, 89, DateTimeKind.Utc),
        };
        foreach (var dt in instants)
        {
            Assert.Equal(D3.CsvFormatValue(dt), D3.CsvFormatValue(new JsDate(dt)));
            Assert.Equal(D3.TsvFormatValue(dt), D3.TsvFormatValue(new JsDate(dt)));
            Assert.Equal(D3.DsvFormat("|").FormatValue(dt), D3.DsvFormat("|").FormatValue(new JsDate(dt)));
        }
        Assert.Equal("2018-01-01T00:00:00.005Z", D3.CsvFormatValue(new JsDate(1514764800005)));
        // JsDate covers the whole JS range (extended years) and Invalid Date, which DateTime cannot hold.
        Assert.Equal("+010001-01-01", D3.CsvFormatValue(new JsDate(JsDate.UTC(10001, 0, 1))));  // node: csvFormatValue(new Date("+010001-01-01"))
        Assert.Equal("-000001-01-01", D3.CsvFormatValue(new JsDate(JsDate.UTC(-1, 0, 1))));     // node: csvFormatValue(new Date("-000001-01-01"))
        Assert.Equal("Invalid Date", D3.CsvFormatValue(new JsDate(double.NaN)));                // node: csvFormatValue(new Date(NaN))
    }

    // expected value from node d3@7.9.2
    [Theory]
    [InlineData("America/Los_Angeles", "2018-01-01T08:00Z", "2021-03-14T10:30Z", "2018-06-01T19:34:56.789Z", "date,n\n2018-01-01T08:00Z,1\nInvalid Date,2")]
    [InlineData("Asia/Tokyo", "2017-12-31T15:00Z", "2021-03-13T17:30Z", "2018-06-01T03:34:56.789Z", "date,n\n2017-12-31T15:00Z,1\nInvalid Date,2")]
    [InlineData("Europe/London", "2018-01-01", "2021-03-14T02:30Z", "2018-06-01T11:34:56.789Z", "date,n\n2018-01-01,1\nInvalid Date,2")]
    public void FormatOfLocalDatesUsesLocalTimeZone(string zone, string y2018, string gap, string withMs, string csv)
    {
        using var _ = JsDate.UseLocalTimeZone(Zone(zone));
        // new Date(2018, 0, 1), new Date(2021, 2, 14, 2, 30), new Date(2018, 5, 1, 12, 34, 56, 789)
        Assert.Equal(y2018, D3.CsvFormatValue(new DateTime(2018, 1, 1)));
        Assert.Equal(y2018, D3.CsvFormatValue(new JsDate(2018, 0, 1)));
        Assert.Equal(gap, D3.CsvFormatValue(new DateTime(2021, 3, 14, 2, 30, 0)));
        Assert.Equal(gap, D3.TsvFormatValue(new JsDate(2021, 2, 14, 2, 30)));
        Assert.Equal(withMs, D3.CsvFormatValue(new DateTime(2018, 6, 1, 12, 34, 56, 789)));
        Assert.Equal(withMs, D3.CsvFormatValue(new JsDate(2018, 5, 1, 12, 34, 56, 789)));
        Assert.Equal(csv, D3.CsvFormat([O(("date", new JsDate(2018, 0, 1)), ("n", 1.0)), O(("date", new JsDate(double.NaN)), ("n", 2.0))]));
        Assert.Equal(csv, D3.CsvFormat([O(("date", new DateTime(2018, 1, 1)), ("n", 1.0)), O(("date", new JsDate(double.NaN)), ("n", 2.0))]));
    }

    // expected value from node d3@7.9.2: d3.autoType({a: text}).a.getTime()
    [Theory]
    [InlineData("America/Los_Angeles", "2018-01-01T00:00", 1514793600000)]
    [InlineData("America/Los_Angeles", "2021-03-14T02:30", 1615717800000)]
    [InlineData("America/Los_Angeles", "2021-11-07T01:30", 1636273800000)]
    [InlineData("America/Los_Angeles", "2018-01-01", 1514764800000)]
    [InlineData("Asia/Tokyo", "2018-01-01T00:00", 1514732400000)]
    [InlineData("Asia/Tokyo", "2021-03-14T02:30", 1615656600000)]
    [InlineData("Asia/Tokyo", "2021-11-07T01:30", 1636216200000)]
    [InlineData("Asia/Tokyo", "2018-01-01", 1514764800000)]
    [InlineData("Europe/London", "2018-01-01T00:00", 1514764800000)]
    [InlineData("Europe/London", "2021-03-14T02:30", 1615689000000)]
    [InlineData("Europe/London", "2021-11-07T01:30", 1636248600000)]
    public void AutoTypeReadsLocalDateTimesInLocalTimeZone(string zone, string text, double expected)
    {
        using var _ = JsDate.UseLocalTimeZone(Zone(zone));
        var date = Assert.IsType<DateTime>(D3.AutoType(O(("a", text)))["a"]); // the result type is unchanged: Utc DateTime
        Assert.Equal(DateTimeKind.Utc, date.Kind);
        Assert.Equal(expected, JsDate.TimeFromDateTime(date));
    }
}
