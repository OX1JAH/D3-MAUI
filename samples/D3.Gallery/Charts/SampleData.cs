using System;
using System.Collections.Generic;
using System.Linq;
using D3Net;

namespace D3Gallery.Charts;

public sealed record ForecastPoint(int Day, double Value, double Low, double High);
/// <summary>A balance forecast: one point per day, <see cref="Today"/> = index of today.</summary>
public sealed record ForecastData(IReadOnlyList<ForecastPoint> Points, int Today)
{
    /// <summary>The calendar date of today in the sample (fixed, so renders are stable).</summary>
    public static readonly DateTime TodayDate = new(2026, 12, 14);

    /// <summary>The date of day index <paramref name="day"/>.</summary>
    public DateTime DateOf(int day) => TodayDate.AddDays(day - Today);
}

public sealed record PairBar(string Label, double In, double Out);
public sealed record ShareItem(string Label, double Value);

public sealed record BurndownPoint(DateTime Date, double Balance);
/// <summary>A debt burndown: actual balance (stepped) to <see cref="Today"/>, projection after it, plus the dates
/// a recurring charge put money back on the balance ("regen").</summary>
public sealed record BurndownData(DateTime Start, DateTime End, DateTime Today, double StartBalance,
    IReadOnlyList<BurndownPoint> Actual, IReadOnlyList<BurndownPoint> Projection, IReadOnlyList<BurndownPoint> Regen);

public sealed record XY(double X, double Y);
public sealed record StackedData(IReadOnlyList<string> Keys, IReadOnlyList<string> Labels, IReadOnlyList<IReadOnlyDictionary<string, double>> Rows);
public sealed record Slice(string Label, double Value);
public sealed record ScatterPoint(double X, double Y, int Group);
public sealed record TimePoint(DateTime Date, double Value);

/// <summary>A force-graph node (also a drag subject: d3-drag reads and writes X/Y).</summary>
public sealed class GraphNode(string id, int group) : ForceNode, IDragSubject
{
    public string Id { get; } = id;
    public int Group { get; } = group;
}
public sealed record GraphData(IReadOnlyList<GraphNode> Nodes, IReadOnlyList<ForceLinkDatum> Links);

public sealed record BudgetNode(string Name, double Value = 0, IReadOnlyList<BudgetNode>? Children = null);
public sealed record ChordData(IReadOnlyList<string> Names, double[][] Matrix);
public sealed record MapData(GeoFeatureCollection States, IReadOnlyDictionary<string, double> Values, string Caption)
{
    private static readonly Dictionary<int, (string Code, string Name)> Fips = new()
    {
        [1] = ("AL", "Alabama"), [2] = ("AK", "Alaska"), [4] = ("AZ", "Arizona"), [5] = ("AR", "Arkansas"), [6] = ("CA", "California"),
        [8] = ("CO", "Colorado"), [9] = ("CT", "Connecticut"), [10] = ("DE", "Delaware"), [11] = ("DC", "District of Columbia"),
        [12] = ("FL", "Florida"), [13] = ("GA", "Georgia"), [15] = ("HI", "Hawaii"), [16] = ("ID", "Idaho"), [17] = ("IL", "Illinois"),
        [18] = ("IN", "Indiana"), [19] = ("IA", "Iowa"), [20] = ("KS", "Kansas"), [21] = ("KY", "Kentucky"), [22] = ("LA", "Louisiana"),
        [23] = ("ME", "Maine"), [24] = ("MD", "Maryland"), [25] = ("MA", "Massachusetts"), [26] = ("MI", "Michigan"), [27] = ("MN", "Minnesota"),
        [28] = ("MS", "Mississippi"), [29] = ("MO", "Missouri"), [30] = ("MT", "Montana"), [31] = ("NE", "Nebraska"), [32] = ("NV", "Nevada"),
        [33] = ("NH", "New Hampshire"), [34] = ("NJ", "New Jersey"), [35] = ("NM", "New Mexico"), [36] = ("NY", "New York"),
        [37] = ("NC", "North Carolina"), [38] = ("ND", "North Dakota"), [39] = ("OH", "Ohio"), [40] = ("OK", "Oklahoma"), [41] = ("OR", "Oregon"),
        [42] = ("PA", "Pennsylvania"), [44] = ("RI", "Rhode Island"), [45] = ("SC", "South Carolina"), [46] = ("SD", "South Dakota"),
        [47] = ("TN", "Tennessee"), [48] = ("TX", "Texas"), [49] = ("UT", "Utah"), [50] = ("VT", "Vermont"), [51] = ("VA", "Virginia"),
        [53] = ("WA", "Washington"), [54] = ("WV", "West Virginia"), [55] = ("WI", "Wisconsin"), [56] = ("WY", "Wyoming"),
        [60] = ("AS", "American Samoa"), [66] = ("GU", "Guam"), [69] = ("MP", "Northern Mariana Islands"), [72] = ("PR", "Puerto Rico"),
        [78] = ("VI", "U.S. Virgin Islands"),
    };

