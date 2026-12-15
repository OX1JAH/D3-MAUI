namespace D3Net.Maui;

/// <summary>A function that describes an element's datum for a tooltip (null: no tooltip for it).</summary>
public delegate TooltipContent? TooltipProvider(DomElement element, object? datum);

/// <summary>
/// Element-mode tooltips from D3 code: attach a provider to marks the way D3 binds data. The provider is stored on
/// each element (property <see cref="PropertyName"/>, next to <c>__data__</c>); when the pointer is over an element,
/// the view walks up from the hit element to the first one with a provider and calls it with that element's datum.
/// <code>
/// svg.SelectAll("rect").Data(rows).Join("rect")
///    .Attr(...)
///    .Tooltip((Row r) => TooltipContent.Create(r.Month).Row("Spent", r.Amount, "$,.0f", "var(--accent)"));
/// </code>
/// </summary>
public static class TooltipSelectionExtensions
{
    /// <summary>The element property holding the provider.</summary>
    public const string PropertyName = "__tooltip";

    /// <summary>Sets a typed provider on every element of <paramref name="selection"/> (null removes it).</summary>
    public static Selection Tooltip<T>(this Selection selection, Func<T, TooltipContent?>? provider)
    {
        ArgumentNullException.ThrowIfNull(selection);
        return selection.Tooltip(provider is null ? null : (TooltipProvider)((_, d) => d is T t ? provider(t) : null));
    }

    /// <summary>Sets a plain-text tooltip (one line) on every element.</summary>
    public static Selection TooltipText<T>(this Selection selection, Func<T, string?> text)
    {
        ArgumentNullException.ThrowIfNull(text);
        return selection.Tooltip<T>(d => text(d) is { } s ? TooltipContent.Text(s, d) : null);
    }

    /// <summary>Sets a provider that also receives the element (null removes it).</summary>
    public static Selection Tooltip(this Selection selection, TooltipProvider? provider)
    {
        ArgumentNullException.ThrowIfNull(selection);
        return selection.Each((node, _, _, _) =>
        {
            if (provider is null) node.DeleteProperty(PropertyName);
            else node.SetProperty(PropertyName, provider);
        });
    }

    /// <summary>The provider on <paramref name="element"/> itself, or null.</summary>
    public static TooltipProvider? GetTooltipProvider(DomElement element)
    {
        ArgumentNullException.ThrowIfNull(element);
        return element.HasProperty(PropertyName) ? element.GetProperty(PropertyName) as TooltipProvider : null;
    }

    /// <summary>The nearest element from <paramref name="element"/> up (itself included) that has a provider, or null.</summary>
    public static DomElement? FindTooltipOwner(DomElement? element)
    {
        for (var e = element; e != null; e = e.ParentElement)
            if (GetTooltipProvider(e) is not null) return e;
        return null;
    }
}
