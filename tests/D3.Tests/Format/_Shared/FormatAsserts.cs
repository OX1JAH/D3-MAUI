// Shared helpers for the d3-format tests.
namespace D3Net.Tests;

/// <summary>Assertion helpers for the Format tests.</summary>
public static class FormatAsserts
{
    /// <summary>JS <c>assert.throws(fn, /message/)</c> for an error thrown by d3-format.</summary>
    public static void Throws(string message, Action action)
    {
        var e = Assert.Throws<ArgumentException>(action);
        Assert.Contains(message, e.Message, StringComparison.Ordinal);
    }

    /// <summary>JS <c>assert.throws(fn, /message/)</c> for a call that returns a value.</summary>
    public static void Throws(string message, Func<object?> action) => Throws(message, () => { action(); });
}

/// <summary>Helpers shared by the locale tests.</summary>
public static class FormatTestHelpers
{
    /// <summary>JS <c>formatLocale(JSON.parse(readFileSync(`./locale/${locale}.json`, "utf8")))</c>.</summary>
    public static FormatLocale Locale(string locale) =>
        D3.FormatLocale(FormatLocaleDefinition.FromJson(File.ReadAllText(TestPaths.Data("Format", "data", "locale", locale + ".json"))));
}

/// <summary>
/// Tests that change the default format locale run in this collection, which xUnit runs on its own after all
/// parallel collections, so no other test (of any module) can observe the temporary locale.
/// </summary>
[CollectionDefinition(Name, DisableParallelization = true)]
public sealed class FormatDefaultLocaleCollection
{
    /// <summary>The collection name.</summary>
    public const string Name = "Format default locale";
}