    /// <summary>The state name and postal code for a FIPS key ("6" → California, CA).</summary>
    public static (string Code, string Name) State(string key) =>
        int.TryParse(key, out var k) && Fips.TryGetValue(k, out var s) ? s : (key, "FIPS " + key);
}
public sealed record SwatchRow(string Name, IReadOnlyList<string> Colors);

/// <summary>Deterministic sample data (seeded LCG), so every run and every test render looks the same.</summary>
public static class SampleData
{
    private static Func<double> Rng(double seed) => D3.RandomLcg(seed);

    private static Func<double> Normal(Func<double> rng) => () =>
    {
        double u = 1 - rng(), v = rng();
        return Math.Sqrt(-2 * Math.Log(u)) * Math.Cos(2 * Math.PI * v);
    };

    public static ForecastData Forecast(int seed = 1)
    {
        var n = Normal(Rng(seed * 0.1234));
        const int days = 60, today = 21;
        var pts = new List<ForecastPoint>(days);
        double v = 2600;
        for (int i = 0; i < days; i++)
        {
            v += -42 + 380 * Math.Cos(i / 4.2) * 0.35 + 60 * n();
            if (i % 14 == 13) v += 1350; // pay day
            double spread = i <= today ? 0 : 35 * Math.Sqrt(i - today) + 4 * (i - today);
            pts.Add(new ForecastPoint(i, v, v - spread, v + spread));
        }
        return new ForecastData(pts, today);
    }

    public static IReadOnlyList<PairBar> PairBars() =>
    [
        new("JUL", 4200, 3650), new("AUG", 4200, 4480), new("SEP", 4350, 3920),
        new("OCT", 4350, 4110), new("NOV", 5100, 4630), new("DEC", 4350, 5280),
    ];

    public static IReadOnlyList<ShareItem> Shares() =>
    [
        new("Groceries", 612), new("Rent", 1450), new("Transport", 238), new("Dining", 305),
        new("Utilities", 184), new("Subscriptions", 96), new("Health", 142),
    ];

    public static BurndownData Burndown()
    {
        var start = new DateTime(2026, 1, 1);
        var end = new DateTime(2026, 12, 31);
        var today = new DateTime(2026, 7, 14);
        const double startBalance = 7200;
        var rng = Rng(0.42);
        var actual = new List<BurndownPoint> { new(start, startBalance) };
        var regen = new List<BurndownPoint>();
        double b = startBalance;
        for (var d = start.AddDays(14); d <= today; d = d.AddDays(14))
        {
            b -= 230 + Math.Round(rng() * 160);
            if (d.Month is 3 or 6 && d.Day <= 14)
            {
                b += 180; // a recurring charge regenerated
                regen.Add(new BurndownPoint(d, b));
            }
            actual.Add(new BurndownPoint(d, Math.Max(0, b)));
        }
        actual.Add(new BurndownPoint(today, b));
        // Projection: the average pace so far, until zero.
        double perDay = (startBalance - b) / (today - start).TotalDays;
        var projection = new List<BurndownPoint> { new(today, b) };
        double days = b / perDay;
        projection.Add(new BurndownPoint(today.AddDays(days), 0));
        return new BurndownData(start, end, today, startBalance, actual, projection, regen);
    }

    public const double Score = 72;

    public static IReadOnlyList<XY> RandomWalk(int seed, int count = 40)
    {
        var n = Normal(Rng(seed * 0.0731 % 1));
        var list = new List<XY>(count);
        double y = 50;
        for (int i = 0; i < count; i++)
        {
            y = Math.Clamp(y + 6 * n(), 5, 95);
            list.Add(new XY(i, y));
        }
        return list;
    }

