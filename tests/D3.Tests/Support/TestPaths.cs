namespace D3Net.Tests;

/// <summary>Locates files in the repository from inside a running test.</summary>
public static class TestPaths
{
    private static readonly Lazy<string> Root = new(() =>
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !File.Exists(System.IO.Path.Combine(dir.FullName, "D3.sln")))
            dir = dir.Parent;
        return dir?.FullName ?? throw new InvalidOperationException("D3.sln not found above " + AppContext.BaseDirectory);
    });

    /// <summary>Absolute path of the repository root (the folder holding D3.sln).</summary>
    public static string RepoRoot => Root.Value;

    /// <summary>Absolute path of a test data file, e.g. Data("Array", "data", "barley.json") -> tests/D3.Tests/Array/data/barley.json.</summary>
    public static string Data(params string[] parts) =>
        System.IO.Path.Combine(new[] { RepoRoot, "tests", "D3.Tests" }.Concat(parts).ToArray());

    /// <summary>Absolute path of a file in the read-only upstream JS sources.</summary>
    public static string Upstream(params string[] parts) =>
        System.IO.Path.Combine(new[] { RepoRoot, "upstream" }.Concat(parts).ToArray());
}
