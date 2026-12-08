namespace AmazonBedrock.Requests.Browsers;

/// <summary>
/// The inputs of the DeleteBrowser operation.
/// </summary>
public sealed record DeleteBrowserRequest
{
    /// <summary>
    /// The unique identifier of the browser to delete.
    /// </summary>
    public required string BrowserId { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier to ensure idempotency of the request.
    /// </summary>
    public string? ClientToken { get; init; }
}
