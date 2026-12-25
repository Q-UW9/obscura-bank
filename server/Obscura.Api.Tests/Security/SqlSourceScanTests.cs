using System.Text.RegularExpressions;

namespace Obscura.Api.Tests.Security;

// M2 (E6, note IX.1): a guard rail against SQL built from strings
// Reads every .cs file in Obscura.Api that uses Dapper or Npgsql and fails on string building:
// interpolation ($"…", $"""…"""), string.Format, string.Concat, StringBuilder, or + joining a string literal
// It can't prove absence (a string built elsewhere and passed in slips past), so the grep stays as backup
public sealed partial class SqlSourceScanTests
{
    // Exceptions, each with the reason it's safe
    // Keyed by file and the exact trimmed line: an edited line drops out of the list and fails again
    private static readonly (string File, string Line, string Reason)[] Allowed =
    [
        ("Data/MigrationRunner.cs",
         "throw new DirectoryNotFoundException($\"Migrations folder not found: {migrationsDir}\");",
         "exception message for a missing folder at startup, never SQL"),
    ];

    [Fact]
    public void NoSqlIsBuiltFromStrings_InFilesThatUseDapperOrNpgsql()
    {
        var root = ApiSourceRoot();

        var hits = DatabaseFiles(root)
            .SelectMany(f => Scan(File.ReadAllText(f)).Select(h => (File: Relative(root, f), h.Number, h.Line)))
            .Where(h => !Allowed.Any(a => a.File == h.File && a.Line == h.Line))
            .Select(h => $"{h.File}:{h.Number}: {h.Line}")
            .ToList();

        Assert.Empty(hits);
    }

    // A scan that finds no files proves nothing: the files doing the SQL must be in it
    [Fact]
    public void TheScan_CoversEveryRepository()
    {
        var root = ApiSourceRoot();
        var files = DatabaseFiles(root).Select(f => Relative(root, f)).ToList();

        Assert.Contains("Data/UserRepository.cs", files);
        Assert.Contains("Data/AccountRepository.cs", files);
        Assert.Contains("Sessions/SessionStore.cs", files);
        Assert.Contains("Transfers/TransferRepository.cs", files);
        Assert.Contains("History/HistoryRepository.cs", files);
    }

    // The guard rail itself: every forbidden shape is caught...
    [Theory]
    [InlineData("conn.QueryAsync($\"SELECT * FROM users WHERE email = '{email}'\");")]
    [InlineData("var sql = $$\"\"\"SELECT * FROM users WHERE id = {{id}}\"\"\";")]
    [InlineData("conn.ExecuteAsync(string.Format(\"DELETE FROM sessions WHERE id = {0}\", id));")]
    [InlineData("var sql = string.Concat(\"SELECT \", column, \" FROM users\");")]
    [InlineData("var sql = \"SELECT * FROM users WHERE email = '\" + email + \"'\";")]
    [InlineData("var sql = new StringBuilder(\"SELECT * FROM users\");")]
    public void Scan_CatchesSqlBuiltFromStrings(string line) => Assert.Single(Scan(line));

    // ...and parameterised SQL, arithmetic inside SQL text and comments are not
    [Theory]
    [InlineData("conn.QueryAsync(\"SELECT * FROM users WHERE email = @email\", new { email });")]
    [InlineData("    LIMIT @limit + 1")]
    [InlineData("// var sql = $\"SELECT {x}\"; - a comment, not code")]
    public void Scan_LeavesParameterisedSqlAlone(string line) => Assert.Empty(Scan(line));

    private static IEnumerable<(int Number, string Line)> Scan(string source) =>
        source.Split('\n')
            .Select((line, i) => (Number: i + 1, Line: line.Trim()))
            .Where(l => !l.Line.StartsWith("//") && StringBuilding().IsMatch(l.Line));

    // $" $$""" $@" @$" | string.Format( string.Concat( | StringBuilder | "… + or + "…
    [GeneratedRegex(@"\$+@?""|@\$""|\b[Ss]tring\.(Format|Concat)\s*\(|\bStringBuilder\b|""\s*\+|\+\s*""")]
    private static partial Regex StringBuilding();

    [GeneratedRegex(@"^using (Dapper|Npgsql)\b", RegexOptions.Multiline)]
    private static partial Regex UsesDatabase();

    private static IEnumerable<string> DatabaseFiles(string root) =>
        Directory.EnumerateFiles(root, "*.cs", SearchOption.AllDirectories)
            .Where(f => !f.Split(Path.DirectorySeparatorChar).Any(part => part is "bin" or "obj"))
            .Where(f => UsesDatabase().IsMatch(File.ReadAllText(f)));

    private static string Relative(string root, string file) =>
        Path.GetRelativePath(root, file).Replace('\\', '/');

    // The test runs from Obscura.Api.Tests/bin/...: walk up to the solution, then into the API project
    private static string ApiSourceRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "Obscura.slnx")))
            dir = dir.Parent;
        return dir is null
            ? throw new DirectoryNotFoundException("Obscura.slnx not found above the test output.")
            : Path.Combine(dir.FullName, "Obscura.Api");
    }
}