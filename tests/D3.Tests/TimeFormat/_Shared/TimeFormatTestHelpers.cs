// Shared helpers for the d3-time-format tests (test/date.js is identical to d3-time's and is reused from
// tests/D3.Tests/Time/_Shared/TimeTestDate.cs: Local/Utc/LocalJs/UtcJs, with the Los Angeles zone set up there).
namespace D3Net.Tests;

/// <summary>Helpers shared by the TimeFormat tests.</summary>
public static class TimeFormatTestHelpers
{
    /// <summary>JS <c>JSON.parse(readFileSync(`./locale/${name}.json`))</c>.</summary>
    public static TimeFormatLocaleDefinition LocaleDefinition(string name) =>
        TimeFormatLocaleDefinition.FromJson(File.ReadAllText(TestPaths.Data("TimeFormat", "data", "locale", name + ".json")));
}

/// <summary>
/// The C# stand-in for a JS object <c>{toString: function() { return value; }}</c>. JS coerces such an object with
/// <c>string += ""</c>; the typed C# API takes strings, so the caller performs the coercion with <c>ToString()</c>.
/// </summary>
public sealed class JsToStringObject(string value)
{
    /// <inheritdoc/>
    public override string ToString() => value;
}

/// <summary>
/// Tests that change the default time format locale run in this collection, which xUnit runs on its own after all
/// parallel collections, so no other test can observe the temporary locale.
/// </summary>
[CollectionDefinition(Name, DisableParallelization = true)]
public sealed class TimeFormatDefaultLocaleCollection
{
    /// <summary>The collection name.</summary>
    public const string Name = "TimeFormat default locale";
}
