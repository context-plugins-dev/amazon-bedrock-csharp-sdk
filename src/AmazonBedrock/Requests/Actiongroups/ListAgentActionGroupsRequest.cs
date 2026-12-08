using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Actiongroups;

/// <summary>
/// The inputs of the ListAgentActionGroups operation.
/// </summary>
public sealed record ListAgentActionGroupsRequest
{
    /// <summary>
    /// The unique identifier of the agent.
    /// </summary>
    public required string AgentId { get; init; }

    /// <summary>
    /// The version of the agent.
    /// </summary>
    public required string AgentVersion { get; init; }

    public AgentsAgentversionsActiongroupsRequestListAgentActionGroups? Body { get; init; }
}
