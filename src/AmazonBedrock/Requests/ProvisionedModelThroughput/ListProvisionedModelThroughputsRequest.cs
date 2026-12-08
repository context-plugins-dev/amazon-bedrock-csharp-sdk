using System;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Requests.ProvisionedModelThroughput;

/// <summary>
/// The inputs of the ListProvisionedModelThroughputs operation.
/// </summary>
public sealed record ListProvisionedModelThroughputsRequest
{
    /// <summary>
    /// A filter that returns Provisioned Throughputs created after the specified time.
    /// </summary>
    public DateTimeOffset? CreationTimeAfter { get; init; }

    /// <summary>
    /// A filter that returns Provisioned Throughputs created before the specified time.
    /// </summary>
    public DateTimeOffset? CreationTimeBefore { get; init; }

    /// <summary>
    /// A filter that returns Provisioned Throughputs if their statuses matches the value that you specify.
    /// </summary>
    public StatusEqualsAmazonBedrockProvisionedModelThroughputApi? StatusEquals { get; init; }

    /// <summary>
    /// A filter that returns Provisioned Throughputs whose model Amazon Resource Name (ARN) is equal to the value that you specify.
    /// </summary>
    public string? ModelArnEquals { get; init; }

    /// <summary>
    /// A filter that returns Provisioned Throughputs if their name contains the expression that you specify.
    /// </summary>
    public string? NameContains { get; init; }

    /// <summary>
    /// THe maximum number of results to return in the response. If there are more results than the number you specified, the response returns a nextToken value. To see the next batch of results, send the nextToken value in another list request.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// If there are more results than the number you specified in the maxResults field, the response returns a nextToken value. To see the next batch of results, specify the nextToken value in this field.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The field by which to sort the returned list of Provisioned Throughputs.
    /// </summary>
    public SortBy? SortBy { get; init; }

    /// <summary>
    /// The sort order of the results.
    /// </summary>
    public SortOrder? SortOrder { get; init; }
}
