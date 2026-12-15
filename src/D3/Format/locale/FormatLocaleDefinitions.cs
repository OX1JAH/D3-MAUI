// Generated from d3-format/locale/*.json by gen-locale-data.mjs (same folder) — do not edit by hand.
namespace D3Net;

/// <summary>
/// The locale definitions shipped with d3-format (the JSON files in <c>d3-format/locale/</c>, e.g. "fr-FR"), built
/// into the library. Use <c>D3.FormatLocale(FormatLocaleDefinitions.Get("fr-FR"))</c>. The JSON originals are in
/// <c>src/D3/Format/locale/</c> and can also be loaded with <see cref="FormatLocaleDefinition.FromJson(string)"/>.
/// </summary>
public static class FormatLocaleDefinitions
{
    private static readonly Dictionary<string, Func<FormatLocaleDefinition>> Table = new(StringComparer.Ordinal)
    {
        ["ar-001"] = () => new FormatLocaleDefinition { Decimal = "\u066b", Thousands = "\u066c", Grouping = new double[] { 3 }, Currency = new string[] { "", "" }, Numerals = new string[] { "\u0660", "\u0661", "\u0662", "\u0663", "\u0664", "\u0665", "\u0666", "\u0667", "\u0668", "\u0669" } },
        ["ar-AE"] = () => new FormatLocaleDefinition { Decimal = "\u066b", Thousands = "\u066c", Grouping = new double[] { 3 }, Currency = new string[] { "", " \u062f.\u0625." }, Numerals = new string[] { "\u0660", "\u0661", "\u0662", "\u0663", "\u0664", "\u0665", "\u0666", "\u0667", "\u0668", "\u0669" } },
        ["ar-BH"] = () => new FormatLocaleDefinition { Decimal = "\u066b", Thousands = "\u066c", Grouping = new double[] { 3 }, Currency = new string[] { "", " \u062f.\u0628." }, Numerals = new string[] { "\u0660", "\u0661", "\u0662", "\u0663", "\u0664", "\u0665", "\u0666", "\u0667", "\u0668", "\u0669" } },
        ["ar-DJ"] = () => new FormatLocaleDefinition { Decimal = "\u066b", Thousands = "\u066c", Grouping = new double[] { 3 }, Currency = new string[] { "\u200fFdj ", "" }, Numerals = new string[] { "\u0660", "\u0661", "\u0662", "\u0663", "\u0664", "\u0665", "\u0666", "\u0667", "\u0668", "\u0669" } },
        ["ar-DZ"] = () => new FormatLocaleDefinition { Decimal = ",", Thousands = ".", Grouping = new double[] { 3 }, Currency = new string[] { "\u062f.\u062c. ", "" } },
        ["ar-EG"] = () => new FormatLocaleDefinition { Decimal = "\u066b", Thousands = "\u066c", Grouping = new double[] { 3 }, Currency = new string[] { "", " \u062c.\u0645." }, Numerals = new string[] { "\u0660", "\u0661", "\u0662", "\u0663", "\u0664", "\u0665", "\u0666", "\u0667", "\u0668", "\u0669" } },
        ["ar-EH"] = () => new FormatLocaleDefinition { Decimal = ".", Thousands = ",", Grouping = new double[] { 3 }, Currency = new string[] { "\u062f.\u0645. ", "" } },
        ["ar-ER"] = () => new FormatLocaleDefinition { Decimal = "\u066b", Thousands = "\u066c", Grouping = new double[] { 3 }, Currency = new string[] { "Nfk ", "" }, Numerals = new string[] { "\u0660", "\u0661", "\u0662", "\u0663", "\u0664", "\u0665", "\u0666", "\u0667", "\u0668", "\u0669" } },
        ["ar-IL"] = () => new FormatLocaleDefinition { Decimal = "\u066b", Thousands = "\u066c", Grouping = new double[] { 3 }, Currency = new string[] { "\u20aa ", "" }, Numerals = new string[] { "\u0660", "\u0661", "\u0662", "\u0663", "\u0664", "\u0665", "\u0666", "\u0667", "\u0668", "\u0669" } },
        ["ar-IQ"] = () => new FormatLocaleDefinition { Decimal = "\u066b", Thousands = "\u066c", Grouping = new double[] { 3 }, Currency = new string[] { "", " \u062f.\u0639." }, Numerals = new string[] { "\u0660", "\u0661", "\u0662", "\u0663", "\u0664", "\u0665", "\u0666", "\u0667", "\u0668", "\u0669" } },
        ["ar-JO"] = () => new FormatLocaleDefinition { Decimal = "\u066b", Thousands = "\u066c", Grouping = new double[] { 3 }, Currency = new string[] { "", " \u062f.\u0623." }, Numerals = new string[] { "\u0660", "\u0661", "\u0662", "\u0663", "\u0664", "\u0665", "\u0666", "\u0667", "\u0668", "\u0669" } },
        ["ar-KM"] = () => new FormatLocaleDefinition { Decimal = "\u066b", Thousands = "\u066c", Grouping = new double[] { 3 }, Currency = new string[] { "", " \u0641.\u062c.\u0642." }, Numerals = new string[] { "\u0660", "\u0661", "\u0662", "\u0663", "\u0664", "\u0665", "\u0666", "\u0667", "\u0668", "\u0669" } },
        ["ar-KW"] = () => new FormatLocaleDefinition { Decimal = "\u066b", Thousands = "\u066c", Grouping = new double[] { 3 }, Currency = new string[] { "", " \u062f.\u0643." }, Numerals = new string[] { "\u0660", "\u0661", "\u0662", "\u0663", "\u0664", "\u0665", "\u0666", "\u0667", "\u0668", "\u0669" } },
        ["ar-LB"] = () => new FormatLocaleDefinition { Decimal = "\u066b", Thousands = "\u066c", Grouping = new double[] { 3 }, Currency = new string[] { "", " \u0644.\u0644." }, Numerals = new string[] { "\u0660", "\u0661", "\u0662", "\u0663", "\u0664", "\u0665", "\u0666", "\u0667", "\u0668", "\u0669" } },
        ["ar-LY"] = () => new FormatLocaleDefinition { Decimal = ",", Thousands = ".", Grouping = new double[] { 3 }, Currency = new string[] { "\u062f.\u0644. ", "" } },
        ["ar-MA"] = () => new FormatLocaleDefinition { Decimal = ",", Thousands = ".", Grouping = new double[] { 3 }, Currency = new string[] { "\u062f.\u0645. ", "" } },
        ["ar-MR"] = () => new FormatLocaleDefinition { Decimal = "\u066b", Thousands = "\u066c", Grouping = new double[] { 3 }, Currency = new string[] { "", " \u0623.\u0645." }, Numerals = new string[] { "\u0660", "\u0661", "\u0662", "\u0663", "\u0664", "\u0665", "\u0666", "\u0667", "\u0668", "\u0669" } },
        ["ar-OM"] = () => new FormatLocaleDefinition { Decimal = "\u066b", Thousands = "\u066c", Grouping = new double[] { 3 }, Currency = new string[] { "", " \u0631.\u0639." }, Numerals = new string[] { "\u0660", "\u0661", "\u0662", "\u0663", "\u0664", "\u0665", "\u0666", "\u0667", "\u0668", "\u0669" } },
        ["ar-PS"] = () => new FormatLocaleDefinition { Decimal = "\u066b", Thousands = "\u066c", Grouping = new double[] { 3 }, Currency = new string[] { "\u20aa ", "" }, Numerals = new string[] { "\u0660", "\u0661", "\u0662", "\u0663", "\u0664", "\u0665", "\u0666", "\u0667", "\u0668", "\u0669" } },
        ["ar-QA"] = () => new FormatLocaleDefinition { Decimal = "\u066b", Thousands = "\u066c", Grouping = new double[] { 3 }, Currency = new string[] { "", " \u0631.\u0642." }, Numerals = new string[] { "\u0660", "\u0661", "\u0662", "\u0663", "\u0664", "\u0665", "\u0666", "\u0667", "\u0668", "\u0669" } },
        ["ar-SA"] = () => new FormatLocaleDefinition { Decimal = "\u066b", Thousands = "\u066c", Grouping = new double[] { 3 }, Currency = new string[] { "", " \u0631.\u0633." }, Numerals = new string[] { "\u0660", "\u0661", "\u0662", "\u0663", "\u0664", "\u0665", "\u0666", "\u0667", "\u0668", "\u0669" } },
        ["ar-SD"] = () => new FormatLocaleDefinition { Decimal = "\u066b", Thousands = "\u066c", Grouping = new double[] { 3 }, Currency = new string[] { "", " \u062c.\u0633." }, Numerals = new string[] { "\u0660", "\u0661", "\u0662", "\u0663", "\u0664", "\u0665", "\u0666", "\u0667", "\u0668", "\u0669" } },
        ["ar-SO"] = () => new FormatLocaleDefinition { Decimal = "\u066b", Thousands = "\u066c", Grouping = new double[] { 3 }, Currency = new string[] { "\u200fS ", "" }, Numerals = new string[] { "\u0660", "\u0661", "\u0662", "\u0663", "\u0664", "\u0665", "\u0666", "\u0667", "\u0668", "\u0669" } },
        ["ar-SS"] = () => new FormatLocaleDefinition { Decimal = "\u066b", Thousands = "\u066c", Grouping = new double[] { 3 }, Currency = new string[] { "\u00a3 ", "" }, Numerals = new string[] { "\u0660", "\u0661", "\u0662", "\u0663", "\u0664", "\u0665", "\u0666", "\u0667", "\u0668", "\u0669" } },
        ["ar-SY"] = () => new FormatLocaleDefinition { Decimal = "\u066b", Thousands = "\u066c", Grouping = new double[] { 3 }, Currency = new string[] { "", " \u0644.\u0633." }, Numerals = new string[] { "\u0660", "\u0661", "\u0662", "\u0663", "\u0664", "\u0665", "\u0666", "\u0667", "\u0668", "\u0669" } },
        ["ar-TD"] = () => new FormatLocaleDefinition { Decimal = "\u066b", Thousands = "\u066c", Grouping = new double[] { 3 }, Currency = new string[] { "\u200fFCFA ", "" }, Numerals = new string[] { "\u0660", "\u0661", "\u0662", "\u0663", "\u0664", "\u0665", "\u0666", "\u0667", "\u0668", "\u0669" } },
        ["ar-TN"] = () => new FormatLocaleDefinition { Decimal = ",", Thousands = ".", Grouping = new double[] { 3 }, Currency = new string[] { "\u062f.\u062a. ", "" } },
        ["ar-YE"] = () => new FormatLocaleDefinition { Decimal = "\u066b", Thousands = "\u066c", Grouping = new double[] { 3 }, Currency = new string[] { "", " \u0631.\u0649." }, Numerals = new string[] { "\u0660", "\u0661", "\u0662", "\u0663", "\u0664", "\u0665", "\u0666", "\u0667", "\u0668", "\u0669" } },
        ["ca-ES"] = () => new FormatLocaleDefinition { Decimal = ",", Thousands = ".", Grouping = new double[] { 3 }, Currency = new string[] { "", "\u00a0\u20ac" } },
        ["cs-CZ"] = () => new FormatLocaleDefinition { Decimal = ",", Thousands = "\u00a0", Grouping = new double[] { 3 }, Currency = new string[] { "", "\u00a0K\u010d" } },
        ["da-DK"] = () => new FormatLocaleDefinition { Decimal = ",", Thousands = ".", Grouping = new double[] { 3 }, Currency = new string[] { "", " kr" } },
        ["de-CH"] = () => new FormatLocaleDefinition { Decimal = ",", Thousands = "'", Grouping = new double[] { 3 }, Currency = new string[] { "", "\u00a0CHF" } },
        ["de-DE"] = () => new FormatLocaleDefinition { Decimal = ",", Thousands = ".", Grouping = new double[] { 3 }, Currency = new string[] { "", "\u00a0\u20ac" } },
        ["en-CA"] = () => new FormatLocaleDefinition { Decimal = ".", Thousands = ",", Grouping = new double[] { 3 }, Currency = new string[] { "$", "" } },
        ["en-GB"] = () => new FormatLocaleDefinition { Decimal = ".", Thousands = ",", Grouping = new double[] { 3 }, Currency = new string[] { "\u00a3", "" } },
        ["en-IE"] = () => new FormatLocaleDefinition { Decimal = ".", Thousands = ",", Grouping = new double[] { 3 }, Currency = new string[] { "\u20ac", "" } },
        ["en-IN"] = () => new FormatLocaleDefinition { Decimal = ".", Thousands = ",", Grouping = new double[] { 3, 2, 2, 2, 2, 2, 2, 2, 2, 2 }, Currency = new string[] { "\u20b9", "" } },
        ["en-US"] = () => new FormatLocaleDefinition { Decimal = ".", Thousands = ",", Grouping = new double[] { 3 }, Currency = new string[] { "$", "" } },
        ["es-BO"] = () => new FormatLocaleDefinition { Decimal = ",", Thousands = ".", Grouping = new double[] { 3 }, Currency = new string[] { "Bs\u00a0", "" }, Percent = "\u202f%" },
        ["es-ES"] = () => new FormatLocaleDefinition { Decimal = ",", Thousands = ".", Grouping = new double[] { 3 }, Currency = new string[] { "", "\u00a0\u20ac" } },
        ["es-MX"] = () => new FormatLocaleDefinition { Decimal = ".", Thousands = ",", Grouping = new double[] { 3 }, Currency = new string[] { "$", "" } },
        ["fi-FI"] = () => new FormatLocaleDefinition { Decimal = ",", Thousands = "\u00a0", Grouping = new double[] { 3 }, Currency = new string[] { "", "\u00a0\u20ac" } },
        ["fr-CA"] = () => new FormatLocaleDefinition { Decimal = ",", Thousands = "\u00a0", Grouping = new double[] { 3 }, Currency = new string[] { "", "$" } },
        ["fr-FR"] = () => new FormatLocaleDefinition { Decimal = ",", Thousands = "\u00a0", Grouping = new double[] { 3 }, Currency = new string[] { "", "\u00a0\u20ac" }, Percent = "\u202f%" },
        ["he-IL"] = () => new FormatLocaleDefinition { Decimal = ".", Thousands = ",", Grouping = new double[] { 3 }, Currency = new string[] { "\u20aa", "" } },
        ["hu-HU"] = () => new FormatLocaleDefinition { Decimal = ",", Thousands = "\u00a0", Grouping = new double[] { 3 }, Currency = new string[] { "", "\u00a0Ft" } },
        ["it-IT"] = () => new FormatLocaleDefinition { Decimal = ",", Thousands = ".", Grouping = new double[] { 3 }, Currency = new string[] { "\u20ac", "" } },
        ["ja-JP"] = () => new FormatLocaleDefinition { Decimal = ".", Thousands = ",", Grouping = new double[] { 3 }, Currency = new string[] { "", "\u5186" } },
        ["ko-KR"] = () => new FormatLocaleDefinition { Decimal = ".", Thousands = ",", Grouping = new double[] { 3 }, Currency = new string[] { "\u20a9", "" } },
        ["mk-MK"] = () => new FormatLocaleDefinition { Decimal = ",", Thousands = ".", Grouping = new double[] { 3 }, Currency = new string[] { "", "\u00a0\u0434\u0435\u043d." } },
        ["nl-NL"] = () => new FormatLocaleDefinition { Decimal = ",", Thousands = ".", Grouping = new double[] { 3 }, Currency = new string[] { "\u20ac\u00a0", "" } },
        ["pl-PL"] = () => new FormatLocaleDefinition { Decimal = ",", Thousands = ".", Grouping = new double[] { 3 }, Currency = new string[] { "", "z\u0142" } },
        ["pt-BR"] = () => new FormatLocaleDefinition { Decimal = ",", Thousands = ".", Grouping = new double[] { 3 }, Currency = new string[] { "R$", "" } },
        ["pt-PT"] = () => new FormatLocaleDefinition { Decimal = ",", Thousands = "\u00a0", Grouping = new double[] { 3 }, Currency = new string[] { "", "\u00a0\u20ac" } },
        ["ru-RU"] = () => new FormatLocaleDefinition { Decimal = ",", Thousands = "\u00a0", Grouping = new double[] { 3 }, Currency = new string[] { "", "\u00a0\u20bd" } },
        ["sl-SI"] = () => new FormatLocaleDefinition { Decimal = ",", Thousands = ".", Grouping = new double[] { 3 }, Currency = new string[] { "", "\u00a0\u20ac" } },
        ["sv-SE"] = () => new FormatLocaleDefinition { Decimal = ",", Thousands = "\u00a0", Grouping = new double[] { 3 }, Currency = new string[] { "", " kr" } },
        ["uk-UA"] = () => new FormatLocaleDefinition { Decimal = ",", Thousands = "\u00a0", Grouping = new double[] { 3 }, Currency = new string[] { "", "\u00a0\u20b4." } },
        ["zh-CN"] = () => new FormatLocaleDefinition { Decimal = ".", Thousands = ",", Grouping = new double[] { 3 }, Currency = new string[] { "\u00a5", "" } },
    };

    /// <summary>The names of the built-in locales (e.g. "en-US"), in ordinal order.</summary>
    public static IReadOnlyList<string> Names { get; } = [.. Table.Keys];

    /// <summary>Returns a new copy of the named locale definition; throws <see cref="KeyNotFoundException"/> if unknown.</summary>
    public static FormatLocaleDefinition Get(string name) =>
        Table.TryGetValue(name, out var f) ? f() : throw new KeyNotFoundException("unknown format locale: " + name);

    /// <summary>Returns a new copy of the named locale definition, or null if there is no such locale.</summary>
    public static FormatLocaleDefinition? TryGet(string name) => Table.TryGetValue(name, out var f) ? f() : null;
}
