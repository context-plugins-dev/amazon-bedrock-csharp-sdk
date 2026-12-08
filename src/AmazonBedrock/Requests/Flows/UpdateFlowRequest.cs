using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Flows;

/// <summary>
/// The inputs of the UpdateFlow operation.
/// </summary>
public sealed record UpdateFlowRequest
{
    /// <summary>
    /// The unique identifier of the flow.
    /// </summary>
    public required string FlowIdentifier { get; init; }

    public FlowsRequest? Body { get; init; }
}
