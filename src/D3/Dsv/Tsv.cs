// Port of d3-dsv/src/tsv.js
namespace D3Net;

/// <summary>The tab-separated values (TSV) parser and formatter of d3-dsv/src/tsv.js: <c>dsv("\t")</c>.</summary>
internal static class DsvTsv
{
    internal static readonly Dsv Tsv = new("\t");
}

public static partial class D3
{
    /// <summary>Equivalent to <c>D3.DsvFormat("\t").Parse(text)</c>. See <see cref="Dsv.Parse(string)"/>.</summary>
    public static DsvRowList<DsvRow> TsvParse(string text) => DsvTsv.Tsv.Parse(text);

    /// <summary>Equivalent to <c>D3.DsvFormat("\t").Parse(text, row)</c>. See <see cref="Dsv.Parse{T}(string, Func{DsvRow, int, IReadOnlyList{string}, T})"/>.</summary>
    public static DsvRowList<T> TsvParse<T>(string text, Func<DsvRow, int, IReadOnlyList<string>, T?> row) => DsvTsv.Tsv.Parse(text, row);

    /// <summary>Equivalent to <c>D3.DsvFormat("\t").Parse(text, row)</c>. See <see cref="Dsv.Parse{T}(string, Func{DsvRow, int, T})"/>.</summary>
    public static DsvRowList<T> TsvParse<T>(string text, Func<DsvRow, int, T?> row) => DsvTsv.Tsv.Parse(text, row);

    /// <summary>Equivalent to <c>D3.DsvFormat("\t").Parse(text, row)</c>. See <see cref="Dsv.Parse{T}(string, Func{DsvRow, T})"/>.</summary>
    public static DsvRowList<T> TsvParse<T>(string text, Func<DsvRow, T?> row) => DsvTsv.Tsv.Parse(text, row);

    /// <summary>Equivalent to <c>D3.DsvFormat("\t").ParseRows(text)</c>. See <see cref="Dsv.ParseRows(string)"/>.</summary>
    public static List<List<string>> TsvParseRows(string text) => DsvTsv.Tsv.ParseRows(text);

    /// <summary>Equivalent to <c>D3.DsvFormat("\t").ParseRows(text, row)</c>. See <see cref="Dsv.ParseRows{T}(string, Func{List{string}, int, T})"/>.</summary>
    public static List<T> TsvParseRows<T>(string text, Func<List<string>, int, T?> row) => DsvTsv.Tsv.ParseRows(text, row);

    /// <summary>Equivalent to <c>D3.DsvFormat("\t").ParseRows(text, row)</c>. See <see cref="Dsv.ParseRows{T}(string, Func{List{string}, T})"/>.</summary>
    public static List<T> TsvParseRows<T>(string text, Func<List<string>, T?> row) => DsvTsv.Tsv.ParseRows(text, row);

    /// <summary>Equivalent to <c>D3.DsvFormat("\t").Format(rows, columns)</c>. See <see cref="Dsv.Format{TValue}"/>.</summary>
    public static string TsvFormat<TValue>(IEnumerable<IReadOnlyDictionary<string, TValue>> rows, IEnumerable<object?>? columns = null) =>
        DsvTsv.Tsv.Format(rows, columns);

    /// <summary>Equivalent to <c>D3.DsvFormat("\t").FormatBody(rows, columns)</c>. See <see cref="Dsv.FormatBody{TValue}"/>.</summary>
    public static string TsvFormatBody<TValue>(IEnumerable<IReadOnlyDictionary<string, TValue>> rows, IEnumerable<object?>? columns = null) =>
        DsvTsv.Tsv.FormatBody(rows, columns);

    /// <summary>Equivalent to <c>D3.DsvFormat("\t").FormatRows(rows)</c>. See <see cref="Dsv.FormatRows{T}"/>.</summary>
    public static string TsvFormatRows<T>(IEnumerable<IEnumerable<T>> rows) => DsvTsv.Tsv.FormatRows(rows);

    /// <summary>Equivalent to <c>D3.DsvFormat("\t").FormatRow(row)</c>. See <see cref="Dsv.FormatRow{T}"/>.</summary>
    public static string TsvFormatRow<T>(IEnumerable<T> row) => DsvTsv.Tsv.FormatRow(row);

    /// <summary>Equivalent to <c>D3.DsvFormat("\t").FormatValue(value)</c>. See <see cref="Dsv.FormatValue"/>.</summary>
    public static string TsvFormatValue(object? value) => DsvTsv.Tsv.FormatValue(value);
}
