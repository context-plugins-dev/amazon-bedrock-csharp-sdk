namespace AmazonBedrock.Requests.Agentversions;

/// <summary>
/// The inputs of the GetAgentVersion operation.
/// </summary>
public sealed record GetAgentVersionRequest
{
    /// <summary>
    /// The unique identifier of the agent.
    /// </summary>
    public required string AgentId { get; init; }

    /// <summary>
    /// The version of the agent.
    /// </summary>
    public required string AgentVersion { get; init; }
}
