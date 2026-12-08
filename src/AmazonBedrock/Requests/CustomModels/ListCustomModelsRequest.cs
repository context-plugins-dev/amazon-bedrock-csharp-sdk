using System;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Requests.CustomModels;

/// <summary>
/// The inputs of the ListCustomModels operation.
/// </summary>
public sealed record ListCustomModelsRequest
{
    /// <summary>
    /// Return custom models created before the specified time.
    /// </summary>
    public DateTimeOffset? CreationTimeBefore { get; init; }

    /// <summary>
    /// Return custom models created after the specified time.
    /// </summary>
    public DateTimeOffset? CreationTimeAfter { get; init; }

    /// <summary>
    /// Return custom models only if the job name contains these characters.
    /// </summary>
    public string? NameContains { get; init; }

    /// <summary>
    /// Return custom models only if the base model Amazon Resource Name (ARN) matches this parameter.
    /// </summary>
    public string? BaseModelArnEquals { get; init; }

    /// <summary>
    /// Return custom models only if the foundation model Amazon Resource Name (ARN) matches this parameter.
    /// </summary>
    public string? FoundationModelArnEquals { get; init; }

    /// <summary>
    /// The maximum number of results to return in the response. If the total number of results is greater than this value, use the token returned in the response in the nextToken field when making another request to return the next batch of results.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// If the total number of results is greater than the maxResults value provided in the request, enter the token returned in the nextToken field in the response in this field to return the next batch of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The field to sort by in the returned list of models.
    /// </summary>
    public SortBy? SortBy { get; init; }

    /// <summary>
    /// The sort order of the results.
    /// </summary>
    public SortOrder? SortOrder { get; init; }

    /// <summary>
    /// Return custom models depending on if the current account owns them (true) or if they were shared with the current account (false).
    /// </summary>
    public bool? IsOwned { get; init; }

    /// <summary>
    /// The status of them model to filter results by. Possible values include: Creating - Include only models that are currently being created and validated. Active - Include only models that have been successfully created and are ready for use. Failed - Include only models where the creation process failed. If you don't specify a status, the API returns models in all states.
    /// </summary>
    public ModelStatusListCustomModels? ModelStatus { get; init; }
}
