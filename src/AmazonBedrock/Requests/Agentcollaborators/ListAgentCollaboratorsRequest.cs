using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Agentcollaborators;

/// <summary>
/// The inputs of the ListAgentCollaborators operation.
/// </summary>
public sealed record ListAgentCollaboratorsRequest
{
    /// <summary>
    /// The agent's ID.
    /// </summary>
    public required string AgentId { get; init; }

    /// <summary>
    /// The agent's version.
    /// </summary>
    public required string AgentVersion { get; init; }

    public AgentsAgentversionsAgentcollaboratorsRequestListAgentCollaborators? Body { get; init; }
}
