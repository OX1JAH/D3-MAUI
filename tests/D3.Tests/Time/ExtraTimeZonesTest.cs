// Extra tests (not in upstream): local intervals in other time zones (half-hour DST in Lord Howe, DST starting at
// midnight in Sao Paulo, +5:30 Kolkata, +12:45 Chatham, -3:30 St Johns, …), using the scoped
// JsDate.UseLocalTimeZone override. Expected values from node d3@7.9.2 (data/gen-zones.mjs, one node process per TZ).
using System.Text.Json;

namespace D3Net.Tests;

public class ExtraTimeZonesTest
{
    private static readonly Lazy<JsonDocument> Data = new(() => JsonDocument.Parse(File.ReadAllText(TestPaths.Data("Time", "data", "zones.json"))));

    public static TheoryData<string> Zones() => new(
        "Europe/London", "Australia/Lord_Howe", "Asia/Kolkata", "America/Sao_Paulo", "America/St_Johns", "Pacific/Chatham",
        "Europe/Berlin", "America/New_York", "UTC");

    private static double[] Numbers(JsonElement e) => e.EnumerateArray().Select(x => x.GetDouble()).ToArray();

    private static double[] Times(IEnumerable<JsDate> dates) => dates.Select(d => d.GetTime()).ToArray();

    // expected value from node d3@7.9.2
    [Theory]
    [MemberData(nameof(Zones))]
    public void LocalIntervalsMatchD3InZone(string zoneId)
    {
        var z = Data.Value.RootElement.GetProperty(zoneId);
        var year = z.GetProperty("year").GetDouble();
        using var scope = JsDate.UseLocalTimeZone(TimeZoneInfo.FindSystemTimeZoneById(zoneId));
        Assert.Equal(zoneId, JsDate.LocalTimeZone.Id);

        double start = JsDate.UTC(year, 0, 1), stop = JsDate.UTC(year + 1, 0, 1);
        Assert.Equal(Numbers(z.GetProperty("days")), Times(D3.TimeDay.Range(start, stop)));
        Assert.Equal(Numbers(z.GetProperty("days2")), Times(D3.TimeDay.Every(2)!.Range(start, stop)));
        Assert.Equal(Numbers(z.GetProperty("weeks")), Times(D3.TimeWeek.Range(start, stop)));
        Assert.Equal(Numbers(z.GetProperty("mondays")), Times(D3.TimeMonday.Range(start, stop)));
        Assert.Equal(Numbers(z.GetProperty("months")), Times(D3.TimeMonth.Range(start, stop)));
        Assert.Equal(Numbers(z.GetProperty("years")), Times(D3.TimeYear.Range(new JsDate(year - 30, 0, 1), new JsDate(year + 30, 0, 1))));
        var counts = new[] { 10.0, 30, 100 };
        var ticks = z.GetProperty("ticks").EnumerateArray().ToArray();
        for (var i = 0; i < counts.Length; i++)
            Assert.Equal(Numbers(ticks[i]), Times(D3.TimeTicks(start, stop, counts[i])));

        var days = Numbers(z.GetProperty("days"));
        var odd = new List<(double, double)>();
        for (var i = 1; i < days.Length; i++) if (days[i] - days[i - 1] != 864e5) odd.Add((days[i - 1], days[i]));
        var hours = z.GetProperty("hours").EnumerateArray().ToArray();
        var hours3 = z.GetProperty("hours3").EnumerateArray().ToArray();
        Assert.Equal(hours.Length, odd.Count);
        for (var i = 0; i < odd.Count; i++)
        {
            Assert.Equal(Numbers(hours[i]), Times(D3.TimeHour.Range(odd[i].Item1, odd[i].Item2)));
            Assert.Equal(Numbers(hours3[i]), Times(D3.TimeHour.Every(3)!.Range(odd[i].Item1, odd[i].Item2)));
        }

        var failures = new List<string>();
        var every15 = D3.TimeMinute.Every(15)!;
        var every30 = D3.TimeMinute.Every(30)!;
        foreach (var row in z.GetProperty("ops").EnumerateArray())
        {
            var t = row[0].GetDouble();
            var d = new JsDate(t);
            double[] actual =
            [
                d.GetTimezoneOffset(), d.GetHours(), d.GetMinutes(),
                D3.TimeDay.Floor(d), D3.TimeDay.Ceil(d), D3.TimeDay.Round(d), D3.TimeDay.Offset(d, 1), D3.TimeDay.Offset(d, -1),
                D3.TimeHour.Floor(d), D3.TimeHour.Ceil(d), D3.TimeHour.Offset(d, 1),
                every15.Floor(d), every30.Ceil(d),
                D3.TimeWeek.Floor(d), D3.TimeMonday.Ceil(d), D3.TimeMonth.Floor(d), D3.TimeMonth.Offset(d, 1), D3.TimeYear.Floor(d),
                D3.TimeDay.Count(start, t), D3.TimeWeek.Count(start, t), D3.TimeHour.Count(start, t),
            ];
            for (var i = 0; i < actual.Length; i++)
                if (!row[i + 1].GetDouble().Equals(actual[i]))
                    failures.Add($"{zoneId} t={t} ({d}) op#{i}: expected {row[i + 1].GetDouble()} got {actual[i]}");
        }
        Assert.True(failures.Count == 0, string.Join("\n", failures.Take(25)));
    }
}
