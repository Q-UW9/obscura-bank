using System.Text.RegularExpressions;

namespace Obscura.Api.Tests.Security;

// CHANGED (E6, Manager 25.12.2026): also the integer-parse rule from F12
// M2 (E6, note IX.1): a guard rail against SQL built from strings
// Reads every .cs file in Obscura.Api that uses Dapper or Npgsql and fails on string building:
// interpolation ($"…", $"""…"""), string.Format, string.Concat, StringBuilder, or + joining a string literal
// It can't prove absence (a string built elsewhere and passed in slips past), so the grep stays as backup
// Second scan (note X.1): every .cs file; an integer Parse/TryParse outside the one helper fails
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

    // NEW (E6, note X.1): every integer from a request goes through one helper,
    // RequestInteger.TryParse (raw cap -> ASCII digits only -> long.TryParse)
    // Exceptions keyed like Allowed above: file + exact trimmed line, each with its reason
    private static readonly (string File, string Line, string Reason)[] AllowedIntegerParses =
    [
        ("Http/RequestInteger.cs",
         "&& long.TryParse(raw, NumberStyles.None, CultureInfo.InvariantCulture, out value);",
         "the helper itself, after the raw cap and the ASCII-digit check"),
        ("Security/PasswordHasher.cs",
         "|| !int.TryParse(pair[prefix.Length..], NumberStyles.None, CultureInfo.InvariantCulture, out var value)",
         "parses the stored PHC string from our own database, never request input"),
        // NEW: found by the first red run
        ("Sessions/ClaimsPrincipalExtensions.cs",
         "long.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!, CultureInfo.InvariantCulture);",
         "the user id claim, written by our own session handler from the database row, never request input"),
    ];

    // NEW (E6, note X.1)
    [Fact]
    public void IntegersAreParsedOnlyByTheHelper()
    {
        var root = ApiSourceRoot();

        var hits = SourceFiles(root)
            .SelectMany(f => ScanIntegerParses(File.ReadAllText(f)).Select(h => (File: Relative(root, f), h.Number, h.Line)))
            .Where(h => !AllowedIntegerParses.Any(a => a.File == h.File && a.Line == h.Line))
            .Select(h => $"{h.File}:{h.Number}: {h.Line}")
            .ToList();

        Assert.Empty(hits);
    }

    // NEW: the second guard rail itself - direct parses are caught...
    [Theory]
    [InlineData("long.TryParse(s, out var v)")]
    [InlineData("&& int.TryParse(raw, NumberStyles.None, CultureInfo.InvariantCulture, out value);")]
    [InlineData("var n = long.Parse(s);")]
    [InlineData("Int64.TryParse(s, out var v)")]
    public void IntegerScan_CatchesDirectParses(string line) => Assert.Single(ScanIntegerParses(line));

    // ...and the helper, other types' TryParse and comments are not
    [Theory]
    [InlineData("RequestInteger.TryParse(raw, MaxRawLength, out value)")]
    [InlineData("DateTimeOffset.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal, out var t)")]
    [InlineData("// long.TryParse ignores a trailing NUL - a comment, not code")]
    public void IntegerScan_LeavesOtherCallsAlone(string line) => Assert.Empty(ScanIntegerParses(line));

    private static IEnumerable<(int Number, string Line)> ScanIntegerParses(string source) =>
        source.Split('\n')
            .Select((line, i) => (Number: i + 1, Line: line.Trim()))
            .Where(l => !l.Line.StartsWith("//") && IntegerParse().IsMatch(l.Line));

    // Any integer type (keyword or System name) followed by .Parse( or .TryParse(
    [GeneratedRegex(@"\b(long|int|short|byte|sbyte|ulong|uint|ushort|Int16|Int32|Int64|UInt16|UInt32|UInt64)\.(Try)?Parse\s*\(")]
    private static partial Regex IntegerParse();

    private static IEnumerable<(int Number, string Line)> Scan(string source) =>
        source.Split('\n')
            .Select((line, i) => (Number: i + 1, Line: line.Trim()))
            .Where(l => !l.Line.StartsWith("//") && StringBuilding().IsMatch(l.Line));

    // $" $$""" $@" @$" | string.Format( string.Concat( | StringBuilder | "… + or + "…
    [GeneratedRegex(@"\$+@?""|@\$""|\b[Ss]tring\.(Format|Concat)\s*\(|\bStringBuilder\b|""\s*\+|\+\s*""")]
    private static partial Regex StringBuilding();

    [GeneratedRegex(@"^using (Dapper|Npgsql)\b", RegexOptions.Multiline)]
    private static partial Regex UsesDatabase();

    // NEW: every .cs file of the API, without build output
    private static IEnumerable<string> SourceFiles(string root) =>
        Directory.EnumerateFiles(root, "*.cs", SearchOption.AllDirectories)
            .Where(f => !f.Split(Path.DirectorySeparatorChar).Any(part => part is "bin" or "obj"));

    // CHANGED: the files above that use Dapper or Npgsql
    private static IEnumerable<string> DatabaseFiles(string root) =>
        SourceFiles(root).Where(f => UsesDatabase().IsMatch(File.ReadAllText(f)));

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