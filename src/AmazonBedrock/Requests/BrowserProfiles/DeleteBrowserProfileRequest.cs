namespace AmazonBedrock.Requests.BrowserProfiles;

/// <summary>
/// The inputs of the DeleteBrowserProfile operation.
/// </summary>
public sealed record DeleteBrowserProfileRequest
{
    /// <summary>
    /// The unique identifier of the browser profile to delete.
    /// </summary>
    public required string ProfileId { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier to ensure idempotency of the request.
    /// </summary>
    public string? ClientToken { get; init; }
}
