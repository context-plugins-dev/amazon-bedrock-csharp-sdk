using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.KnowledgeBases;

/// <summary>
/// The inputs of the UpdateAgentKnowledgeBase operation.
/// </summary>
public sealed record UpdateAgentKnowledgeBaseRequest
{
    /// <summary>
    /// The unique identifier of the agent associated with the knowledge base that you want to update.
    /// </summary>
    public required string AgentId { get; init; }

    /// <summary>
    /// The version of the agent associated with the knowledge base that you want to update.
    /// </summary>
    public required string AgentVersion { get; init; }

    /// <summary>
    /// The unique identifier of the knowledge base that has been associated with an agent.
    /// </summary>
    public required string KnowledgeBaseId { get; init; }

    public AgentsAgentversionsKnowledgebasesKnowledgeBaseIdRequest? Body { get; init; }
}
