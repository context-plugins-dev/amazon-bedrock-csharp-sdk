namespace AmazonBedrock.Requests.KnowledgeBases;

/// <summary>
/// The inputs of the DisassociateAgentKnowledgeBase operation.
/// </summary>
public sealed record DisassociateAgentKnowledgeBaseRequest
{
    /// <summary>
    /// The unique identifier of the agent from which to disassociate the knowledge base.
    /// </summary>
    public required string AgentId { get; init; }

    /// <summary>
    /// The version of the agent from which to disassociate the knowledge base.
    /// </summary>
    public required string AgentVersion { get; init; }

    /// <summary>
    /// The unique identifier of the knowledge base to disassociate.
    /// </summary>
    public required string KnowledgeBaseId { get; init; }
}
