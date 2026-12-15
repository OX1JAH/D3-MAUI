// d3-fetch port support (no JS file): DOMParser.parseFromString for the C# element tree. The parsers live in the Dom
// module (DomDocument.ParseFromString: HTML through the Dom HTML parser, the XML types through its XML parser); this
// class only forwards to them.
namespace D3Net;

internal static class FetchXml
{
    /// <summary>The namespace of the <c>parsererror</c> element of a malformed XML document.</summary>
    public const string ParserErrorNamespace = DomXmlParser.ParserErrorNamespace;

    /// <summary>JS <c>(new DOMParser).parseFromString(text, type)</c> (forwards to <see cref="DomDocument.ParseFromString"/>).</summary>
    public static DomDocument ParseFromString(string text, string type) => DomDocument.ParseFromString(text, type);

    /// <summary>Parses a well-formed XML document; throws <see cref="System.Xml.XmlException"/> otherwise.</summary>
    public static DomDocument ParseXml(string text) => DomXmlParser.ParseWellFormed(text, "application/xml");
}
