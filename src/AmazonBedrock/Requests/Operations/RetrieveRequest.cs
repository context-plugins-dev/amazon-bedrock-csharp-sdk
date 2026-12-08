using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the Retrieve operation.
/// </summary>
public sealed record RetrieveRequest
{
    /// <summary>
    /// The unique identifier of the knowledge base to query.
    /// </summary>
    public required string KnowledgeBaseId { get; init; }

    public KnowledgebasesRetrieveRequest? Body { get; init; }
}
