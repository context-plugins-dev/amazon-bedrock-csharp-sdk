using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the StopRuntimeSession operation.
/// </summary>
public sealed record StopRuntimeSessionRequest
{
    /// <summary>
    /// The ARN of the agent that contains the session that you want to stop.
    /// </summary>
    public required string AgentRuntimeArn { get; init; }

    /// <summary>
    /// Optional qualifier to specify an agent alias, such as prodcode&amp;gt; or dev. If you don't provide a value, the DEFAULT alias is used.
    /// </summary>
    public string? Qualifier { get; init; }

    /// <summary>
    /// The ID of the session that you want to stop.
    /// </summary>
    public required string XAmznBedrockAgentCoreRuntimeSessionId { get; init; }

    public RuntimesStopruntimesessionRequest? Body { get; init; }
}
