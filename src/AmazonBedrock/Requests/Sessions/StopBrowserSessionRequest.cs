using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Sessions;

/// <summary>
/// The inputs of the StopBrowserSession operation.
/// </summary>
public sealed record StopBrowserSessionRequest
{
    /// <summary>
    /// The unique identifier of the browser associated with the session.
    /// </summary>
    public required string BrowserIdentifier { get; init; }

    /// <summary>
    /// The unique identifier of the browser session to stop.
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

    public BrowsersSessionsStopRequest? Body { get; init; }
}
