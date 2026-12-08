namespace AmazonBedrock.Requests.Invocations;

/// <summary>
/// The inputs of the GetAgentCard operation.
/// </summary>
public sealed record GetAgentCardRequest
{
    /// <summary>
    /// The ARN of the AgentCore Runtime agent for which you want to get the A2A agent card.
    /// </summary>
    public required string AgentRuntimeArn { get; init; }

    /// <summary>
    /// Optional qualifier to specify an agent alias, such as prodcode&amp;gt; or dev. If you don't provide a value, the DEFAULT alias is used.
    /// </summary>
    public string? Qualifier { get; init; }

    /// <summary>
    /// The session ID that the AgentCore Runtime agent is using.
    /// </summary>
    public string? XAmznBedrockAgentCoreRuntimeSessionId { get; init; }
}
