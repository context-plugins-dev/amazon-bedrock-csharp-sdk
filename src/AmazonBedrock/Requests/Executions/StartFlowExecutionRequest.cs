using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Executions;

/// <summary>
/// The inputs of the StartFlowExecution operation.
/// </summary>
public sealed record StartFlowExecutionRequest
{
    /// <summary>
    /// The unique identifier of the flow to execute.
    /// </summary>
    public required string FlowIdentifier { get; init; }

    /// <summary>
    /// The unique identifier of the flow alias to use for the flow execution.
    /// </summary>
    public required string FlowAliasIdentifier { get; init; }

    public FlowsAliasesExecutionsRequest? Body { get; init; }
}
