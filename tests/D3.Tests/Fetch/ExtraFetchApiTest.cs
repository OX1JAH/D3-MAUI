// Extra d3-fetch tests: argument juggling, RequestInit mapping, errors, cancellation, local files, data: URLs,
// images, typed JSON, XML parsing details and the usage other modules rely on (Contour's D3.Tsv(path, D3.AutoType)).
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace D3Net.Tests;

public sealed record FetchTestPoint(string Name, int[] Values);

[JsonSourceGenerationOptions(PropertyNameCaseInsensitive = true)]
[JsonSerializable(typeof(FetchTestPoint))]
internal sealed partial class FetchTestJsonContext : JsonSerializerContext;

public class FetchExtraApiTest : FetchFixtureTest
{
    private const string Csv = FetchFixtures.Base + "/data.csv"; // a,b\n1,2\n3,4\n
    private const string Tsv = FetchFixtures.Base + "/data.tsv"; // a\tb\n1\t2\n\t\n
    private const string Semi = FetchFixtures.Base + "/semi.txt"; // a;b\n1;2\nfoo;\n

    private static string Local(string name) => TestPaths.Data("Fetch", "data", name);

    // ---- dsv.js argument juggling ----

    [Fact]
    public async Task CsvAcceptsRowAsSecondArgument()
    {
        // d3.csv(url, (d, i) => i === 0 ? null : {a: d.a * 10, i}) → [{a: 30, i: 1}]
        var rows = await D3.Csv(Csv, (DsvRow d, int i) => i == 0 ? null : new { A = Js.ToNumber(d["a"]) * 10, I = i });
        Assert.Equal([new { A = 30.0, I = 1 }], rows);
        Assert.Equal(["a", "b"], rows.Columns);
    }

    [Fact]
    public async Task CsvAcceptsInitAndRow()
    {
        var init = new FetchInit { Headers = { ["X-Test"] = "1" } };
        var rows = await D3.Csv(Csv, init, (DsvRow d) => d["b"]);
        Assert.Equal(["2", "4"], rows);
        Assert.Equal("1", Handler.Requests.Single().Request.Headers.GetValues("X-Test").Single());
        var cols = await D3.Csv(Csv, null, (DsvRow d, int i, IReadOnlyList<string> columns) => string.Join("|", columns) + i);
        Assert.Equal(["a|b0", "a|b1"], cols);
    }

    [Fact]
    public async Task CsvTsvAndDsvWithNullInitOrNoArguments()
    {
        var a = await D3.Csv(Csv, null);
        var b = await D3.Csv(Csv);
        Assert.Equal(2, a.Count);
        Assert.Equal("3", b[1]["a"]);
        var t = await D3.Tsv(Tsv, null);
        Assert.Equal(["1", ""], t.Select(r => r["a"]));
        var d = await D3.Dsv(";", Semi, null);
        Assert.Equal(["2", ""], d.Select(r => r["b"]));
    }

    [Fact]
    public async Task TsvAndDsvRowOverloads()
    {
        Assert.Equal([2.0, 0.0], await D3.Tsv(Tsv, (DsvRow r) => Js.ToNumber(r["b"]))); // +"" is 0
        Assert.Equal(["1:0", ":1"], await D3.Tsv(Tsv, (DsvRow r, int i) => r["a"] + ":" + Js.NumberToString(i)));
        Assert.Equal(["a,b"], await D3.Tsv(Tsv, new FetchInit(), (DsvRow r, int i, IReadOnlyList<string> c) => i == 0 ? string.Join(",", c) : null));
        Assert.Equal(["1;2", "foo;"], await D3.Dsv(";", Semi, (DsvRow r) => r["a"] + ";" + r["b"]));
        Assert.Equal(["foo"], await D3.Dsv(";", Semi, (DsvRow r, int i) => i == 1 ? r["a"] : null));
        Assert.Equal(["b"], await D3.Dsv(";", Semi, null, (DsvRow r, int i, IReadOnlyList<string> c) => i == 0 ? c[1] : null));
        Assert.Equal([2.0], await D3.Dsv(";", Semi, new FetchInit(), (DsvRow r, int i) => i == 0 ? (object?)Js.ToNumber(r["b"]) : null));
        Assert.Equal(["2"], await D3.Csv(Csv, null, (DsvRow r, int i) => i == 0 ? r["b"] : null));
        Assert.Equal(["4"], await D3.Tsv(FetchFixtures.Base + "/data.csv", null, (DsvRow r) => r["a,b"] == "3,4" ? "4" : null));
    }

