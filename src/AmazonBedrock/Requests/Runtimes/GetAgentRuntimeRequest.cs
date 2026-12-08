namespace AmazonBedrock.Requests.Runtimes;

/// <summary>
/// The inputs of the GetAgentRuntime operation.
/// </summary>
public sealed record GetAgentRuntimeRequest
{
    /// <summary>
    /// The unique identifier of the AgentCore Runtime to retrieve.
    /// </summary>
    public required string AgentRuntimeId { get; init; }

    /// <summary>
    /// The version of the AgentCore Runtime to retrieve.
    /// </summary>
    public string? Version { get; init; }
}
