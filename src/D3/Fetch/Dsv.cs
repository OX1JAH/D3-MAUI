// Port of d3-fetch/src/dsv.js
using System.Runtime.CompilerServices;

namespace D3Net;

// The JS argument juggling — dsv(delimiter, input, row) and csv/tsv(input, row) with the row function in place of
// init (`arguments.length === 3 && typeof init === "function"`) — becomes overloads: (…, input),
// (…, input, init), (…, input, row) and (…, input, init, row), with the three row-function shapes of d3-dsv
// ((d), (d, i), (d, i, columns)). A literal null in the init position binds to the init overload.
public static partial class D3
{
    // export default function dsv(delimiter, input, init, row) {
    //   if (arguments.length === 3 && typeof init === "function") row = init, init = undefined;
    //   var format = dsvFormat(delimiter);
    //   return text(input, init).then(function(response) {
    //     return format.parse(response, row);
    //   });
    // }
    /// <summary>
    /// Fetches the delimiter-separated values file at <paramref name="input"/> and parses it with
    /// <c>D3.DsvFormat(delimiter).Parse</c> (JS <c>d3.dsv(delimiter, input[, init])</c>). Errors are those of
    /// <see cref="Text"/>.
    /// </summary>
    [OverloadResolutionPriority(1)]
    public static Task<DsvRowList<DsvRow>> Dsv(string delimiter, string input, FetchInit? init = null)
    {
        var format = DsvFormat(delimiter);
        return FetchDsv.Then(Text(input, init), format.Parse);
    }

    /// <summary>JS <c>d3.dsv(delimiter, input, row)</c>: parses with a row conversion function (a null result skips the row).</summary>
    public static Task<DsvRowList<T>> Dsv<T>(string delimiter, string input, Func<DsvRow, T?> row) => Dsv(delimiter, input, null, row);

    /// <summary>JS <c>d3.dsv(delimiter, input, (d, i) =&gt; …)</c>.</summary>
    public static Task<DsvRowList<T>> Dsv<T>(string delimiter, string input, Func<DsvRow, int, T?> row) => Dsv(delimiter, input, null, row);

    /// <summary>JS <c>d3.dsv(delimiter, input, (d, i, columns) =&gt; …)</c>.</summary>
    public static Task<DsvRowList<T>> Dsv<T>(string delimiter, string input, Func<DsvRow, int, IReadOnlyList<string>, T?> row) => Dsv(delimiter, input, null, row);

    /// <summary>JS <c>d3.dsv(delimiter, input, init, row)</c>.</summary>
    public static Task<DsvRowList<T>> Dsv<T>(string delimiter, string input, FetchInit? init, Func<DsvRow, T?> row)
    {
        var format = DsvFormat(delimiter);
        return FetchDsv.Then(Text(input, init), response => format.Parse(response, row));
    }

    /// <summary>JS <c>d3.dsv(delimiter, input, init, (d, i) =&gt; …)</c>.</summary>
    public static Task<DsvRowList<T>> Dsv<T>(string delimiter, string input, FetchInit? init, Func<DsvRow, int, T?> row)
    {
        var format = DsvFormat(delimiter);
        return FetchDsv.Then(Text(input, init), response => format.Parse(response, row));
    }

    /// <summary>JS <c>d3.dsv(delimiter, input, init, (d, i, columns) =&gt; …)</c>.</summary>
    public static Task<DsvRowList<T>> Dsv<T>(string delimiter, string input, FetchInit? init, Func<DsvRow, int, IReadOnlyList<string>, T?> row)
    {
        var format = DsvFormat(delimiter);
        return FetchDsv.Then(Text(input, init), response => format.Parse(response, row));
    }

    // export var csv = dsvParse(csvParse);
    /// <summary>
    /// Fetches the CSV file at <paramref name="input"/> and parses it with <see cref="CsvParse(string)"/>
    /// (JS <c>d3.csv(input[, init])</c>).
    /// </summary>
    [OverloadResolutionPriority(1)]
    public static Task<DsvRowList<DsvRow>> Csv(string input, FetchInit? init = null) => FetchDsv.Then(Text(input, init), CsvParse);

    /// <summary>JS <c>d3.csv(input, row)</c>, e.g. <c>await D3.Csv(url, D3.AutoType)</c>.</summary>
    public static Task<DsvRowList<T>> Csv<T>(string input, Func<DsvRow, T?> row) => Csv(input, null, row);

