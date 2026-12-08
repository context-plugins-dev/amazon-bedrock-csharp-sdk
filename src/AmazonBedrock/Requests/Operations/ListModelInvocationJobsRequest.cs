using System;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the ListModelInvocationJobs operation.
/// </summary>
public sealed record ListModelInvocationJobsRequest
{
    /// <summary>
    /// Specify a time to filter for batch inference jobs that were submitted after the time you specify.
    /// </summary>
    public DateTimeOffset? SubmitTimeAfter { get; init; }

    /// <summary>
    /// Specify a time to filter for batch inference jobs that were submitted before the time you specify.
    /// </summary>
    public DateTimeOffset? SubmitTimeBefore { get; init; }

    /// <summary>
    /// Specify a status to filter for batch inference jobs whose statuses match the string you specify. The following statuses are possible: Submitted – This job has been submitted to a queue for validation. Validating – This job is being validated for the requirements described in Format and upload your batch inference data. The criteria include the following: Your IAM service role has access to the Amazon S3 buckets containing your files. Your files are .jsonl files and each individual record is a JSON object in the correct format. Note that validation doesn't check if the modelInput value matches
    /// </summary>
    public StatusEqualsAmazonBedrockOperationsApi? StatusEquals { get; init; }

    /// <summary>
    /// Specify a string to filter for batch inference jobs whose names contain the string.
    /// </summary>
    public string? NameContains { get; init; }

    /// <summary>
    /// The maximum number of results to return. If there are more results than the number that you specify, a nextToken value is returned. Use the nextToken in a request to return the next batch of results.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// If there were more results than the value you specified in the maxResults field in a previous ListModelInvocationJobs request, the response would have returned a nextToken value. To see the next batch of results, send the nextToken value in another request.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// An attribute by which to sort the results.
    /// </summary>
    public SortBy? SortBy { get; init; }

    /// <summary>
    /// Specifies whether to sort the results by ascending or descending order.
    /// </summary>
    public SortOrder? SortOrder { get; init; }
}
