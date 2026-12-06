namespace Obscura.Api.Transfers;

// Transfer limits, bound from the "Transfers" section of appsettings.json (E4)
// Caps what a hijacked session can move in one request
// Daily limits and step-up come with B4
public sealed class TransferOptions
{
    public const string SectionName = "Transfers";

    // Largest single transfer, in integer piconero
    public long MaxAmount { get; set; }
}