namespace AmazonBedrock.Requests.KnowledgeBases;

/// <summary>
/// The inputs of the DeleteKnowledgeBase operation.
/// </summary>
public sealed record DeleteKnowledgeBaseRequest
{
    /// <summary>
    /// The unique identifier of the knowledge base to delete.
    /// </summary>
    public required string KnowledgeBaseId { get; init; }
}
