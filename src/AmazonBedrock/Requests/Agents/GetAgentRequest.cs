namespace AmazonBedrock.Requests.Agents;

/// <summary>
/// The inputs of the GetAgent operation.
/// </summary>
public sealed record GetAgentRequest
{
    /// <summary>
    /// The unique identifier of the agent.
    /// </summary>
    public required string AgentId { get; init; }
}
