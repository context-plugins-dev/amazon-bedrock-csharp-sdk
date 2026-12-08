namespace AmazonBedrock.Requests.Agentaliases;

/// <summary>
/// The inputs of the DeleteAgentAlias operation.
/// </summary>
public sealed record DeleteAgentAliasRequest
{
    /// <summary>
    /// The unique identifier of the agent that the alias belongs to.
    /// </summary>
    public required string AgentId { get; init; }

    /// <summary>
    /// The unique identifier of the alias to delete.
    /// </summary>
    public required string AgentAliasId { get; init; }
}
