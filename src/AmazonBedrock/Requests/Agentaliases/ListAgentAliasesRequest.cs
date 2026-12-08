using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Agentaliases;

/// <summary>
/// The inputs of the ListAgentAliases operation.
/// </summary>
public sealed record ListAgentAliasesRequest
{
    /// <summary>
    /// The unique identifier of the agent.
    /// </summary>
    public required string AgentId { get; init; }

    public AgentsAgentaliasesRequestListAgentAliases? Body { get; init; }
}
