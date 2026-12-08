using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the UpdateMemory operation.
/// </summary>
public sealed record UpdateMemoryRequest
{
    /// <summary>
    /// The unique identifier of the memory to update.
    /// </summary>
    public required string MemoryId { get; init; }

    public MemoriesUpdateRequest? Body { get; init; }
}
