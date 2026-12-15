// Part of the C# element tree (src/D3/Dom) — mirrors DOM §7.1 DOMTokenList (element.classList).
using System.Collections;

namespace D3Net;

/// <summary>
/// The live set of tokens of an attribute, e.g. <c>element.ClassList</c> over the <c>class</c> attribute (DOM
/// <c>DOMTokenList</c>). Reads always reflect the current attribute value; changes rewrite the attribute with the
/// tokens joined by single spaces (duplicates removed), exactly as the DOM "update steps" do.
/// </summary>
public sealed class DomTokenList : IReadOnlyList<string>
{
    private readonly DomElement _element;
    private readonly string _localName;
    private string? _cachedValue;
    private List<string> _tokens = new();

    internal DomTokenList(DomElement element, string localName)
    {
        _element = element;
        _localName = localName;
    }

    private List<string> Tokens()
    {
        string value = _element.GetAttributeNS(null, _localName) ?? "";
        if (!ReferenceEquals(value, _cachedValue) && value != _cachedValue)
        {
            _tokens = ParseOrderedSet(value);
            _cachedValue = value;
        }
        return _tokens;
    }

    /// <summary>Splits on ASCII white space and removes duplicates, keeping the first occurrence (DOM "ordered set parser").</summary>
    internal static List<string> ParseOrderedSet(string value)
    {
        var list = new List<string>();
        int i = 0, n = value.Length;
        while (i < n)
        {
            while (i < n && IsAsciiWhitespace(value[i])) i++;
            int start = i;
            while (i < n && !IsAsciiWhitespace(value[i])) i++;
            if (i > start)
            {
                string token = value.Substring(start, i - start);
                if (!list.Contains(token)) list.Add(token);
            }
        }
        return list;
    }

    internal static bool IsAsciiWhitespace(char c) => c is ' ' or '\t' or '\n' or '\f' or '\r';

    /// <summary>The number of tokens (JS <c>length</c>).</summary>
    public int Length => Tokens().Count;

    /// <inheritdoc/>
    public int Count => Tokens().Count;

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.IndexerName("ItemAt")]

    public string this[int index] => Tokens()[index];

    /// <summary>The token at <paramref name="index"/>, or null (DOM <c>item()</c>).</summary>
    public string? Item(int index)
    {
        var t = Tokens();
        return index >= 0 && index < t.Count ? t[index] : null;
    }

    /// <summary>Whether <paramref name="token"/> is present (false for the empty string, as in the DOM).</summary>
    public bool Contains(string token) => Tokens().Contains(token);

    /// <summary>Adds the tokens that are not present. Throws SyntaxError for "" and InvalidCharacterError for white space.</summary>
    public void Add(params string[] tokens)
    {
        foreach (var t in tokens) Validate(t);
        var set = new List<string>(Tokens());
        foreach (var t in tokens) if (!set.Contains(t)) set.Add(t);
        Update(set);
    }

    /// <summary>Removes the tokens that are present.</summary>
    public void Remove(params string[] tokens)
    {
        foreach (var t in tokens) Validate(t);
        var set = new List<string>(Tokens());
        foreach (var t in tokens) set.Remove(t);
        Update(set);
    }

    /// <summary>Adds <paramref name="token"/> if absent (or if <paramref name="force"/> is true), removes it otherwise;
    /// returns whether it is present afterwards.</summary>
    public bool Toggle(string token, bool? force = null)
    {
        Validate(token);
        var set = new List<string>(Tokens());
        if (set.Contains(token))
        {
            if (force != true) { set.Remove(token); Update(set); return false; }
            return true;
        }
        if (force != false) { set.Add(token); Update(set); return true; }
        return false;
    }

    /// <summary>Replaces <paramref name="token"/> with <paramref name="newToken"/>; returns false if it was absent.</summary>
    public bool Replace(string token, string newToken)
    {
        Validate(token);
        Validate(newToken);
        var set = new List<string>(Tokens());
        int i = set.IndexOf(token);
        if (i < 0) return false;
        int j = set.IndexOf(newToken);
        if (j >= 0 && j != i)
        {
            set[Math.Min(i, j)] = newToken;
            set.RemoveAt(Math.Max(i, j));
        }
        else set[i] = newToken;
        Update(set);
        return true;
    }

    /// <summary>The attribute value (DOM <c>value</c>); setting it sets the attribute.</summary>
    public string Value
    {
        get => _element.GetAttributeNS(null, _localName) ?? "";
        set => _element.SetAttributeNS(null, _localName, value ?? "");
    }

    private static void Validate(string token)
    {
        if (string.IsNullOrEmpty(token)) throw DomException.Syntax("The token provided must not be empty.");
        foreach (char c in token)
            if (IsAsciiWhitespace(c))
                throw DomException.InvalidCharacter($"The token provided ('{token}') contains HTML space characters, which are not valid in tokens.");
    }

    private void Update(List<string> set)
    {
        if (_element.GetAttributeNS(null, _localName) is null && set.Count == 0) return;
        _element.SetAttributeNS(null, _localName, string.Join(" ", set));
    }

    /// <inheritdoc/>
    public IEnumerator<string> GetEnumerator() => Tokens().ToList().GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    /// <summary>The attribute value.</summary>
    public override string ToString() => Value;
}
