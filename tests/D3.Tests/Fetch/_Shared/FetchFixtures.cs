// Test support for d3-fetch: an in-memory HTTP server (no network) built from data/fixtures.json, which
// .work/Fetch/gen.mjs generated together with the results of real d3@7.9.2 for each fixture.
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json.Nodes;

namespace D3Net.Tests;

/// <summary>An <see cref="HttpMessageHandler"/> that answers from a table of canned responses and records requests.</summary>
public sealed class FetchFixtureHandler : HttpMessageHandler
{
    public sealed record Fixture(int Status, string StatusText, string? ContentType, byte[]? Body);

    private readonly Dictionary<string, Fixture> _fixtures;

    public FetchFixtureHandler(Dictionary<string, Fixture> fixtures) => _fixtures = fixtures;

    /// <summary>Requests received, with their body read (method, URI, headers, content headers, body).</summary>
    public List<(HttpRequestMessage Request, byte[]? Body)> Requests { get; } = [];

    /// <summary>When set, every request fails with this exception (a network error).</summary>
    public Exception? Fail { get; set; }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var body = request.Content == null ? null : await request.Content.ReadAsByteArrayAsync(cancellationToken);
        lock (Requests) Requests.Add((request, body));
        if (Fail != null) throw Fail;
        if (!_fixtures.TryGetValue(request.RequestUri!.AbsolutePath, out var f))
            return new HttpResponseMessage(HttpStatusCode.NotFound) { ReasonPhrase = "Not Found", Content = new ByteArrayContent([]) };
        var response = new HttpResponseMessage((HttpStatusCode)f.Status) { ReasonPhrase = f.StatusText, Content = new ByteArrayContent(f.Body ?? []) };
        if (f.ContentType != null) response.Content.Headers.TryAddWithoutValidation("Content-Type", f.ContentType);
        return response;
    }
}

/// <summary>The fixtures and the node results (data/fixtures.json).</summary>
public static class FetchFixtures
{
    public const string Base = "http://fixtures.test";

    private static readonly Lazy<JsonArray> All = new(() =>
        JsonNode.Parse(File.ReadAllText(TestPaths.Data("Fetch", "data", "fixtures.json")))!.AsArray());

    public static IEnumerable<JsonObject> Entries => All.Value.Select(e => e!.AsObject());

    public static JsonObject Entry(string path) => Entries.First(e => (string)e["path"]! == path);

    public static Dictionary<string, FetchFixtureHandler.Fixture> Table() => Entries.ToDictionary(
        e => (string)e["path"]!,
        e => new FetchFixtureHandler.Fixture((int)e["status"]!, (string)e["statusText"]!, (string?)e["type"],
            e["body"] is { } b ? Convert.FromBase64String((string)b!) : null));

    public static FetchFixtureHandler Handler() => new(Table());
}

/// <summary>
/// Base class: each test runs with a fresh in-memory server installed as the current <see cref="FetchContext"/>
/// (base URI <see cref="FetchFixtures.Base"/>), scoped to the test's async flow so tests run in parallel.
/// </summary>
public abstract class FetchFixtureTest : IDisposable
{
    private readonly IDisposable _scope;

    protected FetchFixtureTest()
    {
        Handler = FetchFixtures.Handler();
        _scope = FetchContext.Use(new FetchContext(Handler, new Uri(FetchFixtures.Base + "/")));
    }

    protected FetchFixtureHandler Handler { get; }

    public void Dispose()
    {
        _scope.Dispose();
        GC.SuppressFinalize(this);
    }
}
