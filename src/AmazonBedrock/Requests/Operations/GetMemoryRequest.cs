using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the GetMemory operation.
/// </summary>
public sealed record GetMemoryRequest
{
    /// <summary>
    /// The unique identifier of the memory to retrieve.
    /// </summary>
    public required string MemoryId { get; init; }

    /// <summary>
    /// The level of detail to return for the memory.
    /// </summary>
    public View? View { get; init; }
}
