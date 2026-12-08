using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Agentcollaborators;

/// <summary>
/// The inputs of the AssociateAgentCollaborator operation.
/// </summary>
public sealed record AssociateAgentCollaboratorRequest
{
    /// <summary>
    /// The agent's ID.
    /// </summary>
    public required string AgentId { get; init; }

    /// <summary>
    /// An agent version.
    /// </summary>
    public required string AgentVersion { get; init; }

    public AgentsAgentversionsAgentcollaboratorsRequest? Body { get; init; }
}
