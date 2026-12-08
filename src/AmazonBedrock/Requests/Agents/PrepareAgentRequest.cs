namespace AmazonBedrock.Requests.Agents;

/// <summary>
/// The inputs of the PrepareAgent operation.
/// </summary>
public sealed record PrepareAgentRequest
{
    /// <summary>
    /// The unique identifier of the agent for which to create a DRAFT version.
    /// </summary>
    public required string AgentId { get; init; }
}
