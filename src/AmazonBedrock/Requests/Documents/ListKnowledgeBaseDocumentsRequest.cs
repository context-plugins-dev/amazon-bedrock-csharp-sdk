using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Documents;

/// <summary>
/// The inputs of the ListKnowledgeBaseDocuments operation.
/// </summary>
public sealed record ListKnowledgeBaseDocumentsRequest
{
    /// <summary>
    /// The unique identifier of the knowledge base that is connected to the data source.
    /// </summary>
    public required string KnowledgeBaseId { get; init; }

    /// <summary>
    /// The unique identifier of the data source that contains the documents.
    /// </summary>
    public required string DataSourceId { get; init; }

    public KnowledgebasesDatasourcesDocumentsRequestListKnowledgeBaseDocuments? Body { get; init; }
}
