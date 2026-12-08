using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.KnowledgeBases;

/// <summary>
/// The inputs of the UpdateKnowledgeBase operation.
/// </summary>
public sealed record UpdateKnowledgeBaseRequest
{
    /// <summary>
    /// The unique identifier of the knowledge base to update.
    /// </summary>
    public required string KnowledgeBaseId { get; init; }

    public KnowledgebasesRequestUpdateKnowledgeBase? Body { get; init; }
}
