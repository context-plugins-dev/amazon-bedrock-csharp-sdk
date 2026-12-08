namespace AmazonBedrock.Requests.Stop;

/// <summary>
/// The inputs of the StopIngestionJob operation.
/// </summary>
public sealed record StopIngestionJobRequest
{
    /// <summary>
    /// The unique identifier of the knowledge base for the data ingestion job you want to stop.
    /// </summary>
    public required string KnowledgeBaseId { get; init; }

    /// <summary>
    /// The unique identifier of the data source for the data ingestion job you want to stop.
    /// </summary>
    public required string DataSourceId { get; init; }

    /// <summary>
    /// The unique identifier of the data ingestion job you want to stop.
    /// </summary>
    public required string IngestionJobId { get; init; }
}
