using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Runtimes;

/// <summary>
/// The inputs of the UpdateAgentRuntime operation.
/// </summary>
public sealed record UpdateAgentRuntimeRequest
{
    /// <summary>
    /// The unique identifier of the AgentCore Runtime to update.
    /// </summary>
    public required string AgentRuntimeId { get; init; }

    public RuntimesRequestUpdateAgentRuntime? Body { get; init; }
}
