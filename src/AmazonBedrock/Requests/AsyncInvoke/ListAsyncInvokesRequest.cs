using System;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Requests.AsyncInvoke;

/// <summary>
/// The inputs of the ListAsyncInvokes operation.
/// </summary>
public sealed record ListAsyncInvokesRequest
{
    /// <summary>
    /// Include invocations submitted after this time.
    /// </summary>
    public DateTimeOffset? SubmitTimeAfter { get; init; }

    /// <summary>
    /// Include invocations submitted before this time.
    /// </summary>
    public DateTimeOffset? SubmitTimeBefore { get; init; }

    /// <summary>
    /// Filter invocations by status.
    /// </summary>
    public StatusEquals? StatusEquals { get; init; }

    /// <summary>
    /// The maximum number of invocations to return in one page of results.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Specify the pagination token from a previous request to retrieve the next page of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// How to sort the response.
    /// </summary>
    public SortByAmazonBedrockAsyncInvokeApi? SortBy { get; init; }

    /// <summary>
    /// The sorting order for the response.
    /// </summary>
    public SortOrder? SortOrder { get; init; }
}
