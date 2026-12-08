using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Memoryrecords;

/// <summary>
/// The inputs of the ListMemoryRecords operation.
/// </summary>
public sealed record ListMemoryRecordsRequest
{
    /// <summary>
    /// The identifier of the AgentCore Memory resource for which to list memory records.
    /// </summary>
    public required string MemoryId { get; init; }

    public MemoriesMemoryRecordsRequest? Body { get; init; }
}
