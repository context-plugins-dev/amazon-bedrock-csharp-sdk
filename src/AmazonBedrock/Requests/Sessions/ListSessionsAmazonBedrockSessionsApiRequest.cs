using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Sessions;

/// <summary>
/// The inputs of the ListSessionsAmazonBedrockSessionsApi operation.
/// </summary>
public sealed record ListSessionsAmazonBedrockSessionsApiRequest
{
    /// <summary>
    /// The identifier of the AgentCore Memory resource for which to list sessions.
    /// </summary>
    public required string MemoryId { get; init; }

    /// <summary>
    /// The identifier of the actor for which to list sessions.
    /// </summary>
    public required string ActorId { get; init; }

    public MemoriesActorSessionsRequest? Body { get; init; }
}
