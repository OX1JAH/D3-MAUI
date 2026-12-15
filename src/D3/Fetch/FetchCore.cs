// d3-fetch port support (no JS file): the C# stand-in for the browser's fetch(input, init) that every d3-fetch
// function calls — RequestInit (FetchInit), the pluggable transport (FetchContext) and the Response (FetchResponse).
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;

namespace D3Net;

/// <summary>
/// The options of a request (JS <c>RequestInit</c>, the <c>init</c> argument of <c>d3.text(input, init)</c> etc.),
/// mapped onto an <see cref="HttpRequestMessage"/>.
/// </summary>
public sealed class FetchInit
{
    /// <summary>The request method (<c>"GET"</c> when null).</summary>
    public string? Method { get; set; }

    /// <summary>
    /// Request headers. Content headers (<c>Content-Type</c>, <c>Content-Language</c>…) are applied to the body.
    /// </summary>
    public IDictionary<string, string> Headers { get; set; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

    /// <summary>The request body: a <see cref="string"/> (sent as UTF-8 text/plain, as fetch does), a <see cref="byte"/>
    /// array, a <see cref="Stream"/> or an <see cref="HttpContent"/>.</summary>
    public object? Body { get; set; }

    /// <summary>
    /// The cache mode (<c>"default"</c>, <c>"no-store"</c>, <c>"reload"</c>, <c>"no-cache"</c>, <c>"force-cache"</c>,
    /// <c>"only-if-cached"</c>). As fetch does, "no-cache" adds <c>Cache-Control: max-age=0</c> and "no-store"/"reload"
    /// add <c>Cache-Control: no-cache</c> and <c>Pragma: no-cache</c> unless the headers already set them.
    /// </summary>
    public string? Cache { get; set; }

    /// <summary>The referrer: an absolute URL sent as the <c>Referer</c> header (<c>""</c> or <c>"about:client"</c>: none).</summary>
    public string? Referrer { get; set; }

    /// <summary>
    /// Subresource integrity metadata (<c>"sha256-…"</c>, <c>"sha384-…"</c>, <c>"sha512-…"</c>, space separated): the
    /// body must match one of the strongest hashes listed, else the request fails like a network error.
    /// </summary>
    public string? Integrity { get; set; }

    /// <summary>Cancels the request (JS <c>signal</c> of an <c>AbortController</c>).</summary>
    public CancellationToken Signal { get; set; }

    /// <summary>
    /// Browser-only RequestInit members, kept for completeness and not applied by the .NET transport:
    /// <c>mode</c>, <c>credentials</c>, <c>redirect</c> (configure redirects on the <see cref="HttpMessageHandler"/>),
    /// <c>referrerPolicy</c>, <c>keepalive</c>, <c>priority</c>…
    /// </summary>
    public IDictionary<string, object?> Other { get; set; } = new Dictionary<string, object?>(StringComparer.Ordinal);
}

/// <summary>
/// Where d3-fetch functions get their data: the <see cref="HttpClient"/> for http(s) and custom schemes, and the base
/// URI that relative inputs are resolved against. <see cref="Default"/> is process-wide; <see cref="Use"/> overrides it
/// for the current async flow (tests, or one chart loading from a different source).
/// </summary>
/// <remarks>
/// Input resolution (the browser resolves against the document URL):
/// <list type="bullet">
/// <item>a URL with a scheme (<c>https://…</c>, <c>file:///…</c>, <c>data:…</c>, a custom <c>app://…</c>) is used as is;</item>
/// <item>a rooted local path (<c>/data/x.csv</c>, <c>C:\data\x.csv</c>) is a local file, except that a path starting
/// with <c>/</c> is a root-relative URL when <see cref="BaseUri"/> is a non-file URI (http, a custom scheme);</item>
/// <item>any other relative input is resolved against <see cref="BaseUri"/>, or against the current directory when
/// <see cref="BaseUri"/> is null.</item>
/// </list>
/// <c>file:</c> URLs and local paths are read from disk (missing file: status 404, as from a web server; the content
/// type is guessed from the extension). <c>data:</c> URLs are decoded in memory. Everything else is sent with
/// <see cref="Client"/>, so an <see cref="HttpMessageHandler"/> can serve any scheme — e.g. app-bundled files in MAUI.
/// </remarks>
public sealed class FetchContext
{
    private static readonly Lazy<HttpClient> SharedClient = new(() => new HttpClient());
    private static readonly AsyncLocal<FetchContext?> Scoped = new();
    private static FetchContext? _default;