    /// <summary>JS <c>d3.csv(input, (d, i) =&gt; …)</c>.</summary>
    public static Task<DsvRowList<T>> Csv<T>(string input, Func<DsvRow, int, T?> row) => Csv(input, null, row);

    /// <summary>JS <c>d3.csv(input, (d, i, columns) =&gt; …)</c>.</summary>
    public static Task<DsvRowList<T>> Csv<T>(string input, Func<DsvRow, int, IReadOnlyList<string>, T?> row) => Csv(input, null, row);

    /// <summary>JS <c>d3.csv(input, init, row)</c>.</summary>
    public static Task<DsvRowList<T>> Csv<T>(string input, FetchInit? init, Func<DsvRow, T?> row) =>
        FetchDsv.Then(Text(input, init), response => CsvParse(response, row));

    /// <summary>JS <c>d3.csv(input, init, (d, i) =&gt; …)</c>.</summary>
    public static Task<DsvRowList<T>> Csv<T>(string input, FetchInit? init, Func<DsvRow, int, T?> row) =>
        FetchDsv.Then(Text(input, init), response => CsvParse(response, row));

    /// <summary>JS <c>d3.csv(input, init, (d, i, columns) =&gt; …)</c>.</summary>
    public static Task<DsvRowList<T>> Csv<T>(string input, FetchInit? init, Func<DsvRow, int, IReadOnlyList<string>, T?> row) =>
        FetchDsv.Then(Text(input, init), response => CsvParse(response, row));

    // export var tsv = dsvParse(tsvParse);
    /// <summary>
    /// Fetches the TSV file at <paramref name="input"/> and parses it with <see cref="TsvParse(string)"/>
    /// (JS <c>d3.tsv(input[, init])</c>).
    /// </summary>
    [OverloadResolutionPriority(1)]
    public static Task<DsvRowList<DsvRow>> Tsv(string input, FetchInit? init = null) => FetchDsv.Then(Text(input, init), TsvParse);

    /// <summary>JS <c>d3.tsv(input, row)</c>, e.g. <c>await D3.Tsv(path, D3.AutoType)</c>.</summary>
    public static Task<DsvRowList<T>> Tsv<T>(string input, Func<DsvRow, T?> row) => Tsv(input, null, row);

    /// <summary>JS <c>d3.tsv(input, (d, i) =&gt; …)</c>.</summary>
    public static Task<DsvRowList<T>> Tsv<T>(string input, Func<DsvRow, int, T?> row) => Tsv(input, null, row);

    /// <summary>JS <c>d3.tsv(input, (d, i, columns) =&gt; …)</c>.</summary>
    public static Task<DsvRowList<T>> Tsv<T>(string input, Func<DsvRow, int, IReadOnlyList<string>, T?> row) => Tsv(input, null, row);

    /// <summary>JS <c>d3.tsv(input, init, row)</c>.</summary>
    public static Task<DsvRowList<T>> Tsv<T>(string input, FetchInit? init, Func<DsvRow, T?> row) =>
        FetchDsv.Then(Text(input, init), response => TsvParse(response, row));

    /// <summary>JS <c>d3.tsv(input, init, (d, i) =&gt; …)</c>.</summary>
    public static Task<DsvRowList<T>> Tsv<T>(string input, FetchInit? init, Func<DsvRow, int, T?> row) =>
        FetchDsv.Then(Text(input, init), response => TsvParse(response, row));

    /// <summary>JS <c>d3.tsv(input, init, (d, i, columns) =&gt; …)</c>.</summary>
    public static Task<DsvRowList<T>> Tsv<T>(string input, FetchInit? init, Func<DsvRow, int, IReadOnlyList<string>, T?> row) =>
        FetchDsv.Then(Text(input, init), response => TsvParse(response, row));
}

internal static class FetchDsv
{
    // function dsvParse(parse) {
    //   return function(input, init, row) {
    //     if (arguments.length === 2 && typeof init === "function") row = init, init = undefined;
    //     return text(input, init).then(function(response) {
    //       return parse(response, row);
    //     });
    //   };
    // }
    // (The returned function is spelled out as the D3.Csv/D3.Tsv overloads; this is the `.then(…)`.)
    public static async Task<TResult> Then<TResult>(Task<string> text, Func<string, TResult> parse) =>
        parse(await text.ConfigureAwait(false));
}
