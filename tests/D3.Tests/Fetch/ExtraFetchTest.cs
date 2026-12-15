// Extra d3-fetch tests: every function on every fixture of data/fixtures.json, compared with what real d3@7.9.2
// returned for the same bytes (node's fetch Response + jsdom 21 DOMParser/XMLSerializer; .work/Fetch/gen.mjs).
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace D3Net.Tests;

public class FetchExtraTest : FetchFixtureTest
{
    public static TheoryData<string> Paths => [.. FetchFixtures.Entries.Select(e => (string)e["path"]!)];

    private static string Url(string path) => FetchFixtures.Base + path;

    // Runs `f`; when node threw, C# must throw too (the message is compared when the error comes from d3-fetch itself).
    private static async Task Check<T>(JsonNode expected, Func<Task<T>> f, Action<JsonNode, T> compare, Type errorType, bool compareMessage)
    {
        if ((bool)expected["ok"]!)
        {
            compare(expected["value"]!, await f());
        }
        else
        {
            var e = await Assert.ThrowsAnyAsync<Exception>(f);
            Assert.IsAssignableFrom(errorType, e);
            if (compareMessage) Assert.Equal((string)expected["error"]!, e.Message);
        }
    }

    // expected value from node d3@7.9.2
    [Theory]
    [MemberData(nameof(Paths))]
    public async Task EveryFunctionMatchesJs(string path)
    {
        var x = FetchFixtures.Entry(path);
        var url = Url(path);
        bool httpError = (int)x["status"]! is < 200 or > 299;
        var errorType = httpError ? typeof(HttpRequestException) : typeof(JsonException);

        await Check(x["text"]!, () => D3.Text(url), (e, v) => Assert.Equal((string)e!, v), typeof(HttpRequestException), true);

        await Check(x["json"]!, () => D3.Json(url), (e, v) =>
        {
            if (e["undefined"] != null) Assert.Null(v);
            else Assert.Equal((string)e["json"]!, Stringify(v));
        }, errorType, httpError);

        foreach (var (key, f) in new (string, Func<Task<DsvRowList<DsvRow>>>)[]
        {
            ("csv", () => D3.Csv(url)), ("tsv", () => D3.Tsv(url)), ("dsv", () => D3.Dsv(";", url)),
        })
        {
            await Check(x[key]!, f, CompareRows, typeof(HttpRequestException), true);
        }
        await Check(x["csvAutoType"]!, () => D3.Csv(url, D3.AutoType), CompareRows, typeof(HttpRequestException), true);

        await Check(x["blob"]!, () => D3.Blob(url), (e, v) =>
        {
            Assert.Equal((long)e["size"]!, v.Size);
            Assert.Equal((string)e["type"]!, v.Type);
        }, typeof(HttpRequestException), true);

        await Check(x["buffer"]!, () => D3.Buffer(url), (e, v) => Assert.Equal((string)e!, Convert.ToBase64String(v)), typeof(HttpRequestException), true);

        foreach (var (key, f) in new (string, Func<Task<DomDocument>>)[]
        {
            ("xml", () => D3.Xml(url)), ("svg", () => D3.Svg(url)), ("html", () => D3.Html(url)),
        })
        {
            await Check(x[key]!, f, CompareDocument, typeof(HttpRequestException), true);
        }
    }

    // expected value from node d3@7.9.2 (+ jsdom 21)
    // The HTML tokenizer emits U+0000 in the data state as is, and the "in body" insertion mode ignores it (HTML
    // §13.2.6.4.7), as jsdom does (fixed in the Dom parser in Cleanup 3; also covered by EveryFunctionMatchesJs).
    [Theory]
    [InlineData("/binary.bin")]
    [InlineData("/utf16bom.txt")]
    public async Task HtmlParserDropsNulCharactersInBodyLikeJsdom(string path)
    {
        var expected = FetchFixtures.Entry(path)["html"]!["value"]!;
        CompareDocument(expected, await D3.Html(Url(path)));
    }

    private static void CompareRows<T>(JsonNode expected, DsvRowList<T> actual)
    {
        Assert.Equal(expected["columns"]!.AsArray().Select(c => (string)c!), actual.Columns);
        Assert.Equal(Stringify(expected["rows"]), Stringify(actual));
    }

