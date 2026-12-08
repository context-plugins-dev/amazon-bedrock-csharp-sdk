using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Actiongroups;

/// <summary>
/// The inputs of the CreateAgentActionGroup operation.
/// </summary>
public sealed record CreateAgentActionGroupRequest
{
    /// <summary>
    /// The unique identifier of the agent for which to create the action group.
    /// </summary>
    public required string AgentId { get; init; }

    /// <summary>
    /// The version of the agent for which to create the action group.
    /// </summary>
    public required string AgentVersion { get; init; }

    public AgentsAgentversionsActiongroupsRequest? Body { get; init; }
}
