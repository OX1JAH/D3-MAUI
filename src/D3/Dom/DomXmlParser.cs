// Part of the C# element tree (src/D3/Dom) — an XML parser for DOMParser.parseFromString (DOM Parsing §2.1) with the
// XML types, built on System.Xml and following jsdom 21 (saxes) where the result is observable.
using System.Xml;

namespace D3Net;

/// <summary>
/// Parses XML text into a non-HTML <see cref="DomDocument"/> without a window (what jsdom's
/// <c>new DOMParser().parseFromString(text, "application/xml")</c> returns). Entry points:
/// <see cref="DomDocument.ParseXml"/> and <see cref="DomDocument.ParseFromString"/>.
/// </summary>
internal static class DomXmlParser
{
    /// <summary>The namespace of the <c>parsererror</c> element of a malformed document (as in jsdom and Firefox).</summary>
    public const string ParserErrorNamespace = "http://www.mozilla.org/newlayout/xml/parsererror.xml";

    // DOMParser documents have no browsing context (no window).
    private static DomDocument NewXmlDocument(string contentType) => new(isHtml: false, withWindow: false) { ContentType = contentType };

    /// <summary>
    /// DOMParser semantics: a well-formed document, or for malformed input a document whose only child is a
    /// <c>parsererror</c> element (namespace <see cref="ParserErrorNamespace"/>) holding the error message.
    /// </summary>
    public static DomDocument Parse(string text, string contentType)
    {
        try
        {
            return ParseWellFormed(text, contentType);
        }
        catch (XmlException error)
        {
            var document = NewXmlDocument(contentType);
            var element = document.CreateElementNS(ParserErrorNamespace, "parsererror");
            element.TextContent = error.Message;
            document.AppendChild(element);
            return document;
        }
    }

    /// <summary>
    /// Parses a well-formed XML document; throws <see cref="XmlException"/> otherwise. Elements and attributes keep
    /// their namespace and prefix (namespace declarations are attributes in the XMLNS namespace, as in the DOM); text,
    /// whitespace, comments, CDATA sections (<see cref="DomCDATASection"/>) and processing instructions
    /// (<see cref="DomProcessingInstruction"/>) are kept; the XML declaration is not a node; whitespace outside the
    /// root element is dropped; a DOCTYPE becomes a <see cref="DomDocumentType"/>. Entities defined in the internal
    /// subset are expanded; external DTDs are never loaded.
    /// </summary>
    public static DomDocument ParseWellFormed(string text, string contentType)
    {
        var document = NewXmlDocument(contentType);
        var settings = new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Parse,
            XmlResolver = null,
            IgnoreWhitespace = false,
            IgnoreComments = false,
            IgnoreProcessingInstructions = false,
            CheckCharacters = true,
            ConformanceLevel = ConformanceLevel.Document,
            MaxCharactersFromEntities = 10_000_000,
        };
        using var reader = XmlReader.Create(new StringReader(text), settings);
        DomNode parent = document;
        while (reader.Read())
        {
            switch (reader.NodeType)
            {
                case XmlNodeType.Element:
                {
                    var element = document.CreateElementNS(reader.NamespaceURI.Length == 0 ? null : reader.NamespaceURI, reader.Name);
                    bool empty = reader.IsEmptyElement;
                    if (reader.MoveToFirstAttribute())
                    {
                        do
                        {
                            element.SetAttributeNS(reader.NamespaceURI.Length == 0 ? null : reader.NamespaceURI, reader.Name, reader.Value);
                        }
                        while (reader.MoveToNextAttribute());
                        reader.MoveToElement();
                    }
                    parent.AppendChild(element);
                    if (!empty) parent = element;
                    break;
                }
                case XmlNodeType.EndElement:
                    parent = parent.ParentNode!;
                    break;
                case XmlNodeType.Text:
                case XmlNodeType.Whitespace:
                case XmlNodeType.SignificantWhitespace:
                    // Whitespace outside the root element is not part of the DOM; a run of character data between two
                    // pieces of markup is one text node.
                    if (parent is DomDocument) break;
                    if (parent.LastChild is DomText last and not DomCDATASection) last.AppendData(reader.Value);
                    else parent.AppendChild(document.CreateTextNode(reader.Value));
                    break;
                case XmlNodeType.CDATA:
                    parent.AppendChild(new DomCDATASection(document, reader.Value));
                    break;
                case XmlNodeType.ProcessingInstruction:
                    parent.AppendChild(new DomProcessingInstruction(document, reader.Name, reader.Value));
                    break;
                case XmlNodeType.Comment:
                    parent.AppendChild(document.CreateComment(reader.Value));
                    break;
                case XmlNodeType.DocumentType:
                    parent.AppendChild(new DomDocumentType(document, reader.Name,
                        reader.GetAttribute("PUBLIC") ?? "", reader.GetAttribute("SYSTEM") ?? ""));
                    break;
            }
        }
        return document;
    }
}
