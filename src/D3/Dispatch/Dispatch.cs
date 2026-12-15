// Port of d3-dispatch/src/dispatch.js
using System.Globalization;
using System.Runtime.CompilerServices;

namespace D3Net;

/// <summary>
/// A dispatch callback: the C# shape of a JavaScript listener <c>function(...args) { this … }</c>.
/// <paramref name="that"/> is the JS <c>this</c> context passed to <see cref="Dispatch.Call"/> /
/// <see cref="Dispatch.Apply"/>, and <paramref name="args"/> are the remaining arguments (never null; empty when the
/// JS code passes no arguments). Each invocation receives its own copy of the argument array, like JS
/// <c>arguments</c>, so a callback may mutate it without affecting the next listener.
/// </summary>
public delegate void DispatchCallback(object? that, object?[] args);

public static partial class D3
{
    /// <summary>
    /// Creates a new dispatch for the specified event <paramref name="types"/>. Each type is a string, such as
    /// <c>"start"</c> or <c>"end"</c>. Like JS (<c>arguments[i] + ""</c>), a <c>null</c> type is coerced to the
    /// string <c>"null"</c>. Throws <see cref="ArgumentException"/> <c>"illegal type: …"</c> for an empty type, a
    /// type containing whitespace or a period, a duplicate type, or a name inherited from JS <c>Object.prototype</c>.
    /// </summary>
    public static Dispatch Dispatch(params string?[] types)
    {
        var _ = new Dictionary<string, List<DispatchEntry>>();
        for (int i = 0, n = types.Length; i < n; ++i)
        {
            string t = types[i] ?? "null";
            if (t.Length == 0 || _.ContainsKey(t) || DispatchJs.IsObjectPrototypeKey(t) || DispatchJs.HasSpaceOrDot(t))
                throw new ArgumentException("illegal type: " + t);
            _[t] = new List<DispatchEntry>();
        }
        return new Dispatch(_);
    }
}

/// <summary>One registered callback: a (name, value) pair, exactly the JS <c>{name, value}</c> objects.</summary>
internal sealed class DispatchEntry(string name, DispatchCallback value)
{
    public readonly string Name = name;
    public readonly DispatchCallback Value = value;
}

/// <summary>
/// A dispatch object: named callbacks per event type, invoked with <see cref="Call"/> or <see cref="Apply"/>.
/// Created by <see cref="D3.Dispatch(string?[])"/>.
/// </summary>
public sealed class Dispatch
{
    private static readonly DispatchEntry Noop = new("", static (_, _) => { });

    // A dispatch may wrap an Action/Func in a DispatchCallback; the wrapper is cached per delegate so that
    // registering the same Action twice yields the same callback identity (as in JS).
    private static readonly ConditionalWeakTable<Delegate, DispatchCallback> Wrappers = new();

    internal readonly Dictionary<string, List<DispatchEntry>> _;

    internal Dispatch(Dictionary<string, List<DispatchEntry>> _) => this._ = _;

    private readonly struct TypeName(string type, string name)
    {
        public readonly string Type = type;
        public readonly string Name = name;
    }

    private static TypeName[] ParseTypenames(string typenames, Dictionary<string, List<DispatchEntry>> types)
    {
        string[] parts = DispatchJs.SplitOnSpaces(DispatchJs.Trim(typenames));
        var result = new TypeName[parts.Length];
        for (int k = 0; k < parts.Length; ++k)
        {
            string t = parts[k];
            string name = "";
            int i = t.IndexOf('.');
            if (i >= 0) { name = t.Substring(i + 1); t = t.Substring(0, i); }
            if (t.Length != 0 && !types.ContainsKey(t)) throw new ArgumentException("unknown type: " + t);
            result[k] = new TypeName(t, name);
        }
        return result;
    }

