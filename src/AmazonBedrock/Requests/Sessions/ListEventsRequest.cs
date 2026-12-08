using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Sessions;

/// <summary>
/// The inputs of the ListEvents operation.
/// </summary>
public sealed record ListEventsRequest
{
    /// <summary>
    /// The identifier of the AgentCore Memory resource for which to list events.
    /// </summary>
    public required string MemoryId { get; init; }

    /// <summary>
    /// The identifier of the session for which to list events.
    /// </summary>
    public required string SessionId { get; init; }

    /// <summary>
    /// The identifier of the actor for which to list events.
    /// </summary>
    public required string ActorId { get; init; }

    public MemoriesActorSessionsSessionIdRequest? Body { get; init; }
}
