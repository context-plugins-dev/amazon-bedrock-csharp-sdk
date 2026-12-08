using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Sessions;

/// <summary>
/// The inputs of the StopCodeInterpreterSession operation.
/// </summary>
public sealed record StopCodeInterpreterSessionRequest
{
    /// <summary>
    /// The unique identifier of the code interpreter associated with the session.
    /// </summary>
    public required string CodeInterpreterIdentifier { get; init; }

    /// <summary>
    /// The unique identifier of the code interpreter session to stop.
    /// </summary>
    public required string SessionId { get; init; }

    /// <summary>
    /// The trace identifier for request tracking.
    /// </summary>
    public string? XAmznTraceId { get; init; }

    /// <summary>
    /// The parent trace information for distributed tracing.
    /// </summary>
    public string? Traceparent { get; init; }

    public CodeInterpretersSessionsStopRequest? Body { get; init; }
}
