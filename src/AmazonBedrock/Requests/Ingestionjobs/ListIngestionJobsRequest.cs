using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Ingestionjobs;

/// <summary>
/// The inputs of the ListIngestionJobs operation.
/// </summary>
public sealed record ListIngestionJobsRequest
{
    /// <summary>
    /// The unique identifier of the knowledge base for the list of data ingestion jobs.
    /// </summary>
    public required string KnowledgeBaseId { get; init; }

    /// <summary>
    /// The unique identifier of the data source for the list of data ingestion jobs.
    /// </summary>
    public required string DataSourceId { get; init; }

    public KnowledgebasesDatasourcesIngestionjobsRequest? Body { get; init; }
}
