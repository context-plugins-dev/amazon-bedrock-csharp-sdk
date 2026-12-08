using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the IngestData operation.
/// </summary>
public sealed record IngestDataRequest
{
    /// <summary>
    /// The identifier of the AgentCore Memory resource to ingest content into.
    /// </summary>
    public required string MemoryId { get; init; }

    public MemoriesIngestRequest? Body { get; init; }
}
