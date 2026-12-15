// Part of the C# element tree (src/D3/Dom) — mirrors Selectors Level 4 / DOM §4.2.6 scope-match a selectors string.
using System.Text;
using System.Text.RegularExpressions;

namespace D3Net;

/// <summary>Thrown by <see cref="DomSelectorParser"/> for an invalid selector; converted to a DOM SyntaxError.</summary>
internal sealed class DomSelectorSyntaxError(string message) : Exception(message);

/// <summary>A compiled selector list (<c>a, b, c</c>): matches when any of its complex selectors matches.</summary>
internal sealed class DomSelectorList(DomComplexSelector[] selectors)
{
    public readonly DomComplexSelector[] Selectors = selectors;
}

/// <summary>The combinator between two compound selectors.</summary>
internal enum DomCombinator { Descendant, Child, NextSibling, SubsequentSibling }

/// <summary>
/// A complex selector: compounds left to right, with <c>Combinators[i]</c> between <c>Compounds[i]</c> and
/// <c>Compounds[i + 1]</c>. Matched right to left.
/// </summary>
internal sealed class DomComplexSelector(DomCompoundSelector[] compounds, DomCombinator[] combinators)
{
    public readonly DomCompoundSelector[] Compounds = compounds;
    public readonly DomCombinator[] Combinators = combinators;
}

/// <summary>A compound selector: an optional type selector plus simple selectors, all of which must match.</summary>
internal sealed class DomCompoundSelector(string? typeName, DomSimpleSelector[] simples)
{
    /// <summary>The type name as written (null for none or <c>*</c>).</summary>
    public readonly string? TypeName = typeName;
    /// <summary>The ASCII-lower-cased type name, used for HTML elements in HTML documents.</summary>
    public readonly string? TypeLower = typeName is null ? null : DomSelectorParser.AsciiLower(typeName);
    public readonly DomSimpleSelector[] Simples = simples;
}

/// <summary>The kinds of simple selectors.</summary>
internal enum DomSimpleKind
{
    Id, Class, Attribute,
    FirstChild, LastChild, OnlyChild, NthChild, NthLastChild,
    FirstOfType, LastOfType, OnlyOfType, NthOfType, NthLastOfType,
    Not, Is, Empty, Root, Scope, Checked, Disabled, Enabled, AnyLink, Never,
}

/// <summary>The attribute selector operators.</summary>
internal enum DomAttrOp { Exists, Equals, Includes, DashMatch, Prefix, Suffix, Substring }

/// <summary>One simple selector (id, class, attribute or pseudo-class).</summary>
internal sealed class DomSimpleSelector
{
    public DomSimpleKind Kind;
    public string Name = "";        // id, class, or attribute name as written
    public string NameLower = "";   // attribute name lower-cased (HTML elements in HTML documents)
    public DomAttrOp Op;
    public string Value = "";
    public bool IgnoreCase;
    public int A, B;                // an+b
    public DomSelectorList? List;   // :not / :is / :where
}

/// <summary>
/// Parses a selectors string into a <see cref="DomSelectorList"/>.
/// <para>Supported: type, <c>*</c>, <c>#id</c>, <c>.class</c>, attribute selectors (<c>[a]</c>, <c>=</c>, <c>~=</c>,
/// <c>|=</c>, <c>^=</c>, <c>$=</c>, <c>*=</c>, quoted or identifier values, <c>i</c>/<c>s</c> flags), the four
/// combinators, selector lists, CSS escapes, and the pseudo-classes <c>:first-child</c>, <c>:last-child</c>,
/// <c>:only-child</c>, <c>:nth-child()</c>, <c>:nth-last-child()</c>, <c>:first-of-type</c>, <c>:last-of-type</c>,
/// <c>:only-of-type</c>, <c>:nth-of-type()</c>, <c>:nth-last-of-type()</c>, <c>:not()</c>, <c>:is()</c>,
/// <c>:where()</c>, <c>:empty</c>, <c>:root</c>, <c>:scope</c>, <c>:checked</c>, <c>:disabled</c>, <c>:enabled</c>,
/// <c>:link</c>, <c>:any-link</c>; the dynamic pseudo-classes <c>:hover</c>, <c>:active</c>, <c>:focus</c>,
/// <c>:focus-within</c>, <c>:focus-visible</c>, <c>:visited</c>, <c>:target</c> parse but never match.</para>
/// <para>Not supported (SyntaxError): pseudo-elements, namespace prefixes (<c>svg|rect</c>), <c>:has()</c>,
/// <c>:nth-child(… of S)</c>, <c>:lang()</c>, <c>:dir()</c>, comments, and any other pseudo-class.</para>
/// </summary>
internal sealed partial class DomSelectorParser
{
    private readonly string _s;
    private int _i;

