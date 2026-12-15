// Port of d3-time-format/test/isoFormat-test.js
using static D3Net.Tests.TimeTestDate;

namespace D3Net.Tests;

public class TimeFormatIsoFormatTest
{
    // it("isoFormat(date) returns an ISO 8601 UTC string")
    [Fact]
    public void IsoFormat_Date_Returns_An_ISO_8601_UTC_String()
    {
        Assert.Equal("1990-01-01T00:00:00.000Z", D3.IsoFormat(Utc(1990, 0, 1, 0, 0, 0)));
        Assert.Equal("2011-12-31T23:59:59.000Z", D3.IsoFormat(Utc(2011, 11, 31, 23, 59, 59)));
    }
}
