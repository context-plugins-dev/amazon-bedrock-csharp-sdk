using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.AbTests;

/// <summary>
/// The inputs of the UpdateAbTest operation.
/// </summary>
public sealed record UpdateAbTestRequest
{
    /// <summary>
    /// The unique identifier of the A/B test to update.
    /// </summary>
    public required string AbTestId { get; init; }

    public AbTestsRequestUpdateAbTest? Body { get; init; }
}
