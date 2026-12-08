namespace AmazonBedrock.Requests.Browsers;

/// <summary>
/// The inputs of the GetBrowser operation.
/// </summary>
public sealed record GetBrowserRequest
{
    /// <summary>
    /// The unique identifier of the browser to retrieve.
    /// </summary>
    public required string BrowserId { get; init; }
}
