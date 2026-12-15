// Port of d3-dsv/src/dsv.js (and d3-dsv/src/index.js, which only re-exports)
using System.Text.RegularExpressions;

namespace D3Net;

/// <summary>Internal helpers of d3-dsv/src/dsv.js.</summary>
internal static class DsvHelpers
{
    // var EOL = {}, EOF = {} — unique sentinel tokens
    internal static readonly object Eol = new(), Eof = new();

    internal const int Quote = 34,
        Newline = 10,
        Return = 13;

    // function objectConverter(columns): new Function("d", "return {" + JSON.stringify(name) + ": d[i] || \"\", …}")
    // Ported without code generation (identical observable behaviour): each column becomes a property whose value is
    // the field, or "" if the row is shorter. A later duplicate column name overwrites the earlier one's value (the
    // property keeps its first position), and a column literally named "__proto__" sets the object literal's
    // prototype in JS (to a string, which is ignored), so it produces no property.
    internal static Func<List<string>, DsvRow> ObjectConverter(IReadOnlyList<string> columns) => d =>
    {
        var row = new DsvRow();
        for (int i = 0; i < columns.Count; i++)
        {
            string name = columns[i];
            if (name == "__proto__") continue;
            row[name] = i < d.Count ? d[i] : ""; // d[i] || ""
        }
        return row;
    };

    // function customConverter(columns, f)
    internal static Func<List<string>, int, T?> CustomConverter<T>(IReadOnlyList<string> columns,
        Func<DsvRow, int, IReadOnlyList<string>, T?> f)
    {
        var @object = ObjectConverter(columns);
        return (row, i) => f(@object(row), i, columns);
    }

    // Compute unique columns in order of discovery.
    internal static List<string> InferColumns<TValue>(IEnumerable<IReadOnlyDictionary<string, TValue>> rows)
    {
        var columnSet = new HashSet<string>(StringComparer.Ordinal);
        var columns = new List<string>();

        foreach (var row in rows)
        {
            foreach (var column in row.Keys)
            {
                if (columnSet.Add(column)) columns.Add(column);
            }
        }

        return columns;
    }

    // function pad(value, width)
    internal static string Pad(double value, int width)
    {
        string s = Js.NumberToString(value);
        int length = s.Length;
        return length < width ? new string('0', width - length) + s : s;
    }

    // function formatYear(year)
    internal static string FormatYear(double year) =>
        year < 0 ? "-" + Pad(-year, 6)
        : year > 9999 ? "+" + Pad(year, 6)
        : Pad(year, 4);

    // function formatDate(date) — the date is its JS time value (ms since the epoch, UTC).
    internal static string FormatDate(double time)
    {
        if (double.IsNaN(time)) return "Invalid Date";
        DsvDate.UtcFields(time, out double year, out double month, out double day,
            out double hours, out double minutes, out double seconds, out double milliseconds);
        return FormatYear(year) + "-" + Pad(month + 1, 2) + "-" + Pad(day, 2)
            + (milliseconds != 0 ? "T" + Pad(hours, 2) + ":" + Pad(minutes, 2) + ":" + Pad(seconds, 2) + "." + Pad(milliseconds, 3) + "Z"
            : seconds != 0 ? "T" + Pad(hours, 2) + ":" + Pad(minutes, 2) + ":" + Pad(seconds, 2) + "Z"
            : minutes != 0 || hours != 0 ? "T" + Pad(hours, 2) + ":" + Pad(minutes, 2) + "Z"
            : "");
    }
}

/// <summary>
/// A delimiter-separated values parser and formatter for a given delimiter, as returned by
/// <see cref="D3.DsvFormat"/>. Port of the object returned by d3-dsv's <c>dsvFormat(delimiter)</c>.
/// </summary>
/// <remarks>
/// Parsing follows RFC 4180 exactly as d3-dsv does: fields may be quoted with <c>"</c> (a doubled <c>""</c> is an
/// escaped quote; quoted fields may contain delimiters and newlines), lines end with LF, CR or CRLF, a single
/// trailing newline is ignored, and whitespace is preserved. A byte order mark is not stripped (as in JS, it is part
/// of the first field).
/// </remarks>
public sealed class Dsv
{
    private readonly string _delimiter;
    private readonly Regex _reFormat;
    private readonly int _delimiterCode;

    /// <summary>Constructs a parser and formatter for the given delimiter (normally a single character).</summary>
    public Dsv(string delimiter)
    {
        _delimiter = delimiter;
        // JS: new RegExp("[\"" + delimiter + "\n\r]")
        _reFormat = new Regex("[\"" + delimiter + "\n\r]", RegexOptions.ECMAScript | RegexOptions.CultureInvariant);
        // JS: delimiter.charCodeAt(0) (NaN for "", which never equals a character code)
        _delimiterCode = delimiter.Length > 0 ? delimiter[0] : -1;
    }

