using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.KnowledgeBases;

/// <summary>
/// The inputs of the ListAgentKnowledgeBases operation.
/// </summary>
public sealed record ListAgentKnowledgeBasesRequest
{
    /// <summary>
    /// The unique identifier of the agent for which to return information about knowledge bases associated with it.
    /// </summary>
    public required string AgentId { get; init; }

    /// <summary>
    /// The version of the agent for which to return information about knowledge bases associated with it.
    /// </summary>
    public required string AgentVersion { get; init; }

    public AgentsAgentversionsKnowledgebasesRequestListAgentKnowledgeBases? Body { get; init; }
}
