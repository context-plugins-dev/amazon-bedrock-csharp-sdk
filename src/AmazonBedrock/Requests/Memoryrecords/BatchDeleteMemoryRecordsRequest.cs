using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Memoryrecords;

/// <summary>
/// The inputs of the BatchDeleteMemoryRecords operation.
/// </summary>
public sealed record BatchDeleteMemoryRecordsRequest
{
    /// <summary>
    /// The unique ID of the memory resource where records will be deleted.
    /// </summary>
    public required string MemoryId { get; init; }

    public MemoriesMemoryRecordsBatchDeleteRequest? Body { get; init; }
}
