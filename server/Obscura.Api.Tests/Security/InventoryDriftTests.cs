using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Obscura.Api.Tests.Infrastructure;

namespace Obscura.Api.Tests.Security;

// M1 kept true after E6: every endpoint the API maps has a section in docs/notes/E6-inventory.md,
// and every section is a real endpoint
// A new endpoint (E7, E8, Tier 2) fails here until its inputs are in the inventory
[Collection(DatabaseCollection.Name)]
public sealed partial class InventoryDriftTests
{
    private static readonly string[] InventoryFile = ["docs", "notes", "E6-inventory.md"];

    private readonly DatabaseFixture _db;

    public InventoryDriftTests(DatabaseFixture db) => _db = db;

    [Fact]
    public void EveryEndpoint_HasAnInventorySection_AndEverySectionIsAnEndpoint()
    {
        // The routing table of the real app: every Map* call, also from route groups
        var mapped = _db.Factory.Services.GetRequiredService<EndpointDataSource>().Endpoints
            .OfType<RouteEndpoint>()
            .SelectMany(e => e.Metadata.GetMetadata<HttpMethodMetadata>() is { } methods
                ? methods.HttpMethods.Select(method => $"{method} {e.RoutePattern.RawText}")
                : new[] { $"ANY {e.RoutePattern.RawText}" })
            .Order()
            .ToList();

        var inventory = Section().Matches(File.ReadAllText(InventoryPath()))
            .Select(m => $"{m.Groups["method"].Value} {m.Groups["route"].Value}")
            .Order()
            .ToList();

        Assert.Equal(mapped, inventory);
    }

    // A section heading: ### 7. `GET /api/account/history` (session), ...
    [GeneratedRegex(@"^### \d+\. `(?<method>[A-Z]+) (?<route>/[^`\s]+)`", RegexOptions.Multiline)]
    private static partial Regex Section();

    // The test runs from Obscura.Api.Tests/bin/...: walk up to the repository root
    private static string InventoryPath()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine([dir.FullName, .. InventoryFile])))
            dir = dir.Parent;
        return dir is null
            ? throw new FileNotFoundException("docs/notes/E6-inventory.md not found above the test output.")
            : Path.Combine([dir.FullName, .. InventoryFile]);
    }
}