    [Fact]
    public async Task AutoTypeRowFunction()
    {
        var rows = await D3.Csv(Csv, D3.AutoType);
        Assert.Equal(1.0, rows[0]["a"]);
        Assert.Equal(4.0, rows[1]["b"]);
        var pipe = await D3.Dsv("|", FetchFixtures.Base + "/pipe.txt", D3.AutoType);
        Assert.Equal(new DateTime(2018, 1, 1, 0, 0, 0, DateTimeKind.Utc), pipe[0]["y"]);
    }

    // The exact usage in tests/D3.Tests/Contour (DensityTest.cs and SnapshotTest.cs, #if HAS_FETCH).
    [Fact]
    public async Task ContourUsageCompilesAndWorks()
    {
        using var scope = FetchContext.Use(new FetchContext()); // no base URI: as in the Contour tests
        var path = TestPaths.Data("Contour", "data", "faithful.tsv");
        var rows = await D3.Tsv(path, D3.AutoType);
        var a = rows.Select(d => (Convert.ToDouble(d["waiting"]), Convert.ToDouble(d["eruptions"]))).ToList();
        var rows2 = await D3.Tsv(path, (DsvRow r) => D3.AutoType(r));
        var b = rows2.Select(d => (Convert.ToDouble(d["waiting"]), Convert.ToDouble(d["eruptions"]))).ToList();
        Assert.Equal(272, a.Count);
        Assert.Equal(a, b);
        Assert.Equal((79.0, 3.6), a[0]);
    }

    // ---- RequestInit ----

    [Fact]
    public async Task InitIsMappedOntoTheRequest()
    {
        var init = new FetchInit
        {
            Method = "post",
            Headers = { ["Accept"] = "text/csv", ["Content-Type"] = "application/json", ["X-Custom"] = "y" },
            Body = "{\"q\":1}",
            Cache = "no-store",
            Referrer = "https://example.org/page",
        };
        await D3.Text(Csv, init);
        var (request, body) = Handler.Requests.Single();
        Assert.Equal("POST", request.Method.Method);
        Assert.Equal(new Uri(Csv), request.RequestUri);
        Assert.Equal("text/csv", string.Join(",", request.Headers.GetValues("Accept")));
        Assert.Equal("y", request.Headers.GetValues("X-Custom").Single());
        Assert.Equal("application/json", string.Join(",", request.Content!.Headers.GetValues("Content-Type")));
        Assert.Equal("{\"q\":1}", Encoding.UTF8.GetString(body!));
        Assert.Equal("no-cache", request.Headers.GetValues("Pragma").Single());
        Assert.Equal("no-cache", request.Headers.GetValues("Cache-Control").Single());
        Assert.Equal(new Uri("https://example.org/page"), request.Headers.Referrer);
    }

    [Fact]
    public async Task MethodNormalizationAndCacheModes()
    {
        await D3.Text(Csv, new FetchInit { Method = "patch", Cache = "no-cache" });
        await D3.Text(Csv, new FetchInit { Method = "delete", Body = new byte[] { 1, 2 } });
        await D3.Text(Csv);
        var r = Handler.Requests;
        Assert.Equal("patch", r[0].Request.Method.Method); // fetch only upper-cases DELETE/GET/HEAD/OPTIONS/POST/PUT
        Assert.Equal("max-age=0", r[0].Request.Headers.GetValues("Cache-Control").Single());
        Assert.Equal("DELETE", r[1].Request.Method.Method);
        Assert.Equal(new byte[] { 1, 2 }, r[1].Body);
        Assert.Equal("GET", r[2].Request.Method.Method);
        Assert.Null(r[2].Request.Content);
    }

