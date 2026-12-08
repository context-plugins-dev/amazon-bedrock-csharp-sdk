using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Actiongroups;

/// <summary>
/// The inputs of the UpdateAgentActionGroup operation.
/// </summary>
public sealed record UpdateAgentActionGroupRequest
{
    /// <summary>
    /// The unique identifier of the agent for which to update the action group.
    /// </summary>
    public required string AgentId { get; init; }

    /// <summary>
    /// The unique identifier of the agent version for which to update the action group.
    /// </summary>
    public required string AgentVersion { get; init; }

    /// <summary>
    /// The unique identifier of the action group.
    /// </summary>
    public required string ActionGroupId { get; init; }

    public AgentsAgentversionsActiongroupsActionGroupIdRequest? Body { get; init; }
}
