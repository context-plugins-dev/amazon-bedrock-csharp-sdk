using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Documents;

/// <summary>
/// The inputs of the GetKnowledgeBaseDocuments operation.
/// </summary>
public sealed record GetKnowledgeBaseDocumentsRequest
{
    /// <summary>
    /// The unique identifier of the knowledge base that is connected to the data source.
    /// </summary>
    public required string KnowledgeBaseId { get; init; }

    /// <summary>
    /// The unique identifier of the data source that contains the documents.
    /// </summary>
    public required string DataSourceId { get; init; }

    public KnowledgebasesDatasourcesDocumentsGetDocumentsRequest? Body { get; init; }
}
