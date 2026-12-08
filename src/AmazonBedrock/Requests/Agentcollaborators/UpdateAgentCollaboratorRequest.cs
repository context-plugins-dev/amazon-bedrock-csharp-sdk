using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Agentcollaborators;

/// <summary>
/// The inputs of the UpdateAgentCollaborator operation.
/// </summary>
public sealed record UpdateAgentCollaboratorRequest
{
    /// <summary>
    /// The agent's ID.
    /// </summary>
    public required string AgentId { get; init; }

    /// <summary>
    /// The agent's version.
    /// </summary>
    public required string AgentVersion { get; init; }

    /// <summary>
    /// The collaborator's ID.
    /// </summary>
    public required string CollaboratorId { get; init; }

    public AgentsAgentversionsAgentcollaboratorsCollaboratorIdRequest? Body { get; init; }
}
