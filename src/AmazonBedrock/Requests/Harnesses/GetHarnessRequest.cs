namespace AmazonBedrock.Requests.Harnesses;

/// <summary>
/// The inputs of the GetHarness operation.
/// </summary>
public sealed record GetHarnessRequest
{
    /// <summary>
    /// The ID of the harness to retrieve.
    /// </summary>
    public required string HarnessId { get; init; }

    /// <summary>
    /// Specific version of the harness to retrieve. If omitted, returns the current Harness configuration, including its status.
    /// </summary>
    public string? HarnessVersion { get; init; }
}
