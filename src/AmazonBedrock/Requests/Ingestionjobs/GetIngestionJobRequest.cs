namespace AmazonBedrock.Requests.Ingestionjobs;

/// <summary>
/// The inputs of the GetIngestionJob operation.
/// </summary>
public sealed record GetIngestionJobRequest
{
    /// <summary>
    /// The unique identifier of the knowledge base for the data ingestion job you want to get information on.
    /// </summary>
    public required string KnowledgeBaseId { get; init; }

    /// <summary>
    /// The unique identifier of the data source for the data ingestion job you want to get information on.
    /// </summary>
    public required string DataSourceId { get; init; }

    /// <summary>
    /// The unique identifier of the data ingestion job you want to get information on.
    /// </summary>
    public required string IngestionJobId { get; init; }
}
