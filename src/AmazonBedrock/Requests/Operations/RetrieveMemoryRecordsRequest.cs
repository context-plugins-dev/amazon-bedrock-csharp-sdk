using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the RetrieveMemoryRecords operation.
/// </summary>
public sealed record RetrieveMemoryRecordsRequest
{
    /// <summary>
    /// The identifier of the AgentCore Memory resource from which to retrieve memory records.
    /// </summary>
    public required string MemoryId { get; init; }

    public MemoriesRetrieveRequest? Body { get; init; }
}
