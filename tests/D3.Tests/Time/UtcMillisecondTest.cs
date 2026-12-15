// Port of d3-time/test/utcMillisecond-test.js
using static D3Net.Tests.TimeTestDate;

namespace D3Net.Tests;

public class TimeUtcMillisecondTest
{
    // it("utcMillisecond is an alias for timeMillisecond")
    [Fact]
    public void UtcMillisecondIsAnAliasForTimeMillisecond()
    {
        Assert.Equal(D3.TimeMillisecond, D3.UtcMillisecond);
    }
}
