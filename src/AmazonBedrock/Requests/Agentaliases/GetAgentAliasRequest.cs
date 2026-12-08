namespace AmazonBedrock.Requests.Agentaliases;

/// <summary>
/// The inputs of the GetAgentAlias operation.
/// </summary>
public sealed record GetAgentAliasRequest
{
    /// <summary>
    /// The unique identifier of the agent to which the alias to get information belongs.
    /// </summary>
    public required string AgentId { get; init; }

    /// <summary>
    /// The unique identifier of the alias for which to get information.
    /// </summary>
    public required string AgentAliasId { get; init; }
}
