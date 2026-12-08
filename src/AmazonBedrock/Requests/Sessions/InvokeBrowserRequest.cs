using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Sessions;

/// <summary>
/// The inputs of the InvokeBrowser operation.
/// </summary>
public sealed record InvokeBrowserRequest
{
    /// <summary>
    /// The unique identifier of the browser associated with the session. This must match the identifier used when creating the session with StartBrowserSession.
    /// </summary>
    public required string BrowserIdentifier { get; init; }

    /// <summary>
    /// The unique identifier of the browser session on which to perform the action. This must be an active session created with StartBrowserSession.
    /// </summary>
    public required string XAmznBrowserSessionId { get; init; }

    public BrowsersSessionsInvokeRequest? Body { get; init; }
}
