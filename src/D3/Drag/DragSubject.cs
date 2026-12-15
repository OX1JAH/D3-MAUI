// d3-drag port support (no JS file): the shape of a drag subject. In JS a subject is any object; drag.js reads
// subject.x and subject.y once at gesture start (dx = s.x - p[0] || 0) and listeners typically write them back.
using System.Collections;
using System.Collections.Concurrent;
using System.Reflection;

namespace D3Net;

/// <summary>
/// A drag subject with a position (the JS duck type <c>{x, y}</c>). Implement it on data classes for the fastest
/// path; it is optional (see <see cref="DragBehavior.Subject(object)"/> for the other shapes that work).
/// </summary>
public interface IDragSubject
{
    /// <summary>The subject's x-position (JS <c>subject.x</c>).</summary>
    double X { get; set; }

    /// <summary>The subject's y-position (JS <c>subject.y</c>).</summary>
    double Y { get; set; }
}

/// <summary>
/// The default subject created when the dragged element has no datum (JS <c>{x: event.x, y: event.y}</c>): the
/// pointer position in the container's coordinate system at gesture start. Listeners may mutate it.
/// </summary>
public sealed class DragSubject : IDragSubject
{
    /// <summary>Creates a subject at (<paramref name="x"/>, <paramref name="y"/>).</summary>
    public DragSubject(double x, double y)
    {
        X = x;
        Y = y;
    }

    /// <inheritdoc/>
    public double X { get; set; }

    /// <inheritdoc/>
    public double Y { get; set; }

    /// <inheritdoc/>
    public override string ToString() => "{x: " + Js.NumberToString(X) + ", y: " + Js.NumberToString(Y) + "}";
}

/// <summary>
/// JS property reads <c>subject.x</c> / <c>subject.y</c> on an arbitrary subject object, coerced like JS numeric
/// subtraction (internal). In order: <see cref="IDragSubject"/>; a JS-object stand-in (<see cref="DomEventTarget"/>
/// property bag, <c>IDictionary&lt;string, object?&gt;</c>, <c>IDictionary</c>) with key <c>"x"</c>; a public instance
/// property or field named <c>X</c> or <c>x</c> (reflection, cached per type — so e.g. d3-force's <c>ForceNode</c>
/// works as a subject without an adapter). A missing member or a null value is JS undefined (NaN).
/// </summary>
internal static class DragSubjects
{
    private static readonly ConcurrentDictionary<(Type, string), Func<object, object?>?> Readers = new();

    public static double X(object s) => s is IDragSubject p ? p.X : Read(s, "x", "X");

    public static double Y(object s) => s is IDragSubject p ? p.Y : Read(s, "y", "Y");

    private static double Read(object s, string js, string cs)
    {
        object? value;
        switch (s)
        {
            case DomEventTarget t: value = t.GetProperty(js); break;
            case IDictionary<string, object?> d: value = d.TryGetValue(js, out var v) ? v : null; break;
            case IReadOnlyDictionary<string, object?> d: value = d.TryGetValue(js, out var v2) ? v2 : null; break;
            case IDictionary d: value = d.Contains(js) ? d[js] : null; break;
            default:
                var reader = Readers.GetOrAdd((s.GetType(), js), static (key, cs) => Reader(key.Item1, key.Item2, cs), cs);
                value = reader?.Invoke(s);
                break;
        }
        return value is null ? double.NaN : Js.ToNumber(value);
    }

    private static Func<object, object?>? Reader(Type type, string js, string cs)
    {
        const BindingFlags flags = BindingFlags.Public | BindingFlags.Instance;
        foreach (var name in new[] { cs, js })
        {
            var property = type.GetProperty(name, flags);
            if (property != null && property.CanRead && property.GetIndexParameters().Length == 0) return property.GetValue;
            var field = type.GetField(name, flags);
            if (field != null) return field.GetValue;
        }
        return null;
    }
}
