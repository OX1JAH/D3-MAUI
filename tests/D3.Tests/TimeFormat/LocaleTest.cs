// Port of d3-time-format/test/locale-test.js
namespace D3Net.Tests;

public class TimeFormatLocaleTest
{
    // it("locale data is valid")
    [Fact]
    public void Locale_Data_Is_Valid()
    {
        var dir = TestPaths.Data("TimeFormat", "data", "locale");
        foreach (var localePath in Directory.GetFiles(dir).Select(System.IO.Path.GetFileName).Order(StringComparer.Ordinal))
        {
            if (!localePath!.EndsWith(".json", StringComparison.OrdinalIgnoreCase)) continue;
            var json = File.ReadAllText(System.IO.Path.Combine(dir, localePath));
            using (var doc = System.Text.Json.JsonDocument.Parse(json))
            {
                var keys = doc.RootElement.EnumerateObject().Select(p => p.Name).ToList();
                keys.Sort(StringComparer.Ordinal);
                Assert.Equal(["date", "dateTime", "days", "months", "periods", "shortDays", "shortMonths", "time"], keys);
            }
            D3.TimeFormatLocale(TimeFormatLocaleDefinition.FromJson(json));
        }
    }
}
