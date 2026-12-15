// Part of the C# element tree (src/D3/Dom) — mirrors DOM §4.10 CharacterData, §4.11 Text, §4.12 CDATASection,
// §4.13 ProcessingInstruction, §4.14 Comment.
namespace D3Net;

/// <summary>A node holding a string (DOM <c>CharacterData</c>): the base of <see cref="DomText"/> and <see cref="DomComment"/>.</summary>
public abstract class DomCharacterData : DomNode
{
    private string _data;

    /// <summary>Creates a character-data node.</summary>
    protected DomCharacterData(DomDocument nodeDocument, string data) : base(nodeDocument) => _data = data ?? "";

    /// <summary>The text (DOM <c>data</c>).</summary>
    public string Data
    {
        get => _data;
        set
        {
            _data = value ?? "";
            _nodeDocument.NotifyMutation(new DomMutation(DomMutationKind.CharacterData, this, null));
        }
    }

    /// <summary>The length of <see cref="Data"/> in UTF-16 code units.</summary>
    public int Length => _data.Length;

    /// <inheritdoc/>
    public override string? NodeValue { get => _data; set => Data = value ?? ""; }

    /// <inheritdoc/>
    public override string? TextContent { get => _data; set => Data = value ?? ""; }

    /// <summary>Appends to the data.</summary>
    public void AppendData(string data) => Data = _data + data;

    /// <summary>Returns <paramref name="count"/> code units starting at <paramref name="offset"/>.</summary>
    public string SubstringData(int offset, int count)
    {
        if (offset < 0 || offset > _data.Length) throw new DomException("The offset is out of range.", "IndexSizeError");
        return _data.Substring(offset, Math.Min(count, _data.Length - offset));
    }

    /// <summary>Inserts text at <paramref name="offset"/>.</summary>
    public void InsertData(int offset, string data) => ReplaceData(offset, 0, data);

    /// <summary>Deletes <paramref name="count"/> code units at <paramref name="offset"/>.</summary>
    public void DeleteData(int offset, int count) => ReplaceData(offset, count, "");

    /// <summary>Replaces <paramref name="count"/> code units at <paramref name="offset"/> with <paramref name="data"/>.</summary>
    public void ReplaceData(int offset, int count, string data)
    {
        if (offset < 0 || offset > _data.Length) throw new DomException("The offset is out of range.", "IndexSizeError");
        count = Math.Min(count, _data.Length - offset);
        Data = _data.Substring(0, offset) + data + _data.Substring(offset + count);
    }

    /// <inheritdoc/>
    public override object? GetProperty(string name) => name switch
    {
        "data" => Data,
        "length" => (double)Length,
        _ => base.GetProperty(name),
    };

    /// <inheritdoc/>
    public override void SetProperty(string name, object? value)
    {
        if (name == "data") { Data = value is null ? "null" : Js.ToJsString(value); return; }
        base.SetProperty(name, value);
    }

    /// <inheritdoc/>
    public override bool HasProperty(string name) => name is "data" or "length" || base.HasProperty(name);
}

/// <summary>A text node (DOM <c>Text</c>).</summary>
public class DomText : DomCharacterData
{
    /// <summary>Creates a text node owned by <paramref name="nodeDocument"/>.</summary>
    public DomText(DomDocument nodeDocument, string data) : base(nodeDocument, data) { }

    /// <inheritdoc/>
    public override int NodeType => TEXT_NODE;

    /// <inheritdoc/>
    public override string NodeName => "#text";

    /// <summary>
    /// The text of this node and its adjacent text siblings (DOM <c>wholeText</c>). As in jsdom 21, the siblings
    /// joined are plain text nodes (not CDATA sections); this node itself may be either.
    /// </summary>
    public string WholeText
    {
        get
        {
            DomNode start = this;
            while (start.PreviousSibling is DomText p and not DomCDATASection) start = p;
            var sb = new System.Text.StringBuilder();
            for (DomNode? n = start; n is DomText t && (ReferenceEquals(n, this) || n is not DomCDATASection); n = n.NextSibling) sb.Append(t.Data);
            return sb.ToString();
        }
    }

    /// <summary>Splits this node at <paramref name="offset"/> and returns the new following text node.</summary>
    public DomText SplitText(int offset)
    {
        string rest = SubstringData(offset, Length - offset);
        var node = NodeDocument.CreateTextNode(rest);
        ParentNode?.InsertInternal(node, NextSibling);
        ReplaceData(offset, Length - offset, "");
        return node;
    }

    private protected override DomNode CloneSelf(DomDocument document) => document.CreateTextNode(Data);

    /// <inheritdoc/>
    public override string ToString() => "#text \"" + Data + "\"";
}

/// <summary>A comment node (DOM <c>Comment</c>).</summary>
public class DomComment : DomCharacterData
{
    /// <summary>Creates a comment owned by <paramref name="nodeDocument"/>.</summary>
    public DomComment(DomDocument nodeDocument, string data) : base(nodeDocument, data) { }

    /// <inheritdoc/>
    public override int NodeType => COMMENT_NODE;

    /// <inheritdoc/>
    public override string NodeName => "#comment";

    private protected override DomNode CloneSelf(DomDocument document) => document.CreateComment(Data);
}

/// <summary>
/// A CDATA section (DOM <c>CDATASection</c>, a kind of <see cref="DomText"/>): text that the XML serializer writes as
/// <c>&lt;![CDATA[…]]&gt;</c>. XML parsing (<see cref="DomDocument.ParseXml"/>) produces it; the HTML serializer
/// writes nothing for it, as jsdom 21 does.
/// </summary>
public class DomCDATASection : DomText
{
    /// <summary>Creates a CDATA section owned by <paramref name="nodeDocument"/>.</summary>
    public DomCDATASection(DomDocument nodeDocument, string data) : base(nodeDocument, data) { }

    /// <inheritdoc/>
    public override int NodeType => CDATA_SECTION_NODE;

    /// <inheritdoc/>
    public override string NodeName => "#cdata-section";

    // Cloning copies the node as the DOM's "clone a node" does (jsdom 21 instead calls createCDATASection and throws
    // NotSupportedError when the target document is an HTML document).
    private protected override DomNode CloneSelf(DomDocument document) => new DomCDATASection(document, Data);

    /// <inheritdoc/>
    public override string ToString() => "#cdata-section \"" + Data + "\"";
}

/// <summary>
/// A processing instruction (DOM <c>ProcessingInstruction</c>): <c>&lt;?target data?&gt;</c>. XML parsing produces it;
/// the HTML serializer writes nothing for it, as jsdom 21 does.
/// </summary>
public class DomProcessingInstruction : DomCharacterData
{
    /// <summary>Creates a processing instruction owned by <paramref name="nodeDocument"/>.</summary>
    public DomProcessingInstruction(DomDocument nodeDocument, string target, string data) : base(nodeDocument, data) =>
        Target = target ?? "";

    /// <summary>The target (DOM <c>target</c>), the name after <c>&lt;?</c>.</summary>
    public string Target { get; }

    /// <inheritdoc/>
    public override int NodeType => PROCESSING_INSTRUCTION_NODE;

    /// <inheritdoc/>
    public override string NodeName => Target;

    private protected override DomNode CloneSelf(DomDocument document) => new DomProcessingInstruction(document, Target, Data);

    /// <inheritdoc/>
    public override object? GetProperty(string name) => name == "target" ? Target : base.GetProperty(name);

    /// <inheritdoc/>
    public override bool HasProperty(string name) => name == "target" || base.HasProperty(name);

    /// <inheritdoc/>
    public override string ToString() => "<?" + Target + " " + Data + "?>";
}
