// Part of the C# element tree (src/D3/Dom) — mirrors CSSOM §6.6 CSSStyleDeclaration (element.style).
using System.Text;

namespace D3Net;

/// <summary>
/// An element's inline style (CSSOM <c>CSSStyleDeclaration</c>, as returned by <c>element.style</c>): an ordered
/// list of declarations, each a property name, a value and an optional <c>"important"</c> priority. It stays in sync
/// with the element's <c>style</c> attribute in both directions, serialized as <c>"color: red; opacity: 0.5;"</c>.
/// <para>
/// Values are stored as given (no colour or unit normalization). A value that obviously cannot be valid for a
/// numeric property (for example <c>"NaN"</c> for <c>opacity</c>, or a unit-less non-zero number for
/// <c>font-size</c>) is ignored, like a browser ignores an invalid value; see <see cref="DomCss.IsValidValue"/>.
/// Not implemented: shorthand expansion (<c>margin</c> → <c>margin-top</c>…), <c>!important</c> cascade.
/// </para>
/// </summary>
public class DomStyleDeclaration
{
    private readonly List<(string Name, string Value, string Priority)> _decls = new();
    private readonly DomElement? _owner;
    private bool _updating;

    /// <summary>Creates a detached declaration block (not bound to an element).</summary>
    public DomStyleDeclaration() { }

    internal DomStyleDeclaration(DomElement owner)
    {
        _owner = owner;
        string? attr = owner.GetAttributeNS(null, "style");
        if (attr != null) ParseInto(attr);
    }

    /// <summary>The element this declaration belongs to, or null.</summary>
    public DomElement? OwnerElement => _owner;

    /// <summary>Whether changes are refused (computed styles are read-only).</summary>
    protected virtual bool ReadOnly => false;

    /// <summary>The number of declarations (JS <c>length</c>).</summary>
    public virtual int Length => _decls.Count;

    /// <summary>The property name of the <paramref name="index"/>-th declaration, or "" (DOM <c>item()</c>).</summary>
    public virtual string Item(int index) => index >= 0 && index < _decls.Count ? _decls[index].Name : "";

    /// <summary>The value of <paramref name="property"/>, or "" when not set (CSSOM <c>getPropertyValue</c>).</summary>
    public virtual string GetPropertyValue(string property)
    {
        string name = DomCss.NormalizeName(property);
        foreach (var d in _decls) if (d.Name == name) return d.Value;
        return "";
    }

    /// <summary>The priority of <paramref name="property"/>: <c>"important"</c> or "" (CSSOM <c>getPropertyPriority</c>).</summary>
    public virtual string GetPropertyPriority(string property)
    {
        string name = DomCss.NormalizeName(property);
        foreach (var d in _decls) if (d.Name == name) return d.Priority;
        return "";
    }

    /// <summary>
    /// Sets <paramref name="property"/> (CSSOM <c>setProperty</c>). A null or empty value removes it; a priority
    /// other than "" or "important" (case-insensitive) or an invalid value leaves the declaration unchanged.
    /// </summary>
    public virtual void SetProperty(string property, string? value, string? priority = "")
    {
        if (ReadOnly) throw DomException.NoModification("Failed to execute 'setProperty' on 'CSSStyleDeclaration': These styles are computed, and therefore read-only.");
        string name = DomCss.NormalizeName(property);
        if (string.IsNullOrEmpty(value)) { RemoveProperty(name); return; }
        string prio = priority ?? "";
        if (prio.Length != 0 && !prio.Equals("important", StringComparison.OrdinalIgnoreCase)) return;
        if (prio.Length != 0) prio = "important";
        string v = DomCss.TrimValue(value);
        if (!DomCss.IsValidValue(name, v)) return;
        for (int i = 0; i < _decls.Count; i++)
        {
            if (_decls[i].Name == name)
            {
                if (_decls[i].Value == v && _decls[i].Priority == prio) return;
                _decls[i] = (name, v, prio);
                Changed();
                return;
            }
        }
        _decls.Add((name, v, prio));
        Changed();
    }

    /// <summary>Removes <paramref name="property"/> and returns its old value ("" when absent) (CSSOM <c>removeProperty</c>).</summary>
    public virtual string RemoveProperty(string property)
    {
        if (ReadOnly) throw DomException.NoModification("Failed to execute 'removeProperty' on 'CSSStyleDeclaration': These styles are computed, and therefore read-only.");
        string name = DomCss.NormalizeName(property);
        for (int i = 0; i < _decls.Count; i++)
        {
            if (_decls[i].Name == name)
            {
                string old = _decls[i].Value;
                _decls.RemoveAt(i);
                Changed();
                return old;
            }
        }
        return "";
    }

    /// <summary>
    /// JS camel-case property access: <c>style["fontSize"]</c> is <c>getPropertyValue("font-size")</c>;
    /// <c>style["MozUserSelect"]</c> is <c>-moz-user-select</c>; <c>cssFloat</c> is <c>float</c>. Hyphenated names work too.
    /// Setting null or "" removes the property.
    /// </summary>
    [System.Runtime.CompilerServices.IndexerName("PropertyAt")]
    public string this[string name]
    {
        get => GetPropertyValue(DomCss.CamelToCss(name));
        set => SetProperty(DomCss.CamelToCss(name), value, "");
    }

    /// <summary>The serialized declarations, e.g. <c>"color: red; opacity: 0.5 !important;"</c>; setting it reparses.</summary>
    public virtual string CssText
    {
        get
        {
            var sb = new StringBuilder();
            foreach (var d in _decls)
            {
                if (sb.Length > 0) sb.Append(' ');
                sb.Append(d.Name).Append(": ").Append(d.Value);
                if (d.Priority.Length > 0) sb.Append(" !").Append(d.Priority);
                sb.Append(';');
            }
            return sb.ToString();
        }
        set
        {
            if (ReadOnly) throw DomException.NoModification("Failed to set the 'cssText' property on 'CSSStyleDeclaration': These styles are computed, and therefore read-only.");
            _decls.Clear();
            ParseInto(value ?? "");
            Changed();
        }
    }

    /// <summary>The declarations in order (name, value, priority) — convenient for renderers.</summary>
    public IEnumerable<(string Name, string Value, string Priority)> Declarations => _decls;

    /// <summary>Called by the owner element when its <c>style</c> attribute changed.</summary>
    internal void AttributeChanged(string? value)
    {
        if (_updating) return;
        _decls.Clear();
        if (value != null) ParseInto(value);
    }

    private void ParseInto(string text)
    {
        foreach (var (name, value, important) in DomCss.ParseDeclarations(text))
        {
            if (!DomCss.IsValidValue(name, value)) continue;
            int i = _decls.FindIndex(d => d.Name == name);
            var entry = (name, value, important ? "important" : "");
            if (i >= 0) _decls[i] = entry; else _decls.Add(entry);
        }
    }

    private void Changed()
    {
        if (_owner is null) return;
        _updating = true;
        try { _owner.SetAttributeNS(null, "style", CssText); }
        finally { _updating = false; }
    }

    /// <summary>The serialized declarations.</summary>
    public override string ToString() => CssText;
}
