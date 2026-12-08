namespace AmazonBedrock.Requests.KnowledgeBases;

/// <summary>
/// The inputs of the GetAgentKnowledgeBase operation.
/// </summary>
public sealed record GetAgentKnowledgeBaseRequest
{
    /// <summary>
    /// The unique identifier of the agent with which the knowledge base is associated.
    /// </summary>
    public required string AgentId { get; init; }

    /// <summary>
    /// The version of the agent with which the knowledge base is associated.
    /// </summary>
    public required string AgentVersion { get; init; }

    /// <summary>
    /// The unique identifier of the knowledge base associated with the agent.
    /// </summary>
    public required string KnowledgeBaseId { get; init; }
}
