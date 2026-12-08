namespace AmazonBedrock.Requests.KnowledgeBases;

/// <summary>
/// The inputs of the GetKnowledgeBase operation.
/// </summary>
public sealed record GetKnowledgeBaseRequest
{
    /// <summary>
    /// The unique identifier of the knowledge base you want to get information on.
    /// </summary>
    public required string KnowledgeBaseId { get; init; }
}
