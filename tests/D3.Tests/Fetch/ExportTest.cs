// Port of d3-fetch/test/export-test.js
using System.Text.Json.Nodes;

namespace D3Net.Tests;

public class FetchExportTest
{
    // it("fetch methods", () => {
    //   assert.strictEqual(typeof d3.blob, "function"); … typeof d3.xml …
    // JS checks that each export is a function; here each must bind to a delegate of its JS shape (input, init).
    [Fact]
    public void FetchMethods()
    {
        Func<string, FetchInit?, Task<FetchBlob>> blob = D3.Blob;
        Func<string, FetchInit?, Task<byte[]>> buffer = D3.Buffer;
        Func<string, FetchInit?, Task<DsvRowList<DsvRow>>> csv = D3.Csv;
        Func<string, string, FetchInit?, Task<DsvRowList<DsvRow>>> dsv = D3.Dsv;
        Func<string, FetchInit?, Task<DomDocument>> html = D3.Html;
        Func<string, IEnumerable<KeyValuePair<string, object?>>?, Task<FetchImage>> image = D3.Image;
        Func<string, FetchInit?, Task<JsonNode?>> json = D3.Json;
        Func<string, FetchInit?, Task<DomDocument>> svg = D3.Svg;
        Func<string, FetchInit?, Task<string>> text = D3.Text;
        Func<string, FetchInit?, Task<DsvRowList<DsvRow>>> tsv = D3.Tsv;
        Func<string, FetchInit?, Task<DomDocument>> xml = D3.Xml;
        Assert.All(new Delegate[] { blob, buffer, csv, dsv, html, image, json, svg, text, tsv, xml }, Assert.NotNull);
    }
}
