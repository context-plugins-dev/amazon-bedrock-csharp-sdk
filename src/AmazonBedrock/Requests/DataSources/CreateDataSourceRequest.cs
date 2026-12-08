using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.DataSources;

/// <summary>
/// The inputs of the CreateDataSource operation.
/// </summary>
public sealed record CreateDataSourceRequest
{
    /// <summary>
    /// The unique identifier of the knowledge base to which to add the data source.
    /// </summary>
    public required string KnowledgeBaseId { get; init; }

    public KnowledgebasesDatasourcesRequest? Body { get; init; }
}
