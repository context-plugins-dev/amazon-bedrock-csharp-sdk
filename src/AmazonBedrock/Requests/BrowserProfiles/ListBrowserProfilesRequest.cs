using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.BrowserProfiles;

/// <summary>
/// The inputs of the ListBrowserProfiles operation.
/// </summary>
public sealed record ListBrowserProfilesRequest
{
    /// <summary>
    /// The maximum number of results to return in the response.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// A token to retrieve the next page of results.
    /// </summary>
    public string? NextToken { get; init; }

    public BrowserProfilesRequestListBrowserProfiles? Body { get; init; }
}
