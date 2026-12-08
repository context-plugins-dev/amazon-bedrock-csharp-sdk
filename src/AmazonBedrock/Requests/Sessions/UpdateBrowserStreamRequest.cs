using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Sessions;

/// <summary>
/// The inputs of the UpdateBrowserStream operation.
/// </summary>
public sealed record UpdateBrowserStreamRequest
{
    /// <summary>
    /// The identifier of the browser.
    /// </summary>
    public required string BrowserIdentifier { get; init; }

    /// <summary>
    /// The identifier of the browser session.
    /// </summary>
    public required string SessionId { get; init; }

    public BrowsersSessionsStreamsUpdateRequest? Body { get; init; }
}
