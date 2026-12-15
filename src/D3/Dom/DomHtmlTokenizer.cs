// Part of the C# element tree (src/D3/Dom) — mirrors HTML §13.2.5 tokenization (pragmatic subset).
using System.Text;

namespace D3Net;

internal enum HtmlTokenKind { StartTag, EndTag, Text, Comment, Doctype }

internal sealed class HtmlToken
{
    public HtmlTokenKind Kind;
    public string Name = "";
    public string Data = "";
    public List<(string Name, string Value)> Attributes = new();
    public bool SelfClosing;
    public string PublicId = "";
    public string SystemId = "";

    public string? Attr(string name)
    {
        foreach (var a in Attributes) if (a.Name == name) return a.Value;
        return null;
    }
}

/// <summary>
/// A pull tokenizer for HTML: data, tags with attributes (quoted/unquoted, duplicates dropped, names lower-cased),
/// comments (including <c>&lt;!--&gt;</c> and bogus comments), DOCTYPE, character references, and the RAWTEXT /
/// RCDATA / PLAINTEXT content models that the tree builder switches on (<see cref="SetRawText"/>). CDATA sections
/// are honoured in foreign content (<see cref="AllowCData"/>). Not implemented: script data escape states, the
/// exact error-recovery of every tokenizer state (EOF inside a tag drops the tag, as browsers do).
/// </summary>
internal sealed class DomHtmlTokenizer
{
    private readonly string _s;
    private int _pos;
    private string? _rawTag;
    private bool _rcdata;
    private bool _plaintext;

    public DomHtmlTokenizer(string html)
    {
        var sb = new StringBuilder(html.Length);
        for (int i = 0; i < html.Length; i++)
        {
            char c = html[i];
            if (c == '\r') { sb.Append('\n'); if (i + 1 < html.Length && html[i + 1] == '\n') i++; }
            else sb.Append(c); // U+0000 is kept: data-state NULs reach the tree builder (see Nul)
        }
        _s = sb.ToString();
    }

    /// <summary>Whether <c>&lt;![CDATA[…]]&gt;</c> is a CDATA section (true in foreign content).</summary>
    public bool AllowCData { get; set; }

    /// <summary>Switches to RAWTEXT (or RCDATA) until <c>&lt;/tag</c>.</summary>
    public void SetRawText(string tag, bool rcdata)
    {
        _rawTag = tag;
        _rcdata = rcdata;
    }

    /// <summary>Switches to PLAINTEXT (the rest of the input is text).</summary>
    public void SetPlaintext() => _plaintext = true;

    /// <summary>Skips a single line feed at the current position (after &lt;pre&gt;/&lt;textarea&gt;/&lt;listing&gt;).</summary>
    public void SkipNewline()
    {
        if (_pos < _s.Length && _s[_pos] == '\n') _pos++;
    }