    /// <summary>
    /// Parses the specified string, which must be in the delimiter-separated values format, returning a list of
    /// rows. The first line is the header row; each other row becomes a <see cref="DsvRow"/> keyed by column name.
    /// The result's <see cref="DsvRowList{T}.Columns"/> lists the column names in input order.
    /// </summary>
    public DsvRowList<DsvRow> Parse(string text) => ParseCore<DsvRow>(text, null);

    /// <summary>
    /// Like <see cref="Parse(string)"/>, but converts each row with <paramref name="row"/>(d, i, columns), where d is
    /// the row object, i the zero-based row index (not counting the header) and columns the column names. If the
    /// function returns null, the row is skipped.
    /// </summary>
    public DsvRowList<T> Parse<T>(string text, Func<DsvRow, int, IReadOnlyList<string>, T?> row) => ParseCore(text, row);

    /// <inheritdoc cref="Parse{T}(string, Func{DsvRow, int, IReadOnlyList{string}, T})"/>
    public DsvRowList<T> Parse<T>(string text, Func<DsvRow, int, T?> row) => ParseCore<T>(text, (d, i, _) => row(d, i));

    /// <inheritdoc cref="Parse{T}(string, Func{DsvRow, int, IReadOnlyList{string}, T})"/>
    public DsvRowList<T> Parse<T>(string text, Func<DsvRow, T?> row) => ParseCore<T>(text, (d, _, _) => row(d));

    // function parse(text, f)
    private DsvRowList<T> ParseCore<T>(string text, Func<DsvRow, int, IReadOnlyList<string>, T?>? f)
    {
        Func<List<string>, int, T?>? convert = null;
        IReadOnlyList<string>? columns = null;
        var rows = new DsvRowList<T>();
        int n = 0;
        ParseRowsCore(text, row =>
        {
            int i = n++;
            if (convert != null)
            {
                T? result = convert(row, i - 1);
                if (result is not null) rows.Add(result);
                return;
            }
            columns = row;
            convert = f != null
                ? DsvHelpers.CustomConverter(row, f)
                : (Func<List<string>, int, T?>)(object)WrapObjectConverter(row);
        });
        rows.Columns = columns ?? [];
        return rows;

        static Func<List<string>, int, DsvRow> WrapObjectConverter(IReadOnlyList<string> columns)
        {
            var @object = DsvHelpers.ObjectConverter(columns);
            return (row, _) => @object(row);
        }
    }

    /// <summary>
    /// Parses the specified string, which must be in the delimiter-separated values format, returning a list of
    /// lists of strings (one per row). Unlike <see cref="Parse(string)"/>, the header row is not treated specially.
    /// </summary>
    public List<List<string>> ParseRows(string text)
    {
        var rows = new List<List<string>>();
        ParseRowsCore(text, rows.Add);
        return rows;
    }

    /// <summary>
    /// Like <see cref="ParseRows(string)"/>, but converts each row with <paramref name="row"/>(d, i), where d is the
    /// list of fields and i the zero-based row index. If the function returns null, the row is skipped.
    /// </summary>
    public List<T> ParseRows<T>(string text, Func<List<string>, int, T?> row)
    {
        var rows = new List<T>();
        int n = 0;
        ParseRowsCore(text, d =>
        {
            T? result = row(d, n++);
            if (result is not null) rows.Add(result);
        });
        return rows;
    }

    /// <inheritdoc cref="ParseRows{T}(string, Func{List{string}, int, T})"/>
    public List<T> ParseRows<T>(string text, Func<List<string>, T?> row) => ParseRows<T>(text, (d, _) => row(d));

    // function parseRows(text, f) — the tokenizer; each row is passed to onRow (the f / skip logic is in the callers).
    private void ParseRowsCore(string text, Action<List<string>> onRow)
    {
        int DELIMITER = _delimiterCode;
        int N = text.Length,
            I = 0; // current character index
        object t; // current token
        bool eof = N <= 0, // current token followed by EOF?
            eol = false; // current token followed by EOL?

        // text.charCodeAt(i): NaN (here -1) when out of range
        int CharCodeAt(int i) => (uint)i < (uint)text.Length ? text[i] : -1;

        // Strip the trailing newline.
        if (CharCodeAt(N - 1) == DsvHelpers.Newline) --N;
        if (CharCodeAt(N - 1) == DsvHelpers.Return) --N;

        object Token()
        {
            if (eof) return DsvHelpers.Eof;
            if (eol)
            {
                eol = false;
                return DsvHelpers.Eol;
            }

            // Unescape quotes.
            int i, j = I, c;
            if (CharCodeAt(j) == DsvHelpers.Quote)
            {
                while (I++ < N && CharCodeAt(I) != DsvHelpers.Quote || CharCodeAt(++I) == DsvHelpers.Quote)
                {
                }
                if ((i = I) >= N) eof = true;
                else if ((c = CharCodeAt(I++)) == DsvHelpers.Newline) eol = true;
                else if (c == DsvHelpers.Return)
                {
                    eol = true;
                    if (CharCodeAt(I) == DsvHelpers.Newline) ++I;
                }
                return Js.Slice(text, j + 1, i - 1).Replace("\"\"", "\"", StringComparison.Ordinal);
            }

            // Find next delimiter or newline.
            while (I < N)
            {
                if ((c = CharCodeAt(i = I++)) == DsvHelpers.Newline) eol = true;
                else if (c == DsvHelpers.Return)
                {
                    eol = true;
                    if (CharCodeAt(I) == DsvHelpers.Newline) ++I;
                }
                else if (c != DELIMITER) continue;
                return Js.Slice(text, j, i);
            }

            // Return last token before EOF.
            eof = true;
            return Js.Slice(text, j, N);
        }

        while ((t = Token()) != DsvHelpers.Eof)
        {
            var row = new List<string>();
            while (t != DsvHelpers.Eol && t != DsvHelpers.Eof)
            {
                row.Add((string)t);
                t = Token();
            }
            onRow(row);
        }
    }

