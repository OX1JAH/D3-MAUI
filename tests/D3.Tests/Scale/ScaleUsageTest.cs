// Not a port of an upstream test: the usage examples of the C# API (docs/port/reports/Scale.md §7).
namespace D3Net.Tests;

public class ScaleUsageTest
{
    [Fact]
    public void ChartUsageExamplesCompileAndWork()
    {
        double width = 500;
        var x = D3.ScaleLinear().Domain([0, 100]).Range([0, width]);
        double px = x.Invoke(42);
        Assert.Equal(210, px);

        var c = D3.ScaleLinear<string>().Domain([0, 1]).Range(["white", "steelblue"]);
        Assert.Equal("rgb(163, 193, 218)", c.Invoke(0.5)); // expected value from node d3@7.9.2

        DateTime start = new(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc), end = new(2024, 3, 1, 0, 0, 0, DateTimeKind.Utc);
        var t = D3.ScaleTime().Domain([start, end]).Range([0, width]);
        DateTime[] ticks = t.Ticks(5);
        var fmt = t.TickFormat();
        Assert.Equal(ticks.Length, ticks.Select(fmt.Invoke).Count());

        string[] names = ["a", "b", "c"];
        var b = D3.ScaleBand<string>().Domain(names).Range([0, width]).Padding(0.1);
        Assert.True(b.Bandwidth() > 0);
        Assert.NotNull(b.Invoke("b"));
        Assert.Null(b.Invoke("z"));
    }
}
