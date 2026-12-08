namespace AmazonBedrock.Requests.PolicyGenerations;

/// <summary>
/// The inputs of the ListPolicyGenerations operation.
/// </summary>
public sealed record ListPolicyGenerationsRequest
{
    /// <summary>
    /// The identifier of the policy engine whose policy generations to retrieve.
    /// </summary>
    public required string PolicyEngineId { get; init; }

    /// <summary>
    /// A pagination token for retrieving additional policy generations when results are paginated.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of policy generations to return in a single response.
    /// </summary>
    public int? MaxResults { get; init; }
}