    private DomSelectorParser(string s) => _s = s;

    public static DomSelectorList Parse(string selectors)
    {
        var p = new DomSelectorParser(selectors);
        var list = p.ParseList(nested: false);
        if (p._i < p._s.Length) throw new DomSelectorSyntaxError("unexpected character");
        return list;
    }

    internal static string AsciiLower(string s)
    {
        foreach (char c in s)
            if (c is >= 'A' and <= 'Z') return string.Create(s.Length, s, (span, src) =>
            {
                for (int k = 0; k < src.Length; k++) span[k] = src[k] is >= 'A' and <= 'Z' ? (char)(src[k] + 32) : src[k];
            });
        return s;
    }

    private char Cur => _i < _s.Length ? _s[_i] : '\0';
    private char Peek(int k) => _i + k < _s.Length ? _s[_i + k] : '\0';
    private bool AtEnd => _i >= _s.Length;

    private static bool IsWs(char c) => c is ' ' or '\t' or '\n' or '\r' or '\f';

    private bool SkipWs()
    {
        int start = _i;
        while (!AtEnd && IsWs(_s[_i])) _i++;
        return _i > start;
    }

    private static DomSelectorSyntaxError Error(string what) => new(what);

    private DomSelectorList ParseList(bool nested)
    {
        var list = new List<DomComplexSelector>();
        while (true)
        {
            SkipWs();
            list.Add(ParseComplex());
            SkipWs();
            if (Cur == ',') { _i++; continue; }
            if (nested ? Cur == ')' : AtEnd) break;
            throw Error("unexpected character");
        }
        return new DomSelectorList(list.ToArray());
    }

    private bool AtCompoundStart() => Cur is '*' or '#' or '.' or '[' or ':' || IsIdentStart(_i);

    private DomComplexSelector ParseComplex()
    {
        var compounds = new List<DomCompoundSelector> { ParseCompound() };
        var combinators = new List<DomCombinator>();
        while (true)
        {
            bool ws = SkipWs();
            DomCombinator comb;
            if (Cur is '>' or '+' or '~')
            {
                comb = Cur switch { '>' => DomCombinator.Child, '+' => DomCombinator.NextSibling, _ => DomCombinator.SubsequentSibling };
                _i++;
                SkipWs();
                if (!AtCompoundStart()) throw Error("expected a compound selector after a combinator");
            }
            else if (ws && AtCompoundStart()) comb = DomCombinator.Descendant;
            else break;
            combinators.Add(comb);
            compounds.Add(ParseCompound());
        }
        return new DomComplexSelector(compounds.ToArray(), combinators.ToArray());
    }

    private DomCompoundSelector ParseCompound()
    {
        string? type = null;
        bool any = false;
        if (Cur == '*') { _i++; any = true; }
        else if (IsIdentStart(_i)) { type = ReadIdent(); any = true; }
        if (Cur == '|') throw Error("namespace prefixes are not supported");
        var simples = new List<DomSimpleSelector>();
        while (true)
        {
            switch (Cur)
            {
                case '#':
                    _i++;
                    if (!IsIdentStart(_i)) throw Error("invalid id");
                    simples.Add(new DomSimpleSelector { Kind = DomSimpleKind.Id, Name = ReadIdent() });
                    continue;
                case '.':
                    _i++;
                    if (!IsIdentStart(_i)) throw Error("invalid class");
                    simples.Add(new DomSimpleSelector { Kind = DomSimpleKind.Class, Name = ReadIdent() });
                    continue;
                case '[':
                    _i++;
                    simples.Add(ParseAttribute());
                    continue;
                case ':':
                    _i++;
                    simples.Add(ParsePseudo());
                    continue;
            }
            break;
        }
        if (!any && simples.Count == 0) throw Error("expected a selector");
        return new DomCompoundSelector(type, simples.ToArray());
    }