    /// <summary>A context sending requests with <paramref name="client"/> (a shared default client when null).</summary>
    public FetchContext(HttpClient? client = null, Uri? baseUri = null)
    {
        Client = client ?? SharedClient.Value;
        BaseUri = baseUri;
    }

    /// <summary>A context sending requests through <paramref name="handler"/> (e.g. an in-memory test handler).</summary>
    public FetchContext(HttpMessageHandler handler, Uri? baseUri = null) : this(new HttpClient(handler), baseUri)
    {
    }

    /// <summary>The client used for every request that is not a local file or a data: URL.</summary>
    public HttpClient Client { get; }

    /// <summary>The base that relative inputs are resolved against (null: the current directory).</summary>
    public Uri? BaseUri { get; }

    /// <summary>The process-wide default context (a shared <see cref="HttpClient"/>, no base URI). Settable.</summary>
    public static FetchContext Default
    {
        get => _default ??= new FetchContext();
        set => _default = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>The context in effect: the one installed by <see cref="Use"/> for this async flow, else <see cref="Default"/>.</summary>
    public static FetchContext Current => Scoped.Value ?? Default;

    /// <summary>Makes <paramref name="context"/> current for this async flow until the returned scope is disposed.</summary>
    public static IDisposable Use(FetchContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        var previous = Scoped.Value;
        Scoped.Value = context;
        return new Scope(previous);
    }

    private sealed class Scope(FetchContext? previous) : IDisposable
    {
        private bool _disposed;

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            Scoped.Value = previous;
        }
    }
}

/// <summary>A received response (the parts of JS <c>Response</c> d3-fetch uses), with its body read.</summary>
internal sealed class FetchResponse(int status, string statusText, string? contentType, byte[] body)
{
    public int Status => status;

    public string StatusText => statusText;

    /// <summary>JS <c>response.ok</c>: the status is in the range 200–299.</summary>
    public bool Ok => status >= 200 && status <= 299;

    /// <summary>The Content-Type header value, or null.</summary>
    public string? ContentType => contentType;

    public byte[] Body => body;

    /// <summary>JS <c>new Error(response.status + " " + response.statusText)</c>.</summary>
    public HttpRequestException Error() =>
        new(Js.NumberToString(status) + " " + statusText, null, (System.Net.HttpStatusCode)status);

    /// <summary>JS <c>response.text()</c>: UTF-8 decode (a leading UTF-8 BOM is removed; the charset is ignored).</summary>
    public string Text() => FetchCore.Utf8Decode(body);
}

/// <summary>The fetch implementation behind every d3-fetch function (internal).</summary>
internal static class FetchCore
{
    private static readonly UTF8Encoding Utf8 = new(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: false);

    /// <summary>WHATWG "UTF-8 decode": strip a leading BOM, replace invalid sequences with U+FFFD.</summary>
    public static string Utf8Decode(byte[] bytes)
    {
        int start = bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF ? 3 : 0;
        return Utf8.GetString(bytes, start, bytes.Length - start);
    }

