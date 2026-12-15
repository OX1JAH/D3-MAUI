// Port of d3-time-format/test/isoParse-test.js
using static D3Net.Tests.TimeTestDate;

namespace D3Net.Tests;

public class TimeFormatIsoParseTest
{
    // it("isoParse as ISO 8601")
    [Fact]
    public void IsoParse_As_ISO_8601()
    {
        Assert.Equal(Utc(1990, 0, 1, 0, 0, 0), D3.IsoParse("1990-01-01T00:00:00.000Z"));
        Assert.Equal(Utc(2011, 11, 31, 23, 59, 59), D3.IsoParse("2011-12-31T23:59:59.000Z"));
        Assert.Null(D3.IsoParse("1990-01-01T00:00:00.000X"));
    }
}
