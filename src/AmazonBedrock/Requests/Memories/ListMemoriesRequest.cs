using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Memories;

/// <summary>
/// The inputs of the ListMemories operation.
/// </summary>
public sealed record ListMemoriesRequest
{
    public MemoriesRequest? Body { get; init; }
}