    private static bool IsWs(char c) => c is ' ' or '\t' or '\n' or '\f';
    private static bool IsAlpha(char c) => (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z');
    private static bool IsAlnum(char c) => IsAlpha(c) || (c >= '0' && c <= '9');

    private static string Lower(string s)
    {
        var sb = new StringBuilder(s.Length);
        foreach (char c in s) sb.Append(c >= 'A' && c <= 'Z' ? (char)(c + 32) : c);
        return sb.ToString();
    }

    public HtmlToken? Next()
    {
        while (true)
        {
            if (_pos >= _s.Length) return null;
            if (_plaintext)
            {
                var t = Text(Nul(_s.Substring(_pos)));
                _pos = _s.Length;
                return t;
            }
            if (_rawTag != null)
            {
                int end = FindRawEnd();
                string raw = Nul(_s.Substring(_pos, end - _pos));
                _pos = end;
                _rawTag = null;
                if (raw.Length > 0) return Text(_rcdata ? Decode(raw, false) : raw);
                continue;
            }
            char c = _s[_pos];
            if (c != '<')
            {
                int end = _s.IndexOf('<', _pos);
                if (end < 0) end = _s.Length;
                string text = _s.Substring(_pos, end - _pos);
                _pos = end;
                return Text(Decode(text, false));
            }
            var tok = Markup();
            if (tok != null) return tok.Kind == HtmlTokenKind.Text ? tok : NulToken(tok);
        }
    }

    private int FindRawEnd()
    {
        int i = _pos;
        string tag = _rawTag!;
        while (true)
        {
            int lt = _s.IndexOf("</", i, StringComparison.Ordinal);
            if (lt < 0) return _s.Length;
            int j = lt + 2;
            if (j + tag.Length <= _s.Length && string.Compare(_s, j, tag, 0, tag.Length, StringComparison.OrdinalIgnoreCase) == 0)
            {
                int k = j + tag.Length;
                if (k >= _s.Length || IsWs(_s[k]) || _s[k] == '/' || _s[k] == '>') return lt;
            }
            i = lt + 2;
        }
    }

    // HTML tokenizer: U+0000 in the data state (and in CDATA sections) is emitted as is (the tree builder ignores it
    // in body/table/select text and replaces it in foreign content); in every other state (RCDATA, RAWTEXT, script
    // data, PLAINTEXT, tag and attribute names and values, comments, DOCTYPE) it becomes U+FFFD.
    internal static string Nul(string s) => s.Contains('\0') ? s.Replace('\0', (char)0xFFFD) : s;

    private static HtmlToken NulToken(HtmlToken t)
    {
        t.Name = Nul(t.Name);
        t.Data = Nul(t.Data);
        t.PublicId = Nul(t.PublicId);
        t.SystemId = Nul(t.SystemId);
        for (int i = 0; i < t.Attributes.Count; i++)
        {
            var (n, v) = t.Attributes[i];
            if (n.Contains('\0') || v.Contains('\0')) t.Attributes[i] = (Nul(n), Nul(v));
        }
        return t;
    }

    private static HtmlToken Text(string s) => new() { Kind = HtmlTokenKind.Text, Data = s };

    private HtmlToken? Markup()
    {
        int start = _pos;
        if (_pos + 1 >= _s.Length) { _pos++; return Text("<"); }
        char n = _s[_pos + 1];
        if (n == '!')
        {
            if (string.CompareOrdinal(_s, _pos, "<!--", 0, 4) == 0)
            {
                int p = _pos + 4;
                if (p < _s.Length && _s[p] == '>') { _pos = p + 1; return Comment(""); }
                if (p + 1 < _s.Length && _s[p] == '-' && _s[p + 1] == '>') { _pos = p + 2; return Comment(""); }
                int end = _s.IndexOf("-->", p, StringComparison.Ordinal);
                int endBang = _s.IndexOf("--!>", p, StringComparison.Ordinal);
                if (endBang >= 0 && (end < 0 || endBang < end))
                {
                    _pos = endBang + 4;
                    return Comment(_s.Substring(p, endBang - p));
                }
                if (end < 0) { _pos = _s.Length; return Comment(_s.Substring(p)); }
                _pos = end + 3;
                return Comment(_s.Substring(p, end - p));
            }
            if (_pos + 9 <= _s.Length && string.Compare(_s, _pos + 2, "DOCTYPE", 0, 7, StringComparison.OrdinalIgnoreCase) == 0)
                return Doctype();
            if (AllowCData && string.CompareOrdinal(_s, _pos, "<![CDATA[", 0, 9) == 0)
            {
                int p = _pos + 9;
                int end = _s.IndexOf("]]>", p, StringComparison.Ordinal);
                if (end < 0) { _pos = _s.Length; return Text(_s.Substring(p)); }
                _pos = end + 3;
                return Text(_s.Substring(p, end - p));
            }
            return Bogus(_pos + 2);
        }
        if (n == '?') return Bogus(_pos + 1);
        if (n == '/')
        {
            if (_pos + 2 >= _s.Length) { _pos = _s.Length; return Text("</"); }
            char m = _s[_pos + 2];
            if (m == '>') { _pos += 3; return null; }
            if (!IsAlpha(m)) return Bogus(_pos + 2);
            _pos += 2;
            var tag = Tag(HtmlTokenKind.EndTag);
            if (tag is null) _pos = _s.Length;
            return tag;
        }
        if (IsAlpha(n))
        {
            _pos++;
            var tag = Tag(HtmlTokenKind.StartTag);
            if (tag is null) _pos = _s.Length;
            return tag;
        }
        _pos = start + 1;
        return Text("<");
    }

    private HtmlToken Comment(string data) => new() { Kind = HtmlTokenKind.Comment, Data = data };

    private HtmlToken Bogus(int from)
    {
        int end = _s.IndexOf('>', from);
        string data = end < 0 ? _s.Substring(from) : _s.Substring(from, end - from);
        _pos = end < 0 ? _s.Length : end + 1;
        return Comment(data);
    }

    private HtmlToken Doctype()
    {
        int p = _pos + 9;
        int end = _s.IndexOf('>', p);
        string body = end < 0 ? _s.Substring(p) : _s.Substring(p, end - p);
        _pos = end < 0 ? _s.Length : end + 1;
        var tok = new HtmlToken { Kind = HtmlTokenKind.Doctype };
        int i = 0;
        while (i < body.Length && IsWs(body[i])) i++;
        int ns = i;
        while (i < body.Length && !IsWs(body[i])) i++;
        tok.Name = Lower(body.Substring(ns, i - ns));
        string rest = body.Substring(i);
        tok.PublicId = Quoted(rest, "PUBLIC") ?? "";
        tok.SystemId = Quoted(rest, "SYSTEM") ?? (tok.PublicId.Length > 0 ? SecondQuoted(rest) ?? "" : "");
        return tok;
    }

    private static string? Quoted(string rest, string keyword)
    {
        int k = rest.IndexOf(keyword, StringComparison.OrdinalIgnoreCase);
        if (k < 0) return null;
        int q = k + keyword.Length;
        while (q < rest.Length && IsWs(rest[q])) q++;
        if (q >= rest.Length || (rest[q] != '"' && rest[q] != '\'')) return null;
        int e = rest.IndexOf(rest[q], q + 1);
        return e < 0 ? rest.Substring(q + 1) : rest.Substring(q + 1, e - q - 1);
    }

    private static string? SecondQuoted(string rest)
    {
        int count = 0;
        for (int i = 0; i < rest.Length; i++)
        {
            if (rest[i] is '"' or '\'')
            {
                int e = rest.IndexOf(rest[i], i + 1);
                if (e < 0) return null;
                if (++count == 2) return rest.Substring(i + 1, e - i - 1);
                i = e;
            }
        }
        return null;
    }

    private HtmlToken? Tag(HtmlTokenKind kind)
    {
        int ns = _pos;
        while (_pos < _s.Length && !IsWs(_s[_pos]) && _s[_pos] != '/' && _s[_pos] != '>') _pos++;
        if (_pos >= _s.Length) return null;
        var tok = new HtmlToken { Kind = kind, Name = Lower(_s.Substring(ns, _pos - ns)) };
        while (true)
        {
            while (_pos < _s.Length && IsWs(_s[_pos])) _pos++;
            if (_pos >= _s.Length) return null;
            char c = _s[_pos];
            if (c == '>') { _pos++; return tok; }
            if (c == '/')
            {
                _pos++;
                if (_pos < _s.Length && _s[_pos] == '>') { _pos++; tok.SelfClosing = true; return tok; }
                continue;
            }
            int an = _pos;
            _pos++; // first char may be '='
            while (_pos < _s.Length && !IsWs(_s[_pos]) && _s[_pos] != '/' && _s[_pos] != '>' && _s[_pos] != '=') _pos++;
            string name = Lower(_s.Substring(an, _pos - an));
            while (_pos < _s.Length && IsWs(_s[_pos])) _pos++;
            string value = "";
            if (_pos < _s.Length && _s[_pos] == '=')
            {
                _pos++;
                while (_pos < _s.Length && IsWs(_s[_pos])) _pos++;
                if (_pos >= _s.Length) return null;
                char q = _s[_pos];
                if (q is '"' or '\'')
                {
                    int e = _s.IndexOf(q, _pos + 1);
                    if (e < 0) return null;
                    value = Decode(_s.Substring(_pos + 1, e - _pos - 1), true);
                    _pos = e + 1;
                }
                else
                {
                    int vs = _pos;
                    while (_pos < _s.Length && !IsWs(_s[_pos]) && _s[_pos] != '>') _pos++;
                    value = Decode(_s.Substring(vs, _pos - vs), true);
                }
            }
            if (!tok.Attributes.Exists(a => a.Name == name)) tok.Attributes.Add((name, value));
        }
    }

    /// <summary>Decodes character references (HTML §13.2.5.72 onwards); <paramref name="attribute"/> applies the
    /// attribute-value legacy rule.</summary>
    public static string Decode(string s, bool attribute)
    {
        int amp = s.IndexOf('&');
        if (amp < 0) return s;
        var sb = new StringBuilder(s.Length);
        sb.Append(s, 0, amp);
        int i = amp;
        while (i < s.Length)
        {
            char c = s[i];
            if (c != '&') { sb.Append(c); i++; continue; }
            int j = i + 1;
            if (j < s.Length && s[j] == '#')
            {
                j++;
                bool hex = j < s.Length && (s[j] == 'x' || s[j] == 'X');
                if (hex) j++;
                int ds = j;
                long value = 0;
                while (j < s.Length && (hex ? Uri.IsHexDigit(s[j]) : char.IsAsciiDigit(s[j])))
                {
                    if (value <= 0x10FFFF) value = value * (hex ? 16 : 10) + Convert.ToInt32(s[j].ToString(), hex ? 16 : 10);
                    j++;
                }
                if (j == ds) { sb.Append('&'); i++; continue; }
                if (j < s.Length && s[j] == ';') j++;
                DomHtmlEntities.AppendCodePoint(sb, DomHtmlEntities.FixNumeric(value));
                i = j;
                continue;
            }
            int ne = j;
            while (ne < s.Length && IsAlnum(s[ne]) && ne - j < DomHtmlEntities.MaxNameLength) ne++;
            bool matched = false;
            for (int len = ne - j; len > 0; len--)
            {
                string name = s.Substring(j, len);
                if (!DomHtmlEntities.Named.TryGetValue(name, out int cp)) continue;
                bool semi = j + len < s.Length && s[j + len] == ';';
                if (!semi)
                {
                    if (!DomHtmlEntities.Legacy.Contains(name)) continue;
                    if (attribute && j + len < s.Length && (IsAlnum(s[j + len]) || s[j + len] == '=')) break;
                }
                DomHtmlEntities.AppendCodePoint(sb, cp);
                i = j + len + (semi ? 1 : 0);
                matched = true;
                break;
            }
            if (!matched) { sb.Append('&'); i++; }
        }
        return sb.ToString();
    }
}
