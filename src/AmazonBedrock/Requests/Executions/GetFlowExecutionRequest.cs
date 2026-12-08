namespace AmazonBedrock.Requests.Executions;

/// <summary>
/// The inputs of the GetFlowExecution operation.
/// </summary>
public sealed record GetFlowExecutionRequest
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
    /// The unique identifier of the flow execution to retrieve.
    /// </summary>
    public required string ExecutionIdentifier { get; init; }
}
