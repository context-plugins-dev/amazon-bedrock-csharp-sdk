using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.KnowledgeBases;

/// <summary>
/// The inputs of the ListKnowledgeBases operation.
/// </summary>
public sealed record ListKnowledgeBasesRequest
{
    public KnowledgebasesRequestListKnowledgeBases? Body { get; init; }
}
