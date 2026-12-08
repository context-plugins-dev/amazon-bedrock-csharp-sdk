namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the ListPolicyEngineSummaries operation.
/// </summary>
public sealed record ListPolicyEngineSummariesRequest
{
    /// <summary>
    /// A pagination token returned from a previous ListPolicyEngineSummaries call. Use this token to retrieve the next page of results when the response is paginated.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of policy engine summaries to return in a single response.
    /// </summary>
    public int? MaxResults { get; init; }
}
