using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Memoryrecords;

/// <summary>
/// The inputs of the BatchCreateMemoryRecords operation.
/// </summary>
public sealed record BatchCreateMemoryRecordsRequest
{
    /// <summary>
    /// The unique ID of the memory resource where records will be created.
    /// </summary>
    public required string MemoryId { get; init; }

    public MemoriesMemoryRecordsBatchCreateRequest? Body { get; init; }
}
