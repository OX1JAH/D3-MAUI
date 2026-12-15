using MColor = Microsoft.Maui.Graphics.Color;

namespace D3Net.Maui;

/// <summary>
/// Named design values (colours, fonts, sizes) supplied from outside the chart, the way an app's theme tokens are.
/// The renderer resolves CSS custom-property references against them: <c>fill="var(--accent)"</c>,
/// <c>style("stroke", "var(--rule, #ccc)")</c>, <c>font-family: var(--font-body)</c>. Changing a token raises
/// <see cref="Changed"/>, and every view using these tokens repaints once — the scene is not rebuilt, because the
/// references are resolved at paint time.
/// <para>Lookup order for <c>var(--name)</c> on an element: a <c>--name</c> custom property in the inline style of
/// the element or an ancestor (CSS inheritance), then the view's tokens, then their <see cref="Parent"/> chain
/// (normally <see cref="Global"/>), then the built-in value of the names in <see cref="ChartTokens.Catalog"/>
/// (light or dark, see <see cref="IsDark"/>), then the fallback written in the reference.</para>
/// <para>This is the one theming mechanism: <see cref="ChartTokens.Catalog"/> lists every name a chart reads, what
/// it colours and its default. Nothing set gives the built-in light look.</para>
/// </summary>
public sealed class DesignTokens
{
    private readonly Dictionary<string, string> _values = new(StringComparer.Ordinal);
    private readonly Lock _gate = new();
    private DesignTokens? _parent;
    private int _batch;
    private bool _dirty;

    /// <summary>Creates an empty token set whose missing names fall back to <paramref name="parent"/>.</summary>
    public DesignTokens(DesignTokens? parent = null) => Parent = parent;

    /// <summary>The process-wide token set every view falls back to (set app-wide theme tokens here).</summary>
    public static DesignTokens Global { get; } = new();

    /// <summary>Tokens consulted when a name is missing here (changes there are forwarded to <see cref="Changed"/>).</summary>
    public DesignTokens? Parent
    {
        get => _parent;
        set
        {
            if (ReferenceEquals(value, _parent)) return;
            for (var p = value; p != null; p = p._parent)
                if (ReferenceEquals(p, this)) throw new ArgumentException("A token set cannot be its own ancestor.", nameof(value));
            _parent?.RemoveChild(this);
            _parent = value;
            _parent?.AddChild(this);
            Raise();
        }
    }

    /// <summary>Raised after a token (here or in a parent) changes; once per <see cref="BeginUpdate"/> batch.</summary>
    public event EventHandler? Changed;

    /// <summary>Incremented on every change (here or in a parent).</summary>
    public long Version => Interlocked.Read(ref _version);

    private long _version;

    /// <summary>Sets a token to a CSS value (a colour, a font family list, a length…). <paramref name="name"/> may
    /// be written with or without the leading <c>--</c>. Null removes it.</summary>
    public DesignTokens Set(string name, string? value)
    {
        string key = Normalize(name);
        bool changed;
        lock (_gate)
        {
            if (value is null) changed = _values.Remove(key);
            else
            {
                changed = !_values.TryGetValue(key, out var old) || old != value;
                _values[key] = value;
            }
        }
        if (changed) Raise();
        return this;
    }

    /// <summary>Sets a colour token.</summary>
    public DesignTokens Set(string name, MColor? color) => Set(name, color?.ToCss());

    /// <summary>Sets a numeric token (written as a plain number, i.e. CSS pixels for lengths).</summary>
    public DesignTokens Set(string name, double value) => Set(name, MauiColors.Css(value));

    /// <summary>Removes a token; returns whether it existed here.</summary>
    public bool Remove(string name)
    {
        bool removed;
        lock (_gate) removed = _values.Remove(Normalize(name));
        if (removed) Raise();
        return removed;
    }

    /// <summary>The token's value here or in the parent chain; when nobody has set it, the built-in value for the
    /// names in <see cref="ChartTokens.Catalog"/> that have one (<see cref="ChartTokens.BuiltIn"/>, light or dark
    /// as <see cref="IsDark"/> says); else null. Two names are derived when unset: <c>series-1</c> is the accent and
    /// <c>accent-dim</c> is the accent at 10% (dark: 14%) opacity. Because built-in names always have a value, the
    /// fallback in <c>var(--accent, red)</c> is never used for them.</summary>
    public string? Get(string name)
    {
        string key = Normalize(name);
        if (Find(key) is { } set) return set;
        switch (key)
        {
            case "series-1":
                return Find(ChartTokens.Accent) ?? ChartTokens.BuiltIn(ChartTokens.Accent, IsDark);
            case ChartTokens.AccentDim:
                bool dark = IsDark;
                var accent = Find(ChartTokens.Accent) is { } a ? MauiColors.ParseCss(CssValues.SubstituteVars(a, Get)) : null;
                return accent is null ? ChartTokens.BuiltIn(key, dark) : accent.WithAlpha(accent.Alpha * (dark ? 0.14f : 0.10f)).ToCss();
            default:
                return ChartTokens.BuiltIn(key, IsDark);
        }
    }

