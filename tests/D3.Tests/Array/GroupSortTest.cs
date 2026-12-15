// Port of d3-array/test/groupSort-test.js
using System.Text.Json;

namespace D3Net.Tests;

public class GroupSortTest
{
    private sealed record Barley(double Yield, string Variety, double Year, string Site);

    private static readonly Barley[] barley = JsonSerializer.Deserialize<Barley[]>(
        File.ReadAllText(TestPaths.Data("Array", "data", "barley.json")),
        new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;

    // it("groupSort(data, reduce, key) returns sorted keys when reduce is an accessor")
    [Fact]
    public void GroupSortDataReduceKeyReturnsSortedKeysWhenReduceIsAnAccessor()
    {
        Assert.Equal(
            new[] { "Svansota", "No. 462", "Manchuria", "No. 475", "Velvet", "Peatland", "Glabron", "No. 457", "Wisconsin No. 38", "Trebi" },
            D3.GroupSort(barley, g => D3.Median(g, d => d.Yield), d => d.Variety));
        Assert.Equal(
            new[] { "Trebi", "Wisconsin No. 38", "No. 457", "Glabron", "Peatland", "Velvet", "No. 475", "Manchuria", "No. 462", "Svansota" },
            D3.GroupSort(barley, g => -D3.Median(g, d => d.Yield), d => d.Variety));
        Assert.Equal(
            new[] { "Trebi", "Wisconsin No. 38", "No. 457", "Glabron", "Peatland", "Velvet", "No. 475", "Manchuria", "No. 462", "Svansota" },
            D3.GroupSort(barley, g => D3.Median(g, d => -d.Yield), d => d.Variety));
        Assert.Equal(
            new[] { "Grand Rapids", "Duluth", "University Farm", "Morris", "Crookston", "Waseca" },
            D3.GroupSort(barley, g => D3.Median(g, d => d.Yield), d => d.Site));
        Assert.Equal(
            new[] { "Waseca", "Crookston", "Morris", "University Farm", "Duluth", "Grand Rapids" },
            D3.GroupSort(barley, g => -D3.Median(g, d => d.Yield), d => d.Site));
        Assert.Equal(
            new[] { "Waseca", "Crookston", "Morris", "University Farm", "Duluth", "Grand Rapids" },
            D3.GroupSort(barley, g => D3.Median(g, d => -d.Yield), d => d.Site));
    }

    // it("groupSort(data, reduce, key) returns sorted keys when reduce is a comparator")
    [Fact]
    public void GroupSortDataReduceKeyReturnsSortedKeysWhenReduceIsAComparator()
    {
        Assert.Equal(
            new[] { "Svansota", "No. 462", "Manchuria", "No. 475", "Velvet", "Peatland", "Glabron", "No. 457", "Wisconsin No. 38", "Trebi" },
            D3.GroupSort(barley, (a, b) => D3.Ascending(D3.Median(a, d => d.Yield), D3.Median(b, d => d.Yield)), d => d.Variety));
        Assert.Equal(
            new[] { "Trebi", "Wisconsin No. 38", "No. 457", "Glabron", "Peatland", "Velvet", "No. 475", "Manchuria", "No. 462", "Svansota" },
            D3.GroupSort(barley, (a, b) => D3.Descending(D3.Median(a, d => d.Yield), D3.Median(b, d => d.Yield)), d => d.Variety));
        Assert.Equal(
            new[] { "Grand Rapids", "Duluth", "University Farm", "Morris", "Crookston", "Waseca" },
            D3.GroupSort(barley, (a, b) => D3.Ascending(D3.Median(a, d => d.Yield), D3.Median(b, d => d.Yield)), d => d.Site));
        Assert.Equal(
            new[] { "Waseca", "Crookston", "Morris", "University Farm", "Duluth", "Grand Rapids" },
            D3.GroupSort(barley, (a, b) => D3.Descending(D3.Median(a, d => d.Yield), D3.Median(b, d => d.Yield)), d => d.Site));
    }
}
