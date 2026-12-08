using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the SaveBrowserSessionProfile operation.
/// </summary>
public sealed record SaveBrowserSessionProfileRequest
{
    /// <summary>
    /// The unique identifier for the browser profile. This identifier is used to reference the profile when starting new browser sessions. The identifier must follow the pattern of an alphanumeric name (up to 48 characters) followed by a hyphen and a 10-character alphanumeric suffix.
    /// </summary>
    public required string ProfileIdentifier { get; init; }

    /// <summary>
    /// The trace identifier for request tracking.
    /// </summary>
    public string? XAmznTraceId { get; init; }

    /// <summary>
    /// The parent trace information for distributed tracing.
    /// </summary>
    public string? Traceparent { get; init; }

    public BrowserProfilesSaveRequest? Body { get; init; }
}
