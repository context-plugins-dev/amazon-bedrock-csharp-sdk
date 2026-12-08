namespace AmazonBedrock.Requests.DataSources;

/// <summary>
/// The inputs of the DeleteDataSource operation.
/// </summary>
public sealed record DeleteDataSourceRequest
{
    /// <summary>
    /// The unique identifier of the knowledge base from which to delete the data source.
    /// </summary>
    public required string KnowledgeBaseId { get; init; }

    /// <summary>
    /// The unique identifier of the data source to delete.
    /// </summary>
    public required string DataSourceId { get; init; }
}
