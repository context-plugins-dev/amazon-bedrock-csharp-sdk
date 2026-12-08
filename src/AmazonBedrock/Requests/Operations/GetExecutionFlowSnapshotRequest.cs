namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the GetExecutionFlowSnapshot operation.
/// </summary>
public sealed record GetExecutionFlowSnapshotRequest
{
    /// <summary>
    /// The unique identifier of the flow.
    /// </summary>
    public required string FlowIdentifier { get; init; }

    /// <summary>
    /// The unique identifier of the flow alias used for the flow execution.
    /// </summary>
    public required string FlowAliasIdentifier { get; init; }

    /// <summary>
    /// The unique identifier of the flow execution.
    /// </summary>
    public required string ExecutionIdentifier { get; init; }
}
