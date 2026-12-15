// Port of d3-timer/test/asserts.js
namespace D3Net.Tests;

public static class TimerAsserts
{
    public static void AssertInRange(double actual, double expectedMin, double expectedMax)
    {
        Assert.True(expectedMin <= actual && actual <= expectedMax,
            $"{actual.ToString(System.Globalization.CultureInfo.InvariantCulture)} should be in range of [{expectedMin.ToString(System.Globalization.CultureInfo.InvariantCulture)}, {expectedMax.ToString(System.Globalization.CultureInfo.InvariantCulture)}]");
    }
}
