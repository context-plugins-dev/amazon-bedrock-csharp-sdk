using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Agentaliases;

/// <summary>
/// The inputs of the CreateAgentAlias operation.
/// </summary>
public sealed record CreateAgentAliasRequest
{
    /// <summary>
    /// The unique identifier of the agent.
    /// </summary>
    public required string AgentId { get; init; }

    public AgentsAgentaliasesRequest? Body { get; init; }
}
