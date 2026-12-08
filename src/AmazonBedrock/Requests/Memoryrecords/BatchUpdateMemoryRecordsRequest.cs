using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Memoryrecords;

/// <summary>
/// The inputs of the BatchUpdateMemoryRecords operation.
/// </summary>
public sealed record BatchUpdateMemoryRecordsRequest
{
    /// <summary>
    /// The unique ID of the memory resource where records will be updated.
    /// </summary>
    public required string MemoryId { get; init; }

    public MemoriesMemoryRecordsBatchUpdateRequest? Body { get; init; }
}