    /// <summary>JS <c>fetch(input, init)</c>, resolved with the body fully read.</summary>
    public static async Task<FetchResponse> Fetch(string input, FetchInit? init)
    {
        ArgumentNullException.ThrowIfNull(input);
        var context = FetchContext.Current;
        var ct = init?.Signal ?? CancellationToken.None;
        ct.ThrowIfCancellationRequested();
        var target = Resolve(input, context.BaseUri);
        FetchResponse response;
        if (target.LocalPath is { } path) response = await ReadFile(path, ct).ConfigureAwait(false);
        else if (target.Uri!.Scheme == "data") response = ReadData(target.Uri.OriginalString);
        else response = await Send(context.Client, target.Uri, init, ct).ConfigureAwait(false);
        if (init?.Integrity is { Length: > 0 } integrity && !IntegrityMatches(response.Body, integrity))
            throw new HttpRequestException("Failed to fetch: the response does not match the integrity metadata.");
        return response;
    }

    // ---- input resolution ----

    internal readonly record struct Target(string? LocalPath, Uri? Uri);

    private static bool HasScheme(string input)
    {
        // RFC 3986 scheme followed by ':'; at least two characters so that "C:\…" is a drive letter, not a scheme.
        int i = 0;
        if (input.Length == 0 || !char.IsAsciiLetter(input[0])) return false;
        while (++i < input.Length && (char.IsAsciiLetterOrDigit(input[i]) || input[i] is '+' or '-' or '.')) { }
        return i >= 2 && i < input.Length && input[i] == ':';
    }

    internal static Target Resolve(string input, Uri? baseUri)
    {
        if (HasScheme(input))
        {
            var uri = new Uri(input, UriKind.Absolute);
            return uri.IsFile ? new Target(uri.LocalPath, null) : new Target(null, uri);
        }
        if (baseUri == null || (baseUri.IsFile && System.IO.Path.IsPathRooted(input)))
            return new Target(System.IO.Path.GetFullPath(input), null);
        // With a non-file base, "/x" is a root-relative URL; drive and UNC paths (Windows) stay local files.
        if (System.IO.Path.IsPathFullyQualified(input) && !input.StartsWith('/'))
            return new Target(System.IO.Path.GetFullPath(input), null);
        var resolved = new Uri(baseUri, input);
        return resolved.IsFile ? new Target(resolved.LocalPath, null) : new Target(null, resolved);
    }

    // ---- files ----

    private static async Task<FetchResponse> ReadFile(string path, CancellationToken ct)
    {
        if (!File.Exists(path)) return new FetchResponse(404, "Not Found", null, []);
        var bytes = await File.ReadAllBytesAsync(path, ct).ConfigureAwait(false);
        return new FetchResponse(200, "OK", ContentTypeOf(path), bytes);
    }

    /// <summary>The MIME type for a file extension (the common data and image types; null when unknown).</summary>
    internal static string? ContentTypeOf(string path) => System.IO.Path.GetExtension(path).ToLowerInvariant() switch
    {
        ".csv" => "text/csv",
        ".tsv" => "text/tab-separated-values",
        ".txt" => "text/plain",
        ".json" => "application/json",
        ".geojson" => "application/geo+json",
        ".topojson" => "application/json",
        ".xml" => "application/xml",
        ".svg" => "image/svg+xml",
        ".html" or ".htm" => "text/html",
        ".xhtml" => "application/xhtml+xml",
        ".png" => "image/png",
        ".jpg" or ".jpeg" => "image/jpeg",
        ".gif" => "image/gif",
        ".webp" => "image/webp",
        ".bmp" => "image/bmp",
        ".ico" => "image/x-icon",
        ".bin" => "application/octet-stream",
        _ => null,
    };

    // ---- data: URLs (fetch's "data: URL processor") ----

