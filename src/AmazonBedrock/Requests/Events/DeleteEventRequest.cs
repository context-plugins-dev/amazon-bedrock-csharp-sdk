namespace AmazonBedrock.Requests.Events;

/// <summary>
/// The inputs of the DeleteEvent operation.
/// </summary>
public sealed record DeleteEventRequest
{
    /// <summary>
    /// The identifier of the AgentCore Memory resource from which to delete the event.
    /// </summary>
    public required string MemoryId { get; init; }

    /// <summary>
    /// The identifier of the session containing the event to delete.
    /// </summary>
    public required string SessionId { get; init; }

    /// <summary>
    /// The identifier of the event to delete.
    /// </summary>
    public required string EventId { get; init; }

    /// <summary>
    /// The identifier of the actor associated with the event to delete.
    /// </summary>
    public required string ActorId { get; init; }
}