    [Fact]
    public async Task IntegrityIsChecked()
    {
        var bytes = Encoding.UTF8.GetBytes("a,b\n1,2\n3,4\n");
        var good = "sha256-" + Convert.ToBase64String(System.Security.Cryptography.SHA256.HashData(bytes));
        Assert.Equal("a,b\n1,2\n3,4\n", await D3.Text(Csv, new FetchInit { Integrity = "sha1-ignored " + good }));
        await Assert.ThrowsAsync<HttpRequestException>(() => D3.Text(Csv, new FetchInit { Integrity = "sha256-AAAA" }));
        // Only the strongest algorithm counts (sha512 here, which does not match).
        await Assert.ThrowsAsync<HttpRequestException>(() => D3.Text(Csv, new FetchInit { Integrity = good + " sha512-AAAA" }));
    }

    // ---- errors ----

    [Theory]
    [InlineData("/missing", 404, "404 Not Found")]
    [InlineData("/teapot", 418, "418 I'm a teapot")]
    [InlineData("/error500", 500, "500 Internal Server Error")]
    [InlineData("/nostatustext", 503, "503 ")]
    [InlineData("/redirect-like", 302, "302 Found")]
    [InlineData("/not-in-table", 404, "404 Not Found")]
    public async Task NonOkResponsesThrowStatusAndStatusText(string path, int status, string message)
    {
        var url = FetchFixtures.Base + path;
        foreach (var f in new Func<Task>[]
        {
            () => D3.Text(url), () => D3.Json(url), () => D3.Json<FetchTestPoint>(url, FetchTestJsonContext.Default.FetchTestPoint),
            () => D3.Blob(url), () => D3.Buffer(url), () => D3.Csv(url), () => D3.Tsv(url, D3.AutoType),
            () => D3.Dsv("|", url), () => D3.Xml(url), () => D3.Svg(url), () => D3.Html(url), () => D3.Image(url),
        })
        {
            var e = await Assert.ThrowsAsync<HttpRequestException>(f);
            Assert.Equal(message, e.Message);
            Assert.Equal((HttpStatusCode)status, e.StatusCode);
        }
    }

    [Fact]
    public async Task NetworkErrorsPropagate()
    {
        Handler.Fail = new HttpRequestException("Failed to fetch");
        var e = await Assert.ThrowsAsync<HttpRequestException>(() => D3.Json(Csv));
        Assert.Equal("Failed to fetch", e.Message);
    }

