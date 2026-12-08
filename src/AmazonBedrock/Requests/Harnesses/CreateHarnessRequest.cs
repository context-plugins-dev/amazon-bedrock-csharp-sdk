using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Harnesses;

/// <summary>
/// The inputs of the CreateHarness operation.
/// </summary>
public sealed record CreateHarnessRequest
{
    public HarnessesRequest? Body { get; init; }
}