    private DomSimpleSelector ParseAttribute()
    {
        SkipWs();
        if (Cur == '*' || Cur == '|') throw Error("namespace prefixes are not supported");
        if (!IsIdentStart(_i)) throw Error("invalid attribute name");
        string name = ReadIdent();
        if (Cur == '|' && Peek(1) != '=') throw Error("namespace prefixes are not supported");
        SkipWs();
        var sel = new DomSimpleSelector { Kind = DomSimpleKind.Attribute, Name = name, NameLower = AsciiLower(name), Op = DomAttrOp.Exists };
        if (Cur == ']') { _i++; return sel; }
        DomAttrOp op;
        switch (Cur)
        {
            case '=': op = DomAttrOp.Equals; _i++; break;
            case '~' when Peek(1) == '=': op = DomAttrOp.Includes; _i += 2; break;
            case '|' when Peek(1) == '=': op = DomAttrOp.DashMatch; _i += 2; break;
            case '^' when Peek(1) == '=': op = DomAttrOp.Prefix; _i += 2; break;
            case '$' when Peek(1) == '=': op = DomAttrOp.Suffix; _i += 2; break;
            case '*' when Peek(1) == '=': op = DomAttrOp.Substring; _i += 2; break;
            default: throw Error("invalid attribute operator");
        }
        sel.Op = op;
        SkipWs();
        if (Cur is '"' or '\'') sel.Value = ReadString();
        else if (IsIdentStart(_i)) sel.Value = ReadIdent();
        else throw Error("invalid attribute value");
        SkipWs();
        if (Cur is 'i' or 'I' or 's' or 'S' && !IsNameChar(Peek(1)))
        {
            sel.IgnoreCase = Cur is 'i' or 'I';
            _i++;
            SkipWs();
        }
        if (Cur != ']') throw Error("expected ]");
        _i++;
        return sel;
    }

    private DomSimpleSelector ParsePseudo()
    {
        if (Cur == ':') throw Error("pseudo-elements are not supported");
        if (!IsIdentStart(_i)) throw Error("invalid pseudo-class");
        string name = AsciiLower(ReadIdent());
        if (Cur == '(')
        {
            _i++;
            DomSimpleSelector sel;
            switch (name)
            {
                case "not" or "is" or "where":
                {
                    var list = ParseList(nested: true);
                    sel = new DomSimpleSelector { Kind = name == "not" ? DomSimpleKind.Not : DomSimpleKind.Is, List = list };
                    break;
                }
                case "nth-child" or "nth-last-child" or "nth-of-type" or "nth-last-of-type":
                {
                    int close = _s.IndexOf(')', _i);
                    if (close < 0) throw Error("expected )");
                    var (a, b) = ParseNth(_s.Substring(_i, close - _i));
                    _i = close;
                    sel = new DomSimpleSelector
                    {
                        Kind = name switch
                        {
                            "nth-child" => DomSimpleKind.NthChild,
                            "nth-last-child" => DomSimpleKind.NthLastChild,
                            "nth-of-type" => DomSimpleKind.NthOfType,
                            _ => DomSimpleKind.NthLastOfType,
                        },
                        A = a,
                        B = b,
                    };
                    break;
                }
                default:
                    throw Error("unknown functional pseudo-class");
            }
            if (Cur != ')') throw Error("expected )");
            _i++;
            return sel;
        }
        DomSimpleKind kind = name switch
        {
            "first-child" => DomSimpleKind.FirstChild,
            "last-child" => DomSimpleKind.LastChild,
            "only-child" => DomSimpleKind.OnlyChild,
            "first-of-type" => DomSimpleKind.FirstOfType,
            "last-of-type" => DomSimpleKind.LastOfType,
            "only-of-type" => DomSimpleKind.OnlyOfType,
            "empty" => DomSimpleKind.Empty,
            "root" => DomSimpleKind.Root,
            "scope" => DomSimpleKind.Scope,
            "checked" => DomSimpleKind.Checked,
            "disabled" => DomSimpleKind.Disabled,
            "enabled" => DomSimpleKind.Enabled,
            "link" or "any-link" => DomSimpleKind.AnyLink,
            "hover" or "active" or "focus" or "focus-within" or "focus-visible" or "visited" or "target" => DomSimpleKind.Never,
            _ => throw Error("unknown pseudo-class"),
        };
        return new DomSimpleSelector { Kind = kind };
    }