    /// <summary>
    /// Returns the current callback for the specified <paramref name="typenames"/>, if any (JS
    /// <c>dispatch.on(typenames)</c>). If multiple typenames are specified, the first matching callback is
    /// returned. Returns <c>null</c> (JS <c>undefined</c>) when there is none. A <c>null</c> typenames is coerced to
    /// <c>"null"</c>.
    /// </summary>
    public DispatchCallback? On(string? typenames)
    {
        var _ = this._;
        var T = ParseTypenames(typenames ?? "null", _);
        for (int i = 0, n = T.Length; i < n; ++i)
        {
            string t = T[i].Type;
            if (t.Length != 0)
            {
                var c = Get(_[t], T[i].Name);
                if (c != null) return c;
            }
        }
        return null;
    }

    /// <summary>
    /// Adds, removes or replaces the <paramref name="callback"/> for the specified <paramref name="typenames"/>
    /// (JS <c>dispatch.on(typenames, callback)</c>). The typenames is a string such as <c>start</c> or
    /// <c>end.foo</c>; the type may be followed by a period and a name, allowing several callbacks per type.
    /// Multiple typenames are separated by whitespace (<c>"start end"</c>, <c>"start.foo start.bar"</c>). If a
    /// callback was already registered for the given typename, it is removed before the new one is added.
    /// A <c>null</c> callback removes the callback; <c>on(".foo", null)</c> removes every callback named
    /// <c>foo</c>. Returns this dispatch.
    /// </summary>
    [OverloadResolutionPriority(1)]
    public Dispatch On(string? typenames, DispatchCallback? callback)
    {
        var _ = this._;
        var T = ParseTypenames(typenames ?? "null", _);
        for (int i = 0, n = T.Length; i < n; ++i)
        {
            string t = T[i].Type;
            if (t.Length != 0) _[t] = Set(_[t], T[i].Name, callback);
            else if (callback == null)
                foreach (var key in _.Keys.ToArray()) _[key] = Set(_[key], T[i].Name, null);
        }
        return this;
    }

    /// <summary>
    /// Registers a callback that ignores <c>this</c> and the arguments. The same <see cref="Action"/> instance
    /// always maps to the same <see cref="DispatchCallback"/> (see <see cref="Wrap"/>).
    /// </summary>
    public Dispatch On(string? typenames, Action callback) => On(typenames, Wrap(callback));

    /// <summary>
    /// Registers a callback that ignores <c>this</c> and the arguments (e.g. an expression lambda such as
    /// <c>() =&gt; ++count</c>, whose natural type is <c>Func&lt;int&gt;</c>). The return value is discarded.
    /// </summary>
    public Dispatch On<TResult>(string? typenames, Func<TResult> callback) => On(typenames, Wrap(callback));

    /// <summary>
    /// Dynamically typed form of <see cref="On(string?, DispatchCallback?)"/>, mirroring JS: <c>null</c> removes,
    /// any delegate registers (see <see cref="Wrap"/>), anything else throws
    /// <see cref="ArgumentException"/> <c>"invalid callback: …"</c>.
    /// </summary>
    [OverloadResolutionPriority(-1)]
    public Dispatch On(string? typenames, object? callback)
    {
        if (callback == null) return On(typenames, (DispatchCallback?)null);
        if (callback is Delegate d && TryWrap(d, out var cb)) return On(typenames, cb);
        // As in JS, typenames are parsed (and may throw "unknown type") before the callback is rejected.
        ParseTypenames(typenames ?? "null", _);
        throw new ArgumentException("invalid callback: " + DispatchJs.ToJsString(callback));
    }

    /// <summary>
    /// Returns the <see cref="DispatchCallback"/> used when a plain delegate is registered: a
    /// <see cref="DispatchCallback"/> is returned as is; any other delegate is wrapped once and cached (so
    /// <c>dispatch.On(type) == Dispatch.Wrap(action)</c> after <c>dispatch.On(type, action)</c>). The wrapper calls
    /// it like JS calls a function: parameter <c>i</c> receives <c>args[i]</c> (default value when missing, extra
    /// arguments ignored), the <c>this</c> context is not available and the return value is ignored. Use a
    /// <see cref="DispatchCallback"/> to receive <c>this</c>.
    /// </summary>
    public static DispatchCallback Wrap(Delegate callback)
    {
        ArgumentNullException.ThrowIfNull(callback);
        if (TryWrap(callback, out var cb)) return cb;
        throw new ArgumentException("invalid callback: " + DispatchJs.ToJsString(callback));
    }

