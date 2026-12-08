using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the GetIngestedDocumentAcl operation.
/// </summary>
public sealed record GetIngestedDocumentAclRequest
{
    /// <summary>
    /// The unique identifier of the knowledge base that contains the document.
    /// </summary>
    public required string KnowledgeBaseId { get; init; }

    /// <summary>
    /// The unique identifier of the data source that contains the document.
    /// </summary>
    public required string DataSourceId { get; init; }

    public KnowledgebasesDatasourcesGetIngestedDocumentAclRequest? Body { get; init; }
}