    [GeneratedRegex(@"^(?:([+-]?)(\d*)n(?:\s*([+-])\s*(\d+))?|([+-]?\d+))$", RegexOptions.CultureInvariant)]
    private static partial Regex NthRegex();

    private static (int A, int B) ParseNth(string text)
    {
        string t = AsciiLower(text.Trim(' ', '\t', '\n', '\r', '\f'));
        if (t == "odd") return (2, 1);
        if (t == "even") return (2, 0);
        var m = NthRegex().Match(t);
        if (!m.Success) throw Error("invalid an+b");
        if (m.Groups[5].Success) return (0, int.Parse(m.Groups[5].Value, System.Globalization.CultureInfo.InvariantCulture));
        int a = m.Groups[2].Value.Length == 0 ? 1 : int.Parse(m.Groups[2].Value, System.Globalization.CultureInfo.InvariantCulture);
        if (m.Groups[1].Value == "-") a = -a;
        int b = 0;
        if (m.Groups[3].Success)
        {
            b = int.Parse(m.Groups[4].Value, System.Globalization.CultureInfo.InvariantCulture);
            if (m.Groups[3].Value == "-") b = -b;
        }
        return (a, b);
    }

    // ---------------------------------------------------------------------------------------------------------------
    // CSS identifiers, escapes and strings (CSS Syntax §4.3)
    // ---------------------------------------------------------------------------------------------------------------

    private static bool IsNameStartChar(char c) => c is (>= 'a' and <= 'z') or (>= 'A' and <= 'Z') or '_' || c >= 0x80;
    private static bool IsNameChar(char c) => IsNameStartChar(c) || c is (>= '0' and <= '9') or '-';

    private bool IsValidEscape(int at) => at < _s.Length && _s[at] == '\\' && (at + 1 >= _s.Length || _s[at + 1] != '\n');

    private bool IsIdentStart(int at)
    {
        if (at >= _s.Length) return false;
        char c = _s[at];
        if (IsNameStartChar(c)) return true;
        if (c == '\\') return IsValidEscape(at);
        if (c == '-')
        {
            if (at + 1 >= _s.Length) return false;
            char n = _s[at + 1];
            return IsNameStartChar(n) || n == '-' || IsValidEscape(at + 1);
        }
        return false;
    }

    private string ReadIdent()
    {
        var sb = new StringBuilder();
        while (!AtEnd)
        {
            char c = _s[_i];
            if (IsNameChar(c)) { sb.Append(c); _i++; }
            else if (IsValidEscape(_i)) { _i++; ReadEscape(sb); }
            else break;
        }
        return sb.ToString();
    }

    /// <summary>Reads an escape after the backslash.</summary>
    private void ReadEscape(StringBuilder sb)
    {
        if (AtEnd) { sb.Append('�'); return; }
        if (Uri.IsHexDigit(_s[_i]))
        {
            int start = _i;
            while (!AtEnd && _i - start < 6 && Uri.IsHexDigit(_s[_i])) _i++;
            int cp = Convert.ToInt32(_s.Substring(start, _i - start), 16);
            if (!AtEnd && IsWs(_s[_i]))
            {
                if (_s[_i] == '\r' && Peek(1) == '\n') _i++;
                _i++;
            }
            if (cp == 0 || (cp >= 0xD800 && cp <= 0xDFFF) || cp > 0x10FFFF) sb.Append('�');
            else sb.Append(char.ConvertFromUtf32(cp));
            return;
        }
        sb.Append(_s[_i++]);
    }

    private string ReadString()
    {
        char quote = _s[_i++];
        var sb = new StringBuilder();
        while (true)
        {
            if (AtEnd) throw Error("unterminated string");
            char c = _s[_i];
            if (c == quote) { _i++; return sb.ToString(); }
            if (c == '\n') throw Error("newline in string");
            if (c == '\\')
            {
                _i++;
                if (AtEnd) continue;
                if (_s[_i] == '\n') { _i++; continue; }
                ReadEscape(sb);
                continue;
            }
            sb.Append(c);
            _i++;
        }
    }
}
