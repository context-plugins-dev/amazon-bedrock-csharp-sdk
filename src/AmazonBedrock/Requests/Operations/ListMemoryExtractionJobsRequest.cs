using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the ListMemoryExtractionJobs operation.
/// </summary>
public sealed record ListMemoryExtractionJobsRequest
{
    /// <summary>
    /// The unique identifier of the memory to list extraction jobs for.
    /// </summary>
    public required string MemoryId { get; init; }

    public MemoriesExtractionJobsRequest? Body { get; init; }
}
