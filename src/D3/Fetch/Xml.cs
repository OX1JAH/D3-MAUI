// Port of d3-fetch/src/xml.js
namespace D3Net;

public static partial class D3
{
    // function parser(type) {
    //   return (input, init) => text(input, init)
    //     .then(text => (new DOMParser).parseFromString(text, type));
    // }
    //
    // export default parser("application/xml");
    /// <summary>
    /// Fetches the XML file at <paramref name="input"/> and parses it into a <see cref="DomDocument"/> (JS
    /// <c>d3.xml(input[, init])</c>, <c>DOMParser</c> with <c>"application/xml"</c>). As with DOMParser, malformed XML
    /// does not throw: the document then holds a single <c>parsererror</c> element (namespace
    /// <c>http://www.mozilla.org/newlayout/xml/parsererror.xml</c>) whose text is the error message. Fetch errors are
    /// those of <see cref="Text"/>.
    /// </summary>
    public static async Task<DomDocument> Xml(string input, FetchInit? init = null) =>
        FetchXml.ParseFromString(await Text(input, init).ConfigureAwait(false), "application/xml");

    // export var html = parser("text/html");
    /// <summary>
    /// Fetches the HTML file at <paramref name="input"/> and parses it into an HTML <see cref="DomDocument"/> (JS
    /// <c>d3.html(input[, init])</c>, <c>DOMParser</c> with <c>"text/html"</c>).
    /// </summary>
    public static async Task<DomDocument> Html(string input, FetchInit? init = null) =>
        FetchXml.ParseFromString(await Text(input, init).ConfigureAwait(false), "text/html");

    // export var svg = parser("image/svg+xml");
    /// <summary>
    /// Fetches the SVG file at <paramref name="input"/> and parses it into an XML <see cref="DomDocument"/> (JS
    /// <c>d3.svg(input[, init])</c>, <c>DOMParser</c> with <c>"image/svg+xml"</c>); malformed input gives a
    /// <c>parsererror</c> document as in <see cref="Xml"/>.
    /// </summary>
    public static async Task<DomDocument> Svg(string input, FetchInit? init = null) =>
        FetchXml.ParseFromString(await Text(input, init).ConfigureAwait(false), "image/svg+xml");
}
