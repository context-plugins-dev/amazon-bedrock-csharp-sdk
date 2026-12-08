using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Events;

/// <summary>
/// The inputs of the CreateEvent operation.
/// </summary>
public sealed record CreateEventRequest
{
    /// <summary>
    /// The identifier of the AgentCore Memory resource in which to create the event.
    /// </summary>
    public required string MemoryId { get; init; }

    public MemoriesEventsRequest? Body { get; init; }
}
