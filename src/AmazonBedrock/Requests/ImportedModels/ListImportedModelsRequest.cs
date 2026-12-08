using System;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Requests.ImportedModels;

/// <summary>
/// The inputs of the ListImportedModels operation.
/// </summary>
public sealed record ListImportedModelsRequest
{
    /// <summary>
    /// Return imported models that created before the specified time.
    /// </summary>
    public DateTimeOffset? CreationTimeBefore { get; init; }

    /// <summary>
    /// Return imported models that were created after the specified time.
    /// </summary>
    public DateTimeOffset? CreationTimeAfter { get; init; }

    /// <summary>
    /// Return imported models only if the model name contains these characters.
    /// </summary>
    public string? NameContains { get; init; }

    /// <summary>
    /// The maximum number of results to return in the response. If the total number of results is greater than this value, use the token returned in the response in the nextToken field when making another request to return the next batch of results.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// If the total number of results is greater than the maxResults value provided in the request, enter the token returned in the nextToken field in the response in this field to return the next batch of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The field to sort by in the returned list of imported models.
    /// </summary>
    public SortBy? SortBy { get; init; }

    /// <summary>
    /// Specifies whetehr to sort the results in ascending or descending order.
    /// </summary>
    public SortOrder? SortOrder { get; init; }
}
