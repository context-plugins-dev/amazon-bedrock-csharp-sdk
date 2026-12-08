using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Sessions;

/// <summary>
/// The inputs of the ListBrowserSessions operation.
/// </summary>
public sealed record ListBrowserSessionsRequest
{
    /// <summary>
    /// The unique identifier of the browser to list sessions for. If specified, only sessions for this browser are returned. If not specified, sessions for all browsers are returned.
    /// </summary>
    public required string BrowserIdentifier { get; init; }

    public BrowsersSessionsListRequest? Body { get; init; }
}
