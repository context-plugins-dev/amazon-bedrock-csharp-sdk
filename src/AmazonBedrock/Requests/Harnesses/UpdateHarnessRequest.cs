using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Harnesses;

/// <summary>
/// The inputs of the UpdateHarness operation.
/// </summary>
public sealed record UpdateHarnessRequest
{
    /// <summary>
    /// The ID of the harness to update.
    /// </summary>
    public required string HarnessId { get; init; }

    public HarnessesRequestUpdateHarness? Body { get; init; }
}
