// Generated from d3-time-format/locale/*.json by gen-locale-data.mjs (same folder) — do not edit by hand.
namespace D3Net;

/// <summary>
/// The locale definitions shipped with d3-time-format (the JSON files in <c>d3-time-format/locale/</c>, e.g.
/// "fr-FR"), built into the library. Use <c>D3.TimeFormatLocale(TimeFormatLocaleDefinitions.Get("fr-FR"))</c>. The
/// JSON originals are in <c>src/D3/TimeFormat/locale/</c> and can also be loaded with
/// <see cref="TimeFormatLocaleDefinition.FromJson(string)"/>.
/// </summary>
public static class TimeFormatLocaleDefinitions
{
    private static readonly Dictionary<string, Func<TimeFormatLocaleDefinition>> Table = new(StringComparer.Ordinal)
    {
        ["ar-EG"] = () => new TimeFormatLocaleDefinition
        {
            DateTime = "%x, %X",
            Date = "%-d/%-m/%Y",
            Time = "%-I:%M:%S %p",
            Periods = new string[] { "\u0635", "\u0645" },
            Days = new string[] { "\u0627\u0644\u0623\u062d\u062f", "\u0627\u0644\u0625\u062b\u0646\u064a\u0646", "\u0627\u0644\u062b\u0644\u0627\u062b\u0627\u0621", "\u0627\u0644\u0623\u0631\u0628\u0639\u0627\u0621", "\u0627\u0644\u062e\u0645\u064a\u0633", "\u0627\u0644\u062c\u0645\u0639\u0629", "\u0627\u0644\u0633\u0628\u062a" },
            ShortDays = new string[] { "\u0623\u062d\u062f", "\u0625\u062b\u0646\u064a\u0646", "\u062b\u0644\u0627\u062b\u0627\u0621", "\u0623\u0631\u0628\u0639\u0627\u0621", "\u062e\u0645\u064a\u0633", "\u062c\u0645\u0639\u0629", "\u0633\u0628\u062a" },
            Months = new string[] { "\u064a\u0646\u0627\u064a\u0631", "\u0641\u0628\u0631\u0627\u064a\u0631", "\u0645\u0627\u0631\u0633", "\u0623\u0628\u0631\u064a\u0644", "\u0645\u0627\u064a\u0648", "\u064a\u0648\u0646\u064a\u0648", "\u064a\u0648\u0644\u064a\u0648", "\u0623\u063a\u0633\u0637\u0633", "\u0633\u0628\u062a\u0645\u0628\u0631", "\u0623\u0643\u062a\u0648\u0628\u0631", "\u0646\u0648\u0641\u0645\u0628\u0631", "\u062f\u064a\u0633\u0645\u0628\u0631" },
            ShortMonths = new string[] { "\u064a\u0646\u0627\u064a\u0631", "\u0641\u0628\u0631\u0627\u064a\u0631", "\u0645\u0627\u0631\u0633", "\u0623\u0628\u0631\u064a\u0644", "\u0645\u0627\u064a\u0648", "\u064a\u0648\u0646\u064a\u0648", "\u064a\u0648\u0644\u064a\u0648", "\u0623\u063a\u0633\u0637\u0633", "\u0633\u0628\u062a\u0645\u0628\u0631", "\u0623\u0643\u062a\u0648\u0628\u0631", "\u0646\u0648\u0641\u0645\u0628\u0631", "\u062f\u064a\u0633\u0645\u0628\u0631" },
        },
        ["ar-SY"] = () => new TimeFormatLocaleDefinition
        {
            DateTime = "%x, %X",
            Date = "%-d/%-m/%Y",
            Time = "%-I:%M:%S %p",
            Periods = new string[] { "\u0635", "\u0645" },
            Days = new string[] { "\u0627\u0644\u0623\u062d\u062f", "\u0627\u0644\u0625\u062b\u0646\u064a\u0646", "\u0627\u0644\u062b\u0644\u0627\u062b\u0627\u0621", "\u0627\u0644\u0623\u0631\u0628\u0639\u0627\u0621", "\u0627\u0644\u062e\u0645\u064a\u0633", "\u0627\u0644\u062c\u0645\u0639\u0629", "\u0627\u0644\u0633\u0628\u062a" },
            ShortDays = new string[] { "\u0623\u062d\u062f", "\u0625\u062b\u0646\u064a\u0646", "\u062b\u0644\u0627\u062b\u0627\u0621", "\u0623\u0631\u0628\u0639\u0627\u0621", "\u062e\u0645\u064a\u0633", "\u062c\u0645\u0639\u0629", "\u0633\u0628\u062a" },
            Months = new string[] { "\u0643\u0627\u0646\u0648\u0646 \u0627\u0644\u062b\u0627\u0646\u064a", "\u0634\u0628\u0627\u0637", "\u0622\u0630\u0627\u0631", "\u0646\u064a\u0633\u0627\u0646", "\u0623\u064a\u0627\u0631", "\u062d\u0632\u064a\u0631\u0627\u0646", "\u062a\u0645\u0648\u0632", "\u0622\u0628", "\u0623\u064a\u0644\u0648\u0644", "\u062a\u0634\u0631\u064a\u0646 \u0627\u0644\u0623\u0648\u0644", "\u062a\u0634\u0631\u064a\u0646 \u0627\u0644\u062b\u0627\u0646\u064a", "\u0643\u0627\u0646\u0648\u0646 \u0627\u0644\u0623\u0648\u0644" },
            ShortMonths = new string[] { "\u0643\u0662", "\u0634\u0628\u0627\u0637", "\u0622\u0630\u0627\u0631", "\u0646\u064a\u0633\u0627\u0646", "\u0623\u064a\u0627\u0631", "\u062d\u0632\u064a\u0631\u0627\u0646", "\u062a\u0645\u0648\u0632", "\u0622\u0628", "\u0623\u064a\u0644\u0648\u0644", "\u062a\u0661", "\u062a\u0662", "\u0643\u0661" },
        },
        ["ca-ES"] = () => new TimeFormatLocaleDefinition
        {
            DateTime = "%A, %e de %B de %Y, %X",
            Date = "%d/%m/%Y",
            Time = "%H:%M:%S",
            Periods = new string[] { "AM", "PM" },
            Days = new string[] { "diumenge", "dilluns", "dimarts", "dimecres", "dijous", "divendres", "dissabte" },
            ShortDays = new string[] { "dg.", "dl.", "dt.", "dc.", "dj.", "dv.", "ds." },
            Months = new string[] { "gener", "febrer", "mar\u00e7", "abril", "maig", "juny", "juliol", "agost", "setembre", "octubre", "novembre", "desembre" },
            ShortMonths = new string[] { "gen.", "febr.", "mar\u00e7", "abr.", "maig", "juny", "jul.", "ag.", "set.", "oct.", "nov.", "des." },
        },
        ["cs-CZ"] = () => new TimeFormatLocaleDefinition
        {
            DateTime = "%A,%e.%B %Y, %X",
            Date = "%-d.%-m.%Y",
            Time = "%H:%M:%S",
            Periods = new string[] { "AM", "PM" },
            Days = new string[] { "ned\u011ble", "pond\u011bl\u00ed", "\u00fater\u00fd", "st\u0159eda", "\u010dvrtek", "p\u00e1tek", "sobota" },
            ShortDays = new string[] { "ne.", "po.", "\u00fat.", "st.", "\u010dt.", "p\u00e1.", "so." },
            Months = new string[] { "leden", "\u00fanor", "b\u0159ezen", "duben", "kv\u011bten", "\u010derven", "\u010dervenec", "srpen", "z\u00e1\u0159\u00ed", "\u0159\u00edjen", "listopad", "prosinec" },
            ShortMonths = new string[] { "led", "\u00fano", "b\u0159ez", "dub", "kv\u011b", "\u010der", "\u010derv", "srp", "z\u00e1\u0159", "\u0159\u00edj", "list", "pros" },
        },
        ["da-DK"] = () => new TimeFormatLocaleDefinition
        {
            DateTime = "%A den %d %B %Y %X",
            Date = "%d-%m-%Y",
            Time = "%H:%M:%S",
            Periods = new string[] { "AM", "PM" },
            Days = new string[] { "s\u00f8ndag", "mandag", "tirsdag", "onsdag", "torsdag", "fredag", "l\u00f8rdag" },
            ShortDays = new string[] { "s\u00f8n", "man", "tir", "ons", "tor", "fre", "l\u00f8r" },
            Months = new string[] { "januar", "februar", "marts", "april", "maj", "juni", "juli", "august", "september", "oktober", "november", "december" },
            ShortMonths = new string[] { "jan", "feb", "mar", "apr", "maj", "jun", "jul", "aug", "sep", "okt", "nov", "dec" },
        },
        ["de-CH"] = () => new TimeFormatLocaleDefinition
        {
            DateTime = "%A, der %e. %B %Y, %X",
            Date = "%d.%m.%Y",
            Time = "%H:%M:%S",
            Periods = new string[] { "AM", "PM" },
            Days = new string[] { "Sonntag", "Montag", "Dienstag", "Mittwoch", "Donnerstag", "Freitag", "Samstag" },
            ShortDays = new string[] { "So", "Mo", "Di", "Mi", "Do", "Fr", "Sa" },
            Months = new string[] { "Januar", "Februar", "M\u00e4rz", "April", "Mai", "Juni", "Juli", "August", "September", "Oktober", "November", "Dezember" },
            ShortMonths = new string[] { "Jan", "Feb", "Mrz", "Apr", "Mai", "Jun", "Jul", "Aug", "Sep", "Okt", "Nov", "Dez" },
        },
        ["de-DE"] = () => new TimeFormatLocaleDefinition
        {
            DateTime = "%A, der %e. %B %Y, %X",
            Date = "%d.%m.%Y",
            Time = "%H:%M:%S",
            Periods = new string[] { "AM", "PM" },
            Days = new string[] { "Sonntag", "Montag", "Dienstag", "Mittwoch", "Donnerstag", "Freitag", "Samstag" },
            ShortDays = new string[] { "So", "Mo", "Di", "Mi", "Do", "Fr", "Sa" },
            Months = new string[] { "Januar", "Februar", "M\u00e4rz", "April", "Mai", "Juni", "Juli", "August", "September", "Oktober", "November", "Dezember" },
            ShortMonths = new string[] { "Jan", "Feb", "Mrz", "Apr", "Mai", "Jun", "Jul", "Aug", "Sep", "Okt", "Nov", "Dez" },
        },
        ["en-CA"] = () => new TimeFormatLocaleDefinition
        {
            DateTime = "%a %b %e %X %Y",
            Date = "%Y-%m-%d",
            Time = "%H:%M:%S",
            Periods = new string[] { "AM", "PM" },
            Days = new string[] { "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" },
            ShortDays = new string[] { "Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat" },
            Months = new string[] { "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December" },
            ShortMonths = new string[] { "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" },
        },
        ["en-GB"] = () => new TimeFormatLocaleDefinition
        {
            DateTime = "%a %e %b %X %Y",
            Date = "%d/%m/%Y",
            Time = "%H:%M:%S",
            Periods = new string[] { "AM", "PM" },
            Days = new string[] { "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" },
            ShortDays = new string[] { "Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat" },
            Months = new string[] { "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December" },
            ShortMonths = new string[] { "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" },
        },
        ["en-US"] = () => new TimeFormatLocaleDefinition
        {
            DateTime = "%x, %X",
            Date = "%-m/%-d/%Y",
            Time = "%-I:%M:%S %p",
            Periods = new string[] { "AM", "PM" },
            Days = new string[] { "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" },
            ShortDays = new string[] { "Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat" },
            Months = new string[] { "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December" },
            ShortMonths = new string[] { "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" },
        },
        ["es-ES"] = () => new TimeFormatLocaleDefinition
        {
            DateTime = "%A, %e de %B de %Y, %X",
            Date = "%d/%m/%Y",
            Time = "%H:%M:%S",
            Periods = new string[] { "AM", "PM" },
            Days = new string[] { "domingo", "lunes", "martes", "mi\u00e9rcoles", "jueves", "viernes", "s\u00e1bado" },
            ShortDays = new string[] { "dom", "lun", "mar", "mi\u00e9", "jue", "vie", "s\u00e1b" },
            Months = new string[] { "enero", "febrero", "marzo", "abril", "mayo", "junio", "julio", "agosto", "septiembre", "octubre", "noviembre", "diciembre" },
            ShortMonths = new string[] { "ene", "feb", "mar", "abr", "may", "jun", "jul", "ago", "sep", "oct", "nov", "dic" },
        },
        ["es-MX"] = () => new TimeFormatLocaleDefinition
        {
            DateTime = "%x, %X",
            Date = "%d/%m/%Y",
            Time = "%-I:%M:%S %p",
            Periods = new string[] { "AM", "PM" },
            Days = new string[] { "domingo", "lunes", "martes", "mi\u00e9rcoles", "jueves", "viernes", "s\u00e1bado" },
            ShortDays = new string[] { "dom", "lun", "mar", "mi\u00e9", "jue", "vie", "s\u00e1b" },
            Months = new string[] { "enero", "febrero", "marzo", "abril", "mayo", "junio", "julio", "agosto", "septiembre", "octubre", "noviembre", "diciembre" },
            ShortMonths = new string[] { "ene", "feb", "mar", "abr", "may", "jun", "jul", "ago", "sep", "oct", "nov", "dic" },
        },
        ["fa-IR"] = () => new TimeFormatLocaleDefinition
        {
            DateTime = "%x, %X",
            Date = "%-d/%-m/%Y",
            Time = "%-I:%M:%S %p",
            Periods = new string[] { "\u0635\u0628\u062d", "\u0639\u0635\u0631" },
            Days = new string[] { "\u06cc\u06a9\u0634\u0646\u0628\u0647", "\u062f\u0648\u0634\u0646\u0628\u0647", "\u0633\u0647 \u0634\u0646\u0628\u0647", "\u0686\u0647\u0627\u0631\u0634\u0646\u0628\u0647", "\u067e\u0646\u062c\u0634\u0646\u0628\u0647", "\u062c\u0645\u0639\u0647", "\u0634\u0646\u0628\u0647" },
            ShortDays = new string[] { "\u06cc\u06a9\u0634\u0646\u0628\u0647", "\u062f\u0648\u0634\u0646\u0628\u0647", "\u0633\u0647 \u0634\u0646\u0628\u0647", "\u0686\u0647\u0627\u0631\u0634\u0646\u0628\u0647", "\u067e\u0646\u062c\u0634\u0646\u0628\u0647", "\u062c\u0645\u0639\u0647", "\u0634\u0646\u0628\u0647" },
            Months = new string[] { "\u0698\u0627\u0646\u0648\u06cc\u0647", "\u0641\u0648\u0631\u06cc\u0647", "\u0645\u0627\u0631\u0633", "\u0622\u0648\u0631\u06cc\u0644", "\u0645\u0647", "\u0698\u0648\u0626\u0646", "\u0698\u0648\u0626\u06cc\u0647", "\u0627\u0648\u062a", "\u0633\u067e\u062a\u0627\u0645\u0628\u0631", "\u0627\u06a9\u062a\u0628\u0631", "\u0646\u0648\u0627\u0645\u0628\u0631", "\u062f\u0633\u0627\u0645\u0628\u0631" },
            ShortMonths = new string[] { "\u0698\u0627\u0646\u0648\u06cc\u0647", "\u0641\u0648\u0631\u06cc\u0647", "\u0645\u0627\u0631\u0633", "\u0622\u0648\u0631\u06cc\u0644", "\u0645\u0647", "\u0698\u0648\u0626\u0646", "\u0698\u0648\u0626\u06cc\u0647", "\u0627\u0648\u062a", "\u0633\u067e\u062a\u0627\u0645\u0628\u0631", "\u0627\u06a9\u062a\u0628\u0631", "\u0646\u0648\u0627\u0645\u0628\u0631", "\u062f\u0633\u0627\u0645\u0628\u0631" },
        },
        ["fi-FI"] = () => new TimeFormatLocaleDefinition
        {
            DateTime = "%A, %-d. %Bta %Y klo %X",
            Date = "%-d.%-m.%Y",
            Time = "%H:%M:%S",
            Periods = new string[] { "a.m.", "p.m." },
            Days = new string[] { "sunnuntai", "maanantai", "tiistai", "keskiviikko", "torstai", "perjantai", "lauantai" },
            ShortDays = new string[] { "Su", "Ma", "Ti", "Ke", "To", "Pe", "La" },
            Months = new string[] { "tammikuu", "helmikuu", "maaliskuu", "huhtikuu", "toukokuu", "kes\u00e4kuu", "hein\u00e4kuu", "elokuu", "syyskuu", "lokakuu", "marraskuu", "joulukuu" },
            ShortMonths = new string[] { "Tammi", "Helmi", "Maalis", "Huhti", "Touko", "Kes\u00e4", "Hein\u00e4", "Elo", "Syys", "Loka", "Marras", "Joulu" },
        },
        ["fr-CA"] = () => new TimeFormatLocaleDefinition
        {
            DateTime = "%a %e %b %Y %X",
            Date = "%Y-%m-%d",
            Time = "%H:%M:%S",
            Periods = new string[] { "", "" },
            Days = new string[] { "dimanche", "lundi", "mardi", "mercredi", "jeudi", "vendredi", "samedi" },
            ShortDays = new string[] { "dim", "lun", "mar", "mer", "jeu", "ven", "sam" },
            Months = new string[] { "janvier", "f\u00e9vrier", "mars", "avril", "mai", "juin", "juillet", "ao\u00fbt", "septembre", "octobre", "novembre", "d\u00e9cembre" },
            ShortMonths = new string[] { "jan", "f\u00e9v", "mar", "avr", "mai", "jui", "jul", "ao\u00fb", "sep", "oct", "nov", "d\u00e9c" },
        },
        ["fr-FR"] = () => new TimeFormatLocaleDefinition
        {
            DateTime = "%A %e %B %Y \u00e0 %X",
            Date = "%d/%m/%Y",
            Time = "%H:%M:%S",
            Periods = new string[] { "AM", "PM" },
            Days = new string[] { "dimanche", "lundi", "mardi", "mercredi", "jeudi", "vendredi", "samedi" },
            ShortDays = new string[] { "dim.", "lun.", "mar.", "mer.", "jeu.", "ven.", "sam." },
            Months = new string[] { "janvier", "f\u00e9vrier", "mars", "avril", "mai", "juin", "juillet", "ao\u00fbt", "septembre", "octobre", "novembre", "d\u00e9cembre" },
            ShortMonths = new string[] { "janv.", "f\u00e9vr.", "mars", "avr.", "mai", "juin", "juil.", "ao\u00fbt", "sept.", "oct.", "nov.", "d\u00e9c." },
        },
        ["he-IL"] = () => new TimeFormatLocaleDefinition
        {
            DateTime = "%A, %e \u05d1%B %Y %X",
            Date = "%d.%m.%Y",
            Time = "%H:%M:%S",
            Periods = new string[] { "AM", "PM" },
            Days = new string[] { "\u05e8\u05d0\u05e9\u05d5\u05df", "\u05e9\u05e0\u05d9", "\u05e9\u05dc\u05d9\u05e9\u05d9", "\u05e8\u05d1\u05d9\u05e2\u05d9", "\u05d7\u05de\u05d9\u05e9\u05d9", "\u05e9\u05d9\u05e9\u05d9", "\u05e9\u05d1\u05ea" },
            ShortDays = new string[] { "\u05d0\u05f3", "\u05d1\u05f3", "\u05d2\u05f3", "\u05d3\u05f3", "\u05d4\u05f3", "\u05d5\u05f3", "\u05e9\u05f3" },
            Months = new string[] { "\u05d9\u05e0\u05d5\u05d0\u05e8", "\u05e4\u05d1\u05e8\u05d5\u05d0\u05e8", "\u05de\u05e8\u05e5", "\u05d0\u05e4\u05e8\u05d9\u05dc", "\u05de\u05d0\u05d9", "\u05d9\u05d5\u05e0\u05d9", "\u05d9\u05d5\u05dc\u05d9", "\u05d0\u05d5\u05d2\u05d5\u05e1\u05d8", "\u05e1\u05e4\u05d8\u05de\u05d1\u05e8", "\u05d0\u05d5\u05e7\u05d8\u05d5\u05d1\u05e8", "\u05e0\u05d5\u05d1\u05de\u05d1\u05e8", "\u05d3\u05e6\u05de\u05d1\u05e8" },
            ShortMonths = new string[] { "\u05d9\u05e0\u05d5\u05f3", "\u05e4\u05d1\u05e8\u05f3", "\u05de\u05e8\u05e5", "\u05d0\u05e4\u05e8\u05f3", "\u05de\u05d0\u05d9", "\u05d9\u05d5\u05e0\u05d9", "\u05d9\u05d5\u05dc\u05d9", "\u05d0\u05d5\u05d2\u05f3", "\u05e1\u05e4\u05d8\u05f3", "\u05d0\u05d5\u05e7\u05f3", "\u05e0\u05d5\u05d1\u05f3", "\u05d3\u05e6\u05de\u05f3" },
        },
        ["hr-HR"] = () => new TimeFormatLocaleDefinition
        {
            DateTime = "%A, %e. %B %Y., %X",
            Date = "%d.\u00a0%m.\u00a0%Y.",
            Time = "%H:%M:%S",
            Periods = new string[] { "AM", "PM" },
            Days = new string[] { "Nedjelja", "Ponedjeljak", "Utorak", "Srijeda", "\u010cetvtrak", "Petak", "Subota" },
            ShortDays = new string[] { "Ne", "Po", "Ut", "Sr", "\u010ce", "Pe", "Su" },
            Months = new string[] { "Sije\u010danj", "Velja\u010da", "O\u017eujak", "Travanj", "Svibanj", "Lipanj", "Srpanj", "Kolovoz", "Rujan", "Listopad", "Studeni", "Prosinac" },
            ShortMonths = new string[] { "Sij", "Velj", "O\u017eu", "Tra", "Svi", "Lip", "Srp", "Kol", "Ruj", "Lis", "Stu", "Pro" },
        },
        ["hu-HU"] = () => new TimeFormatLocaleDefinition
        {
            DateTime = "%Y. %B %-e., %A %X",
            Date = "%Y. %m. %d.",
            Time = "%H:%M:%S",
            Periods = new string[] { "de.", "du." },
            Days = new string[] { "vas\u00e1rnap", "h\u00e9tf\u0151", "kedd", "szerda", "cs\u00fct\u00f6rt\u00f6k", "p\u00e9ntek", "szombat" },
            ShortDays = new string[] { "V", "H", "K", "Sze", "Cs", "P", "Szo" },
            Months = new string[] { "janu\u00e1r", "febru\u00e1r", "m\u00e1rcius", "\u00e1prilis", "m\u00e1jus", "j\u00fanius", "j\u00falius", "augusztus", "szeptember", "okt\u00f3ber", "november", "december" },
            ShortMonths = new string[] { "jan.", "feb.", "m\u00e1r.", "\u00e1pr.", "m\u00e1j.", "j\u00fan.", "j\u00fal.", "aug.", "szept.", "okt.", "nov.", "dec." },
        },
        ["it-IT"] = () => new TimeFormatLocaleDefinition
        {
            DateTime = "%A %e %B %Y, %X",
            Date = "%d/%m/%Y",
            Time = "%H:%M:%S",
            Periods = new string[] { "AM", "PM" },
            Days = new string[] { "Domenica", "Luned\u00ec", "Marted\u00ec", "Mercoled\u00ec", "Gioved\u00ec", "Venerd\u00ec", "Sabato" },
            ShortDays = new string[] { "Dom", "Lun", "Mar", "Mer", "Gio", "Ven", "Sab" },
            Months = new string[] { "Gennaio", "Febbraio", "Marzo", "Aprile", "Maggio", "Giugno", "Luglio", "Agosto", "Settembre", "Ottobre", "Novembre", "Dicembre" },
            ShortMonths = new string[] { "Gen", "Feb", "Mar", "Apr", "Mag", "Giu", "Lug", "Ago", "Set", "Ott", "Nov", "Dic" },
        },
        ["ja-JP"] = () => new TimeFormatLocaleDefinition
        {
            DateTime = "%x %a %X",
            Date = "%Y/%m/%d",
            Time = "%H:%M:%S",
            Periods = new string[] { "AM", "PM" },
            Days = new string[] { "\u65e5\u66dc\u65e5", "\u6708\u66dc\u65e5", "\u706b\u66dc\u65e5", "\u6c34\u66dc\u65e5", "\u6728\u66dc\u65e5", "\u91d1\u66dc\u65e5", "\u571f\u66dc\u65e5" },
            ShortDays = new string[] { "\u65e5", "\u6708", "\u706b", "\u6c34", "\u6728", "\u91d1", "\u571f" },
            Months = new string[] { "1\u6708", "2\u6708", "3\u6708", "4\u6708", "5\u6708", "6\u6708", "7\u6708", "8\u6708", "9\u6708", "10\u6708", "11\u6708", "12\u6708" },
            ShortMonths = new string[] { "1\u6708", "2\u6708", "3\u6708", "4\u6708", "5\u6708", "6\u6708", "7\u6708", "8\u6708", "9\u6708", "10\u6708", "11\u6708", "12\u6708" },
        },
        ["ko-KR"] = () => new TimeFormatLocaleDefinition
        {
            DateTime = "%Y/%m/%d %a %X",
            Date = "%Y/%m/%d",
            Time = "%H:%M:%S",
            Periods = new string[] { "\uc624\uc804", "\uc624\ud6c4" },
            Days = new string[] { "\uc77c\uc694\uc77c", "\uc6d4\uc694\uc77c", "\ud654\uc694\uc77c", "\uc218\uc694\uc77c", "\ubaa9\uc694\uc77c", "\uae08\uc694\uc77c", "\ud1a0\uc694\uc77c" },
            ShortDays = new string[] { "\uc77c", "\uc6d4", "\ud654", "\uc218", "\ubaa9", "\uae08", "\ud1a0" },
            Months = new string[] { "1\uc6d4", "2\uc6d4", "3\uc6d4", "4\uc6d4", "5\uc6d4", "6\uc6d4", "7\uc6d4", "8\uc6d4", "9\uc6d4", "10\uc6d4", "11\uc6d4", "12\uc6d4" },
            ShortMonths = new string[] { "1\uc6d4", "2\uc6d4", "3\uc6d4", "4\uc6d4", "5\uc6d4", "6\uc6d4", "7\uc6d4", "8\uc6d4", "9\uc6d4", "10\uc6d4", "11\uc6d4", "12\uc6d4" },
        },
        ["mk-MK"] = () => new TimeFormatLocaleDefinition
        {
            DateTime = "%A, %e %B %Y \u0433. %X",
            Date = "%d.%m.%Y",
            Time = "%H:%M:%S",
            Periods = new string[] { "AM", "PM" },
            Days = new string[] { "\u043d\u0435\u0434\u0435\u043b\u0430", "\u043f\u043e\u043d\u0435\u0434\u0435\u043b\u043d\u0438\u043a", "\u0432\u0442\u043e\u0440\u043d\u0438\u043a", "\u0441\u0440\u0435\u0434\u0430", "\u0447\u0435\u0442\u0432\u0440\u0442\u043e\u043a", "\u043f\u0435\u0442\u043e\u043a", "\u0441\u0430\u0431\u043e\u0442\u0430" },
            ShortDays = new string[] { "\u043d\u0435\u0434", "\u043f\u043e\u043d", "\u0432\u0442\u043e", "\u0441\u0440\u0435", "\u0447\u0435\u0442", "\u043f\u0435\u0442", "\u0441\u0430\u0431" },
            Months = new string[] { "\u0458\u0430\u043d\u0443\u0430\u0440\u0438", "\u0444\u0435\u0432\u0440\u0443\u0430\u0440\u0438", "\u043c\u0430\u0440\u0442", "\u0430\u043f\u0440\u0438\u043b", "\u043c\u0430\u0458", "\u0458\u0443\u043d\u0438", "\u0458\u0443\u043b\u0438", "\u0430\u0432\u0433\u0443\u0441\u0442", "\u0441\u0435\u043f\u0442\u0435\u043c\u0432\u0440\u0438", "\u043e\u043a\u0442\u043e\u043c\u0432\u0440\u0438", "\u043d\u043e\u0435\u043c\u0432\u0440\u0438", "\u0434\u0435\u043a\u0435\u043c\u0432\u0440\u0438" },
            ShortMonths = new string[] { "\u0458\u0430\u043d", "\u0444\u0435\u0432", "\u043c\u0430\u0440", "\u0430\u043f\u0440", "\u043c\u0430\u0458", "\u0458\u0443\u043d", "\u0458\u0443\u043b", "\u0430\u0432\u0433", "\u0441\u0435\u043f", "\u043e\u043a\u0442", "\u043d\u043e\u0435", "\u0434\u0435\u043a" },
        },
        ["nb-NO"] = () => new TimeFormatLocaleDefinition
        {
            DateTime = "%A den %d. %B %Y %X",
            Date = "%d.%m.%Y",
            Time = "%H:%M:%S",
            Periods = new string[] { "AM", "PM" },
            Days = new string[] { "s\u00f8ndag", "mandag", "tirsdag", "onsdag", "torsdag", "fredag", "l\u00f8rdag" },
            ShortDays = new string[] { "s\u00f8n", "man", "tir", "ons", "tor", "fre", "l\u00f8r" },
            Months = new string[] { "januar", "februar", "mars", "april", "mai", "juni", "juli", "august", "september", "oktober", "november", "desember" },
            ShortMonths = new string[] { "jan", "feb", "mars", "apr", "mai", "juni", "juli", "aug", "sep", "okt", "nov", "des" },
        },
        ["nl-BE"] = () => new TimeFormatLocaleDefinition
        {
            DateTime = "%a %e %B %Y %X",
            Date = "%d/%m/%Y",
            Time = "%H:%M:%S",
            Periods = new string[] { "AM", "PM" },
            Days = new string[] { "zondag", "maandag", "dinsdag", "woensdag", "donderdag", "vrijdag", "zaterdag" },
            ShortDays = new string[] { "zo", "ma", "di", "wo", "do", "vr", "za" },
            Months = new string[] { "januari", "februari", "maart", "april", "mei", "juni", "juli", "augustus", "september", "oktober", "november", "december" },
            ShortMonths = new string[] { "jan", "feb", "mrt", "apr", "mei", "jun", "jul", "aug", "sep", "okt", "nov", "dec" },
        },
        ["nl-NL"] = () => new TimeFormatLocaleDefinition
        {
            DateTime = "%a %e %B %Y %X",
            Date = "%d-%m-%Y",
            Time = "%H:%M:%S",
            Periods = new string[] { "AM", "PM" },
            Days = new string[] { "zondag", "maandag", "dinsdag", "woensdag", "donderdag", "vrijdag", "zaterdag" },
            ShortDays = new string[] { "zo", "ma", "di", "wo", "do", "vr", "za" },
            Months = new string[] { "januari", "februari", "maart", "april", "mei", "juni", "juli", "augustus", "september", "oktober", "november", "december" },
            ShortMonths = new string[] { "jan", "feb", "mrt", "apr", "mei", "jun", "jul", "aug", "sep", "okt", "nov", "dec" },
        },
        ["pl-PL"] = () => new TimeFormatLocaleDefinition
        {
            DateTime = "%A, %e %B %Y, %X",
            Date = "%d/%m/%Y",
            Time = "%H:%M:%S",
            Periods = new string[] { "AM", "PM" },
            Days = new string[] { "Niedziela", "Poniedzia\u0142ek", "Wtorek", "\u015aroda", "Czwartek", "Pi\u0105tek", "Sobota" },
            ShortDays = new string[] { "Niedz.", "Pon.", "Wt.", "\u015ar.", "Czw.", "Pt.", "Sob." },
            Months = new string[] { "Stycze\u0144", "Luty", "Marzec", "Kwiecie\u0144", "Maj", "Czerwiec", "Lipiec", "Sierpie\u0144", "Wrzesie\u0144", "Pa\u017adziernik", "Listopad", "Grudzie\u0144" },
            ShortMonths = new string[] { "Stycz.", "Luty", "Marz.", "Kwie.", "Maj", "Czerw.", "Lipc.", "Sierp.", "Wrz.", "Pa\u017adz.", "Listop.", "Grudz." },
        },
        ["pt-BR"] = () => new TimeFormatLocaleDefinition
        {
            DateTime = "%A, %e de %B de %Y. %X",
            Date = "%d/%m/%Y",
            Time = "%H:%M:%S",
            Periods = new string[] { "AM", "PM" },
            Days = new string[] { "Domingo", "Segunda", "Ter\u00e7a", "Quarta", "Quinta", "Sexta", "S\u00e1bado" },
            ShortDays = new string[] { "Dom", "Seg", "Ter", "Qua", "Qui", "Sex", "S\u00e1b" },
            Months = new string[] { "Janeiro", "Fevereiro", "Mar\u00e7o", "Abril", "Maio", "Junho", "Julho", "Agosto", "Setembro", "Outubro", "Novembro", "Dezembro" },
            ShortMonths = new string[] { "Jan", "Fev", "Mar", "Abr", "Mai", "Jun", "Jul", "Ago", "Set", "Out", "Nov", "Dez" },
        },
        ["ru-RU"] = () => new TimeFormatLocaleDefinition
        {
            DateTime = "%A, %e %B %Y \u0433. %X",
            Date = "%d.%m.%Y",
            Time = "%H:%M:%S",
            Periods = new string[] { "AM", "PM" },
            Days = new string[] { "\u0432\u043e\u0441\u043a\u0440\u0435\u0441\u0435\u043d\u044c\u0435", "\u043f\u043e\u043d\u0435\u0434\u0435\u043b\u044c\u043d\u0438\u043a", "\u0432\u0442\u043e\u0440\u043d\u0438\u043a", "\u0441\u0440\u0435\u0434\u0430", "\u0447\u0435\u0442\u0432\u0435\u0440\u0433", "\u043f\u044f\u0442\u043d\u0438\u0446\u0430", "\u0441\u0443\u0431\u0431\u043e\u0442\u0430" },
            ShortDays = new string[] { "\u0432\u0441", "\u043f\u043d", "\u0432\u0442", "\u0441\u0440", "\u0447\u0442", "\u043f\u0442", "\u0441\u0431" },
            Months = new string[] { "\u044f\u043d\u0432\u0430\u0440\u044f", "\u0444\u0435\u0432\u0440\u0430\u043b\u044f", "\u043c\u0430\u0440\u0442\u0430", "\u0430\u043f\u0440\u0435\u043b\u044f", "\u043c\u0430\u044f", "\u0438\u044e\u043d\u044f", "\u0438\u044e\u043b\u044f", "\u0430\u0432\u0433\u0443\u0441\u0442\u0430", "\u0441\u0435\u043d\u0442\u044f\u0431\u0440\u044f", "\u043e\u043a\u0442\u044f\u0431\u0440\u044f", "\u043d\u043e\u044f\u0431\u0440\u044f", "\u0434\u0435\u043a\u0430\u0431\u0440\u044f" },
            ShortMonths = new string[] { "\u044f\u043d\u0432", "\u0444\u0435\u0432", "\u043c\u0430\u0440", "\u0430\u043f\u0440", "\u043c\u0430\u0439", "\u0438\u044e\u043d", "\u0438\u044e\u043b", "\u0430\u0432\u0433", "\u0441\u0435\u043d", "\u043e\u043a\u0442", "\u043d\u043e\u044f", "\u0434\u0435\u043a" },
        },
        ["sv-SE"] = () => new TimeFormatLocaleDefinition
        {
            DateTime = "%A den %d %B %Y %X",
            Date = "%Y-%m-%d",
            Time = "%H:%M:%S",
            Periods = new string[] { "fm", "em" },
            Days = new string[] { "S\u00f6ndag", "M\u00e5ndag", "Tisdag", "Onsdag", "Torsdag", "Fredag", "L\u00f6rdag" },
            ShortDays = new string[] { "S\u00f6n", "M\u00e5n", "Tis", "Ons", "Tor", "Fre", "L\u00f6r" },
            Months = new string[] { "Januari", "Februari", "Mars", "April", "Maj", "Juni", "Juli", "Augusti", "September", "Oktober", "November", "December" },
            ShortMonths = new string[] { "Jan", "Feb", "Mar", "Apr", "Maj", "Jun", "Jul", "Aug", "Sep", "Okt", "Nov", "Dec" },
        },
        ["tr-TR"] = () => new TimeFormatLocaleDefinition
        {
            DateTime = "%a %e %b %X %Y",
            Date = "%d/%m/%Y",
            Time = "%H:%M:%S",
            Periods = new string[] { "AM", "PM" },
            Days = new string[] { "Pazar", "Pazartesi", "Sal\u0131", "\u00c7ar\u015famba", "Per\u015fembe", "Cuma", "Cumartesi" },
            ShortDays = new string[] { "Paz", "Pzt", "Sal", "\u00c7ar", "Per", "Cum", "Cmt" },
            Months = new string[] { "Ocak", "\u015eubat", "Mart", "Nisan", "May\u0131s", "Haziran", "Temmuz", "A\u011fustos", "Eyl\u00fcl", "Ekim", "Kas\u0131m", "Aral\u0131k" },
            ShortMonths = new string[] { "Oca", "\u015eub", "Mar", "Nis", "May", "Haz", "Tem", "A\u011fu", "Eyl", "Eki", "Kas", "Ara" },
        },
        ["uk-UA"] = () => new TimeFormatLocaleDefinition
        {
            DateTime = "%A, %e %B %Y \u0440. %X",
            Date = "%d.%m.%Y",
            Time = "%H:%M:%S",
            Periods = new string[] { "\u0434\u043f", "\u043f\u043f" },
            Days = new string[] { "\u043d\u0435\u0434\u0456\u043b\u044f", "\u043f\u043e\u043d\u0435\u0434\u0456\u043b\u043e\u043a", "\u0432\u0456\u0432\u0442\u043e\u0440\u043e\u043a", "\u0441\u0435\u0440\u0435\u0434\u0430", "\u0447\u0435\u0442\u0432\u0435\u0440", "\u043f'\u044f\u0442\u043d\u0438\u0446\u044f", "\u0441\u0443\u0431\u043e\u0442\u0430" },
            ShortDays = new string[] { "\u043d\u0434", "\u043f\u043d", "\u0432\u0442", "\u0441\u0440", "\u0447\u0442", "\u043f\u0442", "\u0441\u0431" },
            Months = new string[] { "\u0441\u0456\u0447\u043d\u044f", "\u043b\u044e\u0442\u043e\u0433\u043e", "\u0431\u0435\u0440\u0435\u0437\u043d\u044f", "\u043a\u0432\u0456\u0442\u043d\u044f", "\u0442\u0440\u0430\u0432\u043d\u044f", "\u0447\u0435\u0440\u0432\u043d\u044f", "\u043b\u0438\u043f\u043d\u044f", "\u0441\u0435\u0440\u043f\u043d\u044f", "\u0432\u0435\u0440\u0435\u0441\u043d\u044f", "\u0436\u043e\u0432\u0442\u043d\u044f", "\u043b\u0438\u0441\u0442\u043e\u043f\u0430\u0434\u0430", "\u0433\u0440\u0443\u0434\u043d\u044f" },
            ShortMonths = new string[] { "\u0441\u0456\u0447.", "\u043b\u044e\u0442.", "\u0431\u0435\u0440.", "\u043a\u0432\u0456\u0442.", "\u0442\u0440\u0430\u0432.", "\u0447\u0435\u0440\u0432.", "\u043b\u0438\u043f.", "\u0441\u0435\u0440\u043f.", "\u0432\u0435\u0440.", "\u0436\u043e\u0432\u0442.", "\u043b\u0438\u0441\u0442.", "\u0433\u0440\u0443\u0434." },
        },
        ["vi-VN"] = () => new TimeFormatLocaleDefinition
        {
            DateTime = "%a, %e %b, %Y %H:%M",
            Date = "%d/%m/%Y",
            Time = "%H:%M:%S",
            Periods = new string[] { "AM", "PM" },
            Days = new string[] { "Ch\u1ee7 nh\u1eadt", "Th\u1ee9 hai", "Th\u1ee9 ba", "Th\u1ee9 t\u01b0", "Th\u1ee9 n\u0103m", "Th\u1ee9 s\u00e1u", "Th\u1ee9 b\u1ea3y" },
            ShortDays = new string[] { "CN", "Th\u1ee9 2", "Th\u1ee9 3", "Th\u1ee9 4", "Th\u1ee9 5", "Th\u1ee9 6", "Th\u1ee9 7" },
            Months = new string[] { "Th\u00e1ng m\u1ed9t", "Th\u00e1ng hai", "Th\u00e1ng ba", "Th\u00e1ng t\u01b0", "Th\u00e1ng n\u0103m", "Th\u00e1ng s\u00e1u", "Th\u00e1ng b\u1ea3y", "Th\u00e1ng t\u00e1m", "Th\u00e1ng ch\u00edn", "Th\u00e1ng m\u01b0\u1eddi", "Th\u00e1ng m\u01b0\u1eddi m\u1ed9t", "Th\u00e1ng m\u01b0\u1eddi hai" },
            ShortMonths = new string[] { "Th\u00e1ng 1", "Th\u00e1ng 2", "Th\u00e1ng 3", "Th\u00e1ng 4", "Th\u00e1ng 5", "Th\u00e1ng 6", "Th\u00e1ng 7", "Th\u00e1ng 8", "Th\u00e1ng 9", "Th\u00e1ng 10", "Th\u00e1ng 11", "Th\u00e1ng 12" },
        },
        ["zh-CN"] = () => new TimeFormatLocaleDefinition
        {
            DateTime = "%x %A %X",
            Date = "%Y\u5e74%-m\u6708%-d\u65e5",
            Time = "%H:%M:%S",
            Periods = new string[] { "\u4e0a\u5348", "\u4e0b\u5348" },
            Days = new string[] { "\u661f\u671f\u65e5", "\u661f\u671f\u4e00", "\u661f\u671f\u4e8c", "\u661f\u671f\u4e09", "\u661f\u671f\u56db", "\u661f\u671f\u4e94", "\u661f\u671f\u516d" },
            ShortDays = new string[] { "\u5468\u65e5", "\u5468\u4e00", "\u5468\u4e8c", "\u5468\u4e09", "\u5468\u56db", "\u5468\u4e94", "\u5468\u516d" },
            Months = new string[] { "\u4e00\u6708", "\u4e8c\u6708", "\u4e09\u6708", "\u56db\u6708", "\u4e94\u6708", "\u516d\u6708", "\u4e03\u6708", "\u516b\u6708", "\u4e5d\u6708", "\u5341\u6708", "\u5341\u4e00\u6708", "\u5341\u4e8c\u6708" },
            ShortMonths = new string[] { "\u4e00\u6708", "\u4e8c\u6708", "\u4e09\u6708", "\u56db\u6708", "\u4e94\u6708", "\u516d\u6708", "\u4e03\u6708", "\u516b\u6708", "\u4e5d\u6708", "\u5341\u6708", "\u5341\u4e00\u6708", "\u5341\u4e8c\u6708" },
        },
        ["zh-TW"] = () => new TimeFormatLocaleDefinition
        {
            DateTime = "%x %A %X",
            Date = "%Y\u5e74%-m\u6708%-d\u65e5",
            Time = "%H:%M:%S",
            Periods = new string[] { "\u4e0a\u5348", "\u4e0b\u5348" },
            Days = new string[] { "\u661f\u671f\u65e5", "\u661f\u671f\u4e00", "\u661f\u671f\u4e8c", "\u661f\u671f\u4e09", "\u661f\u671f\u56db", "\u661f\u671f\u4e94", "\u661f\u671f\u516d" },
            ShortDays = new string[] { "\u65e5", "\u4e00", "\u4e8c", "\u4e09", "\u56db", "\u4e94", "\u516d" },
            Months = new string[] { "\u4e00\u6708", "\u4e8c\u6708", "\u4e09\u6708", "\u56db\u6708", "\u4e94\u6708", "\u516d\u6708", "\u4e03\u6708", "\u516b\u6708", "\u4e5d\u6708", "\u5341\u6708", "\u5341\u4e00\u6708", "\u5341\u4e8c\u6708" },
            ShortMonths = new string[] { "1\u6708", "2\u6708", "3\u6708", "4\u6708", "5\u6708", "6\u6708", "7\u6708", "8\u6708", "9\u6708", "10\u6708", "11\u6708", "12\u6708" },
        },
    };

    /// <summary>The names of the built-in locales (e.g. "en-US"), in ordinal order.</summary>
    public static IReadOnlyList<string> Names { get; } = [.. Table.Keys];

    /// <summary>Returns a new copy of the named locale definition; throws <see cref="KeyNotFoundException"/> if unknown.</summary>
    public static TimeFormatLocaleDefinition Get(string name) =>
        Table.TryGetValue(name, out var f) ? f() : throw new KeyNotFoundException("unknown time format locale: " + name);

    /// <summary>Returns a new copy of the named locale definition, or null if there is no such locale.</summary>
    public static TimeFormatLocaleDefinition? TryGet(string name) => Table.TryGetValue(name, out var f) ? f() : null;
}