    // function preformatBody(rows, columns)
    private IEnumerable<string> PreformatBody<TValue>(IEnumerable<IReadOnlyDictionary<string, TValue>> rows, List<object?> columns) =>
        rows.Select(row => string.Join(_delimiter, columns.Select(column =>
            FormatValue(row.TryGetValue(Js.ToJsString(column), out var value) ? value : null))));

    /// <summary>
    /// Formats the specified list of object rows as delimiter-separated values, returning a string. The first row
    /// is a header of column names. If <paramref name="columns"/> is null, the columns are the union of all
    /// properties of all rows, in order of first appearance. Values are converted with <see cref="FormatValue"/>;
    /// missing and null values become the empty string. Rows are separated by "\n".
    /// </summary>
    public string Format<TValue>(IEnumerable<IReadOnlyDictionary<string, TValue>> rows, IEnumerable<object?>? columns = null)
    {
        var rowList = rows as IReadOnlyCollection<IReadOnlyDictionary<string, TValue>> ?? rows.ToList();
        var columnList = columns == null ? DsvHelpers.InferColumns(rowList).Cast<object?>().ToList() : columns.ToList();
        return string.Join("\n",
            new[] { string.Join(_delimiter, columnList.Select(FormatValue)) }.Concat(PreformatBody(rowList, columnList)));
    }

    /// <summary>
    /// Like <see cref="Format{TValue}"/>, but omits the header row (useful when appending rows to existing data).
    /// </summary>
    public string FormatBody<TValue>(IEnumerable<IReadOnlyDictionary<string, TValue>> rows, IEnumerable<object?>? columns = null)
    {
        var rowList = rows as IReadOnlyCollection<IReadOnlyDictionary<string, TValue>> ?? rows.ToList();
        var columnList = columns == null ? DsvHelpers.InferColumns(rowList).Cast<object?>().ToList() : columns.ToList();
        return string.Join("\n", PreformatBody(rowList, columnList));
    }

    /// <summary>
    /// Formats the specified list of lists of values as delimiter-separated values, returning a string (no header
    /// row is generated). Fields are separated by the delimiter and rows by "\n".
    /// </summary>
    public string FormatRows<T>(IEnumerable<IEnumerable<T>> rows) => string.Join("\n", rows.Select(FormatRow));

    /// <summary>Formats a single list of values as one line of delimiter-separated values.</summary>
    public string FormatRow<T>(IEnumerable<T> row) => string.Join(_delimiter, row.Select(v => FormatValue(v)));

    /// <summary>
    /// Formats a single value as a delimiter-separated field: null → ""; a date (<see cref="JsDate"/>,
    /// <see cref="DateTime"/>, <see cref="DateTimeOffset"/>; an Invalid JsDate gives "Invalid Date", as in JS) → ISO
    /// 8601 UTC in the shortest form (<c>YYYY-MM-DD</c>, then <c>THH:MMZ</c>,
    /// <c>THH:MM:SSZ</c> or <c>THH:MM:SS.MMMZ</c>); anything else → its JS string form, enclosed in double quotes
    /// (with inner quotes doubled) if it contains the delimiter, a double quote, or a newline.
    /// </summary>
    public string FormatValue(object? value)
    {
        if (value == null) return "";
        if (DsvDate.TryGetTime(value, out double time)) return DsvHelpers.FormatDate(time);
        string s = Js.ToJsString(value);
        return _reFormat.IsMatch(s) ? "\"" + s.Replace("\"", "\"\"", StringComparison.Ordinal) + "\"" : s;
    }
}

public static partial class D3
{
    /// <summary>
    /// Constructs a new DSV parser and formatter for the specified <paramref name="delimiter"/>, which must be a
    /// single character (i.e., a single 16-bit code unit); so, ASCII delimiters are fine, but emoji delimiters are
    /// not.
    /// </summary>
    public static Dsv DsvFormat(string delimiter) => new(delimiter);
}
