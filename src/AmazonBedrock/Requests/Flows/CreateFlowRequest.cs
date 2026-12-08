using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Flows;

/// <summary>
/// The inputs of the CreateFlow operation.
/// </summary>
public sealed record CreateFlowRequest
{
    public FlowsRequestCreateFlow? Body { get; init; }
}
