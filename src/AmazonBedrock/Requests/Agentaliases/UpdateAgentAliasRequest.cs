using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Agentaliases;

/// <summary>
/// The inputs of the UpdateAgentAlias operation.
/// </summary>
public sealed record UpdateAgentAliasRequest
{
    /// <summary>
    /// The unique identifier of the agent.
    /// </summary>
    public required string AgentId { get; init; }

    /// <summary>
    /// The unique identifier of the alias.
    /// </summary>
    public required string AgentAliasId { get; init; }

    public AgentsAgentaliasesRequestUpdateAgentAlias? Body { get; init; }
}