    [Fact]
    public async Task SignalCancelsTheRequest()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => D3.Text(Csv, new FetchInit { Signal = cts.Token }));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => D3.Text(Local("sample.csv"), new FetchInit { Signal = cts.Token }));
    }

    // ---- JSON ----

    [Fact]
    public async Task TypedJson()
    {
        using (FetchContext.Use(new FetchContext())) // local files only
        {
#pragma warning disable IL2026, IL3050 // reflection-based overload: fine in tests
            var p = await D3.Json<FetchTestPoint>(Local("sample.json"), null, new JsonSerializerOptions(JsonSerializerDefaults.Web));
#pragma warning restore IL2026, IL3050
            Assert.Equal("sample", p!.Name);
            Assert.Equal([1, 2, 3], p.Values);
            var q = await D3.Json(Local("sample.json"), FetchTestJsonContext.Default.FetchTestPoint);
            Assert.Equal([1, 2, 3], q!.Values);
        }
        Assert.Null(await D3.Json(FetchFixtures.Base + "/empty204", FetchTestJsonContext.Default.FetchTestPoint));
        Assert.Null(await D3.Json(FetchFixtures.Base + "/reset205"));
        Assert.Equal(7, (int)(await D3.Json(FetchFixtures.Base + "/created201.json"))!["id"]!);
        Assert.Null(await D3.Json(FetchFixtures.Base + "/null.json"));
    }

    // ---- local files, base URIs and data: URLs ----

    [Fact]
    public async Task LocalPathsAndFileUrls()
    {
        using var scope = FetchContext.Use(new FetchContext(Handler)); // no base URI
        var path = Local("sample.csv");
        Assert.Equal("name,value\nalpha,1\nbeta,2\n", await D3.Text(path));
        Assert.Equal("beta", (await D3.Csv(new Uri(path).AbsoluteUri))[1]["name"]);
        var blob = await D3.Blob(Local("sample.svg"));
        Assert.Equal("image/svg+xml", blob.Type);
        Assert.Equal(95, blob.Size);
        Assert.Equal("text/tab-separated-values", (await D3.Blob(Local("sample.tsv"))).Type);
        var e = await Assert.ThrowsAsync<HttpRequestException>(() => D3.Text(Local("does-not-exist.csv")));
        Assert.Equal("404 Not Found", e.Message);
        Assert.Empty(Handler.Requests); // never sent over HTTP
    }

    [Fact]
    public async Task RelativeInputsResolveAgainstTheBaseUri()
    {
        Assert.Equal(2, (await D3.Csv("data.csv")).Count); // http://fixtures.test/ + data.csv
        Assert.Equal(2, (await D3.Csv("/data.csv")).Count); // root-relative against an http base
        if (!OperatingSystem.IsWindows()) // "/…" is a root-relative URL with an http base (404 from the server)
            await Assert.ThrowsAsync<HttpRequestException>(() => D3.Text(Local("sample.csv")));
        Assert.Equal(new Uri(Csv), Handler.Requests[0].Request.RequestUri);
        using (FetchContext.Use(new FetchContext(baseUri: new Uri(TestPaths.Data("Fetch", "data") + System.IO.Path.DirectorySeparatorChar))))
        {
            Assert.Equal("alpha", (await D3.Tsv("sample.tsv"))[0]["name"]);
            Assert.Equal("one", (await D3.Xml("sample.xml")).DocumentElement!.TextContent);
            Assert.Equal("alpha", (await D3.Csv(Local("sample.csv")))[0]["name"]); // rooted paths stay local
        }
        Assert.Equal(FetchContext.Current.BaseUri, new Uri(FetchFixtures.Base + "/"));
    }

    [Fact]
    public async Task ScopesNestAndRestore()
    {
        var outer = FetchContext.Current;
        var inner = new FetchContext(new FetchFixtureHandler([]));
        using (FetchContext.Use(inner))
        {
            Assert.Same(inner, FetchContext.Current);
            Assert.Null(inner.BaseUri);
        }
        Assert.Same(outer, FetchContext.Current);
        Assert.NotNull(FetchContext.Default.Client);
    }

    [Fact]
    public async Task DataUrls()
    {
        Assert.Equal("Hello", await D3.Text("data:text/plain;base64,SGVsbG8="));
        Assert.Equal("a b", await D3.Text("data:,a%20b"));
        Assert.Equal("text/plain;charset=us-ascii", (await D3.Blob("data:,x")).Type);
        Assert.Equal("image/png", (await D3.Blob("data:image/png;base64,iVBORw0KGgo=")).Type);
        Assert.Equal([0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A], await D3.Buffer("data:image/png;base64,iVBORw0KGgo="));
        Assert.Equal(1.0, (await D3.Csv("data:text/csv,x%0A1", D3.AutoType))[0]["x"]);
        Assert.Empty(Handler.Requests);
    }

    // ---- image ----

    [Fact]
    public async Task ImageCarriesBytesTypeAndInitProperties()
    {
        var image = await D3.Image(FetchFixtures.Base + "/image.png", new Dictionary<string, object?> { ["crossOrigin"] = "anonymous", ["width"] = 20 });
        Assert.Equal(FetchFixtures.Base + "/image.png", image.Src);
        Assert.Equal("image/png", image.Type);
        Assert.Equal(8, image.Bytes.Length);
        Assert.Equal("anonymous", image["crossOrigin"]);
        Assert.Equal(20, image["width"]);
        Assert.Null(image["missing"]);
        Assert.Equal(["crossOrigin", "width"], image.Properties.Keys);
        var local = await D3.Image(new Uri(Local("sample.png")).AbsoluteUri);
        Assert.Equal("image/png", local.Type);
        Assert.Empty(local.Properties);
    }

    // ---- xml / svg / html ----

    [Fact]
    public async Task SvgDocumentsAreXmlWithSvgElements()
    {
        var doc = await D3.Svg(FetchFixtures.Base + "/image.svg");
        Assert.False(doc.IsHtml);
        Assert.Null(doc.DefaultView); // DOMParser documents have no window (jsdom: defaultView === null)
        var svg = doc.DocumentElement!;
        Assert.Equal(DomNamespaces.Svg, svg.NamespaceURI);
        Assert.IsAssignableFrom<DomSvgElement>(svg);
        var use = (DomElement)svg.QuerySelector("use")!;
        Assert.Equal("#a", use.GetAttributeNS(DomNamespaces.Xlink, "href"));
        Assert.Equal("0 0 10 20", svg.GetAttribute("viewBox"));
        // A parsed SVG can be imported into a page, as d3 examples do (document.importNode).
        var page = DomDocument.CreateHtmlDocument();
        page.QuerySelector("body")!.AppendChild(page.ImportNode(svg, true));
        Assert.Single(page.QuerySelectorAll("svg rect"));
    }

    [Fact]
    public async Task HtmlDocuments()
    {
        var doc = await D3.Html(FetchFixtures.Base + "/page.html");
        Assert.True(doc.IsHtml);
        Assert.Equal("T", doc.QuerySelector("title")!.TextContent);
        Assert.Equal(2, doc.QuerySelectorAll("li").Count);
    }

    // CDATA sections and processing instructions are kept as nodes, as jsdom does.
    // expected value from node d3@7.9.2 (+ jsdom 21): XMLSerializer gives '<?pi data?><r><![CDATA[<x>&]]> t<?inner v?></r>'
    // and r has 3 child nodes (4, 3, 7).
    [Fact]
    public void XmlCDataAndProcessingInstructions()
    {
        var doc = FetchXml.ParseFromString("<?xml version=\"1.0\"?><?pi data?><r><![CDATA[<x>&]]> t<?inner v?></r>", "application/xml");
        Assert.Equal("<?pi data?><r><![CDATA[<x>&]]> t<?inner v?></r>", DomXmlSerializer.SerializeToString(doc));
        Assert.Equal([DomNode.CDATA_SECTION_NODE, DomNode.TEXT_NODE, DomNode.PROCESSING_INSTRUCTION_NODE],
            doc.DocumentElement!.ChildNodes.Select(n => n.NodeType));
        Assert.Equal("inner", ((DomProcessingInstruction)doc.DocumentElement.LastChild!).Target);
    }

    // expected value from node d3@7.9.2 (+ jsdom 21): document.contentType of d3.xml / d3.svg / d3.html results.
    [Fact]
    public async Task ParsedDocumentsHaveTheContentTypeTheyWereParsedAs()
    {
        Assert.Equal("application/xml", (await D3.Xml(FetchFixtures.Base + "/image.svg")).ContentType);
        Assert.Equal("image/svg+xml", (await D3.Svg(FetchFixtures.Base + "/image.svg")).ContentType);
        Assert.Equal("text/html", (await D3.Html(FetchFixtures.Base + "/page.html")).ContentType);
        Assert.Equal("text/xml", FetchXml.ParseFromString("<a/>", "text/xml").ContentType);
        Assert.Equal("image/svg+xml", FetchXml.ParseFromString("<a>", "image/svg+xml").ContentType);
    }

    [Fact]
    public void ParseFromStringRejectsUnknownTypes()
    {
        Assert.Throws<ArgumentException>(() => FetchXml.ParseFromString("<a/>", "text/plain"));
        var error = FetchXml.ParseFromString("<a>", "image/svg+xml");
        Assert.Equal("parsererror", error.DocumentElement!.LocalName);
        Assert.Equal(FetchXml.ParserErrorNamespace, error.DocumentElement.NamespaceURI);
        Assert.Single(error.ChildNodes);
    }

    // ---- blob ----

    [Fact]
    public async Task BlobTextAndBytes()
    {
        var blob = await D3.Blob(FetchFixtures.Base + "/bom.csv");
        Assert.Equal("a,b\r\n1,2\r\n", blob.Text()); // the BOM is removed by UTF-8 decode
        Assert.Equal(0xEF, blob.Bytes[0]);
        Assert.Equal("text/csv;charset=utf-8", blob.Type);
        Assert.Equal("", new FetchBlob([]).Type);
    }
}