    private static FetchResponse ReadData(string url)
    {
        int comma = url.IndexOf(',', StringComparison.Ordinal);
        if (comma < 0) throw new HttpRequestException("Failed to fetch: invalid data: URL.");
        var meta = url[5..comma].Trim();
        var bytes = PercentDecode(url[(comma + 1)..]);
        bool base64 = false;
        int semi = meta.LastIndexOf(';');
        if (semi >= 0 && meta[(semi + 1)..].Trim().Equals("base64", StringComparison.OrdinalIgnoreCase))
        {
            base64 = true;
            meta = meta[..semi];
        }
        if (base64)
        {
            var s = new string([.. Encoding.Latin1.GetString(bytes).Where(c => !char.IsWhiteSpace(c))]);
            try
            {
                bytes = Convert.FromBase64String(s.Length % 4 == 0 ? s : s.PadRight(s.Length + (4 - s.Length % 4) % 4, '='));
            }
            catch (FormatException)
            {
                throw new HttpRequestException("Failed to fetch: invalid base64 in data: URL.");
            }
        }
        if (meta.StartsWith(';')) meta = "text/plain" + meta;
        var type = meta.Length == 0 ? "text/plain;charset=US-ASCII" : meta;
        return new FetchResponse(200, "OK", type, bytes);
    }

    private static byte[] PercentDecode(string s)
    {
        var input = Encoding.UTF8.GetBytes(s);
        var output = new List<byte>(input.Length);
        for (int i = 0; i < input.Length; i++)
        {
            if (input[i] == (byte)'%' && i + 2 < input.Length && IsHex(input[i + 1]) && IsHex(input[i + 2]))
            {
                output.Add((byte)(Hex(input[i + 1]) * 16 + Hex(input[i + 2])));
                i += 2;
            }
            else output.Add(input[i]);
        }
        return [.. output];
    }

    private static bool IsHex(byte b) => b is >= (byte)'0' and <= (byte)'9' or >= (byte)'a' and <= (byte)'f' or >= (byte)'A' and <= (byte)'F';

    private static int Hex(byte b) => b <= '9' ? b - '0' : (b | 0x20) - 'a' + 10;

    // ---- HTTP ----

    private static async Task<FetchResponse> Send(HttpClient client, Uri uri, FetchInit? init, CancellationToken ct)
    {
        using var request = CreateRequest(uri, init);
        using var message = await client.SendAsync(request, HttpCompletionOption.ResponseContentRead, ct).ConfigureAwait(false);
        var bytes = await message.Content.ReadAsByteArrayAsync(ct).ConfigureAwait(false);
        string? contentType = message.Content.Headers.TryGetValues("Content-Type", out var values) ? string.Join(", ", values) : null;
        return new FetchResponse((int)message.StatusCode, message.ReasonPhrase ?? "", contentType, bytes);
    }

    internal static HttpRequestMessage CreateRequest(Uri uri, FetchInit? init)
    {
        var method = init?.Method ?? "GET";
        if (IsNormalized(method.ToUpperInvariant())) method = method.ToUpperInvariant();
        var request = new HttpRequestMessage(new HttpMethod(method), uri);
        if (init == null) return request;
        request.Content = init.Body switch
        {
            null => null,
            HttpContent c => c,
            string s => new StringContent(s, new UTF8Encoding(false), new MediaTypeHeaderValue("text/plain") { CharSet = "UTF-8" }),
            byte[] b => new ByteArrayContent(b),
            Stream st => new StreamContent(st),
            _ => throw new ArgumentException("FetchInit.Body must be a string, byte[], Stream or HttpContent."),
        };
        foreach (var (name, value) in init.Headers)
        {
            if (request.Headers.TryAddWithoutValidation(name, value)) continue;
            request.Content ??= new ByteArrayContent([]);
            request.Content.Headers.Remove(name);
            request.Content.Headers.TryAddWithoutValidation(name, value);
        }
        if (init.Referrer is { Length: > 0 } referrer && referrer != "about:client" && Uri.TryCreate(referrer, UriKind.Absolute, out var r))
            request.Headers.Referrer = r;
        bool hasCacheControl = request.Headers.Contains("Cache-Control");
        switch (init.Cache)
        {
            case "no-cache":
                if (!hasCacheControl) request.Headers.TryAddWithoutValidation("Cache-Control", "max-age=0");
                break;
            case "no-store":
            case "reload":
                if (!request.Headers.Contains("Pragma")) request.Headers.TryAddWithoutValidation("Pragma", "no-cache");
                if (!hasCacheControl) request.Headers.TryAddWithoutValidation("Cache-Control", "no-cache");
                break;
        }
        return request;
    }

