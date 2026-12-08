using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Requests.InferenceProfiles;

/// <summary>
/// The inputs of the ListInferenceProfiles operation.
/// </summary>
public sealed record ListInferenceProfilesRequest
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
    /// Filters for inference profiles that match the type you specify. SYSTEM_DEFINED – The inference profile is defined by Amazon Bedrock. You can route inference requests across regions with these inference profiles. APPLICATION – The inference profile was created by a user. This type of inference profile can track metrics and costs when invoking the model in it. The inference profile may route requests to one or multiple regions.
    /// </summary>
    public TypeListInferenceProfiles? Type { get; init; }
}
