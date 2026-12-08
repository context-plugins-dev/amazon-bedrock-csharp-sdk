using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Ingestionjobs;

/// <summary>
/// The inputs of the StartIngestionJob operation.
/// </summary>
public sealed record StartIngestionJobRequest
{
    /// <summary>
    /// The unique identifier of the knowledge base for the data ingestion job.
    /// </summary>
    public required string KnowledgeBaseId { get; init; }

    /// <summary>
    /// The unique identifier of the data source you want to ingest into your knowledge base.
    /// </summary>
    public required string DataSourceId { get; init; }

    public KnowledgebasesDatasourcesIngestionjobsRequestStartIngestionJob? Body { get; init; }
}