    private static void CompareDocument(JsonNode expected, DomDocument actual)
    {
        if (expected["html"] is { } html)
        {
            Assert.True(actual.IsHtml);
            Assert.Equal((string)html!, actual.DocumentElement!.OuterHTML);
            Assert.Equal((string?)expected["doctype"], actual.Doctype?.Name);
            return;
        }
        Assert.False(actual.IsHtml);
        Assert.Equal((string)expected["root"]!, actual.DocumentElement!.LocalName);
        Assert.Equal((string?)expected["rootNs"], actual.DocumentElement!.NamespaceURI);
        // A parse error's message comes from the XML parser (saxes in jsdom, System.Xml here): compare the structure.
        if ((string)expected["root"]! != "parsererror")
            Assert.Equal((string)expected["xml"]!, DomXmlSerializer.SerializeToString(actual));
        else
            Assert.False(string.IsNullOrEmpty(actual.DocumentElement.TextContent));
    }

    /// <summary>JS <c>JSON.stringify(value)</c> for JSON nodes, DSV rows/lists and the values autoType produces.</summary>
    internal static string Stringify(object? value)
    {
        var sb = new StringBuilder();
        Write(sb, value);
        return sb.ToString();
    }

    private static void Write(StringBuilder sb, object? v)
    {
        switch (v)
        {
            case null:
                sb.Append("null");
                break;
            case JsonValue jv:
                switch (jv.GetValueKind())
                {
                    case JsonValueKind.String: WriteString(sb, jv.GetValue<string>()); break;
                    case JsonValueKind.Number: Write(sb, jv.GetValue<double>()); break;
                    case JsonValueKind.True: sb.Append("true"); break;
                    case JsonValueKind.False: sb.Append("false"); break;
                    default: sb.Append("null"); break;
                }
                break;
            case JsonObject o:
                WriteObject(sb, o.Select(p => new KeyValuePair<string, object?>(p.Key, p.Value)));
                break;
            case JsonArray a:
                WriteArray(sb, a);
                break;
            case string s:
                WriteString(sb, s);
                break;
            case bool b:
                sb.Append(b ? "true" : "false");
                break;
            case double d:
                sb.Append(double.IsFinite(d) ? Js.NumberToString(d) : "null");
                break;
            case DateTime dt:
                WriteString(sb, dt.ToUniversalTime().ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'", CultureInfo.InvariantCulture));
                break;
            case IEnumerable<KeyValuePair<string, string>> row:
                WriteObject(sb, row.Select(p => new KeyValuePair<string, object?>(p.Key, p.Value)));
                break;
            case IEnumerable<KeyValuePair<string, object?>> obj:
                WriteObject(sb, obj);
                break;
            case System.Collections.IEnumerable list:
                WriteArray(sb, list.Cast<object?>());
                break;
            default:
                throw new ArgumentException(v.GetType().Name);
        }
    }

    private static void WriteObject(StringBuilder sb, IEnumerable<KeyValuePair<string, object?>> props)
    {
        sb.Append('{');
        bool first = true;
        foreach (var (k, val) in props)
        {
            if (!first) sb.Append(',');
            first = false;
            WriteString(sb, k);
            sb.Append(':');
            Write(sb, val);
        }
        sb.Append('}');
    }

    private static void WriteArray(StringBuilder sb, IEnumerable<object?> items)
    {
        sb.Append('[');
        bool first = true;
        foreach (var item in items)
        {
            if (!first) sb.Append(',');
            first = false;
            Write(sb, item);
        }
        sb.Append(']');
    }

    private static void WriteString(StringBuilder sb, string s)
    {
        sb.Append('"');
        for (int i = 0; i < s.Length; i++)
        {
            char c = s[i];
            switch (c)
            {
                case '"': sb.Append("\\\""); break;
                case '\\': sb.Append("\\\\"); break;
                case '\b': sb.Append("\\b"); break;
                case '\f': sb.Append("\\f"); break;
                case '\n': sb.Append("\\n"); break;
                case '\r': sb.Append("\\r"); break;
                case '\t': sb.Append("\\t"); break;
                default:
                    bool lone = char.IsHighSurrogate(c) ? !(i + 1 < s.Length && char.IsLowSurrogate(s[i + 1]))
                        : char.IsLowSurrogate(c) && !(i > 0 && char.IsHighSurrogate(s[i - 1]));
                    if (c < 0x20 || lone) sb.Append("\\u").Append(((int)c).ToString("x4", CultureInfo.InvariantCulture));
                    else sb.Append(c);
                    break;
            }
        }
        sb.Append('"');
    }
}
