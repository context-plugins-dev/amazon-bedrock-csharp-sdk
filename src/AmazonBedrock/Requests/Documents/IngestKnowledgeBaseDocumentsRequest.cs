using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Documents;

/// <summary>
/// The inputs of the IngestKnowledgeBaseDocuments operation.
/// </summary>
public sealed record IngestKnowledgeBaseDocumentsRequest
{
    /// <summary>
    /// The unique identifier of the knowledge base to ingest the documents into.
    /// </summary>
    public required string KnowledgeBaseId { get; init; }

    /// <summary>
    /// The unique identifier of the data source connected to the knowledge base that you're adding documents to.
    /// </summary>
    public required string DataSourceId { get; init; }

    public KnowledgebasesDatasourcesDocumentsRequest? Body { get; init; }
}
