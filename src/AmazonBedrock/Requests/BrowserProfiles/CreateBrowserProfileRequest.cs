using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.BrowserProfiles;

/// <summary>
/// The inputs of the CreateBrowserProfile operation.
/// </summary>
public sealed record CreateBrowserProfileRequest
{
    public BrowserProfilesRequest? Body { get; init; }
}
