// Part of the C# element tree (src/D3/Dom) — the JS property ↔ attribute/state mapping of HTML elements that
// selection.property() commonly touches (HTML §2.6.1 reflection, §4.10 form control state: value/checked/selected).
namespace D3Net;

/// <summary>
/// Maps JS properties of HTML elements to attributes or form state, so <c>selection.property("checked", true)</c>
/// and friends behave as in a browser. Only a pragmatic subset is mapped (see <see cref="Reflected"/> and
/// <see cref="BooleanReflected"/>, plus <c>value</c>, <c>checked</c>, <c>selected</c>, <c>defaultValue</c>,
/// <c>defaultChecked</c>); every other name falls through to the expando bag.
/// </summary>
internal static class DomElementProperties
{
    /// <summary>String properties that reflect an attribute of the same (or given) name on HTML elements.</summary>
    public static readonly IReadOnlyDictionary<string, string> Reflected = new Dictionary<string, string>
    {
        ["title"] = "title", ["lang"] = "lang", ["dir"] = "dir", ["name"] = "name", ["type"] = "type",
        ["href"] = "href", ["src"] = "src", ["alt"] = "alt", ["placeholder"] = "placeholder", ["htmlFor"] = "for",
        ["rel"] = "rel", ["target"] = "target", ["accessKey"] = "accesskey", ["min"] = "min", ["max"] = "max",
        ["step"] = "step", ["pattern"] = "pattern", ["label"] = "label",
    };

    /// <summary>Boolean properties that reflect the presence of an attribute on HTML elements.</summary>
    public static readonly IReadOnlyDictionary<string, string> BooleanReflected = new Dictionary<string, string>
    {
        ["disabled"] = "disabled", ["hidden"] = "hidden", ["required"] = "required", ["readOnly"] = "readonly",
        ["multiple"] = "multiple", ["autofocus"] = "autofocus", ["open"] = "open", ["defaultChecked"] = "checked",
        ["defaultSelected"] = "selected",
    };

    private static bool IsHtml(DomElement e) => e.NamespaceURI == DomNamespaces.Xhtml;

    private static bool HasValue(DomElement e) => IsHtml(e) && e.LocalName is "input" or "option" or "button"
        or "textarea" or "select" or "param" or "data" or "output" or "li" or "meter" or "progress";

    private static bool HasChecked(DomElement e) => IsHtml(e) && e.LocalName == "input";
    private static bool HasSelected(DomElement e) => IsHtml(e) && e.LocalName == "option";

    private const string StateValue = "[[value]]", StateChecked = "[[checked]]", StateSelected = "[[selected]]";

    private static object? State(DomElement e, string key) => e.ReadState(key, out var v) ? v : null;

    public static bool Has(DomElement e, string name) =>
        (IsHtml(e) && (Reflected.ContainsKey(name) || BooleanReflected.ContainsKey(name)))
        || (name is "value" or "defaultValue" && HasValue(e))
        || (name == "checked" && HasChecked(e))
        || (name == "selected" && HasSelected(e));

    public static bool TryGet(DomElement e, string name, out object? value)
    {
        value = null;
        if (!Has(e, name)) return false;
        switch (name)
        {
            case "value":
                if (e.ReadState(StateValue, out var v)) { value = v; return true; }
                value = e.LocalName switch
                {
                    "textarea" => e.TextContent ?? "",
                    "option" => e.GetAttribute("value") ?? (e.TextContent ?? "").Trim(),
                    "select" => SelectValue(e),
                    "li" or "meter" or "progress" => Js.ToNumber(e.GetAttribute("value") ?? "0"),
                    _ => e.GetAttribute("value") ?? "",
                };
                return true;
            case "defaultValue":
                value = e.LocalName == "textarea" ? e.TextContent ?? "" : e.GetAttribute("value") ?? "";
                return true;
            case "checked":
                value = e.ReadState(StateChecked, out var c) ? c : e.HasAttribute("checked");
                return true;
            case "selected":
                value = e.ReadState(StateSelected, out var s) ? s : e.HasAttribute("selected");
                return true;
        }
        if (BooleanReflected.TryGetValue(name, out var battr)) { value = e.HasAttribute(battr); return true; }
        if (Reflected.TryGetValue(name, out var attr)) { value = e.GetAttribute(attr) ?? ""; return true; }
        return false;
    }

    private static string SelectValue(DomElement select)
    {
        foreach (var o in select.DescendantElements())
            if (o.LocalName == "option" && Js.Truthy(TryGet(o, "selected", out var s) ? s : null))
                return (string)(TryGet(o, "value", out var v) ? v ?? "" : "");
        var first = select.DescendantElements().FirstOrDefault(o => o.LocalName == "option");
        return first != null && TryGet(first, "value", out var fv) ? (string)(fv ?? "") : "";
    }

    public static bool TrySet(DomElement e, string name, object? value)
    {
        if (!Has(e, name)) return false;
        switch (name)
        {
            case "value":
                if (e.LocalName is "li" or "meter" or "progress") { e.SetAttribute("value", Js.ToJsString(value)); return true; }
                if (e.LocalName is "option" or "button" or "param" or "data" or "output") { e.SetAttribute("value", value is null ? "" : Js.ToJsString(value)); return true; }
                e.WriteState(StateValue, value is null ? "" : Js.ToJsString(value));
                return true;
            case "defaultValue":
                if (e.LocalName == "textarea") e.TextContent = Js.ToJsString(value);
                else e.SetAttribute("value", Js.ToJsString(value));
                return true;
            case "checked":
                e.WriteState(StateChecked, Js.Truthy(value));
                return true;
            case "selected":
                e.WriteState(StateSelected, Js.Truthy(value));
                return true;
        }
        if (BooleanReflected.TryGetValue(name, out var battr))
        {
            if (Js.Truthy(value)) e.SetAttribute(battr, ""); else e.RemoveAttribute(battr);
            return true;
        }
        if (Reflected.TryGetValue(name, out var attr)) { e.SetAttribute(attr, Js.ToJsString(value)); return true; }
        return false;
    }

    /// <summary>Deleting a built-in property is a no-op in JS (the accessor lives on the prototype).</summary>
    public static bool Delete(DomElement e, string name) => true;
}
