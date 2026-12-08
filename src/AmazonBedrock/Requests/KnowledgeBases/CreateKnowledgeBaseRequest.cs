using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.KnowledgeBases;

/// <summary>
/// The inputs of the CreateKnowledgeBase operation.
/// </summary>
public sealed record CreateKnowledgeBaseRequest
{
    public KnowledgebasesRequest? Body { get; init; }
}
