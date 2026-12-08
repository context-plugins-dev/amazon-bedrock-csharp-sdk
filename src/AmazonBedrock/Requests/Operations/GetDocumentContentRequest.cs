using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the GetDocumentContent operation.
/// </summary>
public sealed record GetDocumentContentRequest
{
    /// <summary>
    /// The unique identifier of the knowledge base that contains the document.
    /// </summary>
    public required string KnowledgeBaseId { get; init; }

    /// <summary>
    /// The unique identifier of the data source that contains the document.
    /// </summary>
    public required string DataSourceId { get; init; }

    /// <summary>
    /// The unique identifier of the document to retrieve content for.
    /// </summary>
    public required string DocumentId { get; init; }

    public KnowledgebasesDatasourcesDocumentsDocumentIdContentRequest? Body { get; init; }
}
