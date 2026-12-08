using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Requests.AdvancedPromptOptimizationJobs;

/// <summary>
/// The inputs of the ListAdvancedPromptOptimizationJobs operation.
/// </summary>
public sealed record ListAdvancedPromptOptimizationJobsRequest
{
    /// <summary>
    /// The maximum number of results to return in the response.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// If the total number of results is greater than the maxResults value provided in the request, use this token in a subsequent request to get the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The field to sort the results by.
    /// </summary>
    public SortBy? SortBy { get; init; }

    /// <summary>
    /// The sort order for the results.
    /// </summary>
    public SortOrder? SortOrder { get; init; }
}
