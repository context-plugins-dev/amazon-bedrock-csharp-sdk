namespace AmazonBedrock.Requests.Stop;

/// <summary>
/// The inputs of the StopFlowExecution operation.
/// </summary>
public sealed record StopFlowExecutionRequest
{
    /// <summary>
    /// The unique identifier of the flow.
    /// </summary>
    public required string FlowIdentifier { get; init; }

    /// <summary>
    /// The unique identifier of the flow alias used for the execution.
    /// </summary>
    public required string FlowAliasIdentifier { get; init; }

    /// <summary>
    /// The unique identifier of the flow execution to stop.
    /// </summary>
    public required string ExecutionIdentifier { get; init; }
}
