namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the ListPolicyGenerationSummaries operation.
/// </summary>
public sealed record ListPolicyGenerationSummariesRequest
{
    /// <summary>
    /// The identifier of the policy engine whose policy generation summaries to retrieve.
    /// </summary>
    public required string PolicyEngineId { get; init; }

    /// <summary>
    /// A pagination token returned from a previous ListPolicyGenerationSummaries call. Use this token to retrieve the next page of results when the response is paginated.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of policy generation summaries to return in a single response.
    /// </summary>
    public int? MaxResults { get; init; }
}
