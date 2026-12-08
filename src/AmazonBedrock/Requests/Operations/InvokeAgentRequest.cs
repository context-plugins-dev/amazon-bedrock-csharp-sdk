using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the InvokeAgent operation.
/// </summary>
public sealed record InvokeAgentRequest
{
    /// <summary>
    /// The unique identifier of the agent to use.
    /// </summary>
    public required string AgentId { get; init; }

    /// <summary>
    /// The alias of the agent to use.
    /// </summary>
    public required string AgentAliasId { get; init; }

    /// <summary>
    /// The unique identifier of the session. Use the same value across requests to continue the same conversation.
    /// </summary>
    public required string SessionId { get; init; }

    /// <summary>
    /// The ARN of the resource making the request.
    /// </summary>
    public string? XAmzSourceArn { get; init; }

    public AgentsAgentAliasesSessionsSessionIdTextRequest? Body { get; init; }
}
