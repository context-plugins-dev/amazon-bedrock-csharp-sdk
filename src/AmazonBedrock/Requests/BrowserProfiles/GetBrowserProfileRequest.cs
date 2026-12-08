namespace AmazonBedrock.Requests.BrowserProfiles;

/// <summary>
/// The inputs of the GetBrowserProfile operation.
/// </summary>
public sealed record GetBrowserProfileRequest
{
    /// <summary>
    /// The unique identifier of the browser profile to retrieve.
    /// </summary>
    public required string ProfileId { get; init; }
}