    public static StackedData Stacked()
    {
        string[] keys = ["Housing", "Food", "Transport", "Leisure"];
        string[] months = ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];
        var rng = Rng(0.77);
        var rows = new List<IReadOnlyDictionary<string, double>>();
        for (int i = 0; i < months.Length; i++)
        {
            rows.Add(new Dictionary<string, double>
            {
                ["Housing"] = 1450 + (i >= 6 ? 50 : 0),
                ["Food"] = 520 + 120 * Math.Sin(i / 2.0) + 60 * rng(),
                ["Transport"] = 210 + 90 * rng(),
                ["Leisure"] = 180 + 220 * Math.Max(0, Math.Sin((i - 4) / 2.5)) + 40 * rng(),
            });
        }
        return new StackedData(keys, months, rows);
    }

    public static IReadOnlyList<Slice> Slices() =>
    [
        new("Rent", 1450), new("Groceries", 612), new("Dining", 305), new("Transport", 238),
        new("Utilities", 184), new("Other", 260),
    ];

    public static IReadOnlyList<Slice> Letters() =>
    [
        new("A", .08167), new("B", .01492), new("C", .02782), new("D", .04253), new("E", .12702), new("F", .02288),
        new("G", .02015), new("H", .06094), new("I", .06966), new("J", .00153), new("K", .00772), new("L", .04025),
        new("M", .02406), new("N", .06749), new("O", .07507), new("P", .01929), new("Q", .00095), new("R", .05987),
        new("S", .06327), new("T", .09056), new("U", .02758), new("V", .00978), new("W", .02360), new("X", .00150),
        new("Y", .01974), new("Z", .00074),
    ];

    public static IReadOnlyList<ScatterPoint> Scatter()
    {
        var n = Normal(Rng(0.31));
        var list = new List<ScatterPoint>();
        double[][] centres = [[30, 40], [65, 70], [70, 25]];
        for (int g = 0; g < centres.Length; g++)
            for (int i = 0; i < 80; i++)
                list.Add(new ScatterPoint(centres[g][0] + 9 * n(), centres[g][1] + 8 * n(), g));
        return list;
    }

    public static IReadOnlyList<TimePoint> Daily()
    {
        var n = Normal(Rng(0.58));
        var start = new DateTime(2026, 1, 1);
        var list = new List<TimePoint>();
        double v = 120;
        for (int i = 0; i < 180; i++)
        {
            v = Math.Max(10, v + 4 * n() + 1.8 * Math.Sin(i / 9.0));
            list.Add(new TimePoint(start.AddDays(i), v));
        }
        return list;
    }

    public static GraphData Graph()
    {
        var rng = Rng(0.19);
        var nodes = new List<GraphNode>();
        var links = new List<ForceLinkDatum>();
        int id = 0;
        for (int g = 0; g < 4; g++)
        {
            int hub = id;
            nodes.Add(new GraphNode("n" + id++, g));
            int size = 5 + g * 2;
            for (int i = 0; i < size; i++)
            {
                int me = id;
                nodes.Add(new GraphNode("n" + id++, g));
                links.Add(new ForceLinkDatum("n" + hub, "n" + me));
                if (i > 0 && rng() < 0.35) links.Add(new ForceLinkDatum("n" + (me - 1), "n" + me));
            }
            if (g > 0) links.Add(new ForceLinkDatum("n0", "n" + hub));
        }
        links.Add(new ForceLinkDatum("n3", "n" + (nodes.Count - 2)));
        return new GraphData(nodes, links);
    }

    public static BudgetNode Budget() => new("Budget", Children:
    [
        new("Home", Children: [new("Rent", 1450), new("Electricity", 96), new("Internet", 55), new("Insurance", 38)]),
        new("Food", Children: [new("Groceries", 612), new("Dining out", 305), new("Coffee", 64)]),
        new("Transport", Children: [new("Transit pass", 128), new("Rideshare", 74), new("Bike repair", 36)]),
        new("Health", Children: [new("Pharmacy", 58), new("Gym", 45), new("Dentist", 39)]),
        new("Fun", Children: [new("Streaming", 41), new("Concerts", 120), new("Books", 32), new("Games", 25)]),
    ]);

    public static ChordData Chord() => new(
        ["Checking", "Savings", "Credit", "Bills", "Food", "Fun"],
        [
            [0, 900, 1250, 980, 120, 60],
            [150, 0, 0, 0, 0, 40],
            [0, 0, 0, 410, 690, 380],
            [20, 0, 0, 0, 0, 0],
            [10, 0, 35, 0, 0, 0],
            [0, 25, 15, 0, 0, 0],
        ]);

    public static MapData UsStates()
    {
        var geo = GeoJson.Parse(ChartKit.Resource("us-states.json")) as GeoFeatureCollection
            ?? throw new InvalidOperationException("us-states.json is not a FeatureCollection");
        var values = new Dictionary<string, double>();
        foreach (var f in geo.Features)
        {
            string key = Convert.ToString(f.Id, System.Globalization.CultureInfo.InvariantCulture) ?? "";
            // A stable pseudo value per state (FIPS code hashed), 0…1.
            int code = int.TryParse(key, out var c) ? c : key.Length;
            values[key] = (Math.Sin(code * 12.9898) * 43758.5453 % 1 + 1) % 1;
        }
        return new MapData(geo, values, "Share of spending online, by state (synthetic)");
    }

    public static IReadOnlyList<SwatchRow> Swatches()
    {
        static IReadOnlyList<string> Sample(Func<double, string?> f, int n = 24) =>
            Enumerable.Range(0, n).Select(i => f(i / (n - 1.0)) ?? "#000").ToList();
        return
        [
            new("Viridis", Sample(t => D3.InterpolateViridis(t))),
            new("Magma", Sample(t => D3.InterpolateMagma(t))),
            new("Turbo", Sample(t => D3.InterpolateTurbo(t))),
            new("Cividis", Sample(t => D3.InterpolateCividis(t))),
            new("Blues", Sample(t => D3.InterpolateBlues(t))),
            new("YlOrRd", Sample(t => D3.InterpolateYlOrRd(t))),
            new("RdBu", Sample(t => D3.InterpolateRdBu(t))),
            new("Spectral", Sample(t => D3.InterpolateSpectral(t))),
            new("Rainbow", Sample(t => D3.InterpolateRainbow(t))),
            new("Category10", D3.SchemeCategory10),
            new("Tableau10", D3.SchemeTableau10),
            new("Set2", D3.SchemeSet2),
            new("RdYlGn[9]", D3.SchemeRdYlGn[9]!),
        ];
    }
}
