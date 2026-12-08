using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Requests.Browsers;

/// <summary>
/// The inputs of the ListBrowsers operation.
/// </summary>
public sealed record ListBrowsersRequest
{
    /// <summary>
    /// The maximum number of results to return in a single call. The default value is 10. The maximum value is 50.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next set of results. Use the value returned in the previous response in the next request to retrieve the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The type of browsers to list. If not specified, all browser types are returned.
    /// </summary>
    public TypeListBrowsers? Type { get; init; }
}
