using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Versions;

/// <summary>
/// The inputs of the CreateFlowVersion operation.
/// </summary>
public sealed record CreateFlowVersionRequest
{
    /// <summary>
    /// The unique identifier of the flow that you want to create a version of.
    /// </summary>
    public required string FlowIdentifier { get; init; }

    public FlowsVersionsRequest? Body { get; init; }
}
