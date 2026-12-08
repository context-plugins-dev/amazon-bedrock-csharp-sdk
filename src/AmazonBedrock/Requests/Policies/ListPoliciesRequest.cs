namespace AmazonBedrock.Requests.Policies;

/// <summary>
/// The inputs of the ListPolicies operation.
/// </summary>
public sealed record ListPoliciesRequest
{
    /// <summary>
    /// The identifier of the policy engine whose policies to retrieve.
    /// </summary>
    public required string PolicyEngineId { get; init; }

    /// <summary>
    /// A pagination token returned from a previous ListPolicies call. Use this token to retrieve the next page of results when the response is paginated.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of policies to return in a single response. If not specified, the default is 10 policies per page, with a maximum of 100 per page.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Optional filter to list policies that apply to a specific resource scope or resource type. This helps narrow down policy results to those relevant for particular Amazon Web Services resources, agent tools, or operational contexts within the policy engine ecosystem.
    /// </summary>
    public string? TargetResourceScope { get; init; }
}
