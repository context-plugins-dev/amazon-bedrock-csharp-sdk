using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.DataSources;

/// <summary>
/// The inputs of the UpdateDataSource operation.
/// </summary>
public sealed record UpdateDataSourceRequest
{
    /// <summary>
    /// The unique identifier of the knowledge base for the data source.
    /// </summary>
    public required string KnowledgeBaseId { get; init; }

    /// <summary>
    /// The unique identifier of the data source.
    /// </summary>
    public required string DataSourceId { get; init; }

    public KnowledgebasesDatasourcesRequestUpdateDataSource? Body { get; init; }
}
