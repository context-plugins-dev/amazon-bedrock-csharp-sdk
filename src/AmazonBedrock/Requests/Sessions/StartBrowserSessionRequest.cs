using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Sessions;

/// <summary>
/// The inputs of the StartBrowserSession operation.
/// </summary>
public sealed record StartBrowserSessionRequest
{
    /// <summary>
    /// The unique identifier of the browser to use for this session. This identifier specifies which browser environment to initialize for the session.
    /// </summary>
    public required string BrowserIdentifier { get; init; }

    /// <summary>
    /// The trace identifier for request tracking.
    /// </summary>
    public string? XAmznTraceId { get; init; }

    /// <summary>
    /// The parent trace information for distributed tracing.
    /// </summary>
    public string? Traceparent { get; init; }

    public BrowsersSessionsStartRequest? Body { get; init; }
}
