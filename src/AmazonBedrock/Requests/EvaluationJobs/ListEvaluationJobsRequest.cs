using System;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Requests.EvaluationJobs;

/// <summary>
/// The inputs of the ListEvaluationJobs operation.
/// </summary>
public sealed record ListEvaluationJobsRequest
{
    /// <summary>
    /// A filter to only list evaluation jobs created after a specified time.
    /// </summary>
    public DateTimeOffset? CreationTimeAfter { get; init; }

    /// <summary>
    /// A filter to only list evaluation jobs created before a specified time.
    /// </summary>
    public DateTimeOffset? CreationTimeBefore { get; init; }

    /// <summary>
    /// A filter to only list evaluation jobs that are of a certain status.
    /// </summary>
    public StatusEqualsAmazonBedrockEvaluationJobsApi? StatusEquals { get; init; }

    /// <summary>
    /// A filter to only list evaluation jobs that are either model evaluations or knowledge base evaluations.
    /// </summary>
    public ApplicationTypeEquals? ApplicationTypeEquals { get; init; }

    /// <summary>
    /// A filter to only list evaluation jobs that contain a specified string in the job name.
    /// </summary>
    public string? NameContains { get; init; }

    /// <summary>
    /// The maximum number of results to return.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Continuation token from the previous response, for Amazon Bedrock to list the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// Specifies a creation time to sort the list of evaluation jobs by when they were created.
    /// </summary>
    public SortBy? SortBy { get; init; }

    /// <summary>
    /// Specifies whether to sort the list of evaluation jobs by either ascending or descending order.
    /// </summary>
    public SortOrder? SortOrder { get; init; }
}