    private static bool TryWrap(Delegate d, out DispatchCallback cb)
    {
        if (d is DispatchCallback dc) { cb = dc; return true; }
        if (Wrappers.TryGetValue(d, out var cached)) { cb = cached; return true; }
        DispatchCallback w;
        if (d is Action a) w = (_, _) => a();
        else
        {
            // Like a JS function called with fewer/more arguments than it declares: parameter i receives args[i],
            // missing ones receive their default value, extra arguments are ignored. The return value is ignored.
            var ps = d.Method.GetParameters();
            var types = new Type[ps.Length];
            for (int i = 0; i < ps.Length; ++i) types[i] = ps[i].ParameterType;
            w = (_, args) =>
            {
                var call = new object?[types.Length];
                for (int i = 0; i < types.Length; ++i)
                    call[i] = i < args.Length ? args[i] : types[i].IsValueType ? Activator.CreateInstance(types[i]) : null;
                try { d.DynamicInvoke(call); }
                catch (System.Reflection.TargetInvocationException e) when (e.InnerException != null)
                {
                    System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerException).Throw();
                }
            };
        }
        cb = Wrappers.GetValue(d, _ => w);
        return true;
    }

    /// <summary>
    /// Returns a copy of this dispatch object. Changes to this dispatch do not affect the returned copy and vice
    /// versa.
    /// </summary>
    public Dispatch Copy()
    {
        var copy = new Dictionary<string, List<DispatchEntry>>();
        foreach (var (t, list) in _) copy[t] = new List<DispatchEntry>(list);
        return new Dispatch(copy);
    }

    /// <summary>
    /// Like JS <c>function.call</c>, invokes each registered callback for the specified <paramref name="type"/>,
    /// passing the callback the specified <paramref name="args"/>, with <paramref name="that"/> as the <c>this</c>
    /// context. Throws <see cref="ArgumentException"/> <c>"unknown type: …"</c> for an unknown type.
    /// </summary>
    public void Call(string type, object? that = null, params object?[] args)
    {
        if (!_.TryGetValue(type, out var t)) throw new ArgumentException("unknown type: " + type);
        for (int i = 0, n = t.Count; i < n; ++i) Invoke(t[i].Value, that, args);
    }

    /// <summary>
    /// Like JS <c>function.apply</c>, invokes each registered callback for the specified <paramref name="type"/>,
    /// passing the callback the specified <paramref name="args"/> (null means no arguments), with
    /// <paramref name="that"/> as the <c>this</c> context.
    /// </summary>
    public void Apply(string type, object? that = null, IReadOnlyList<object?>? args = null)
    {
        if (!_.TryGetValue(type, out var t)) throw new ArgumentException("unknown type: " + type);
        object?[] a = args == null ? [] : args as object?[] ?? args.ToArray();
        for (int i = 0, n = t.Count; i < n; ++i) Invoke(t[i].Value, that, a);
    }

    private static void Invoke(DispatchCallback callback, object? that, object?[] args) =>
        callback(that, args.Length == 0 ? args : (object?[])args.Clone());

    private static DispatchCallback? Get(List<DispatchEntry> type, string name)
    {
        for (int i = 0, n = type.Count; i < n; ++i)
        {
            var c = type[i];
            if (c.Name == name) return c.Value;
        }
        return null;
    }

    private static List<DispatchEntry> Set(List<DispatchEntry> type, string name, DispatchCallback? callback)
    {
        for (int i = 0, n = type.Count; i < n; ++i)
        {
            if (type[i].Name == name)
            {
                // Replace in place with noop so an in-progress Call over the old list won't invoke it, then
                // continue with a new list (JS: type[i] = noop, type = type.slice(0, i).concat(type.slice(i + 1))).
                type[i] = Noop;
                var next = new List<DispatchEntry>(n - 1);
                for (int j = 0; j < n; ++j) if (j != i) next.Add(type[j]);
                type = next;
                break;
            }
        }
        if (callback != null) type.Add(new DispatchEntry(name, callback));
        return type;
    }
}

