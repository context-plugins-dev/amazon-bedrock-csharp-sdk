using System;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Requests.ModelCopyJobs;

/// <summary>
/// The inputs of the ListModelCopyJobs operation.
/// </summary>
public sealed record ListModelCopyJobsRequest
{
    /// <summary>
    /// Filters for model copy jobs created after the specified time.
    /// </summary>
    public DateTimeOffset? CreationTimeAfter { get; init; }

    /// <summary>
    /// Filters for model copy jobs created before the specified time.
    /// </summary>
    public DateTimeOffset? CreationTimeBefore { get; init; }

    /// <summary>
    /// Filters for model copy jobs whose status matches the value that you specify.
    /// </summary>
    public StatusEquals? StatusEquals { get; init; }

    /// <summary>
    /// Filters for model copy jobs in which the account that the source model belongs to is equal to the value that you specify.
    /// </summary>
    public string? SourceAccountEquals { get; init; }

    /// <summary>
    /// Filters for model copy jobs in which the Amazon Resource Name (ARN) of the source model to is equal to the value that you specify.
    /// </summary>
    public string? SourceModelArnEquals { get; init; }

    /// <summary>
    /// Filters for model copy jobs in which the name of the copied model contains the string that you specify.
    /// </summary>
    public string? OutputModelNameContains { get; init; }

    /// <summary>
    /// The maximum number of results to return in the response. If the total number of results is greater than this value, use the token returned in the response in the nextToken field when making another request to return the next batch of results.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// If the total number of results is greater than the maxResults value provided in the request, enter the token returned in the nextToken field in the response in this field to return the next batch of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The field to sort by in the returned list of model copy jobs.
    /// </summary>
    public SortBy? SortBy { get; init; }

    /// <summary>
    /// Specifies whether to sort the results in ascending or descending order.
    /// </summary>
    public SortOrder? SortOrder { get; init; }
}
