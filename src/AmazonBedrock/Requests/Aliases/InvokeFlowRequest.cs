using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Aliases;

/// <summary>
/// The inputs of the InvokeFlow operation.
/// </summary>
public sealed record InvokeFlowRequest
{
    /// <summary>
    /// The unique identifier of the flow.
    /// </summary>
    public required string FlowIdentifier { get; init; }

    /// <summary>
    /// The unique identifier of the flow alias.
    /// </summary>
    public required string FlowAliasIdentifier { get; init; }

    public FlowsAliasesRequestInvokeFlow? Body { get; init; }
}