/// <summary>JS-semantics helpers private to the dispatch module.</summary>
internal static class DispatchJs
{
    // Own and inherited properties of a plain JS object literal ({}), which make `t in _` true.
    private static readonly HashSet<string> ObjectPrototypeKeys =
    [
        "__proto__", "constructor", "hasOwnProperty", "isPrototypeOf", "propertyIsEnumerable", "toLocaleString",
        "toString", "valueOf", "__defineGetter__", "__defineSetter__", "__lookupGetter__", "__lookupSetter__",
    ];

    public static bool IsObjectPrototypeKey(string t) => ObjectPrototypeKeys.Contains(t);

    /// <summary>JS <c>\s</c> / <c>String.prototype.trim</c> whitespace (WhiteSpace + LineTerminator).</summary>
    public static bool IsJsSpace(char c) => (int)c switch
    {
        0x09 or 0x0A or 0x0B or 0x0C or 0x0D or 0x20 or 0xA0 or 0x1680 or 0x2028 or 0x2029 or 0x202F or 0x205F
            or 0x3000 or 0xFEFF => true,
        >= 0x2000 and <= 0x200A => true,
        _ => false,
    };

    /// <summary>JS <c>/[\s.]/.test(t)</c>.</summary>
    public static bool HasSpaceOrDot(string t)
    {
        foreach (char c in t) if (c == '.' || IsJsSpace(c)) return true;
        return false;
    }

    /// <summary>JS <c>String.prototype.trim</c>.</summary>
    public static string Trim(string s)
    {
        int start = 0, end = s.Length;
        while (start < end && IsJsSpace(s[start])) ++start;
        while (end > start && IsJsSpace(s[end - 1])) --end;
        return s.Substring(start, end - start);
    }

    /// <summary>JS <c>s.split(/^|\s+/)</c> (the <c>^</c> alternative never splits; an empty string yields <c>[""]</c>).</summary>
    public static string[] SplitOnSpaces(string s)
    {
        var parts = new List<string>();
        int i = 0, start = 0, n = s.Length;
        while (i < n)
        {
            if (IsJsSpace(s[i]))
            {
                int j = i;
                while (j < n && IsJsSpace(s[j])) ++j;
                parts.Add(s.Substring(start, i - start));
                start = i = j;
            }
            else ++i;
        }
        parts.Add(s.Substring(start));
        return parts.ToArray();
    }

    /// <summary>Approximates JS <c>String(value)</c> for error messages.</summary>
    public static string ToJsString(object value) => value switch
    {
        string s => s,
        bool b => b ? "true" : "false",
        double d => NumberToString(d),
        float f => NumberToString(f),
        IFormattable f => f.ToString(null, CultureInfo.InvariantCulture),
        Delegate => "function",
        System.Collections.IEnumerable e when value is not string =>
            string.Join(",", e.Cast<object?>().Select(x => x == null ? "" : ToJsString(x))),
        _ => "[object Object]",
    };

    private static string NumberToString(double d)
    {
        if (double.IsNaN(d)) return "NaN";
        if (double.IsPositiveInfinity(d)) return "Infinity";
        if (double.IsNegativeInfinity(d)) return "-Infinity";
        if (d == 0) return "0";
        // Shortest round-trip digits, with JS exponent spelling; only used in error messages.
        string r = d.ToString("R", CultureInfo.InvariantCulture);
        int e = r.IndexOf('E');
        if (e < 0) return r;
        string exp = r.Substring(e + 2).TrimStart('0');
        return r.Substring(0, e) + "e" + r[e + 1] + (exp.Length == 0 ? "0" : exp);
    }
}