    // fetch normalizes DELETE, GET, HEAD, OPTIONS, POST and PUT to upper case; other methods are sent as given.
    private static bool IsNormalized(string upper) => upper is "DELETE" or "GET" or "HEAD" or "OPTIONS" or "POST" or "PUT";

    // ---- subresource integrity ----

    private static bool IntegrityMatches(byte[] body, string metadata)
    {
        var entries = new List<(int Strength, string Alg, string Digest)>();
        foreach (var token in metadata.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
        {
            int dash = token.IndexOf('-', StringComparison.Ordinal);
            if (dash < 0) continue;
            var alg = token[..dash].ToLowerInvariant();
            var digest = token[(dash + 1)..];
            int q = digest.IndexOf('?', StringComparison.Ordinal);
            if (q >= 0) digest = digest[..q];
            int strength = alg switch { "sha256" => 1, "sha384" => 2, "sha512" => 3, _ => 0 };
            if (strength > 0) entries.Add((strength, alg, digest));
        }
        if (entries.Count == 0) return true; // no supported metadata: SRI passes
        int strongest = entries.Max(e => e.Strength);
        foreach (var (strength, alg, digest) in entries)
        {
            if (strength != strongest) continue;
            var actual = alg switch
            {
                "sha256" => SHA256.HashData(body),
                "sha384" => SHA384.HashData(body),
                _ => SHA512.HashData(body),
            };
            // base64 or base64url, padding optional
            if (Convert.ToBase64String(actual).TrimEnd('=') == digest.Replace('-', '+').Replace('_', '/').TrimEnd('='))
                return true;
        }
        return false;
    }

    /// <summary>
    /// The MIME type of a Content-Type value as fetch's <c>Blob.type</c>: the MIME type serialized (parameters joined
    /// with <c>;</c> without spaces, quotes removed where not needed), then ASCII-lowercased as the File API does for
    /// every blob type; "" when it cannot be parsed.
    /// </summary>
    internal static string BlobType(string? contentType)
    {
        if (contentType == null) return "";
        // Several values: the last one with a valid type wins (fetch "extract a MIME type", simplified).
        var last = contentType.Split(',').Select(v => v.Trim()).LastOrDefault(v => v.Contains('/'));
        if (last == null) return "";
        var parts = last.Split(';');
        var essence = parts[0].Trim().ToLowerInvariant();
        int slash = essence.IndexOf('/', StringComparison.Ordinal);
        if (slash <= 0 || slash == essence.Length - 1 || essence.Any(char.IsWhiteSpace)) return "";
        var sb = new StringBuilder(essence);
        var seen = new HashSet<string>(StringComparer.Ordinal);
        for (int i = 1; i < parts.Length; i++)
        {
            var p = parts[i].Trim();
            int eq = p.IndexOf('=', StringComparison.Ordinal);
            if (eq <= 0) continue;
            var name = p[..eq].Trim().ToLowerInvariant();
            var value = p[(eq + 1)..].Trim();
            if (value.Length >= 2 && value[0] == '"' && value[^1] == '"') value = value[1..^1];
            if (value.Length == 0 || !seen.Add(name)) continue;
            bool token = value.All(c => char.IsAsciiLetterOrDigit(c) || "!#$%&'*+-.^_`|~".Contains(c));
            sb.Append(';').Append(name).Append('=').Append(token ? value : "\"" + value.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"");
        }
        return sb.ToString().ToLowerInvariant();
    }
}
