using System;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Requests.ModelCustomization;

/// <summary>
/// The inputs of the ListCustomModelDeployments operation.
/// </summary>
public sealed record ListCustomModelDeploymentsRequest
{
    /// <summary>
    /// Filters deployments created before the specified date and time.
    /// </summary>
    public DateTimeOffset? CreatedBefore { get; init; }

    /// <summary>
    /// Filters deployments created after the specified date and time.
    /// </summary>
    public DateTimeOffset? CreatedAfter { get; init; }

    /// <summary>
    /// Filters deployments whose names contain the specified string.
    /// </summary>
    public string? NameContains { get; init; }

    /// <summary>
    /// The maximum number of results to return in a single call.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next set of results. Use this token to retrieve additional results when the response is truncated.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The field to sort the results by. The only supported value is CreationTime.
    /// </summary>
    public SortBy? SortBy { get; init; }

    /// <summary>
    /// The sort order for the results. Valid values are Ascending and Descending. Default is Descending.
    /// </summary>
    public SortOrder? SortOrder { get; init; }

    /// <summary>
    /// Filters deployments by status. Valid values are CREATING, ACTIVE, and FAILED.
    /// </summary>
    public StatusEqualsAmazonBedrockModelCustomizationApi? StatusEquals { get; init; }

    /// <summary>
    /// Filters deployments by the Amazon Resource Name (ARN) of the associated custom model.
    /// </summary>
    public string? ModelArnEquals { get; init; }
}
