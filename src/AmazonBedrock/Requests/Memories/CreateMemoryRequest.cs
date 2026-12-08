using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Memories;

/// <summary>
/// The inputs of the CreateMemory operation.
/// </summary>
public sealed record CreateMemoryRequest
{
    public MemoriesCreateRequest? Body { get; init; }
}
