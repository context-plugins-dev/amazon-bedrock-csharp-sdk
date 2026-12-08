using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the ListActors operation.
/// </summary>
public sealed record ListActorsRequest
{
    /// <summary>
    /// The identifier of the AgentCore Memory resource for which to list actors.
    /// </summary>
    public required string MemoryId { get; init; }

    public MemoriesActorsRequest? Body { get; init; }
}
