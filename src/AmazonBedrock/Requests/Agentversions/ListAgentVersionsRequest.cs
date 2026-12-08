using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Agentversions;

/// <summary>
/// The inputs of the ListAgentVersions operation.
/// </summary>
public sealed record ListAgentVersionsRequest
{
    /// <summary>
    /// The unique identifier of the agent.
    /// </summary>
    public required string AgentId { get; init; }

    public AgentsAgentversionsRequest? Body { get; init; }
}
