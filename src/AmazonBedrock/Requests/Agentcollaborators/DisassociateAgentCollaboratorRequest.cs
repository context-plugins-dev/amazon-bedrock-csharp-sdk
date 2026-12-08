namespace AmazonBedrock.Requests.Agentcollaborators;

/// <summary>
/// The inputs of the DisassociateAgentCollaborator operation.
/// </summary>
public sealed record DisassociateAgentCollaboratorRequest
{
    /// <summary>
    /// An agent ID.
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
}
