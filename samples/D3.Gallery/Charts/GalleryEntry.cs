using System;
using Microsoft.Maui.Controls;

namespace D3Gallery.Charts;

/// <summary>One chart in the gallery: <see cref="Create"/> returns a ready view that already shows its data;
/// <see cref="Update"/> (optional) feeds that view new data.</summary>
public sealed record GalleryEntry(string Id, string Title, string Group, string Description, Func<View> Create, Action<View>? Update = null);
