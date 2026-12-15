// Port of d3-dsv/src/csv.js
namespace D3Net;

/// <summary>The comma-separated values (CSV) parser and formatter of d3-dsv/src/csv.js: <c>dsv(",")</c>.</summary>
internal static class DsvCsv
{
    internal static readonly Dsv Csv = new(",");
}

public static partial class D3
{
    /// <summary>Equivalent to <c>D3.DsvFormat(",").Parse(text)</c>. See <see cref="Dsv.Parse(string)"/>.</summary>
    public static DsvRowList<DsvRow> CsvParse(string text) => DsvCsv.Csv.Parse(text);

    /// <summary>Equivalent to <c>D3.DsvFormat(",").Parse(text, row)</c>. See <see cref="Dsv.Parse{T}(string, Func{DsvRow, int, IReadOnlyList{string}, T})"/>.</summary>
    public static DsvRowList<T> CsvParse<T>(string text, Func<DsvRow, int, IReadOnlyList<string>, T?> row) => DsvCsv.Csv.Parse(text, row);

    /// <summary>Equivalent to <c>D3.DsvFormat(",").Parse(text, row)</c>. See <see cref="Dsv.Parse{T}(string, Func{DsvRow, int, T})"/>.</summary>
    public static DsvRowList<T> CsvParse<T>(string text, Func<DsvRow, int, T?> row) => DsvCsv.Csv.Parse(text, row);

    /// <summary>Equivalent to <c>D3.DsvFormat(",").Parse(text, row)</c>. See <see cref="Dsv.Parse{T}(string, Func{DsvRow, T})"/>.</summary>
    public static DsvRowList<T> CsvParse<T>(string text, Func<DsvRow, T?> row) => DsvCsv.Csv.Parse(text, row);

    /// <summary>Equivalent to <c>D3.DsvFormat(",").ParseRows(text)</c>. See <see cref="Dsv.ParseRows(string)"/>.</summary>
    public static List<List<string>> CsvParseRows(string text) => DsvCsv.Csv.ParseRows(text);

    /// <summary>Equivalent to <c>D3.DsvFormat(",").ParseRows(text, row)</c>. See <see cref="Dsv.ParseRows{T}(string, Func{List{string}, int, T})"/>.</summary>
    public static List<T> CsvParseRows<T>(string text, Func<List<string>, int, T?> row) => DsvCsv.Csv.ParseRows(text, row);

    /// <summary>Equivalent to <c>D3.DsvFormat(",").ParseRows(text, row)</c>. See <see cref="Dsv.ParseRows{T}(string, Func{List{string}, T})"/>.</summary>
    public static List<T> CsvParseRows<T>(string text, Func<List<string>, T?> row) => DsvCsv.Csv.ParseRows(text, row);

    /// <summary>Equivalent to <c>D3.DsvFormat(",").Format(rows, columns)</c>. See <see cref="Dsv.Format{TValue}"/>.</summary>
    public static string CsvFormat<TValue>(IEnumerable<IReadOnlyDictionary<string, TValue>> rows, IEnumerable<object?>? columns = null) =>
        DsvCsv.Csv.Format(rows, columns);

    /// <summary>Equivalent to <c>D3.DsvFormat(",").FormatBody(rows, columns)</c>. See <see cref="Dsv.FormatBody{TValue}"/>.</summary>
    public static string CsvFormatBody<TValue>(IEnumerable<IReadOnlyDictionary<string, TValue>> rows, IEnumerable<object?>? columns = null) =>
        DsvCsv.Csv.FormatBody(rows, columns);

    /// <summary>Equivalent to <c>D3.DsvFormat(",").FormatRows(rows)</c>. See <see cref="Dsv.FormatRows{T}"/>.</summary>
    public static string CsvFormatRows<T>(IEnumerable<IEnumerable<T>> rows) => DsvCsv.Csv.FormatRows(rows);

    /// <summary>Equivalent to <c>D3.DsvFormat(",").FormatRow(row)</c>. See <see cref="Dsv.FormatRow{T}"/>.</summary>
    public static string CsvFormatRow<T>(IEnumerable<T> row) => DsvCsv.Csv.FormatRow(row);

    /// <summary>Equivalent to <c>D3.DsvFormat(",").FormatValue(value)</c>. See <see cref="Dsv.FormatValue"/>.</summary>
    public static string CsvFormatValue(object? value) => DsvCsv.Csv.FormatValue(value);
}
