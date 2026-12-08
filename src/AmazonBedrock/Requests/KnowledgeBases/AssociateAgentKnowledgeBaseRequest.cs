using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.KnowledgeBases;

/// <summary>
/// The inputs of the AssociateAgentKnowledgeBase operation.
/// </summary>
public sealed record AssociateAgentKnowledgeBaseRequest
{
    /// <summary>
    /// The unique identifier of the agent with which you want to associate the knowledge base.
    /// </summary>
    public required string AgentId { get; init; }

    /// <summary>
    /// The version of the agent with which you want to associate the knowledge base.
    /// </summary>
    public required string AgentVersion { get; init; }

    public AgentsAgentversionsKnowledgebasesRequest? Body { get; init; }
}
