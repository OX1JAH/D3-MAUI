// Port of d3-format/src/defaultLocale.js
namespace D3Net;

/// <summary>Holds the default format locale (the JS module-level <c>locale</c>, <c>format</c> and <c>formatPrefix</c>).</summary>
internal static class FormatDefaultLocaleState
{
    private static FormatLocale? locale;

    /// <summary>The current default locale; initialized to U.S. English on first use, as in JS.</summary>
    public static FormatLocale Locale
    {
        get
        {
            var l = Volatile.Read(ref locale);
            if (l is null)
            {
                l = new FormatLocale(new FormatLocaleDefinition
                {
                    Thousands = ",",
                    Grouping = [3],
                    Currency = ["$", ""],
                });
                l = Interlocked.CompareExchange(ref locale, l, null) ?? l;
            }
            return l;
        }
        set => Volatile.Write(ref locale, value);
    }
}

public static partial class D3
{
    /// <summary>
    /// Equivalent to <see cref="FormatLocale(FormatLocaleDefinition)"/>, except it also redefines <see cref="Format(string)"/>
    /// and <see cref="FormatPrefix(string, double)"/> to the new locale's format and formatPrefix. If you do not set a
    /// default locale, it defaults to U.S. English.
    /// </summary>
    public static D3Net.FormatLocale FormatDefaultLocale(FormatLocaleDefinition definition)
    {
        var locale = new D3Net.FormatLocale(definition);
        FormatDefaultLocaleState.Locale = locale;
        return locale;
    }

    /// <summary>
    /// Returns a new format function for the given string specifier, using the default locale. An alias for
    /// <c>locale.Format</c> on the default locale.
    /// </summary>
    public static NumberFormat Format(string specifier) => FormatDefaultLocaleState.Locale.Format(specifier);

    /// <summary>As <see cref="Format(string)"/>, for a specifier object (stringified and parsed again, as in JS).</summary>
    public static NumberFormat Format(D3Net.FormatSpecifier specifier) => FormatDefaultLocaleState.Locale.Format(specifier);

    /// <summary>
    /// Returns a format function that converts values to the units of the SI prefix appropriate for the reference
    /// value, then formats them in fixed point notation, using the default locale.
    /// </summary>
    public static NumberFormat FormatPrefix(string specifier, double value) => FormatDefaultLocaleState.Locale.FormatPrefix(specifier, value);

    /// <summary>As <see cref="FormatPrefix(string, double)"/>, for a specifier object.</summary>
    public static NumberFormat FormatPrefix(D3Net.FormatSpecifier specifier, double value) => FormatDefaultLocaleState.Locale.FormatPrefix(specifier, value);
}
