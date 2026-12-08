namespace AmazonBedrock.Requests.Sessions;

/// <summary>
/// The inputs of the GetBrowserSession operation.
/// </summary>
public sealed record GetBrowserSessionRequest
{
    /// <summary>
    /// The unique identifier of the browser associated with the session.
    /// </summary>
    public required string BrowserIdentifier { get; init; }

    /// <summary>
    /// The unique identifier of the browser session to retrieve.
    /// </summary>
    public required string SessionId { get; init; }
}
