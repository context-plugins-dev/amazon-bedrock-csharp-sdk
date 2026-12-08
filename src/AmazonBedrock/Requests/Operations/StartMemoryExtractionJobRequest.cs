using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the StartMemoryExtractionJob operation.
/// </summary>
public sealed record StartMemoryExtractionJobRequest
{
    /// <summary>
    /// The unique identifier of the memory for which to start extraction jobs.
    /// </summary>
    public required string MemoryId { get; init; }

    public MemoriesExtractionJobsStartRequest? Body { get; init; }
}
