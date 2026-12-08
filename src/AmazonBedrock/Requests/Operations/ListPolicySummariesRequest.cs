namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the ListPolicySummaries operation.
/// </summary>
public sealed record ListPolicySummariesRequest
{
    /// <summary>
    /// The identifier of the policy engine whose policy summaries to retrieve.
    /// </summary>
    public required string PolicyEngineId { get; init; }

    /// <summary>
    /// A pagination token returned from a previous ListPolicySummaries call. Use this token to retrieve the next page of results when the response is paginated.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of policy summaries to return in a single response.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Optional filter to list policy summaries that apply to a specific resource scope or resource type. This helps narrow down results to those relevant for particular Amazon Web Services resources, agent tools, or operational contexts within the policy engine ecosystem.
    /// </summary>
    public string? TargetResourceScope { get; init; }
}
