namespace AmazonBedrock.Requests.Events;

/// <summary>
/// The inputs of the GetEvent operation.
/// </summary>
public sealed record GetEventRequest
{
    /// <summary>
    /// The identifier of the AgentCore Memory resource containing the event.
    /// </summary>
    public required string MemoryId { get; init; }

    /// <summary>
    /// The identifier of the session containing the event.
    /// </summary>
    public required string SessionId { get; init; }

    /// <summary>
    /// The identifier of the actor associated with the event.
    /// </summary>
    public required string ActorId { get; init; }

    /// <summary>
    /// The identifier of the event to retrieve.
    /// </summary>
    public required string EventId { get; init; }
}
