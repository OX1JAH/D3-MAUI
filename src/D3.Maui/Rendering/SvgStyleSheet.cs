namespace D3Net.Maui;

/// <summary>
/// A small author style sheet for the rendered element tree: rules of a CSS selector (anything the Dom's selector
/// engine matches, e.g. <c>.tick text</c>, <c>path.domain</c>, <c>#chart .bar:nth-child(2n)</c>) and declarations.
/// As in CSS, a rule beats presentation attributes (<c>fill="…"</c>) and loses to inline style; among rules the
/// higher specificity wins, then the later rule. Custom properties (<c>--accent: …</c>) may be declared too.
/// <code>renderer.StyleSheet.Add(".axis text", "fill: var(--muted); font-size: 10px");</code>
/// </summary>
public sealed class SvgStyleSheet
{
    private readonly List<Rule> _rules = [];
    private readonly Lock _gate = new();
    private int _order;

    /// <summary>Raised after rules are added or removed.</summary>
    public event EventHandler? Changed;

    /// <summary>Incremented on every change.</summary>
    public long Version { get; private set; }

    /// <summary>The number of rules (a comma-separated selector counts once per selector).</summary>
    public int Count
    {
        get { lock (_gate) return _rules.Count; }
    }

    /// <summary>Adds a rule: <paramref name="selector"/> (a selector list) and <paramref name="declarations"/>
    /// (<c>"fill: red; stroke-width: 2"</c>).</summary>
    public SvgStyleSheet Add(string selector, string declarations)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(selector);
        ArgumentNullException.ThrowIfNull(declarations);
        var decls = CssValues.Declarations(declarations);
        lock (_gate)
        {
            foreach (var part in SplitSelectors(selector))
                _rules.Add(new Rule(part, Specificity(part), _order++, decls));
            _rules.Sort(static (a, b) => a.Specificity != b.Specificity ? a.Specificity.CompareTo(b.Specificity) : a.Order.CompareTo(b.Order));
        }
        Raise();
        return this;
    }

    /// <summary>Removes every rule.</summary>
    public void Clear()
    {
        lock (_gate) _rules.Clear();
        Raise();
    }

    /// <summary>The value the highest-priority matching rule declares for <paramref name="property"/>, or null.</summary>
    internal string? Find(DomElement element, string property)
    {
        Rule[] rules;
        lock (_gate)
        {
            if (_rules.Count == 0) return null;
            rules = [.. _rules];
        }
        for (int i = rules.Length - 1; i >= 0; i--)
        {
            var r = rules[i];
            string? value = null;
            foreach (var (n, v) in r.Declarations) if (n == property) value = v;
            if (value is null) continue;
            bool matches;
            try { matches = element.Matches(r.Selector); }
            catch (DomException) { matches = false; }
            if (matches) return value;
        }
        return null;
    }

    private void Raise()
    {
        Version++;
        Changed?.Invoke(this, EventArgs.Empty);
    }

    private static IEnumerable<string> SplitSelectors(string selector)
    {
        int depth = 0, start = 0;
        for (int k = 0; k <= selector.Length; k++)
        {
            if (k < selector.Length)
            {
                char c = selector[k];
                if (c is '(' or '[') depth++;
                else if (c is ')' or ']') depth--;
                if (c != ',' || depth != 0) continue;
            }
            var part = selector[start..k].Trim();
            start = k + 1;
            if (part.Length > 0) yield return part;
        }
    }

    /// <summary>An approximate CSS specificity (ids, classes/attributes/pseudo-classes, types) packed in one int.</summary>
    private static int Specificity(string selector)
    {
        int ids = 0, classes = 0, types = 0;
        bool atStart = true;
        for (int k = 0; k < selector.Length; k++)
        {
            char c = selector[k];
            if (c == '#') { ids++; atStart = false; }
            else if (c is '.' or '[' or ':') { classes++; atStart = false; }
            else if (c is ' ' or '>' or '+' or '~') atStart = true;
            else if (atStart && (char.IsLetter(c) || c == '*'))
            {
                if (c != '*') types++;
                atStart = false;
            }
        }
        return ids * 10000 + classes * 100 + types;
    }

    private sealed record Rule(string Selector, int Specificity, int Order, List<(string Name, string Value)> Declarations);
}
