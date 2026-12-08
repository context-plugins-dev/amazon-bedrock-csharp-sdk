using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Requests.Recommendations;

/// <summary>
/// The inputs of the ListRecommendations operation.
/// </summary>
public sealed record ListRecommendationsRequest
{
    /// <summary>
    /// The maximum number of results to return in the response. If the total number of results is greater than this value, use the token returned in the response in the nextToken field when making another request to return the next batch of results.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// If the total number of results is greater than the maxResults value provided in the request, enter the token returned in the nextToken field in the response in this field to return the next batch of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// Optional filter to return only recommendations with the specified status.
    /// </summary>
    public StatusListRecommendations? Status { get; init; }
}
