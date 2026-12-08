using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Sessions;

/// <summary>
/// The inputs of the StartCodeInterpreterSession operation.
/// </summary>
public sealed record StartCodeInterpreterSessionRequest
{
    /// <summary>
    /// The unique identifier of the code interpreter to use for this session. This identifier specifies which code interpreter environment to initialize for the session.
    /// </summary>
    public required string CodeInterpreterIdentifier { get; init; }

    /// <summary>
    /// The trace identifier for request tracking.
    /// </summary>
    public string? XAmznTraceId { get; init; }

    /// <summary>
    /// The parent trace information for distributed tracing.
    /// </summary>
    public string? Traceparent { get; init; }

    public CodeInterpretersSessionsStartRequest? Body { get; init; }
}