    /// <summary>The value somebody has set for the token here or in the parent chain, or null (no built-in value).</summary>
    public string? GetExplicit(string name) => Find(Normalize(name));

    private string? Find(string key)
    {
        for (var t = this; t != null; t = t._parent)
        {
            lock (t._gate)
                if (t._values.TryGetValue(key, out var v)) return v;
        }
        return null;
    }

    /// <summary>Whether unset tokens take the dark built-in values (and axes, badges and tooltips use their dark
    /// look). Decided by the nearest token set (this one first, then the parents) that has any of:
    /// <c>color-scheme</c> (<c>dark</c> or <c>light</c>), <c>ink</c> (a light ink means dark), <c>bg</c> (a dark
    /// background means dark), checked in that order within a set. Nothing set: light. Cached per
    /// <see cref="Version"/>.</summary>
    public bool IsDark
    {
        get
        {
            long version = Version;
            if (Volatile.Read(ref _darkCache) is { } c && c.Version == version) return c.Dark;
            bool dark = ComputeDark();
            Volatile.Write(ref _darkCache, new DarkCache(version, dark));
            return dark;
        }
    }

    private sealed record DarkCache(long Version, bool Dark);

    private DarkCache? _darkCache;

    private bool ComputeDark()
    {
        for (var t = this; t != null; t = t._parent)
        {
            string? scheme, ink, bg;
            lock (t._gate)
            {
                t._values.TryGetValue(ChartTokens.ColorScheme, out scheme);
                t._values.TryGetValue(ChartTokens.Ink, out ink);
                t._values.TryGetValue(ChartTokens.Background, out bg);
            }
            // var() in these values may refer to other set tokens (not to built-ins: they depend on this answer).
            if (scheme is not null && CssValues.SubstituteVars(scheme, Find)?.Trim() is { } s)
            {
                if (s.Equals("dark", StringComparison.OrdinalIgnoreCase)) return true;
                if (s.Equals("light", StringComparison.OrdinalIgnoreCase)) return false;
            }
            if (ink is not null && MauiColors.ParseCss(CssValues.SubstituteVars(ink, Find)) is { } i) return LabelColors.Luminance(i) > 0.5;
            if (bg is not null && MauiColors.ParseCss(CssValues.SubstituteVars(bg, Find)) is { } b) return LabelColors.Luminance(b) < 0.5;
        }
        return false;
    }

    /// <summary>The token parsed as a colour, <c>var()</c> references resolved (see <see cref="MauiColors.TryParseCss"/>).</summary>
    public MColor? GetColor(string name) => Get(name) is { } v ? MauiColors.ParseCss(CssValues.SubstituteVars(v, Get)) : null;

    /// <summary>The names defined here (not in parents).</summary>
    public IReadOnlyList<string> Names
    {
        get { lock (_gate) return _values.Keys.ToArray(); }
    }

    /// <summary>Starts a batch: <see cref="Changed"/> is raised once when the returned scope is disposed.</summary>
    public IDisposable BeginUpdate()
    {
        Interlocked.Increment(ref _batch);
        return new Batch(this);
    }

    // Children are held weakly, so a view's token set (child of Global) can be collected with the view.
    private readonly List<WeakReference<DesignTokens>> _children = [];

    private void AddChild(DesignTokens child)
    {
        lock (_children) _children.Add(new WeakReference<DesignTokens>(child));
    }

    private void RemoveChild(DesignTokens child)
    {
        lock (_children) _children.RemoveAll(w => !w.TryGetTarget(out var c) || ReferenceEquals(c, child));
    }

    private void Notify()
    {
        Changed?.Invoke(this, EventArgs.Empty);
        List<DesignTokens> live = [];
        lock (_children)
        {
            _children.RemoveAll(w => !w.TryGetTarget(out _));
            foreach (var w in _children) if (w.TryGetTarget(out var c)) live.Add(c);
        }
        foreach (var c in live) c.Raise();
    }

    private void Raise()
    {
        Interlocked.Increment(ref _version);
        if (Volatile.Read(ref _batch) > 0)
        {
            _dirty = true;
            return;
        }
        Notify();
    }

    private static string Normalize(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        name = name.Trim();
        return name.StartsWith("--", StringComparison.Ordinal) ? name[2..] : name;
    }

    private sealed class Batch(DesignTokens owner) : IDisposable
    {
        private bool _done;

        public void Dispose()
        {
            if (_done) return;
            _done = true;
            if (Interlocked.Decrement(ref owner._batch) == 0 && owner._dirty)
            {
                owner._dirty = false;
                owner.Notify();
            }
        }
    }
}
